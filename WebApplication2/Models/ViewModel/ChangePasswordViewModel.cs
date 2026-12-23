using System.ComponentModel.DataAnnotations;

namespace Eng360Web.Models.ViewModel
{
    public class ChangePasswordViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current password"),
        RegularExpressionAttribute(@"^(?=.*\d)(?=.*[a-zA-Z]).{8,120}$", ErrorMessage = "Password must be alphanumeric with a minimum of 8 characters in length")]
        public string OldPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New password"),
        RegularExpression(@"^(?=.*\d)(?=.*[a-zA-Z]).{8,120}$", ErrorMessage = "Password must be alphanumeric with a minimum of 8 characters in length")]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password"),
        RegularExpression(@"^(?=.*\d)(?=.*[a-zA-Z]).{8,120}$", ErrorMessage = "Password must be alphanumeric with a minimum of 8 characters in length")]
        public string ConfirmPassword { get; set; }
        public int StatusFlag { get; set; }
    }
    //public class GeneratePasswordViewModel
    //{

    //    [Required]
    //    [DataType(DataType.Password)]
    //    [Display(Name = "Password")]
    //    public string Password { get; set; }
    //}
}