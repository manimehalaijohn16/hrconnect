using System;
using System.Collections.Generic;



namespace Eng360Web.Models.ViewModel
{
    public class IndexViewModel
    {


        public string Gender { get; set; }


        public int ProjectCount { get; set; }
        public int ClientCount { get; set; }
        public int EmpCount { get; set; }
        public int PendingCount { get; set; }
        public int PendingLevCount { get; set; }
        public int PendingDirCount { get; set; }
        public int PendingDirLevCount { get; set; }
        public int RejectedCount { get; set; }
        public int ManagerEmpCount { get; set; }
        public int UserCount { get; set; }
        public Decimal RLAnnualCount { get; set; }
        public Decimal AnnualCount { get; set; }
        public Decimal RLMCount { get; set; }
        public Decimal MedicalCount { get; set; }
        public Decimal CalendarCount { get; set; }
        public Decimal RLCalCount { get; set; }
        public Decimal maternitycount { get; set; }
        public Decimal RLMaternity { get; set; }
        public Decimal flexileavecount { get; set; }

        public Decimal RLFlexi { get; set; }
        public List<DashBoardHREmpViewModel> DB_Emp { get; set; }
        public List<DashBoardCompanyViewModel> DB_Company { get; set; }
        public List<DashBoardVehicleViewModel> DB_Vehicle { get; set; }
        public List<DashBoardPayableViewModel> DB_Payable { get; set; }
        public List<DashBoardReceivableViewModel> DB_Receivable { get; set; }
        public List<DashBoardOperationViewModel> DB_Operation { get; set; }
        public List<DashBoardDirectorProjectViewModel> DB_Director_Project { get; set; }
        public List<DashBoardSVManProjectViewModel> DB_SVMan_Project { get; set; }
        public List<DashBoardSVManDTTRViewModel> DB_SVMan_DTTR { get; set; }
        public List<DashBoardSVManQualityViewModel> DB_SVMan_Quality { get; set; }
        public List<LeaveMasViewModel> DB_Leave_master { get; set; }
        public List<LeaveSettingViewModel> DB_Leave_Settings { get; set; }
        public List<HolidayMasterViewModel> eng_holiday { get; set; }


    }
}