using System;

namespace Eng360Web.Models.ViewModel
{
    public class RAMastersViewModel
    {
        public int ItemID { get; set; }
        public string ItemDescription { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }

        public string ramastertype { get; set; }

    }
}