using System;

namespace Eng360Web.Models.ViewModel
{
    public class QualityDefectFilesViewModel
    {
        public int DefectFileID { get; set; }
        public Nullable<int> AssetID { get; set; }
        public string BillFIleCaption { get; set; }
        public string BillFileName { get; set; }
        public string BillFilePath { get; set; }
        public string LabelFileCaption { get; set; }
        public string LabelFileName { get; set; }
        public string LabelFilePath { get; set; }

    }
}