using System;

namespace Eng360Web.Models.ViewModel
{
    public class QualityDefectCPAFilesViewModel
    {
        public int CpaFileID { get; set; }
        public Nullable<int> DPCID { get; set; }
        public string FIleCaption { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }

    }
}