using System.ComponentModel.DataAnnotations;

namespace Eng360Web.Models.ViewModel
{
    public class CurrencyViewModel
    {
        public int ID { get; set; }

        [Display(Name = "Currency Code ")]
        public string CurrencyCode { get; set; }

        [Display(Name = "Currency Nme"), Required]
        public string CurrencyName { get; set; }

        [Display(Name = "Currency Symbol"), Required]
        public string CurrencySymbol { get; set; }

    }
}