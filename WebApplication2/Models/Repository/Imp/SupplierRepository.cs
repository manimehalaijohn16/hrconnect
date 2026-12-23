using AutoMapper;
using Eng360Web.Models.Domain;
using Eng360Web.Models.Repository.Imp;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;

namespace Eng360Web.Models.Repository.Interface
{
    public class SupplierRepository : ISupplierRepository
    {
        Eng360DemoEntities Eng360DB = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();

        public int CreateSupplier(SupplierViewModel supplier)
        {

            eng_address_master address = new eng_address_master()
            {
                Address1 = supplier.eng_address_master.Address1,
                Address2 = supplier.eng_address_master.Address2,
                City = supplier.eng_address_master.City,
                Fax1 = supplier.eng_address_master.Fax1,
                Email = supplier.eng_address_master.Email,
                Web = supplier.eng_address_master.Web,
                Tel = supplier.eng_address_master.Tel,
                Mobile = supplier.eng_address_master.Mobile,
                Postal_Code = supplier.eng_address_master.Postal_Code
            };
            supplier.AddressID = address.AddressID;

            var _db_supplier = Mapper.Map<eng_supplier_master>(supplier);

            Eng360DB.eng_supplier_master.Add(_db_supplier);
            return Eng360DB.SaveChanges();
        }

        public int SaveSupplier(SupplierViewModel supplier)
        {

            var _db_supplier = Mapper.Map<eng_supplier_master>(supplier);
            Eng360DB.Entry(_db_supplier).State = EntityState.Modified;

            var domainAddress = Eng360DB.eng_address_master.First(a => a.AddressID == supplier.AddressID);

            Eng360DB.Entry(domainAddress).State = EntityState.Modified;

            return Eng360DB.SaveChanges();


        }

        public int DeleteSupplier(int supplierID)
        {


            var _db_supplier = Eng360DB.eng_supplier_master.First(a => a.SupplierID == supplierID);

            _db_supplier.UpdatedBy = AppSession.GetCurrentUserId();
            _db_supplier.UpdatedDate = DateTime.Now;
            _db_supplier.IsActive = 0;


            Eng360DB.Entry(_db_supplier).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }

        public SupplierViewModel getSupplier(int supplierID)
        {
            eng_supplier_master eng_supplier_master = Eng360DB.eng_supplier_master.Find(supplierID);

            return Mapper.Map<SupplierViewModel>(eng_supplier_master);
        }

        public List<SupplierViewModel> getAllSuppliers()
        {
            var eng_supplier_master = Eng360DB.eng_supplier_master.ToList();
            var lstSupplierView = Mapper.Map<List<SupplierViewModel>>(eng_supplier_master);
            return lstSupplierView;
        }

        public List<LeaveSettingViewModel> getAllLeaveSettings()
        {
            var eng_lev_master = Eng360DB.eng_leave_settings.ToList();
            var lstSupplierView = Mapper.Map<List<LeaveSettingViewModel>>(eng_lev_master);
            return lstSupplierView;
        }
        public int DeleteLeaveSetting(int leaveID)
        {


            var _db_lev = Eng360DB.eng_leave_settings.First(a => a.LeaveId == leaveID);


            _db_lev.IsActive = 0;


            Eng360DB.Entry(_db_lev).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }

        public LeaveSettingViewModel getLeaveSetting(int leaveID)
        {
            eng_leave_settings eng_leave_settings = Eng360DB.eng_leave_settings.Find(leaveID);

            return Mapper.Map<LeaveSettingViewModel>(eng_leave_settings);
        }
        public int SaveLeaveSetting(LeaveSettingViewModel leave)
        {
            var existleave = Eng360DB.eng_leave_settings.Find(leave.LeaveId);
            var _db_leave = Mapper.Map<eng_leave_settings>(existleave);
            _db_leave.LeaveId = leave.LeaveId;
            _db_leave.LeaveName = leave.LeaveName;
            _db_leave.LeaveCode = leave.LeaveCode;
            _db_leave.LeaveDescription = leave.LeaveDescription;
            _db_leave.Days = leave.Days;
            _db_leave.CreatedBy = leave.CreatedBy;
            _db_leave.CreatedDate = leave.CreatedDate;
            _db_leave.Remarks = leave.Remarks;
            _db_leave.UpdatedBy = leave.UpdatedBy;
            _db_leave.UpdatedDate = leave.UpdatedDate;

            Eng360DB.Entry(_db_leave).State = EntityState.Modified;

            return Eng360DB.SaveChanges();

        }
        public int CreateLeaveSetting(LeaveSettingViewModel leave)
        {
            var _db_leave = Mapper.Map<eng_leave_settings>(leave);

            Eng360DB.eng_leave_settings.Add(_db_leave);
            return Eng360DB.SaveChanges();
        }
        public List<GroupViewModel> getAllGroups()
        {
            var eng_Group = Eng360DB.eng_usergroup.ToList();
            var lstroleView = Mapper.Map<List<GroupViewModel>>(eng_Group);
            return lstroleView;
        }

        public int DeleteGroup(int GroupID)
        {


            var _db_Group = Eng360DB.eng_usergroup.First(a => a.GroupID == GroupID);


            _db_Group.IsActive = 0;


            Eng360DB.Entry(_db_Group).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public GroupViewModel getGroup(int GroupId)
        {
            eng_usergroup eng_usergroup = Eng360DB.eng_usergroup.Find(GroupId);

            return Mapper.Map<GroupViewModel>(eng_usergroup);
        }

        public int CreateGroup(GroupViewModel Group)
        {
            var _db_usergroup = Mapper.Map<eng_usergroup>(Group);

            Eng360DB.eng_usergroup.Add(_db_usergroup);
            return Eng360DB.SaveChanges();
        }
        public int SaveGroup(GroupViewModel Group)
        {
            var editgrp = Eng360DB.eng_usergroup.Find(Group.GroupID);
            var _db_group = Mapper.Map<eng_usergroup>(editgrp);
            _db_group.GroupID = Group.GroupID;
            _db_group.GroupName = Group.GroupName;
            _db_group.Remarks = Group.Remarks;
            _db_group.CreateDate = Group.CreateDate;
            _db_group.CreatedBy = Group.CreatedBy;
            _db_group.UpdatedBy = Group.UpdatedBy;
            _db_group.UpdatedDate = Group.UpdatedDate;
            Eng360DB.Entry(_db_group).State = EntityState.Modified;

            return Eng360DB.SaveChanges();


        }
        public List<ProjectNewViewModel> getAllProjects()
        {
            var eng_project = Eng360DB.eng_project.ToList();
            var lstprojectView = Mapper.Map<List<ProjectNewViewModel>>(eng_project);
            return lstprojectView;
        }

        public int CreateProject(ProjectNewViewModel project)
        {
            var _db_project = Mapper.Map<eng_project>(project);


            Eng360DB.eng_project.Add(_db_project);
            return Eng360DB.SaveChanges();
        }
        public int DeleteProject(int projectID)
        {


            var _db_Project = Eng360DB.eng_project.First(a => a.ProjectId == projectID);



            _db_Project.IsActive = 0;


            Eng360DB.Entry(_db_Project).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public ProjectNewViewModel getProject(int ProjectId)
        {
            eng_project eng_project = Eng360DB.eng_project.Find(ProjectId);

            return Mapper.Map<ProjectNewViewModel>(eng_project);
        }


        public int SaveProject(ProjectNewViewModel project)
        {
            var projectlst = Eng360DB.eng_project.Find(project.ProjectId);
            var _db_project = Mapper.Map<eng_project>(projectlst);
            _db_project.ProjectId = project.ProjectId;
            _db_project.ProjectName = project.ProjectName;
            _db_project.ProjectCode = project.ProjectCode;
            _db_project.ProjectLeader = project.ProjectLeader;
            _db_project.IsActive = project.IsActive;
            _db_project.ClientId = project.ClientId;
            _db_project.CreatedBy = project.CreatedBy;
            _db_project.CreatedDate = project.CreatedDate;
            _db_project.UpdatedBy = project.UpdatedBy;
            _db_project.UpdatedDate = project.UpdatedDate;
            var fdt = project.StartDate;
            DateTime dt1 = Convert.ToDateTime(fdt);
            _db_project.StartDate = dt1;
            var tdt = project.EndDate;
            DateTime dt2 = Convert.ToDateTime(tdt);
            _db_project.EndDate = dt2;
            Eng360DB.Entry(_db_project).State = EntityState.Modified;



            return Eng360DB.SaveChanges();


        }

        public List<HolidayMasterViewModel> getAllHoliday()
        {
            var eng_holiday = Eng360DB.eng_holiday.ToList();
            var lstholidayView = Mapper.Map<List<HolidayMasterViewModel>>(eng_holiday);
            return lstholidayView;
        }

        public int DeleteHoliday(int holidayID)
        {


            var _db_Holiday = Eng360DB.eng_holiday.First(a => a.HolidayId == holidayID);


            _db_Holiday.IsActive = 0;


            Eng360DB.Entry(_db_Holiday).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public HolidayMasterViewModel getHoliday(int HolidayId)
        {
            eng_holiday eng_holiday = Eng360DB.eng_holiday.Find(HolidayId);

            return Mapper.Map<HolidayMasterViewModel>(eng_holiday);
        }

        public int CreateHoliday(List<HolidayMasterViewModel> holiday)
        {
            var _db_holiday = Mapper.Map<List<eng_holiday>>(holiday);

            Eng360DB.eng_holiday.AddRange(_db_holiday);
            return Eng360DB.SaveChanges();
        }
        public int SaveHoliday(HolidayMasterViewModel Holiday)
        {
            var editholiday = Eng360DB.eng_holiday.Find(Holiday.HolidayId);
            var _db_holiday = Mapper.Map<eng_holiday>(editholiday);

            _db_holiday.HolidayId = Holiday.HolidayId;
            _db_holiday.HolidayCode = Holiday.HolidayCode;
            

            var dt = Holiday.Date;
            DateTime dt1 = Convert.ToDateTime(dt);
            _db_holiday.Date = dt1;
            _db_holiday.Description = Holiday.Description;
            _db_holiday.CreatedBy = Holiday.CreatedBy;
            _db_holiday.CreatedDate = Holiday.CreatedDate;
            _db_holiday.UpdatedBy = Holiday.UpdatedBy;
            _db_holiday.UpdatedDate = Holiday.UpdatedDate;
            _db_holiday.IsActive = Holiday.IsActive;
            _db_holiday.Country = Holiday.Country;
            _db_holiday.Day = Holiday.Day;
            _db_holiday.FlexiLeave = Holiday.FlexiLeave;
            Eng360DB.Entry(_db_holiday).State = EntityState.Modified;
            var domainAddress = Eng360DB.eng_holiday.First(a => a.HolidayId == Holiday.HolidayId);
            Eng360DB.Entry(domainAddress).State = EntityState.Modified;

            return Eng360DB.SaveChanges();


        }

        public List<ProjectPermissionViewModel> getAllPermissions()
        {
            var Permn = Eng360DB.eng_project_permission.ToList();
            var result = Mapper.Map<List<ProjectPermissionViewModel>>(Permn);
            return result;
        }

        public List<LeaveMasViewModel> getAllLeaveMaster()
        {
            var eng_leave = Eng360DB.eng_leave_master.ToList();
            var levview = Mapper.Map<List<LeaveMasViewModel>>(eng_leave);
            return levview;
        }
        public List<LeaveMasViewModel> getAllLeaveMas(int userid, int groupid)
        {
            List<eng_leave_master> LeaveList;
            if (groupid == 2)
            {

                LeaveList = Eng360DB.eng_leave_master.Where(a => a.ManagerID == userid || a.EmpID == userid).ToList();
            }
            else if (groupid == 1023 || groupid == 1030)
            {
                LeaveList = Eng360DB.eng_leave_master.ToList();
            }
            else
            {
                LeaveList = Eng360DB.eng_leave_master.Where(a => a.SubmittedBy == userid).ToList();

            }
            var lstTimeEntryView = Mapper.Map<List<LeaveMasViewModel>>(LeaveList);
            return lstTimeEntryView;

        }
        public int CreateLeaveMas(LeaveMasViewModel leave)
        {
            var _db_leave = Mapper.Map<eng_leave_master>(leave); Eng360DB.eng_leave_master.Add(_db_leave);
            return Eng360DB.SaveChanges();
        }
        public LeaveMasViewModel getLeaveApply(int levapplyId)
        {
            eng_leave_master eng_leave_master = Eng360DB.eng_leave_master.Find(levapplyId); return Mapper.Map<LeaveMasViewModel>(eng_leave_master);
        }
        public int SaveLeave(LeaveMasViewModel lev)
        {
            var editlev = Eng360DB.eng_leave_master.Find(lev.LeaveMasId);
            var _db_leave = Mapper.Map<eng_leave_master>(editlev);
            _db_leave.status = 1;
            _db_leave.LeaveMasType = lev.LeaveId;
            _db_leave.LeaveId = lev.LeaveMasType;
            Eng360DB.Entry(_db_leave).State = EntityState.Modified;
            var fdt = lev.FromDate;
            DateTime dt1 = Convert.ToDateTime(fdt);
            _db_leave.FromDate = dt1;
            var tdt = lev.ToDate;
            DateTime dt2 = Convert.ToDateTime(tdt);
            _db_leave.ToDate = dt2;
            _db_leave.NoOfDays = lev.NoOfDays;
            _db_leave.RemainingLeaves = lev.RemainingLeaves;
            return Eng360DB.SaveChanges();
        }
        public int ApproveLeave(int lev)
        {
            var _db_TM = Eng360DB.eng_leave_master.First(a => a.LeaveMasId == lev);
            _db_TM.ApprovedBy = AppSession.GetCurrentUserId();
            _db_TM.ApprovalDate = DateTime.Now;
            _db_TM.status = 2;
            Eng360DB.Entry(_db_TM).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public int RejectLeave(int lev, string remark)
        {
            var _db_TM = Eng360DB.eng_leave_master.First(a => a.LeaveMasId == lev);
            _db_TM.RejectedBy = AppSession.GetCurrentUserId();
            _db_TM.RejectedDate = DateTime.Now;
            _db_TM.RejectedRemarks = remark;
            _db_TM.status = 3;
            Eng360DB.Entry(_db_TM).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }


        public int CreateMenu(int projectid, List<int> employeeNames)
        {
            var modules = Eng360DB.eng_project_permission.Where(a => a.ProjectID == projectid).ToList();

            foreach (var mods in modules)
            {
                var delmod = Eng360DB.eng_project_permission.First(a => a.Project_Permission_ID == mods.Project_Permission_ID);
                Eng360DB.eng_project_permission.Remove(delmod);
            }
            if (employeeNames != null)
            {
                foreach (var mod in employeeNames)
                {
                    eng_project_permission domainPer = new eng_project_permission();
                    domainPer.ProjectID = projectid;
                    domainPer.EmployeeID = mod;
                    domainPer.Access = 1;
                    Eng360DB.eng_project_permission.Add(domainPer);
                }
            }


            return Eng360DB.SaveChanges();
        }
        public List<TimeEntryMasterViewModel> getAllTimeEntry(int userid, int groupid)
        {
            List<eng_time_entry_master> timeEntryList;

            if (groupid == 2 || groupid == 1030)
            {
                //claimList = Eng360DB.eng_claim.Where(a => a.ApprovedBy == userid).ToList();

                timeEntryList = Eng360DB.eng_time_entry_master.Where(a => a.ManagerID == userid || a.EmpID == userid).ToList();
            }
            else if (groupid == 1023)
            {
                timeEntryList = Eng360DB.eng_time_entry_master.ToList();

            }
            else
            {
                timeEntryList = Eng360DB.eng_time_entry_master.Where(a => a.SubmittedBy == userid).ToList();
            }


            var lstTimeEntryView = Mapper.Map<List<TimeEntryMasterViewModel>>(timeEntryList);

            return lstTimeEntryView;
        }
        public List<TimeEntryMasterViewModel> getAllTimeEntries()
        {
            var eng_time_entry_master = Eng360DB.eng_time_entry_master.ToList();
            var lstleaveView = Mapper.Map<List<TimeEntryMasterViewModel>>(eng_time_entry_master);
            return lstleaveView;
        }
        public int CreateTimeEntrySubmit(TimeEntrySubmitViewModel eng_time)
        {

            eng_time_entry_submit domainClaim = Mapper.Map<eng_time_entry_submit>(eng_time);
            Eng360DB.eng_time_entry_submit.Add(domainClaim);

            var result = Eng360DB.SaveChanges();



            Eng360DB.SaveChanges();
            return result;


        }

        public TimeEntrySubmitViewModel getTimeEntrySubmit(int TimeEntryId)
        {
            eng_time_entry_submit eng_time_entry_submit = Eng360DB.eng_time_entry_submit.AsNoTracking().Where(a => a.TimeEntryId == TimeEntryId).FirstOrDefault();

            return Mapper.Map<TimeEntrySubmitViewModel>(eng_time_entry_submit);
        }
        public int ApproveRejectTimeEntrySubmit(TimeEntrySubmitViewModel TM)
        {

            //try
            //{
            eng_time_entry_submit eng_time_entry_submit = Eng360DB.eng_time_entry_submit.AsNoTracking().Where(a => a.TimeEntryId == TM.TimeEntryId).FirstOrDefault();

            eng_time_entry_submit.ApprovalRemarks = TM.ApprovalRemarks;
            eng_time_entry_submit.ApprovedBy = TM.ApprovedBy;
            eng_time_entry_submit.ApprovedDate = DateTime.Now;
            eng_time_entry_submit.Status = TM.Status;

            eng_time_entry_submit.RejectedRemarks = TM.RejectedRemarks;

            Eng360DB.Entry(eng_time_entry_submit).State = EntityState.Modified;

            return Eng360DB.SaveChanges();


            //catch (Exception ex)
            //{
            //    logger.Info("Claim Approval Error:");
            //    logger.Error(ex.Message);
            //    logger.Error(ex.StackTrace);


            //    return -1;
            //}

            // return Eng360DB.SaveChanges();

        }

        public int ApproveTimeEntry(int TM)
        {


            var _db_TM = Eng360DB.eng_time_entry_master.First(a => a.TEMasterID == TM);

            _db_TM.ApprovedBy = AppSession.GetCurrentUserId();
            _db_TM.ApprovalDate = DateTime.Now;
            _db_TM.status = 2;


            Eng360DB.Entry(_db_TM).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public int RejectTimeEntry(int TM, string remark)
        {


            var _db_TM = Eng360DB.eng_time_entry_master.First(a => a.TEMasterID == TM);

            _db_TM.RejectedBy = AppSession.GetCurrentUserId();
            _db_TM.RejectedDate = DateTime.Now;
            _db_TM.RejectedRemarks = remark;
            _db_TM.status = 3;


            Eng360DB.Entry(_db_TM).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }

        public List<countryViewModel> getAllcountry()
        {
            var Permn = Eng360DB.countryMasters.ToList();
            var result = Mapper.Map<List<countryViewModel>>(Permn);
            return result;
        }
        public TimeEntryMasterViewModel getTimeEntry(int id)
        {
            eng_time_entry_master eng_time_entry_master = Eng360DB.eng_time_entry_master.Find(id);

            return Mapper.Map<TimeEntryMasterViewModel>(eng_time_entry_master);
        }
        public int SaveTimeEntry(TimeEntrySubmitViewModel tm)
        {

            var _db_holiday = Mapper.Map<eng_time_entry_submit>(tm);
            Eng360DB.Entry(_db_holiday).State = EntityState.Modified;



            return Eng360DB.SaveChanges();


        }


        public List<PEMappingViewModel> getAllProjectIDs()
        {

            var pemap = Eng360DB.eng_project_permission.ToList();
            var lstPEMap = Mapper.Map<List<PEMappingViewModel>>(pemap);
            return lstPEMap;


        }
        public TimeEntryMasterViewModel getTEMaster(int EID, DateTime temonth)
        {
            var tem = Eng360DB.eng_time_entry_master.Where(a => a.EmpID == EID && a.Month == temonth).FirstOrDefault();

            var temnew = Mapper.Map<TimeEntryMasterViewModel>(tem);
            if (temnew != null)
            {
                var teg = Eng360DB.eng_time_entry_grid.Where(a => a.TEMasterID == tem.TEMasterID).ToList();

                temnew.tegridvm = Mapper.Map<List<TimeEntryGridViewModel>>(teg);
            }

            return temnew;
        }

        public int SaveDraft(TimeEntryMasterViewModel tevm)
        {
            logger.Info("trace:6");
            try
            {
                logger.Info("trace:7");
                logger.Info("Month" + tevm.Month);
                if (tevm.Status == 3)
                {
                    if (!string.IsNullOrEmpty(tevm.Month))
                        tevm.Month = DateTime.ParseExact(tevm.Month, "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");


                }
                else
                {
                    if (!string.IsNullOrEmpty(tevm.Month))
                        tevm.Month = DateTime.ParseExact(tevm.Month, "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");


                }
                //if (!string.IsNullOrEmpty(tevm.Month))
                //tevm.Month = DateTime.ParseExact(tevm.Month, "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
                logger.Info(tevm.Month);
                logger.Info("trace:8");
                // if (!string.IsNullOrEmpty(tevm.Month))
                //   tevm.Month = DateTime.Parse(tevm.Month).ToShortDateString();
                tevm.Status = 1;
                eng_time_entry_master _db_tevm = Mapper.Map<eng_time_entry_master>(tevm);
                logger.Info("trace:9");

                Eng360DB.Entry(_db_tevm).State = EntityState.Modified;
                logger.Info("trace:10");
                foreach (var desc in tevm.tegridvm)
                {
                    if (desc.TEGridID > 0)
                    {
                        eng_time_entry_grid teDetail = Mapper.Map<eng_time_entry_grid>(desc);
                        //var teDetail = Eng360DB.eng_time_entry_grid.Find(desc.TEGridID);
                        teDetail.TEMasterID = tevm.TEMasterID;
                        Eng360DB.Entry(teDetail).State = EntityState.Modified;
                        logger.Info("trace:11");
                    }
                    else
                    {
                        eng_time_entry_grid teDetail = Mapper.Map<eng_time_entry_grid>(desc);
                        teDetail.TEMasterID = tevm.TEMasterID;
                        Eng360DB.eng_time_entry_grid.Add(teDetail);
                        logger.Info("trace:12");
                    }

                }
                logger.Info("trace:13");
                return Eng360DB.SaveChanges();

            }
            catch (Exception ex)
            {
                logger.Debug("TE Save:");
                logger.Debug(ex.Message);
                logger.Debug(ex.StackTrace);
                if (ex.InnerException.Message != null)
                {
                    logger.Debug(ex.InnerException.Message);
                    logger.Debug(ex.InnerException.StackTrace);
                }
                return -1;
            }


        }

        public int Creategrid(TimeEntryMasterViewModel tevm)
        {
            //try
            //{
            if (!string.IsNullOrEmpty(tevm.Month))
                tevm.Month = DateTime.ParseExact(tevm.Month, "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            eng_time_entry_master _db_tevm = Mapper.Map<eng_time_entry_master>(tevm);

            Eng360DB.eng_time_entry_master.Add(_db_tevm);
            Eng360DB.SaveChanges();
            foreach (var desc in tevm.tegridvm)
            {
                eng_time_entry_grid teDetail = Mapper.Map<eng_time_entry_grid>(desc);
                teDetail.TEMasterID = _db_tevm.TEMasterID;
                Eng360DB.eng_time_entry_grid.Add(teDetail);
            }

            return Eng360DB.SaveChanges();

            //}
            //catch (Exception ex)
            //{
            //    logger.Debug("TE Submission:");
            //    logger.Debug(ex.Message);
            //    logger.Debug(ex.StackTrace);
            //    if (ex.InnerException.Message != null)
            //    {
            //        logger.Debug(ex.InnerException.Message);
            //        logger.Debug(ex.InnerException.StackTrace);
            //    }
            //    return -1;
            //}
        }
        public List<PayrollViewModel> getAllPayrolls()
        {
            var eng_payroll = Eng360DB.eng_payroll.ToList();
            var lstpayrollView = Mapper.Map<List<PayrollViewModel>>(eng_payroll);
            return lstpayrollView;
        }

        public int CreatePayroll(PayrollViewModel eng_payroll)
        {
            var _db_eng_payroll = Mapper.Map<eng_payroll>(eng_payroll);

            Eng360DB.eng_payroll.Add(_db_eng_payroll);
            return Eng360DB.SaveChanges();
        }

        public PayrollViewModel getEmployeeSalary(int EmployeeSalaryID)
        {
            logger.Info("check pay 3");
            eng_payroll eng_payroll = Eng360DB.eng_payroll.Find(EmployeeSalaryID);
            logger.Info("check pay 4");
            return Mapper.Map<PayrollViewModel>(eng_payroll);
        }


        public int SavePayroll(PayrollViewModel eng_payroll)
        {

            var _db_payroll = Mapper.Map<eng_payroll>(eng_payroll);
            Eng360DB.Entry(_db_payroll).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public int DeleteEmployeeSalary(int payroll)
        {


            var _db_payroll = Eng360DB.eng_payroll.First(a => a.PayrollID == payroll);


            _db_payroll.IsActive = 0;


            Eng360DB.Entry(_db_payroll).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public List<CurrencyViewModel> getAllCurrency()
        {
            var eng_currency = Eng360DB.eng_currency.ToList();
            var lstcurrencyView = Mapper.Map<List<CurrencyViewModel>>(eng_currency);
            return lstcurrencyView;
        }
        public List<AssetInventoryViewModel> getAllAssets()
        {
            var eng_asset = Eng360DB.eng_asset.ToList();
            var lstAssset = Mapper.Map<List<AssetInventoryViewModel>>(eng_asset);
            return lstAssset;
        }
        public AssetInventoryViewModel getAsset(int assetID)
        {
            eng_asset eng_asset = Eng360DB.eng_asset.Find(assetID);

            return Mapper.Map<AssetInventoryViewModel>(eng_asset);
        }
        public int CreateAsset(AssetInventoryViewModel asset)
        {


            logger.Info("asset:6.0");




            var _db_asset = Mapper.Map<eng_asset>(asset);
            logger.Info("asset:6.1");
            Eng360DB.eng_asset.Add(_db_asset);
            logger.Info("asset:6.2");
            try
            {
                return Eng360DB.SaveChanges();

            }
            catch (Exception ex)
            {
                logger.Info("asset create Error:");
                logger.Error(ex.Message);
                logger.Error(ex.StackTrace);
                logger.Error(ex.InnerException);
                logger.Error(ex.Source);
                logger.Error(ex.Data);
                logger.Error(ex.HelpLink);


                return -1;
            }
        }


        public int SaveAsset(AssetInventoryViewModel asset)

        {

            var Asset = Eng360DB.eng_asset.Find(asset.AssetID);

            var _db_asset = Mapper.Map<eng_asset>(Asset);

            _db_asset.AssetCode = asset.AssetCode;

            _db_asset.AssetDetails = asset.AssetDetails;

            _db_asset.AssetType = asset.AssetType;

            _db_asset.SerialNumber = asset.SerialNumber;

            _db_asset.Description = asset.Description;

            _db_asset.Note = asset.Note;

            _db_asset.EmpID = asset.EmpID;

            _db_asset.EmpName = asset.EmpName;

            var Jdt = asset.DateOfPurchase;
            DateTime dt1 = Convert.ToDateTime(Jdt);
            _db_asset.DateOfPurchase = dt1;


            _db_asset.Currency = asset.Currency;

            _db_asset.Country = asset.Country;

            _db_asset.CostOfPurchase = Convert.ToString(asset.CostOfPurchase);

            _db_asset.FileFlagBill = asset.FileflagBill;

            _db_asset.FileFlagLabel = asset.FileflagLabel;

            _db_asset.Stock = asset.Stock;

            _db_asset.Supplier_Name = asset.Supplier_Name;

            _db_asset.Sup_Address = asset.Sup_Address;

            _db_asset.Sup_mobilenumber = asset.Sup_mobilenumber;

            _db_asset.Warrenty = asset.Warrenty;
            _db_asset.FromDate = asset.FromDate;
            _db_asset.ToDate = asset.ToDate;
            //var Fdt = asset.FromDate;
            //DateTime fd = Convert.ToDateTime(Fdt);
            //_db_asset.FromDate = fd;
            //var Tdt = asset.ToDate;
            //DateTime td = Convert.ToDateTime(Tdt);
            //_db_asset.ToDate = td;
            Eng360DB.Entry(_db_asset).State = EntityState.Modified;

            return Eng360DB.SaveChanges();



        }
        public List<AssetInventoryViewModel> getAllBills()
        {
            var eng_bill = Eng360DB.eng_asset.ToList();
            var lstdocView = Mapper.Map<List<AssetInventoryViewModel>>(eng_bill);
            return lstdocView;
        }
        public List<AssetInventoryViewModel> getAllLabels()
        {
            var eng_label = Eng360DB.eng_asset.ToList();
            var lstdocView = Mapper.Map<List<AssetInventoryViewModel>>(eng_label);
            return lstdocView;
        }
        public int CreateAssetFiles(QualityDefectFilesViewModel files)
        {

            var _db_files = Mapper.Map<eng_qa_defect_files>(files);

            Eng360DB.eng_qa_defect_files.Add(_db_files);

            return Eng360DB.SaveChanges();
        }

        public int CreateAssetHistory(AssetHistoryViewModel asset)

        {

            var _db_asset = Mapper.Map<eng_assethistory>(asset);

            Eng360DB.eng_assethistory.Add(_db_asset);

            return Eng360DB.SaveChanges();

        }

        public int SaveAssetHistory(AssetHistoryViewModel assethistory)

        {

            var Assethistory = Eng360DB.eng_assethistory.Find(assethistory.AssetHistoryID);

            var _db_assethistory = Mapper.Map<eng_assethistory>(Assethistory);
            _db_assethistory.AssetID = assethistory.AssetID;

            _db_assethistory.AssetCode = assethistory.AssetCode;

            _db_assethistory.AssetDetails = assethistory.AssetDetails;

            _db_assethistory.AssetType = assethistory.AssetType;

            _db_assethistory.SerialNumber = assethistory.SerialNumber;

            _db_assethistory.Description = assethistory.Description;

            _db_assethistory.Note = assethistory.Note;

            _db_assethistory.EmpID = assethistory.EmpID;

            _db_assethistory.EmpName = assethistory.EmpName;

            _db_assethistory.DateOfPurchase = assethistory.DateOfPurchase;

            _db_assethistory.Currency = assethistory.Currency;

            //_db_assethistory.Country = assethistory.Country;

            _db_assethistory.CostOfPurchase = Convert.ToString(assethistory.CostOfPurchase);


            _db_assethistory.Stock = assethistory.Stock;

            _db_assethistory.Supplier_Name = assethistory.Supplier_Name;

            _db_assethistory.Sup_Address = assethistory.Sup_Address;

            _db_assethistory.Sup_mobilenumber = assethistory.Sup_mobilenumber;

            _db_assethistory.Warrenty = assethistory.Warrenty;
            _db_assethistory.From_Date = assethistory.From_Date;
            _db_assethistory.To_Date = assethistory.To_Date;
            Eng360DB.Entry(_db_assethistory).State = EntityState.Modified;

            return Eng360DB.SaveChanges();



        }
        public List<QualityDefectFilesViewModel> getAllAssetFiles()
        {
            var eng_doc = Eng360DB.eng_qa_defect_files.ToList();
            var lstdocView = Mapper.Map<List<QualityDefectFilesViewModel>>(eng_doc);
            return lstdocView;
        }
        public List<AssetHistoryViewModel> getAllHistory()

        {

            var eng_assethistory = Eng360DB.eng_assethistory.ToList();

            var lsthistory = Mapper.Map<List<AssetHistoryViewModel>>(eng_assethistory);

            return lsthistory;

        }
        public int CreateOffboarding(OffboardingViewModel offboarding)
        {

            var _db_offboarding = Mapper.Map<eng_offboarding>(offboarding);
            //string feedback = Convert.ToString(offboarding.Feedback);
            //_db_offboarding.Feedback = feedback;
            _db_offboarding.EmployeeName = offboarding.EmployeeName;
            _db_offboarding.ConsultantDetails = offboarding.ConsultantDetails;
            _db_offboarding.ResignationDate = offboarding.ResignationDate;

            string asset = Convert.ToString(offboarding.AssetClearance);

            _db_offboarding.AssetClearance = asset;

            Eng360DB.eng_offboarding.Add(_db_offboarding);
            return Eng360DB.SaveChanges();
        }
        public List<OffboardingViewModel> getAllOffboarding()
        {
            var eng_offboarding = Eng360DB.eng_offboarding.ToList();
            var lstOffboarding = Mapper.Map<List<OffboardingViewModel>>(eng_offboarding);
            return lstOffboarding;
        }
        public OffboardingViewModel getOffboarding(int offboardingID)
        {
            eng_offboarding eng_offboarding = Eng360DB.eng_offboarding.Find(offboardingID);

            return Mapper.Map<OffboardingViewModel>(eng_offboarding);
        }

        public int SaveOffboarding(OffboardingViewModel offboarding)
        {
            var Offboarding = Eng360DB.eng_offboarding.Find(offboarding.OffboardingID);
            var _db_offboarding = Mapper.Map<eng_offboarding>(Offboarding);
            _db_offboarding.EmployeeName = offboarding.EmployeeName;
            _db_offboarding.ConsultantDetails = offboarding.ConsultantDetails;
            _db_offboarding.ResignationDate = offboarding.ResignationDate;
            _db_offboarding.Reason = offboarding.Reason;
            _db_offboarding.NoticePeriod = offboarding.NoticePeriod;
            _db_offboarding.SalaryClearance = offboarding.SalaryClearance;

            _db_offboarding.KTDescription = offboarding.KTDescription;
            _db_offboarding.Feedback = offboarding.Feedback;
            _db_offboarding.Status = offboarding.Status;
            _db_offboarding.EmpID = offboarding.EmpID;
            string asset = Convert.ToString(offboarding.AssetClearance);


            _db_offboarding.AssetClearance = asset;

            _db_offboarding.ProjectDoc = offboarding.ProjectDoc;

            Eng360DB.Entry(_db_offboarding).State = EntityState.Modified;
            return Eng360DB.SaveChanges();

        }
        public List<ExitFeedbackViewModel> getAllOffDocuments()
        {
            var eng_documents = Eng360DB.eng_exitfeedback.ToList();
            var lstdocView = Mapper.Map<List<ExitFeedbackViewModel>>(eng_documents);
            return lstdocView;
        }
        public int DeleteOffboardingProcess(int offboarding)
        {
            var _db_offboarding = Eng360DB.eng_offboarding.First(a => a.OffboardingID == offboarding);

            _db_offboarding.IsActive = 0;

            Eng360DB.Entry(_db_offboarding).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public int CreateExitfeedback(ExitFeedbackViewModel exitFeedback)
        {

            var _db_exitfeedback = Mapper.Map<eng_exitfeedback>(exitFeedback);
            //string feedback = Convert.ToString(offboarding.Feedback);
            //_db_offboarding.Feedback = feedback;
            _db_exitfeedback.Question1 = exitFeedback.Question1;
            _db_exitfeedback.Question2 = exitFeedback.Question2;
            _db_exitfeedback.Question3 = exitFeedback.Question3;
            _db_exitfeedback.Question4 = exitFeedback.Question4;
            _db_exitfeedback.Question5 = exitFeedback.Question5;


            Eng360DB.eng_exitfeedback.Add(_db_exitfeedback);
            return Eng360DB.SaveChanges();
        }
        public List<ExitFeedbackViewModel> getAllFeedback()
        {
            var eng_feedback = Eng360DB.eng_exitfeedback.ToList();
            var lstfeedback = Mapper.Map<List<ExitFeedbackViewModel>>(eng_feedback);
            return lstfeedback;
        }
        public List<ExitFeedbackViewModel> getAllExitfeedback()
        {
            var eng_exitfeedback = Eng360DB.eng_exitfeedback.ToList();
            var lstOffboarding = Mapper.Map<List<ExitFeedbackViewModel>>(eng_exitfeedback);
            return lstOffboarding;
        }
        
   public List<ExpenseViewModel> getAllExpenses()

        {

            var eng_expense = Eng360DB.eng_expense.ToList();

            var lstExpense = Mapper.Map<List<ExpenseViewModel>>(eng_expense);

            return lstExpense;

        }

        public int CreateNewExpenses(ExpenseViewModel expense)

        {

            var _db_expense = Mapper.Map<eng_expense>(expense);

            Eng360DB.eng_expense.Add(_db_expense);

            try

            {

                return Eng360DB.SaveChanges();

            }

            catch (Exception ex)

            {



                return -1;

            }

        }

        public ExpenseViewModel getExpense(int expense)

        {

            eng_expense eng_expense = Eng360DB.eng_expense.Find(expense);

            return Mapper.Map<ExpenseViewModel>(eng_expense);

        }

        public int SaveExpense(ExpenseViewModel expense)

        {

            var Expense = Eng360DB.eng_expense.Find(expense.ExpenseID);

            var _db_expense = Mapper.Map<eng_expense>(Expense);

            _db_expense.ApprovalDate = Expense.ApprovalDate;

            _db_expense.ApprovedBy = Expense.ApprovedBy;

            _db_expense.Bill_path = expense.Bill_path;

            _db_expense.CreateDate = Expense.CreateDate;

            _db_expense.CreatedBy = Expense.CreatedBy;

            _db_expense.Description = expense.Description;

            _db_expense.ExpenseID = expense.ExpenseID;

            _db_expense.Expense_amount = expense.Expense_amount;

            var Fdt = expense.Expense_Date;

            DateTime fd = Convert.ToDateTime(Fdt);

            _db_expense.Expense_Date = fd;

            _db_expense.Expense_status = expense.Expense_status;

            _db_expense.Expense_type = expense.Expense_type;

            _db_expense.RejectedBy = Expense.RejectedBy;

            _db_expense.RejectedDate = Expense.RejectedDate;

            _db_expense.RejectedRemarks = Expense.RejectedRemarks;

            _db_expense.Status = expense.Status;

            _db_expense.SubmittedBy = expense.SubmittedBy;

            var sub_date= expense.SubmittedDate;
           
            DateTime sd = Convert.ToDateTime(sub_date);

            _db_expense.SubmittedDate = sd;
           Eng360DB.Entry(_db_expense).State = EntityState.Modified;

            return Eng360DB.SaveChanges();


        }

        public int ApproveExpense(int expense)

        {

            var _db_TM = Eng360DB.eng_expense.First(a => a.ExpenseID == expense);

            _db_TM.ApprovedBy = AppSession.GetCurrentUserId();

            _db_TM.ApprovalDate = DateTime.Now;

            _db_TM.Expense_status = 2;

            Eng360DB.Entry(_db_TM).State = EntityState.Modified;

            return Eng360DB.SaveChanges();

        }

        public int RejectExpense(int expense, string remark)

        {

            var _db_TM = Eng360DB.eng_expense.First(a => a.ExpenseID == expense);

            _db_TM.RejectedBy = AppSession.GetCurrentUserId();

            _db_TM.RejectedDate = DateTime.Now;

            _db_TM.RejectedRemarks = remark;

            _db_TM.Expense_status = 3;

            Eng360DB.Entry(_db_TM).State = EntityState.Modified;

            return Eng360DB.SaveChanges();

        }
    }
}