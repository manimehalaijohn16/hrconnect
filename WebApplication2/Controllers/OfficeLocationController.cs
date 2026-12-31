using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Web.Mvc;

namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin)]
    public class OfficeLocationController : SuperBaseController
    {
        private readonly IOfficeLocationServices officeLocationService;
        private readonly Logger logger = LogManager.GetCurrentClassLogger();

        public OfficeLocationController(IOfficeLocationServices _officeLocationService)
        {
            officeLocationService = _officeLocationService;
        }

        // GET: OfficeLocation
        public ActionResult Index(string search = null, string locationType = null, string status = null, string letter = null)
        {
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentType = locationType;
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentLetter = letter;

            var locations = officeLocationService.GetAllLocations(search, locationType, status, letter);
            return View(locations);
        }

        // GET: OfficeLocation/Create
        public ActionResult Create()
        {
            var model = new OfficeLocationViewModel
            {
                LocationType = "Office",
                Country = "India",
                AllowedRadius = 100,
                AttendanceEnabled = true,
                IsActive = 1
            };

            return PartialView(model);
        }

        // POST: OfficeLocation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OfficeLocationViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return getFailedOperation("Please fill all mandatory fields correctly.");
                }

                if (model.LocationType == "Client" && string.IsNullOrWhiteSpace(model.ClientName))
                {
                    return getFailedOperation("Client Name is required when Location Type is Client.");
                }

                if (!model.Latitude.HasValue || model.Latitude < -90m || model.Latitude > 90m)
                {
                    return getFailedOperation("Valid Latitude between -90 and 90 is required.");
                }

                if (!model.Longitude.HasValue || model.Longitude < -180m || model.Longitude > 180m)
                {
                    return getFailedOperation("Valid Longitude between -180 and 180 is required.");
                }

                if (officeLocationService.IsDuplicate(model.LocationName, model.OfficeCode))
                {
                    return getFailedOperation("A location with the same name or office code already exists.");
                }

                model.CreatedBy = AppSession.GetCurrentUserId();
                var result = officeLocationService.CreateLocation(model);

                return result > 0 ? getSuccessfulOperation() : getFailedOperation("Failed to save location.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error creating office location");
                return getFailedOperation("An error occurred while saving the location: " + ex.Message);
            }
        }

        // GET: OfficeLocation/Edit/5
        public ActionResult Edit(int id)
        {
            var location = officeLocationService.GetLocationById(id);
            if (location == null)
            {
                return HttpNotFound();
            }

            return PartialView(location);
        }

        // POST: OfficeLocation/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(OfficeLocationViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return getFailedOperation("Please fill all mandatory fields correctly.");
                }

                if (model.LocationType == "Client" && string.IsNullOrWhiteSpace(model.ClientName))
                {
                    return getFailedOperation("Client Name is required when Location Type is Client.");
                }

                if (!model.Latitude.HasValue || model.Latitude < -90m || model.Latitude > 90m)
                {
                    return getFailedOperation("Valid Latitude between -90 and 90 is required.");
                }

                if (!model.Longitude.HasValue || model.Longitude < -180m || model.Longitude > 180m)
                {
                    return getFailedOperation("Valid Longitude between -180 and 180 is required.");
                }

                if (officeLocationService.IsDuplicate(model.LocationName, model.OfficeCode, model.LocationID))
                {
                    return getFailedOperation("Another location with the same name or office code already exists.");
                }

                model.UpdatedBy = AppSession.GetCurrentUserId();
                var result = officeLocationService.UpdateLocation(model);

                return result > 0 ? getSuccessfulOperation() : getFailedOperation("Failed to update location.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Error updating office location {model.LocationID}");
                return getFailedOperation("An error occurred while updating the location: " + ex.Message);
            }
        }

        // GET: OfficeLocation/Details/5
        public ActionResult Details(int id)
        {
            var location = officeLocationService.GetLocationById(id);
            if (location == null)
            {
                return HttpNotFound();
            }

            return PartialView(location);
        }

        // POST: OfficeLocation/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                var result = officeLocationService.DeleteLocation(id);
                return result > 0 ? getSuccessfulOperation() : getFailedOperation("Failed to delete location.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Error deleting office location {id}");
                return getFailedOperation("An error occurred while deleting the location.");
            }
        }

        // POST: OfficeLocation/ToggleStatus
        [HttpPost]
        public ActionResult ToggleStatus(int id, int status)
        {
            try
            {
                var result = officeLocationService.ToggleStatus(id, status);
                return result > 0 ? getSuccessfulOperation() : getFailedOperation("Failed to update location status.");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"Error toggling status for location {id}");
                return getFailedOperation("An error occurred while updating status.");
            }
        }

        // POST: OfficeLocation/ExtractLocation
        [HttpGet]
        [HttpPost]
        public ActionResult ExtractLocation(string input, string url)
        {
            try
            {
                var target = !string.IsNullOrWhiteSpace(input) ? input : url;
                if (string.IsNullOrWhiteSpace(target))
                {
                    return Json(new LocationExtractionResult
                    {
                        Success = false,
                        Message = "Please provide a valid location link or coordinate string."
                    }, JsonRequestBehavior.AllowGet);
                }

                var result = officeLocationService.ExtractLocationFromInput(target);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error extracting location");
                return Json(new LocationExtractionResult
                {
                    Success = false,
                    Message = "Error processing location link: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: OfficeLocation/ReverseGeocode
        [HttpGet]
        [HttpPost]
        public ActionResult ReverseGeocode(decimal? lat, decimal? lon, decimal? latitude, decimal? longitude)
        {
            try
            {
                var resolvedLat = lat ?? latitude;
                var resolvedLon = lon ?? longitude;

                if (!resolvedLat.HasValue || !resolvedLon.HasValue)
                {
                    return Json(new ReverseGeocodeResult
                    {
                        Success = false,
                        DisplayName = "Latitude and Longitude parameters are required."
                    }, JsonRequestBehavior.AllowGet);
                }

                var result = officeLocationService.ReverseGeocode(resolvedLat.Value, resolvedLon.Value);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error in reverse geocoding");
                return Json(new ReverseGeocodeResult
                {
                    Success = false,
                    DisplayName = "Could not reverse geocode coordinates."
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET/POST: OfficeLocation/ForwardGeocode
        [HttpGet]
        [HttpPost]
        public ActionResult ForwardGeocode(string address, string city = null, string state = null, string country = null, string postalCode = null, string query = null)
        {
            try
            {
                var target = !string.IsNullOrWhiteSpace(address) ? address : query;
                if (string.IsNullOrWhiteSpace(target) && string.IsNullOrWhiteSpace(city) && string.IsNullOrWhiteSpace(postalCode))
                {
                    return Json(new ForwardGeocodeResult
                    {
                        Success = false,
                        Message = "Please enter an address, city, or postal code to detect location."
                    }, JsonRequestBehavior.AllowGet);
                }

                var result = officeLocationService.ForwardGeocode(target, city, state, country, postalCode);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error in forward geocoding");
                return Json(new ForwardGeocodeResult
                {
                    Success = false,
                    Message = "Could not detect coordinates for the entered address: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
