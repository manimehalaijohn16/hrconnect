using Eng360Web.Models.Repository.Imp;
using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.ViewModel;
using System;
using System.Collections.Generic;

namespace Eng360Web.Models.Service.Interface
{
    public class SupplierServices : ISupplierServices
    {
        private readonly ISupplierRepository supplierRepository;
        public SupplierServices(ISupplierRepository _supplierRepository)
        {
            supplierRepository = _supplierRepository;
        }


        public int CreateSupplier(SupplierViewModel supplier)
        {
            return supplierRepository.CreateSupplier(supplier);
        }

        public int SaveSupplier(SupplierViewModel supplier)
        {
            return supplierRepository.SaveSupplier(supplier);
        }
        public int DeleteSupplier(int supplierID)
        {
            return supplierRepository.DeleteSupplier(supplierID);
        }

        public SupplierViewModel getSupplier(int supplierID)
        {

            return supplierRepository.getSupplier(supplierID);
        }
        public List<SupplierViewModel> getAllSuppliers()
        {
            return supplierRepository.getAllSuppliers();
        }
        public List<LeaveSettingViewModel> getAllLeaveSettings()
        {
            return supplierRepository.getAllLeaveSettings();

        }
        public int DeleteLeaveSetting(int leaveID)
        {
            return supplierRepository.DeleteLeaveSetting(leaveID);
        }



        public LeaveSettingViewModel getLeaveSetting(int leaveID)
        {

            return supplierRepository.getLeaveSetting(leaveID);
        }

        public int SaveLeaveSetting(LeaveSettingViewModel leave)
        {
            return supplierRepository.SaveLeaveSetting(leave);
        }


        public int CreateLeaveSetting(LeaveSettingViewModel leave)
        {
            return supplierRepository.CreateLeaveSetting(leave);
        }
        public List<GroupViewModel> getAllGroups()
        {
            return supplierRepository.getAllGroups();
        }


        public int DeleteGroup(int GroupID)
        {
            return supplierRepository.DeleteGroup(GroupID);
        }
        public GroupViewModel getGroup(int GroupId)
        {

            return supplierRepository.getGroup(GroupId);
        }
        public int CreateGroup(GroupViewModel Group)
        {
            return supplierRepository.CreateGroup(Group);
        }
        public int SaveGroup(GroupViewModel Group)
        {
            return supplierRepository.SaveGroup(Group);
        }
        public List<ProjectNewViewModel> getAllProjects()
        {
            return supplierRepository.getAllProjects();
        }
        public List<PEMappingViewModel> getAllProjectIDs()
        {
            return supplierRepository.getAllProjectIDs();
        }
        public int CreateProject(ProjectNewViewModel project)
        {
            return supplierRepository.CreateProject(project);
        }
        public int DeleteProject(int ProjectID)
        {
            return supplierRepository.DeleteProject(ProjectID);
        }
        public ProjectNewViewModel getProject(int ProjectId)
        {

            return supplierRepository.getProject(ProjectId);
        }
        public int SaveProject(ProjectNewViewModel project)
        {
            return supplierRepository.SaveProject(project);
        }
        public List<HolidayMasterViewModel> getAllHoliday()
        {
            return supplierRepository.getAllHoliday();
        }
        public int CreateTimeEntrySubmit(TimeEntrySubmitViewModel eng_time)
        {
            return supplierRepository.CreateTimeEntrySubmit(eng_time);
        }

        public int DeleteHoliday(int HolidayID)
        {
            return supplierRepository.DeleteHoliday(HolidayID);
        }
        public HolidayMasterViewModel getHoliday(int HolidayID)
        {

            return supplierRepository.getHoliday(HolidayID);
        }
        public int CreateHoliday(List<HolidayMasterViewModel> holiday)
        {
            return supplierRepository.CreateHoliday(holiday);
        }
        public int SaveHoliday(HolidayMasterViewModel holiday)
        {
            return supplierRepository.SaveHoliday(holiday);
        }
        public List<LeaveMasViewModel> getAllLeaveMaster()
        {
            return supplierRepository.getAllLeaveMaster();
        }
        public List<LeaveMasViewModel> getAllLeaveMas(int userid, int groupid)
        {
            return supplierRepository.getAllLeaveMas(userid, groupid);
        }
        public int CreateLeaveMas(LeaveMasViewModel leave)
        {
            return supplierRepository.CreateLeaveMas(leave);
        }
        public LeaveMasViewModel getLeaveApply(int levapplyId)
        {



            return supplierRepository.getLeaveApply(levapplyId);
        }
        public int SaveLeave(LeaveMasViewModel lev)
        {
            return supplierRepository.SaveLeave(lev);
        }
        public int ApproveLeave(int lev)
        {
            return supplierRepository.ApproveLeave(lev);
        }
        public int RejectLeave(int lev, string remark)
        {
            return supplierRepository.RejectLeave(lev, remark);
        }


        public List<ProjectPermissionViewModel> getAllPermissions()
        {
            return supplierRepository.getAllPermissions();
        }
        public int CreateMenu(int projectid, List<int> employeeNames)
        {
            return supplierRepository.CreateMenu(projectid, employeeNames);
        }
        public List<TimeEntryMasterViewModel> getAllTimeEntry(int userid, int groupid)
        {
            return supplierRepository.getAllTimeEntry(userid, groupid);
        }
        public List<TimeEntryMasterViewModel> getAllTimeEntries()
        {
            return supplierRepository.getAllTimeEntries();
        }
        public TimeEntrySubmitViewModel getTimeEntrySubmit(int TimeEntryId)
        {

            return supplierRepository.getTimeEntrySubmit(TimeEntryId);
        }
        public int ApproveRejectTimeEntrySubmit(TimeEntrySubmitViewModel TM)
        {
            return supplierRepository.ApproveRejectTimeEntrySubmit(TM);
        }
        public int ApproveTimeEntry(int TM)
        {
            return supplierRepository.ApproveTimeEntry(TM);
        }
        public int RejectTimeEntry(int TM, string remark)
        {
            return supplierRepository.RejectTimeEntry(TM, remark);
        }
        public List<countryViewModel> getAllcountry()
        {
            return supplierRepository.getAllcountry();
        }
        public TimeEntryMasterViewModel getTimeEntry(int id)
        {

            return supplierRepository.getTimeEntry(id);
        }
        public int SaveTimeEntry(TimeEntrySubmitViewModel tm)
        {
            return supplierRepository.SaveTimeEntry(tm);
        }

        public int SaveDraft(TimeEntryMasterViewModel tevm)
        {
            return supplierRepository.SaveDraft(tevm);
        }

        public int Creategrid(TimeEntryMasterViewModel tevm)
        {
            return supplierRepository.Creategrid(tevm);
        }

        public TimeEntryMasterViewModel getTEMaster(int EID, DateTime temonth)
        {
            return supplierRepository.getTEMaster(EID, temonth);
        }

        public List<PayrollViewModel> getAllPayrolls()
        {
            return supplierRepository.getAllPayrolls();
        }

        public int CreatePayroll(PayrollViewModel eng_payroll)
        {
            return supplierRepository.CreatePayroll(eng_payroll);
        }

        public PayrollViewModel getEmployeeSalary(int EmployeeSalaryID)
        {

            return supplierRepository.getEmployeeSalary(EmployeeSalaryID);
        }

        public int SavePayroll(PayrollViewModel eng_payroll)
        {
            return supplierRepository.SavePayroll(eng_payroll);
        }
        public int DeleteEmployeeSalary(int payroll)
        {
            return supplierRepository.DeleteEmployeeSalary(payroll);
        }
        public List<CurrencyViewModel> getAllCurrency()
        {
            return supplierRepository.getAllCurrency();
        }
        public List<AssetInventoryViewModel> getAllAssets()
        {
            return supplierRepository.getAllAssets();
        }
        public AssetInventoryViewModel getAsset(int assetID)
        {

            return supplierRepository.getAsset(assetID);
        }
        public int CreateAsset(AssetInventoryViewModel asset)
        {
            return supplierRepository.CreateAsset(asset);
        }
        public int SaveAsset(AssetInventoryViewModel asset)
        {
            return supplierRepository.SaveAsset(asset);
        }
        public int CreateAssetFiles(QualityDefectFilesViewModel files)
        {
            return supplierRepository.CreateAssetFiles(files);
        }
        public List<QualityDefectFilesViewModel> getAllAssetFiles()
        {
            return supplierRepository.getAllAssetFiles();
        }
        public int SaveAssetHistory(AssetHistoryViewModel assethistory)
        {
            return supplierRepository.SaveAssetHistory(assethistory);
        }
        public List<AssetInventoryViewModel> getAllBills()
        {
            return supplierRepository.getAllBills();
        }
        public List<AssetInventoryViewModel> getAllLabels()
        {
            return supplierRepository.getAllLabels();
        }
        public int CreateAssetHistory(AssetHistoryViewModel asset)
        {
            return supplierRepository.CreateAssetHistory(asset);
        }
        public List<AssetHistoryViewModel> getAllHistory()
        {
            return supplierRepository.getAllHistory();
        }
        public int CreateOffboarding(OffboardingViewModel offboarding)
        {
            return supplierRepository.CreateOffboarding(offboarding);
        }
        public List<OffboardingViewModel> getAllOffboarding()
        {
            return supplierRepository.getAllOffboarding();
        }
        public OffboardingViewModel getOffboarding(int offboardingID)
        {
            return supplierRepository.getOffboarding(offboardingID);
        }
        public int SaveOffboarding(OffboardingViewModel offboarding)
        {
            return supplierRepository.SaveOffboarding(offboarding);
        }
        public List<ExitFeedbackViewModel> getAllOffDocuments()
        {
            return supplierRepository.getAllOffDocuments();
        }
        public int DeleteOffboardingProcess(int offboarding)
        {
            return supplierRepository.DeleteOffboardingProcess(offboarding);
        }
        public int CreateExitfeedback(ExitFeedbackViewModel exitFeedback)
        {
            return supplierRepository.CreateExitfeedback(exitFeedback);
        }
        public List<ExitFeedbackViewModel> getAllFeedback()
        {
            return supplierRepository.getAllFeedback();
        }
        public List<ExitFeedbackViewModel> getAllExitfeedback()
        {
            return supplierRepository.getAllExitfeedback();
        }
      
public List<ExpenseViewModel> getAllExpenses()

        {

            return supplierRepository.getAllExpenses();

        }

        public int CreateNewExpenses(ExpenseViewModel expense)

        {

            return supplierRepository.CreateNewExpenses(expense);

        }

        public ExpenseViewModel getExpense(int expense)

        {

            return supplierRepository.getExpense(expense);

        }

        public int SaveExpense(ExpenseViewModel expense)

        {

            return supplierRepository.SaveExpense(expense);

        }

        public int ApproveExpense(int expense)

        {

            return supplierRepository.ApproveExpense(expense);

        }

        public int RejectExpense(int expense, string remark)

        {

            return supplierRepository.RejectExpense(expense, remark);

        }
    }
}