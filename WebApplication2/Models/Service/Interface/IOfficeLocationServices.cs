using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Service.Interface
{
    public class LocationExtractionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string ResolvedUrl { get; set; }
        public ReverseGeocodeResult AddressDetails { get; set; }
    }

    public class ReverseGeocodeResult
    {
        public bool Success { get; set; }
        public string DisplayName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
    }

    public class ForwardGeocodeCandidate
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string DisplayName { get; set; }
        public ReverseGeocodeResult AddressDetails { get; set; }
    }

    public class ForwardGeocodeResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string DisplayName { get; set; }
        public ReverseGeocodeResult AddressDetails { get; set; }
        public List<ForwardGeocodeCandidate> Candidates { get; set; } = new List<ForwardGeocodeCandidate>();
    }

    public interface IOfficeLocationServices
    {
        List<OfficeLocationViewModel> GetAllLocations(string search = null, string locationType = null, string status = null, string letter = null);
        OfficeLocationViewModel GetLocationById(int locationId);
        int CreateLocation(OfficeLocationViewModel location);
        int UpdateLocation(OfficeLocationViewModel location);
        int DeleteLocation(int locationId);
        int ToggleStatus(int locationId, int status);
        bool IsDuplicate(string locationName, string officeCode, int? excludeId = null);
        LocationExtractionResult ExtractLocationFromInput(string input);
        ReverseGeocodeResult ReverseGeocode(decimal latitude, decimal longitude);
        ForwardGeocodeResult ForwardGeocode(string address, string city = null, string state = null, string country = null, string postalCode = null);
    }
}
