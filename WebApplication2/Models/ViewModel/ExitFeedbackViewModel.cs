using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;







namespace Eng360Web.Models.ViewModel

{

    public class ExitFeedbackViewModel

    {

        public int FeedbackID { get; set; }

        public int EmpID { get; set; }

        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Only alphabetic characters are allowed.")]

        [Display(Name = "Your experience on your journey with us?"), Required(ErrorMessage = "Please enter the required Field")]

        public string Question1 { get; set; }





        [Display(Name = "What new skills did you learn here?"), Required(ErrorMessage = "Please enter the required Field")]

        public string Question2 { get; set; }





        [Display(Name = "Client side working experience , if any ?"), Required(ErrorMessage = "Please enter the required Field")]

        public string Question3 { get; set; }





        [Display(Name = "Work life balance and organization culture?"), Required(ErrorMessage = "Please enter the required Field")]

        public string Question4 { get; set; }





        [Display(Name = "Any other specific suggestions?"), Required(ErrorMessage = "Please enter the required Field")]

        public string Question5 { get; set; }





        [Display(Name = "Please Upload Project & Task List Report(s)"), Required(ErrorMessage = "Please upload the file")]

        public List<HttpPostedFileBase> OffboardDocuments { get; set; }





        public string ProjectlistDoc { get; set; }







        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<int> CreatedBy { get; set; }

        public Nullable<int> UpdatedBy { get; set; }

    }

}