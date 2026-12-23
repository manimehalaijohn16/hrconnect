using Eng360Web.Models.ViewModel;
using System;
using System.Collections.Generic;

namespace Eng360Web.Models.Service.Imp
{
    public interface ISupplierServices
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
        List<ProjectNewViewModel> getAllProjects();


        int DeleteGroup(int GroupID);
        GroupViewModel getGroup(int GroupId);
        int CreateGroup(GroupViewModel Group);
        int SaveGroup(GroupViewModel Group);
        int CreateProject(ProjectNewViewModel project);
        int DeleteProject(int ProjectID);
        ProjectNewViewModel getProject(int ProjectId);
        int SaveProject(ProjectNewViewModel project);
        List<HolidayMasterViewModel> getAllHoliday();
        int DeleteHoliday(int HolidayID);
        HolidayMasterViewModel getHoliday(int HolidayID);
        int CreateHoliday(List<HolidayMasterViewModel> holiday);
        int SaveHoliday(HolidayMasterViewModel holiday);
        int SaveLeave(LeaveMasViewModel lev);
        List<LeaveMasViewModel> getAllLeaveMaster();
        List<LeaveMasViewModel> getAllLeaveMas(int userid, int groupid);
        int CreateLeaveMas(LeaveMasViewModel leave);
        LeaveMasViewModel getLeaveApply(int levapplyId);
        int ApproveLeave(int lev);
        int RejectLeave(int lev, string remark);
        List<ProjectPermissionViewModel> getAllPermissions();
        int CreateMenu(int projectid, List<int> employeeNames);
        List<TimeEntryMasterViewModel> getAllTimeEntry(int userid, int groupid);
        List<TimeEntryMasterViewModel> getAllTimeEntries();
        List<PEMappingViewModel> getAllProjectIDs();
        int CreateTimeEntrySubmit(TimeEntrySubmitViewModel eng_time);
        TimeEntrySubmitViewModel getTimeEntrySubmit(int TimeEntryId);
        int ApproveRejectTimeEntrySubmit(TimeEntrySubmitViewModel TM);
        int ApproveTimeEntry(int TM);
        int RejectTimeEntry(int TM, string remark);
        List<countryViewModel> getAllcountry();
        TimeEntryMasterViewModel getTimeEntry(int id);
        int SaveTimeEntry(TimeEntrySubmitViewModel tm);
        int SaveDraft(TimeEntryMasterViewModel tevm);
        int Creategrid(TimeEntryMasterViewModel tevm);

        TimeEntryMasterViewModel getTEMaster(int EID, DateTime temonth);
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
        int CreateOffboarding(OffboardingViewModel offboarding);
        List<OffboardingViewModel> getAllOffboarding();
        OffboardingViewModel getOffboarding(int offboardingID);
        int SaveOffboarding(OffboardingViewModel offboarding);
        List<ExitFeedbackViewModel> getAllOffDocuments();
        int DeleteOffboardingProcess(int offboarding);
        int CreateExitfeedback(ExitFeedbackViewModel exitFeedback);
        List<ExitFeedbackViewModel> getAllFeedback();
        List<ExitFeedbackViewModel> getAllExitfeedback();
        int CreateAssetHistory(AssetHistoryViewModel asset);
        int SaveAssetHistory(AssetHistoryViewModel assethistory);
        List<AssetHistoryViewModel> getAllHistory();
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