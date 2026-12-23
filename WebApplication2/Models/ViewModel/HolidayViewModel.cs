using System;
using System.ComponentModel.DataAnnotations;

namespace Eng360Web.Models.ViewModel
{
    public class HolidayViewModel
    {
        public int HolidayId { get; set; }

        [Display(Name = "Holiday Code"), StringLength(50)]
        public string HolidayCode { get; set; }

        [Display(Name = "Date"), Required]
        public DateTime Date { get; set; }

        [Display(Name = "Day")]
        public string Day { get; set; }

        [Display(Name = "Country")]
        public int Country { get; set; }

        [Display(Name = "Holiday Description"), StringLength(100), Required]
        public string Description { get; set; }





        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<int> IsActive { get; set; }


        public countryViewModel country { get; set; }


    }
}