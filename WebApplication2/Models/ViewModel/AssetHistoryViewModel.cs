

using System;

using System.ComponentModel.DataAnnotations;







namespace Eng360Web.Models.ViewModel

{

    public class AssetHistoryViewModel

    {

        public int AssetHistoryID { get; set; }

        public int AssetID { get; set; }

        [Display(Name = "Asset Code"), StringLength(50), Required]

        public string AssetCode { get; set; }





        [Display(Name = "Date of Purchase"), StringLength(50), Required]

        public string DateOfPurchase { get; set; }





        [Display(Name = "Currency"), StringLength(50), Required]

        public string Currency { get; set; }



        [Display(Name = "Cost of Purchase"), StringLength(50), Required]

        public string CostOfPurchase { get; set; }





        [Display(Name = "Asset Type"), StringLength(50), Required]

        public string AssetType { get; set; }





        [Display(Name = "Asset Details"), StringLength(1500)]

        public string AssetDetails { get; set; }





        [Display(Name = "Serial Number"), StringLength(50), Required]

        public string SerialNumber { get; set; }







        public int EmpID { get; set; }



        [Display(Name = "User Name")]

        public string EmpName { get; set; }





        [Display(Name = "Description"), StringLength(1500)]

        public string Description { get; set; }







        [Display(Name = "Country"), StringLength(50)]

        public string Country { get; set; }

        [Display(Name = "Note"), StringLength(50)]

        public string Note { get; set; }





        [Display(Name = "From Date"), StringLength(50)]

        public string From_Date { get; set; }

        [Display(Name = "To Date"), StringLength(50)]

        public string To_Date { get; set; }

        public string Warrenty { get; set; }

        [Display(Name = "Supplier Name"), StringLength(100)]

        public string Supplier_Name { get; set; }

        [Display(Name = "Supplier Mobilenumber")]

        public string Sup_mobilenumber { get; set; }

        [Display(Name = "Supplier Address"), StringLength(500)]

        public string Sup_Address { get; set; }


        public bool Stock { get; set; }






        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<int> CreatedBy { get; set; }

        public Nullable<int> UpdatedBy { get; set; }

    }

}