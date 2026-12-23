using System;
using System.ComponentModel.DataAnnotations;

namespace Eng360Web.Models.ViewModel
{
    public class OfficeLocationViewModel
    {
        public int LocationID { get; set; }

        [Required(ErrorMessage = "Location Type is required")]
        [Display(Name = "Location Type")]
        public string LocationType { get; set; } = "Office";

        [Required(ErrorMessage = "Location Name is required")]
        [StringLength(150, ErrorMessage = "Location Name cannot exceed 150 characters")]
        [Display(Name = "Location Name")]
        public string LocationName { get; set; }

        [StringLength(50, ErrorMessage = "Office Code cannot exceed 50 characters")]
        [Display(Name = "Office Code (Optional)")]
        public string OfficeCode { get; set; }

        [StringLength(150, ErrorMessage = "Client Name cannot exceed 150 characters")]
        [Display(Name = "Client Name")]
        public string ClientName { get; set; }

        [Required(ErrorMessage = "Address Line 1 is required")]
        [StringLength(250, ErrorMessage = "Address Line 1 cannot exceed 250 characters")]
        [Display(Name = "Address Line 1")]
        public string AddressLine1 { get; set; }

        [StringLength(250, ErrorMessage = "Address Line 2 cannot exceed 250 characters")]
        [Display(Name = "Address Line 2 (Optional)")]
        public string AddressLine2 { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        [Display(Name = "City")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        [StringLength(100, ErrorMessage = "State cannot exceed 100 characters")]
        [Display(Name = "State")]
        public string State { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
        [Display(Name = "Country")]
        public string Country { get; set; } = "India";

        [Required(ErrorMessage = "Postal Code is required")]
        [StringLength(50, ErrorMessage = "Postal Code cannot exceed 50 characters")]
        [Display(Name = "Postal Code")]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = "Latitude is required")]
        [Range(-90.0, 90.0, ErrorMessage = "Latitude must be between -90 and 90")]
        [Display(Name = "Latitude")]
        public decimal? Latitude { get; set; }

        [Required(ErrorMessage = "Longitude is required")]
        [Range(-180.0, 180.0, ErrorMessage = "Longitude must be between -180 and 180")]
        [Display(Name = "Longitude")]
        public decimal? Longitude { get; set; }

        [Required(ErrorMessage = "Allowed Radius is required")]
        [Range(10, 5000, ErrorMessage = "Radius must be between 10 and 5000 meters")]
        [Display(Name = "Allowed Radius")]
        public int AllowedRadius { get; set; } = 100;

        [Display(Name = "Attendance Enabled")]
        public bool AttendanceEnabled { get; set; } = true;

        public int IsActive { get; set; } = 1;

        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public string FormattedAddress
        {
            get
            {
                var addr = AddressLine1 ?? "";
                if (!string.IsNullOrWhiteSpace(AddressLine2))
                {
                    addr += (addr.Length > 0 ? ", " : "") + AddressLine2;
                }
                return addr;
            }
        }

        public string FullAddress
        {
            get
            {
                var parts = new System.Collections.Generic.List<string>();
                if (!string.IsNullOrWhiteSpace(AddressLine1)) parts.Add(AddressLine1.Trim());
                if (!string.IsNullOrWhiteSpace(AddressLine2)) parts.Add(AddressLine2.Trim());
                if (!string.IsNullOrWhiteSpace(City)) parts.Add(City.Trim());
                if (!string.IsNullOrWhiteSpace(State)) parts.Add(State.Trim());
                if (!string.IsNullOrWhiteSpace(Country)) parts.Add(Country.Trim());

                var baseAddress = string.Join(", ", parts);
                if (!string.IsNullOrWhiteSpace(PostalCode))
                {
                    baseAddress += " - " + PostalCode.Trim();
                }
                return baseAddress;
            }
        }
    }
}
