using Eng360Web.Models.ViewModel;
using System;
using System.Collections.Generic;

namespace Eng360Web.Models.Repository.Imp
{
    public interface ISupplierRepository
    {


        int CreateSupplier(SupplierViewModel supplier);
        int SaveSupplier(SupplierViewModel supplier);
        int DeleteSupplier(int supplierID);
        SupplierViewModel getSupplier(int supplierID);
        List<SupplierViewModel> getAllSuppliers();
        List<LeaveSettingViewModel> getAllLeaveSettings();
        int DeleteLeaveSetting(int leaveID);
        LeaveSettingViewModel getLeaveSetting(int leaveID);
        int SaveLeaveSetting(LeaveSettingViewModel leave);
        int CreateLeaveSetting(LeaveSettingViewModel leave);
        List<GroupViewModel> getAllGroups();
        int CreateMenu(int projectid, List<int> employeeNames);

        int DeleteGroup(int GroupID);
        GroupViewModel getGroup(int GroupId);
        int CreateGroup(GroupViewModel Group);
        int SaveGroup(GroupViewModel Group);
        List<ProjectNewViewModel> getAllProjects();
        int CreateProject(ProjectNewViewModel project);
        int DeleteProject(int projectID);
        ProjectNewViewModel getProject(int ProjectId);
        int SaveProject(ProjectNewViewModel project);
        List<HolidayMasterViewModel> getAllHoliday();
        int DeleteHoliday(int holidayID);
        HolidayMasterViewModel getHoliday(int HolidayId);
        int CreateHoliday(List<HolidayMasterViewModel> holiday);
        int SaveHoliday(HolidayMasterViewModel Holiday);    
        List<LeaveMasViewModel> getAllLeaveMaster();
        List<LeaveMasViewModel> getAllLeaveMas(int userid, int groupid);
        LeaveMasViewModel getLeaveApply(int levId);
        int SaveLeave(LeaveMasViewModel lev);
        int CreateLeaveMas(LeaveMasViewModel leave);
        int ApproveLeave(int lev);
        int RejectLeave(int lev, string remark);
        List<ProjectPermissionViewModel> getAllPermissions();
        List<TimeEntryMasterViewModel> getAllTimeEntry(int userid, int groupid);
        int CreateTimeEntrySubmit(TimeEntrySubmitViewModel eng_time);
        TimeEntrySubmitViewModel getTimeEntrySubmit(int TimeEntryId);
        int ApproveRejectTimeEntrySubmit(TimeEntrySubmitViewModel TM);
        int ApproveTimeEntry(int TM);
        List<PEMappingViewModel> getAllProjectIDs();
        List<TimeEntryMasterViewModel> getAllTimeEntries();
        int RejectTimeEntry(int TM, string remark);
        List<countryViewModel> getAllcountry();
        TimeEntryMasterViewModel getTimeEntry(int id);
        int SaveTimeEntry(TimeEntrySubmitViewModel tm);


        TimeEntryMasterViewModel getTEMaster(int EID, DateTime temonth);
        int SaveDraft(TimeEntryMasterViewModel tevm);
        int Creategrid(TimeEntryMasterViewModel tevm);
        List<PayrollViewModel> getAllPayrolls();
        int CreatePayroll(PayrollViewModel eng_payroll);
        PayrollViewModel getEmployeeSalary(int EmployeeSalaryID);
        int SavePayroll(PayrollViewModel eng_payroll);
        int DeleteEmployeeSalary(int payroll);
        List<CurrencyViewModel> getAllCurrency();
        List<AssetInventoryViewModel> getAllAssets();
        AssetInventoryViewModel getAsset(int assetID);
        int CreateAsset(AssetInventoryViewModel asset);
        int SaveAsset(AssetInventoryViewModel asset);
        List<AssetInventoryViewModel> getAllBills();
        List<AssetInventoryViewModel> getAllLabels();
        int CreateAssetHistory(AssetHistoryViewModel asset);
        List<AssetHistoryViewModel> getAllHistory();
        int SaveAssetHistory(AssetHistoryViewModel assethistory);
        int CreateOffboarding(OffboardingViewModel offboarding);
        List<OffboardingViewModel> getAllOffboarding();
        OffboardingViewModel getOffboarding(int offboardingID);
        int SaveOffboarding(OffboardingViewModel offboarding);
        List<ExitFeedbackViewModel> getAllOffDocuments();
        int DeleteOffboardingProcess(int offboarding);
        int CreateExitfeedback(ExitFeedbackViewModel exitFeedback);
        List<ExitFeedbackViewModel> getAllFeedback();
        List<ExitFeedbackViewModel> getAllExitfeedback();
        int CreateAssetFiles(QualityDefectFilesViewModel files);
        List<QualityDefectFilesViewModel> getAllAssetFiles();
        List<ExpenseViewModel> getAllExpenses();
        int CreateNewExpenses(ExpenseViewModel expense);
        ExpenseViewModel getExpense(int expense);
        int SaveExpense(ExpenseViewModel expense);
        int ApproveExpense(int expense);
        int RejectExpense(int expense, string remark);
    }
}