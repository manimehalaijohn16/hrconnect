using System.Collections.Generic;
namespace Eng360Web.Models.ViewModel
{


    public class ModuleViewModel
    {
        public int ModuleID { get; set; }
        public string ModuleName { get; set; }
        public int order_by { get; set; }
        public int AccessType { get; set; }
        public string Icon { get; set; }
        public List<ScreenViewModel> eng_screens { get; set; }

    }
}