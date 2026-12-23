using System.ComponentModel.DataAnnotations;

namespace Eng360Web.Models.ViewModel
{
    public class AddressViewModel
    {
        public int AddressID { get; set; }
        [Display(Name = "Email"), Required]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail is not valid")]
        public string Email { get; set; }
        [Required]
        [MaxLength(16,ErrorMessage = "The mobile number should not exceed 16 digits.")]
        [MinLength(7, ErrorMessage = "The mobile number must containt atleast 7 digits.")]
        [RegularExpression("^\\+?\\d{1,4}?[-.\\s]?\\(?\\d{1,3}?\\)?[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,9}$", ErrorMessage = "The Mobile number is not valid")]
        public string Mobile { get; set; }


        public string Tel { get; set; }
        public string Web { get; set; }
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z0-9,/.\-' ]*$", ErrorMessage = "Only alphanumeric characters, commas, periods, slashes, hyphens, apostrophes, and spaces are allowed.")]
        [Display(Name ="Address Line 1")]
        public string Address1 { get; set; }
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z0-9,/.\-' ]*$", ErrorMessage = "Only alphanumeric characters, commas, periods, slashes, hyphens, apostrophes, and spaces are allowed.")]
        [Display(Name = "Address Line 2")]
        public string Address2 { get; set; }
        [StringLength(50), RegularExpression(@"^[a-zA-Z0-9 ]*$", ErrorMessage = "Only alphanumeric characters are allowed.")]
        public string City { get; set; }
        [StringLength(10)]
        public string Country { get; set; }
        //[RegularExpression(@"^\d{6}(-\d{4})?$", ErrorMessage = "Postal Code is not valid")]
        [Display(Name = "Postal Code")]
        [MaxLength(9,ErrorMessage = "The Postal Code should not exceed 9 characters.")]
        [MinLength(5, ErrorMessage = "The postal code must contain  minimum of 5 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9 ]*$", ErrorMessage = "Only alphanumeric characters are allowed.")]
        public string Postal_Code { get; set; }
        [Display(Name = "Fax")]
        public string Fax1 { get; set; }
        public string SkypeID { get; set; }
        public string Remarks { get; set; }
        public countryViewModel countryMaster { get; set; }
    }
}