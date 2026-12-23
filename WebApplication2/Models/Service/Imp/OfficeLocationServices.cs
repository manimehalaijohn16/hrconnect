using Eng360Web.Models.Repository.Interface;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.ViewModel;
using Newtonsoft.Json.Linq;
using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace Eng360Web.Models.Service.Imp
{
    public class OfficeLocationServices : IOfficeLocationServices
    {
        private readonly IOfficeLocationRepository officeLocationRepository;
        private readonly Logger logger = LogManager.GetCurrentClassLogger();

        // In-memory cache for reverse geocoding to prevent excessive requests
        private static readonly ConcurrentDictionary<string, ReverseGeocodeResult> GeocodeCache =
            new ConcurrentDictionary<string, ReverseGeocodeResult>();

        static OfficeLocationServices()
        {
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch { }
        }

        public OfficeLocationServices(IOfficeLocationRepository _officeLocationRepository)
        {
            officeLocationRepository = _officeLocationRepository;
        }

        public List<OfficeLocationViewModel> GetAllLocations(string search = null, string locationType = null, string status = null, string letter = null)
        {
            return officeLocationRepository.GetAllLocations(search, locationType, status, letter);
        }

        public OfficeLocationViewModel GetLocationById(int locationId)
        {
            return officeLocationRepository.GetLocationById(locationId);
        }

        public int CreateLocation(OfficeLocationViewModel location)
        {
            ValidateLocation(location, isUpdate: false);
            return officeLocationRepository.CreateLocation(location);
        }

        public int UpdateLocation(OfficeLocationViewModel location)
        {
            ValidateLocation(location, isUpdate: true);
            return officeLocationRepository.UpdateLocation(location);
        }

        public int DeleteLocation(int locationId)
        {
            return officeLocationRepository.DeleteLocation(locationId);
        }

        public int ToggleStatus(int locationId, int status)
        {
            return officeLocationRepository.ToggleStatus(locationId, status);
        }

        public bool IsDuplicate(string locationName, string officeCode, int? excludeId = null)
        {
            return officeLocationRepository.IsDuplicate(locationName, officeCode, excludeId);
        }

        private void ValidateLocation(OfficeLocationViewModel location, bool isUpdate)
        {
            if (location == null)
            {
                throw new ArgumentNullException(nameof(location), "Location data cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(location.LocationName))
            {
                throw new ArgumentException("Location Name is required.", nameof(location.LocationName));
            }

            if (string.IsNullOrWhiteSpace(location.LocationType))
            {
                location.LocationType = "Office";
            }

            if (location.LocationType.Equals("Client", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(location.ClientName))
            {
                throw new ArgumentException("Client Name is required when Location Type is Client.", nameof(location.ClientName));
            }

            if (string.IsNullOrWhiteSpace(location.AddressLine1))
            {
                throw new ArgumentException("Address Line 1 is required.", nameof(location.AddressLine1));
            }

            if (string.IsNullOrWhiteSpace(location.City))
            {
                throw new ArgumentException("City is required.", nameof(location.City));
            }

            if (string.IsNullOrWhiteSpace(location.State))
            {
                throw new ArgumentException("State is required.", nameof(location.State));
            }

            if (string.IsNullOrWhiteSpace(location.Country))
            {
                location.Country = "India";
            }

            if (string.IsNullOrWhiteSpace(location.PostalCode))
            {
                throw new ArgumentException("Postal Code is required.", nameof(location.PostalCode));
            }

            if (!location.Latitude.HasValue || location.Latitude.Value < -90m || location.Latitude.Value > 90m)
            {
                throw new ArgumentOutOfRangeException(nameof(location.Latitude), "Valid Latitude between -90 and 90 is required.");
            }

            if (!location.Longitude.HasValue || location.Longitude.Value < -180m || location.Longitude.Value > 180m)
            {
                throw new ArgumentOutOfRangeException(nameof(location.Longitude), "Valid Longitude between -180 and 180 is required.");
            }

            if (location.AllowedRadius <= 0)
            {
                location.AllowedRadius = 100;
            }

            int? excludeId = isUpdate ? location.LocationID : (int?)null;
            if (officeLocationRepository.IsDuplicate(location.LocationName, location.OfficeCode, excludeId))
            {
                throw new InvalidOperationException("A location with the same name or office code already exists.");
            }
        }

        public LocationExtractionResult ExtractLocationFromInput(string input)
        {
            var result = new LocationExtractionResult();

            if (string.IsNullOrWhiteSpace(input))
            {
                result.Success = false;
                result.Message = "Please paste a WhatsApp location link, Google Maps URL, or coordinate pair.";
                return result;
            }

            input = input.Trim();

            // 1. Direct coordinate pair format: e.g. "11.016844, 76.955832", "11.016844,76.955832", or space-separated
            var directCoordMatch = Regex.Match(input, @"^\s*(-?\d{1,2}(?:\.\d+)?)[,\s]+(-?\d{1,3}(?:\.\d+)?)\s*$");
            if (directCoordMatch.Success)
            {
                decimal lat, lon;
                if (TryParseCoordinates(directCoordMatch.Groups[1].Value, directCoordMatch.Groups[2].Value, out lat, out lon))
                {
                    result.Success = true;
                    result.Latitude = lat;
                    result.Longitude = lon;
                    result.Message = "Coordinates extracted successfully.";
                    result.AddressDetails = ReverseGeocode(lat, lon);
                    return result;
                }
            }

            // 2. Check if text contains a URL
            var urlMatch = Regex.Match(input, @"https?://[^\s""'<>]+", RegexOptions.IgnoreCase);
            string urlToProcess = urlMatch.Success ? urlMatch.Value : input;

            // 3. Try extracting coordinates directly from URL without network call
            decimal urlLat, urlLon;
            if (TryExtractCoordinatesFromUrl(urlToProcess, out urlLat, out urlLon))
            {
                result.Success = true;
                result.Latitude = urlLat;
                result.Longitude = urlLon;
                result.ResolvedUrl = urlToProcess;
                result.Message = "Coordinates extracted from link.";
                result.AddressDetails = ReverseGeocode(urlLat, urlLon);
                return result;
            }

            // 4. If it is a link, resolve redirects safely
            if (urlMatch.Success)
            {
                try
                {
                    string resolvedUrl = SafeResolveRedirectUrl(urlToProcess);
                    result.ResolvedUrl = resolvedUrl;

                    decimal resLat, resLon;
                    if (!string.IsNullOrEmpty(resolvedUrl) && TryExtractCoordinatesFromUrl(resolvedUrl, out resLat, out resLon))
                    {
                        result.Success = true;
                        result.Latitude = resLat;
                        result.Longitude = resLon;
                        result.Message = "Short link resolved and coordinates extracted.";
                        result.AddressDetails = ReverseGeocode(resLat, resLon);
                        return result;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = "The link was resolved, but no explicit coordinates could be identified. Never guess coordinates; please use Capture GPS or select on the map.";
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    logger.Warn(ex, "Failed to resolve shared map link: {0}", urlToProcess);
                    result.Success = false;
                    result.Message = "Could not safely resolve the shared map link. Please check that the link is valid or enter coordinates manually.";
                    return result;
                }
            }

            // 5. Fallback regex to search for any valid coordinate pair in the text
            var embeddedCoordMatch = Regex.Match(input, @"(?:lat(?:itude)?[:\s=]+)?(-?\d{1,2}\.\d{3,})[,\s]+(?:lon(?:gitude)?[:\s=]+)?(-?\d{1,3}\.\d{3,})", RegexOptions.IgnoreCase);
            if (embeddedCoordMatch.Success)
            {
                decimal embLat, embLon;
                if (TryParseCoordinates(embeddedCoordMatch.Groups[1].Value, embeddedCoordMatch.Groups[2].Value, out embLat, out embLon))
                {
                    result.Success = true;
                    result.Latitude = embLat;
                    result.Longitude = embLon;
                    result.Message = "Coordinates found in message text.";
                    result.AddressDetails = ReverseGeocode(embLat, embLon);
                    return result;
                }
            }

            result.Success = false;
            result.Message = "Could not detect valid coordinates in the provided link or text. Never guess coordinates; please use Capture GPS or click on the map.";
            return result;
        }

        private bool TryExtractCoordinatesFromUrl(string url, out decimal lat, out decimal lon)
        {
            lat = 0;
            lon = 0;

            if (string.IsNullOrWhiteSpace(url)) return false;

            string unescaped = url;
            try
            {
                unescaped = Uri.UnescapeDataString(url);
            }
            catch { }

            // Format 0: #extracted=lat,lon (from body resolver)
            var extMatch = Regex.Match(unescaped, @"#extracted=(-?\d{1,2}\.\d+),(-?\d{1,3}\.\d+)");
            if (extMatch.Success && TryParseCoordinates(extMatch.Groups[1].Value, extMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            // Format 1: @latitude,longitude (e.g., https://www.google.com/maps/place/.../@11.0168445,76.9558321,17z)
            var atMatch = Regex.Match(unescaped, @"@(-?\d{1,2}\.\d+),(-?\d{1,3}\.\d+)");
            if (atMatch.Success && TryParseCoordinates(atMatch.Groups[1].Value, atMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            // Format 2: ?q=latitude,longitude or ?ll=... or ?query=... or ?daddr=... or ?saddr=... or loc:lat,lon
            var queryMatch = Regex.Match(unescaped, @"[?&](?:q|ll|query|daddr|saddr|center|destination|origin)=(?:loc:)?(-?\d{1,2}\.\d+)[,\s+](-?\d{1,3}\.\d+)");
            if (queryMatch.Success && TryParseCoordinates(queryMatch.Groups[1].Value, queryMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            // Format 3: !3dlatitude!4dlongitude (common in Google Maps place embed URLs)
            var dMatch = Regex.Match(unescaped, @"!3d(-?\d{1,2}\.\d+)!4d(-?\d{1,3}\.\d+)");
            if (dMatch.Success && TryParseCoordinates(dMatch.Groups[1].Value, dMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            // Format 4: search/latitude,longitude or place/latitude,longitude
            var searchMatch = Regex.Match(unescaped, @"/(?:search|place)/(-?\d{1,2}\.\d+)[,\s+]+(-?\d{1,3}\.\d+)");
            if (searchMatch.Success && TryParseCoordinates(searchMatch.Groups[1].Value, searchMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            // Format 5: OpenStreetMap mlat & mlon
            var osmMatch1 = Regex.Match(unescaped, @"[?&]mlat=(-?\d{1,2}\.\d+)&mlon=(-?\d{1,3}\.\d+)");
            if (osmMatch1.Success && TryParseCoordinates(osmMatch1.Groups[1].Value, osmMatch1.Groups[2].Value, out lat, out lon))
            {
                return true;
            }
            var osmMatch2 = Regex.Match(unescaped, @"[?&]mlon=(-?\d{1,3}\.\d+)&mlat=(-?\d{1,2}\.\d+)");
            if (osmMatch2.Success && TryParseCoordinates(osmMatch2.Groups[2].Value, osmMatch2.Groups[1].Value, out lat, out lon))
            {
                return true;
            }

            // Format 6: OpenStreetMap hash #map=16/lat/lon
            var osmHash = Regex.Match(unescaped, @"(?:#map=\d+|/map/\d+)/(-?\d{1,2}\.\d+)/(-?\d{1,3}\.\d+)");
            if (osmHash.Success && TryParseCoordinates(osmHash.Groups[1].Value, osmHash.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            // Format 7: geo:latitude,longitude
            var geoMatch = Regex.Match(unescaped, @"geo:(-?\d{1,2}\.\d+),(-?\d{1,3}\.\d+)");
            if (geoMatch.Success && TryParseCoordinates(geoMatch.Groups[1].Value, geoMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            return false;
        }

        private bool TryParseCoordinates(string latStr, string lonStr, out decimal lat, out decimal lon)
        {
            lat = 0;
            lon = 0;

            if (decimal.TryParse(latStr, NumberStyles.Float, CultureInfo.InvariantCulture, out lat) &&
                decimal.TryParse(lonStr, NumberStyles.Float, CultureInfo.InvariantCulture, out lon))
            {
                if (lat >= -90m && lat <= 90m && lon >= -180m && lon <= 180m)
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsSupportedShortLinkDomain(string url)
        {
            try
            {
                var uri = new Uri(url);
                string host = uri.Host.ToLowerInvariant();
                return host == "maps.app.goo.gl" ||
                       host == "goo.gl" ||
                       host.EndsWith(".google.com") ||
                       host == "google.com";
            }
            catch
            {
                return false;
            }
        }

        private string SafeResolveRedirectUrl(string shortUrl)
        {
            var uri = new Uri(shortUrl);

            // Permitted scheme check
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException("Invalid URL scheme. Only HTTP and HTTPS are permitted.");
            }

            // SSRF Protection: verify resolved IP is not loopback, private or link-local
            ValidateIpSafe(uri.Host);

            int maxRedirects = 5;
            string currentUrl = shortUrl;

            for (int i = 0; i < maxRedirects; i++)
            {
                var request = (HttpWebRequest)WebRequest.Create(currentUrl);
                request.Method = "GET";
                request.AllowAutoRedirect = false;
                request.Timeout = 6000;
                request.ReadWriteTimeout = 6000;
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

                try
                {
                    using (var response = (HttpWebResponse)request.GetResponse())
                    {
                        if ((int)response.StatusCode >= 300 && (int)response.StatusCode < 400)
                        {
                            string location = response.Headers["Location"];
                            if (string.IsNullOrWhiteSpace(location))
                            {
                                break;
                            }

                            if (!Uri.IsWellFormedUriString(location, UriKind.Absolute))
                            {
                                location = new Uri(new Uri(currentUrl), location).ToString();
                            }

                            var nextUri = new Uri(location);
                            ValidateIpSafe(nextUri.Host);

                            currentUrl = location;

                            // If the redirect URL already contains coordinates, stop early
                            decimal dummyLat, dummyLon;
                            if (TryExtractCoordinatesFromUrl(currentUrl, out dummyLat, out dummyLon))
                            {
                                return currentUrl;
                            }
                        }
                        else if (response.StatusCode == HttpStatusCode.OK)
                        {
                            // If landed on 200 OK page, read up to 32KB of HTML to find coordinates if any
                            using (var stream = response.GetResponseStream())
                            using (var reader = new StreamReader(stream))
                            {
                                char[] buffer = new char[32768];
                                int read = reader.ReadBlock(buffer, 0, buffer.Length);
                                string body = new string(buffer, 0, read);
                                decimal bodyLat, bodyLon;
                                if (TryExtractCoordinatesFromBody(body, out bodyLat, out bodyLon))
                                {
                                    return currentUrl + "#extracted=" + bodyLat.ToString(CultureInfo.InvariantCulture) + "," + bodyLon.ToString(CultureInfo.InvariantCulture);
                                }
                            }
                            break;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                catch (WebException wex)
                {
                    var errResp = wex.Response as HttpWebResponse;
                    if (errResp != null && (int)errResp.StatusCode >= 300 && (int)errResp.StatusCode < 400)
                    {
                        string location = errResp.Headers["Location"];
                        if (!string.IsNullOrWhiteSpace(location))
                        {
                            if (!Uri.IsWellFormedUriString(location, UriKind.Absolute))
                            {
                                location = new Uri(new Uri(currentUrl), location).ToString();
                            }
                            currentUrl = location;
                            decimal dummyLat, dummyLon;
                            if (TryExtractCoordinatesFromUrl(currentUrl, out dummyLat, out dummyLon))
                            {
                                return currentUrl;
                            }
                            continue;
                        }
                    }
                    break;
                }
            }

            return currentUrl;
        }

        private bool TryExtractCoordinatesFromBody(string body, out decimal lat, out decimal lon)
        {
            lat = 0;
            lon = 0;
            if (string.IsNullOrWhiteSpace(body)) return false;

            // 1. staticmap?center=lat,lon or center=lat%2Clon
            var centerMatch = Regex.Match(body, @"center=(-?\d{1,2}\.\d+)(?:,|%2C|\+)(-?\d{1,3}\.\d+)", RegexOptions.IgnoreCase);
            if (centerMatch.Success && TryParseCoordinates(centerMatch.Groups[1].Value, centerMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            // 2. @lat,lon in meta content
            var atMatch = Regex.Match(body, @"@(-?\d{1,2}\.\d+),(-?\d{1,3}\.\d+)");
            if (atMatch.Success && TryParseCoordinates(atMatch.Groups[1].Value, atMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            // 3. !3dlat!4dlon in body
            var dMatch = Regex.Match(body, @"!3d(-?\d{1,2}\.\d+)!4d(-?\d{1,3}\.\d+)");
            if (dMatch.Success && TryParseCoordinates(dMatch.Groups[1].Value, dMatch.Groups[2].Value, out lat, out lon))
            {
                return true;
            }

            return false;
        }

        private void ValidateIpSafe(string host)
        {
            var addresses = Dns.GetHostAddresses(host);
            foreach (var ip in addresses)
            {
                if (IPAddress.IsLoopback(ip) || IsPrivateIp(ip))
                {
                    throw new InvalidOperationException("Access to internal or private addresses is strictly prohibited.");
                }
            }
        }

        private bool IsPrivateIp(IPAddress ip)
        {
            if (ip.AddressFamily == AddressFamily.InterNetworkV6)
            {
                return ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal;
            }

            byte[] bytes = ip.GetAddressBytes();
            // 10.0.0.0 - 10.255.255.255
            if (bytes[0] == 10) return true;
            // 172.16.0.0 - 172.31.255.255
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
            // 192.168.0.0 - 192.168.255.255
            if (bytes[0] == 192 && bytes[1] == 168) return true;
            // 169.254.0.0 - 169.254.255.255 (Link-Local)
            if (bytes[0] == 169 && bytes[1] == 254) return true;
            // 0.0.0.0
            if (bytes[0] == 0) return true;

            return false;
        }

        public ReverseGeocodeResult ReverseGeocode(decimal latitude, decimal longitude)
        {
            string cacheKey = string.Format(CultureInfo.InvariantCulture, "{0:F5},{1:F5}", latitude, longitude);
            ReverseGeocodeResult cached;
            if (GeocodeCache.TryGetValue(cacheKey, out cached))
            {
                return cached;
            }

            var result = new ReverseGeocodeResult
            {
                Success = false,
                Country = "India"
            };

            try
            {
                string url = string.Format(
                    CultureInfo.InvariantCulture,
                    "https://nominatim.openstreetmap.org/reverse?format=json&lat={0}&lon={1}&zoom=18&addressdetails=1",
                    latitude,
                    longitude
                );

                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.Timeout = 8000;
                request.ReadWriteTimeout = 8000;
                request.UserAgent = "SmartTimeSheet-OfficeLocation/1.0 (admin@cybervault.in)";
                request.Accept = "application/json";

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var stream = response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string json = reader.ReadToEnd();
                    var jObj = JObject.Parse(json);

                    string displayName = jObj["display_name"]?.ToString() ?? "";
                    var addr = jObj["address"] as JObject;

                    result = ParseAddressDetails(addr, displayName);
                }

                GeocodeCache[cacheKey] = result;
            }
            catch (Exception ex)
            {
                logger.Warn(ex, "Reverse geocoding failed for {0}, {1}", latitude, longitude);
            }

            return result;
        }

        public ForwardGeocodeResult ForwardGeocode(string address, string city = null, string state = null, string country = null, string postalCode = null)
        {
            var result = new ForwardGeocodeResult { Success = false };

            var queryParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(address)) queryParts.Add(address.Trim());
            if (!string.IsNullOrWhiteSpace(city)) queryParts.Add(city.Trim());
            if (!string.IsNullOrWhiteSpace(state)) queryParts.Add(state.Trim());
            if (!string.IsNullOrWhiteSpace(postalCode)) queryParts.Add(postalCode.Trim());
            if (!string.IsNullOrWhiteSpace(country)) queryParts.Add(country.Trim());
            else queryParts.Add("India");

            string fullQuery = string.Join(", ", queryParts);
            if (string.IsNullOrWhiteSpace(fullQuery))
            {
                result.Message = "Please enter an address, city, or postal code to detect location.";
                return result;
            }

            try
            {
                var candidates = QueryNominatimSearch(fullQuery);
                // If 0 results and fullQuery was detailed, fallback to city/state/postalCode/country
                if ((candidates == null || candidates.Count == 0) && queryParts.Count > 2)
                {
                    var fallbackParts = new List<string>();
                    if (!string.IsNullOrWhiteSpace(city)) fallbackParts.Add(city.Trim());
                    if (!string.IsNullOrWhiteSpace(state)) fallbackParts.Add(state.Trim());
                    if (!string.IsNullOrWhiteSpace(postalCode)) fallbackParts.Add(postalCode.Trim());
                    if (!string.IsNullOrWhiteSpace(country)) fallbackParts.Add(country.Trim());
                    else fallbackParts.Add("India");

                    string fallbackQuery = string.Join(", ", fallbackParts);
                    if (!string.IsNullOrWhiteSpace(fallbackQuery))
                    {
                        candidates = QueryNominatimSearch(fallbackQuery);
                    }
                }

                if (candidates != null && candidates.Count > 0)
                {
                    result.Success = true;
                    result.Candidates = candidates;
                    var best = candidates[0];
                    result.Latitude = best.Latitude;
                    result.Longitude = best.Longitude;
                    result.DisplayName = best.DisplayName;
                    result.AddressDetails = best.AddressDetails;
                    result.Message = "Location detected successfully.";
                    return result;
                }

                result.Success = false;
                result.Message = "No matching location found for the entered address. Please verify spelling or use live GPS / map pin.";
                return result;
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error in ForwardGeocode for query: {0}", fullQuery);
                result.Success = false;
                result.Message = "Error performing geocoding search: " + ex.Message;
                return result;
            }
        }

        private List<ForwardGeocodeCandidate> QueryNominatimSearch(string query)
        {
            var list = new List<ForwardGeocodeCandidate>();
            string url = string.Format(
                CultureInfo.InvariantCulture,
                "https://nominatim.openstreetmap.org/search?format=json&q={0}&limit=5&addressdetails=1",
                Uri.EscapeDataString(query)
            );

            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Timeout = 8000;
            request.ReadWriteTimeout = 8000;
            request.UserAgent = "SmartTimeSheet-OfficeLocation/1.0 (admin@cybervault.in)";
            request.Accept = "application/json";

            using (var response = (HttpWebResponse)request.GetResponse())
            using (var stream = response.GetResponseStream())
            using (var reader = new StreamReader(stream))
            {
                string json = reader.ReadToEnd();
                var jArray = JArray.Parse(json);
                foreach (var item in jArray)
                {
                    decimal lat, lon;
                    string latStr = item["lat"]?.ToString();
                    string lonStr = item["lon"]?.ToString();
                    if (TryParseCoordinates(latStr, lonStr, out lat, out lon))
                    {
                        string disp = item["display_name"]?.ToString() ?? "";
                        var addrObj = item["address"] as JObject;
                        var addrDetails = ParseAddressDetails(addrObj, disp);

                        list.Add(new ForwardGeocodeCandidate
                        {
                            Latitude = lat,
                            Longitude = lon,
                            DisplayName = disp,
                            AddressDetails = addrDetails
                        });
                    }
                }
            }
            return list;
        }

        private ReverseGeocodeResult ParseAddressDetails(JObject addr, string displayName)
        {
            var res = new ReverseGeocodeResult
            {
                Success = true,
                DisplayName = displayName ?? "",
                Country = "India"
            };

            if (addr != null)
            {
                // 1. Line 1:
                string houseNumber = addr["house_number"]?.ToString() ?? addr["house_name"]?.ToString() ?? "";
                string road = addr["road"]?.ToString() ?? addr["street"]?.ToString() ?? addr["pedestrian"]?.ToString() ?? addr["footway"]?.ToString() ?? addr["cycleway"]?.ToString() ?? addr["highway"]?.ToString() ?? addr["path"]?.ToString() ?? "";
                string placeName = addr["amenity"]?.ToString() ?? addr["building"]?.ToString() ?? addr["office"]?.ToString() ?? addr["shop"]?.ToString() ?? addr["commercial"]?.ToString() ?? addr["industrial"]?.ToString() ?? addr["tourism"]?.ToString() ?? addr["leisure"]?.ToString() ?? addr["historic"]?.ToString() ?? "";

                string line1 = "";
                if (!string.IsNullOrWhiteSpace(placeName) && !string.IsNullOrWhiteSpace(road))
                {
                    line1 = (houseNumber + " " + placeName).Trim() + ", " + road;
                }
                else if (!string.IsNullOrWhiteSpace(road))
                {
                    line1 = (houseNumber + " " + road).Trim();
                }
                else if (!string.IsNullOrWhiteSpace(placeName))
                {
                    line1 = (houseNumber + " " + placeName).Trim();
                }
                else
                {
                    line1 = addr["suburb"]?.ToString() ?? addr["neighbourhood"]?.ToString() ?? addr["residential"]?.ToString() ?? "";
                    if (string.IsNullOrWhiteSpace(line1) && !string.IsNullOrWhiteSpace(displayName))
                    {
                        line1 = displayName.Split(',')[0].Trim();
                    }
                }
                res.AddressLine1 = line1;

                // 2. Line 2:
                string suburb = addr["suburb"]?.ToString() ?? "";
                string neighbourhood = addr["neighbourhood"]?.ToString() ?? "";
                string cityDistrict = addr["city_district"]?.ToString() ?? addr["quarter"]?.ToString() ?? addr["residential"]?.ToString() ?? "";
                string locality = addr["locality"]?.ToString() ?? "";

                string line2 = "";
                if (!string.IsNullOrWhiteSpace(suburb) && !line1.Contains(suburb))
                {
                    line2 = suburb;
                }
                else if (!string.IsNullOrWhiteSpace(neighbourhood) && !line1.Contains(neighbourhood))
                {
                    line2 = neighbourhood;
                }
                else if (!string.IsNullOrWhiteSpace(cityDistrict) && !line1.Contains(cityDistrict))
                {
                    line2 = cityDistrict;
                }
                else if (!string.IsNullOrWhiteSpace(locality) && !line1.Contains(locality))
                {
                    line2 = locality;
                }
                res.AddressLine2 = line2;

                // 3. City:
                string city = addr["city"]?.ToString() ?? addr["town"]?.ToString() ?? addr["village"]?.ToString() ?? addr["municipality"]?.ToString() ?? addr["city_district"]?.ToString() ?? addr["county"]?.ToString() ?? addr["state_district"]?.ToString() ?? addr["suburb"]?.ToString() ?? "";
                res.City = city;

                // 4. State:
                string state = addr["state"]?.ToString() ?? addr["province"]?.ToString() ?? addr["region"]?.ToString() ?? addr["state_district"]?.ToString() ?? "";
                res.State = state;

                // 5. Country:
                string country = addr["country"]?.ToString() ?? "";
                res.Country = !string.IsNullOrWhiteSpace(country) ? country : "India";

                // 6. Postal Code:
                string postalCode = addr["postcode"]?.ToString() ?? addr["postal_code"]?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(postalCode) && !string.IsNullOrWhiteSpace(displayName))
                {
                    var match = Regex.Match(displayName, @"\b\d{6}\b");
                    if (match.Success)
                    {
                        postalCode = match.Value;
                    }
                }
                res.PostalCode = postalCode;
            }
            else if (!string.IsNullOrWhiteSpace(displayName))
            {
                var parts = displayName.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0) res.AddressLine1 = parts[0].Trim();
                if (parts.Length > 1) res.AddressLine2 = parts[1].Trim();
                if (parts.Length > 2) res.City = parts[2].Trim();
                if (parts.Length > 3) res.State = parts[parts.Length - 2].Trim();
                if (parts.Length > 0) res.Country = parts[parts.Length - 1].Trim();
                var match = Regex.Match(displayName, @"\b\d{6}\b");
                if (match.Success) res.PostalCode = match.Value;
            }

            return res;
        }
    }
}
