using System;

namespace Eng360Web.Models.ViewModel
{
    public class EmployeeImageFilesViewModel
    {
        public int Image_ID { get; set; }

        public string File_Caption { get; set; }
        public string File_Name { get; set; }
        public string File_Path { get; set; }
        public Nullable<int> EmpID { get; set; }

    }
}