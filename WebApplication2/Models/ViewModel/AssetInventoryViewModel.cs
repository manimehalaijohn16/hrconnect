using System;

using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

using System.Web;





namespace Eng360Web.Models.ViewModel

{

    public class AssetInventoryViewModel

    {

        public int AssetID { get; set; }



        [Display(Name = "Asset Code"), StringLength(50), Required]

        public string AssetCode { get; set; }



        [Display(Name = "Date of Purchase"), StringLength(50), Required]

        public string DateOfPurchase { get; set; }



        [Display(Name = "Currency"), StringLength(50), Required]

        public string Currency { get; set; }


        [Display(Name = "Cost of Purchase"), Required]
        [RegularExpression("^[a-zA-Z0-9_]*$", ErrorMessage = "Only Alphanumeric characters allowed")]

        public string CostOfPurchase { get; set; }



        [Display(Name = "Asset Type"), StringLength(50), Required]

        public string AssetType { get; set; }



        [Display(Name = "Asset Details"), StringLength(1500), Required]

        public string AssetDetails { get; set; }



        [Display(Name = "Serial Number"), StringLength(50)]

        public string SerialNumber { get; set; }



        [Display(Name = "Employee Name")]

        public int EmpID { get; set; }



        [Display(Name = "User Name"), StringLength(50), Required]

        public string EmpName { get; set; }



        [Display(Name = "Description"), StringLength(1500)]

        public string Description { get; set; }



        [Display(Name = "Note"), StringLength(1500)]

        public string Note { get; set; }



        [Display(Name = "Upload Bill")]

        public List<HttpPostedFileBase> bill { get; set; }



        [Display(Name = "Upload Label")]

        public List<HttpPostedFileBase> label { get; set; }



        [Display(Name = "Country"), Required(ErrorMessage = "The Country field is required.")]

        public string Country { get; set; }


        public string CountryName { get; set; }

        [Display(Name = "Currency Type"), Required]

        public int CurrencyType { get; set; }

        public string CurrencySymbol { get; set; }

        public int FileflagBill { get; set; }

        public int FileflagLabel { get; set; }



        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<int> CreatedBy { get; set; }

        public Nullable<int> UpdatedBy { get; set; }
        [Display(Name = "Warranty"), Required(ErrorMessage = "The Warranty field is required.")]
        [RegularExpression("^[a-zA-Z0-9 ]*$", ErrorMessage = "Only Alphanumeric characters allowed")]
        public string Warrenty { get; set; }

        [Display(Name = "Supplier Name"), StringLength(100)]

        public string Supplier_Name { get; set; }

        [MaxLength(16, ErrorMessage = "The mobile number should not exceed 16 digits.")]
        [MinLength(7, ErrorMessage = "The mobile number must containt atleast 7 digits.")]
        [RegularExpression("^\\+?\\d{1,4}?[-.\\s]?\\(?\\d{1,3}?\\)?[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,9}$", ErrorMessage = "The Mobile number is not valid")]
        [Display(Name = "Supplier Mobile Number")]

        public string Sup_mobilenumber { get; set; }

        [Display(Name = "Supplier Address"), StringLength(100)]

        public string Sup_Address { get; set; }


        public bool Stock { get; set; }

        [Display(Name = "From Date"),Required(ErrorMessage ="The From Date Field is required")]
        [RegularExpression(@"^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/\d{4}$", ErrorMessage = "Please enter the date in DD/MM/YYYY format.")]

        public string FromDate { get; set; }

        [Display(Name = "To Date")]
        [RegularExpression(@"^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/\d{4}$", ErrorMessage = "Please enter the date in DD/MM/YYYY format.")]

        public string ToDate { get; set; }

    }

}

