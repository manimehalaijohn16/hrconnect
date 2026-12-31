using AutoMapper;
using Eng360Web.Models.Domain;
using Eng360Web.Models.Repository.Imp;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Eng360Web.Models.Repository.Interface
{
    public class EmployeeRepository : IEmployeeRepository
    {
        Eng360DemoEntities Eng360DB = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();



        public int CreateEmployee(EmployeeViewModel employee)
        {
            eng_address_master address = new eng_address_master()
            {
                Address1 = employee.eng_address_master.Address1,
                Address2 = employee.eng_address_master.Address2,
                City = employee.eng_address_master.City,
                //Country = employee.eng_address_master.Country,
                Fax1 = employee.eng_address_master.Fax1,
                Email = employee.eng_address_master.Email,
                Web = employee.eng_address_master.Web,
                Tel = employee.eng_address_master.Tel,
                Mobile = employee.eng_address_master.Mobile,
                Postal_Code = employee.eng_address_master.Postal_Code
            };
            employee.AddressID = address.AddressID;

            var _db_employee = Mapper.Map<eng_employee_profile>(employee);

            Eng360DB.eng_employee_profile.Add(_db_employee);

            return Eng360DB.SaveChanges();
        }
        public int CreateFiles(ProjectReportFilesViewModel files)
        {
            logger.Info("Edit trace:8");
            var _db_files = Mapper.Map<eng_project_report_files>(files);
            logger.Info("Edit trace:8.1");
            Eng360DB.eng_project_report_files.Add(_db_files);
            logger.Info("Edit trace:8.2");
            return Eng360DB.SaveChanges();
        }
        public List<ProjectReportFilesViewModel> getAllFiles()
        {
            var eng_doc = Eng360DB.eng_project_report_files.ToList();
            var lstdocView = Mapper.Map<List<ProjectReportFilesViewModel>>(eng_doc);
            return lstdocView;
        }
        public int DeleteEmployeeDoc(int doc)
        {
            var _db_files = Eng360DB.eng_project_report_files.First(a => a.ProjectSupportFileID == doc);
            _db_files.IsActive = 0;
            Eng360DB.Entry(_db_files).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }


        public int SaveEmployee(EmployeeViewModel employee)
        {
            logger.Info("Edit trace:9");
            var editemp = Eng360DB.eng_employee_profile.Find(employee.UserID);
            var _db_employee = Mapper.Map<eng_employee_profile>(editemp);
            _db_employee.EmpID = employee.EmpID;
            _db_employee.Gender = employee.Gender;
            _db_employee.FirstName = employee.FirstName;
            _db_employee.LastName = employee.LastName;
            _db_employee.GroupID = employee.GroupID;
            _db_employee.ClientID = employee.ClientID;
            _db_employee.FileFlag = employee.FileFlag;
            _db_employee.Report_Manager = employee.Report_Manager;
            _db_employee.ReportManager = employee.ReportManager;
            _db_employee.Designation = employee.Designation;
            _db_employee.Nationality = employee.Nationality;
            _db_employee.eng_address_master.Mobile = employee.eng_address_master.Mobile;
            _db_employee.MaritalStatus = employee.MaritalStatus;
            _db_employee.Country = employee.Country;
            _db_employee.Salary = employee.Salary;
            _db_employee.eng_address_master.Postal_Code = employee.eng_address_master.Postal_Code;
            _db_employee.eng_address_master.Address1 = employee.eng_address_master.Address1;
            _db_employee.eng_address_master.Address2 = employee.eng_address_master.Address2;
            _db_employee.eng_address_master.City = employee.eng_address_master.City;
            _db_employee.eng_address_master.Email = employee.eng_address_master.Email;
            logger.Info("Edit trace:9");
            if (employee.DoJ != null)
            {
                var Jdt = employee.DoJ;
                DateTime dt1 = Convert.ToDateTime(Jdt);
                _db_employee.DoJ = dt1;
            }
            else
            {
                _db_employee.DoJ = null;
            }
            if (employee.DoB != null)
            {
                var bdt = employee.DoB;
                DateTime dt2 = Convert.ToDateTime(bdt);
                _db_employee.DoB = dt2;
            }
            else
            {
                _db_employee.DoB = null;
            }
            _db_employee.Relationship = employee.Relationship;
            _db_employee.RelName = employee.RelName;
            _db_employee.Phone = employee.Phone;
            _db_employee.AccountNo = employee.AccountNo;
            _db_employee.BankName = employee.BankName;
            _db_employee.IFSCCode = employee.IFSCCode;
            logger.Info("Edit trace:10");
            Eng360DB.Entry(_db_employee).State = EntityState.Modified;

            var domainAddress = Eng360DB.eng_address_master.First(a => a.AddressID == employee.AddressID);

            Eng360DB.Entry(domainAddress).State = EntityState.Modified;

            return Eng360DB.SaveChanges();




        }
        public int SaveEmployeeProfile(EmployeeViewModel employee)
        {
            var editemp = Eng360DB.eng_employee_profile.Find(employee.UserID);
            var _db_employee = Mapper.Map<eng_employee_profile>(editemp);
            _db_employee.Gender = employee.Gender;
            _db_employee.FirstName = employee.FirstName;
            _db_employee.LastName = employee.LastName;
            _db_employee.GroupID = employee.GroupID;
            _db_employee.ReportManager = employee.ReportManager;
            _db_employee.ClientID = employee.ClientID;
            _db_employee.Report_Manager = employee.Report_Manager;
            _db_employee.Designation = employee.Designation;
            _db_employee.Nationality = employee.Nationality;
            _db_employee.eng_address_master.Mobile = employee.eng_address_master.Mobile;
            _db_employee.MaritalStatus = editemp.MaritalStatus;
            _db_employee.Country = editemp.Country;
            _db_employee.Salary = editemp.Salary;
            _db_employee.eng_address_master.Country = editemp.eng_address_master.Country;
            _db_employee.eng_address_master.Postal_Code = editemp.eng_address_master.Postal_Code;
            _db_employee.eng_address_master.Address1 = editemp.eng_address_master.Address1;
            _db_employee.eng_address_master.Address2 = editemp.eng_address_master.Address2;
            _db_employee.eng_address_master.City = editemp.eng_address_master.City;
            _db_employee.ClientID = editemp.ClientID;
            _db_employee.RelName = editemp.RelName;
            _db_employee.Relationship = editemp.Relationship;
            _db_employee.Phone = editemp.Phone;
            _db_employee.Phone2 = editemp.Phone2;
            _db_employee.BankName = editemp.BankName;
            _db_employee.IFSCCode = editemp.IFSCCode;
            _db_employee.AccountNo = editemp.AccountNo;
            if (employee.Image_Path == null)
            {
                _db_employee.Image_Path = editemp.Image_Path;
            }
            else
            {
                _db_employee.Image_Path = employee.Image_Path;

            }

            if (employee.DoJ != null)
            {
                var Jdt = employee.DoJ;
                DateTime dt1 = Convert.ToDateTime(Jdt);
                _db_employee.DoJ = dt1;
            }
            else
            {
                _db_employee.DoJ = null;
            }
            if (employee.DoB != null)
            {
                var bdt = employee.DoB;
                DateTime dt2 = Convert.ToDateTime(bdt);
                _db_employee.DoB = dt2;
            }
            else
            {
                _db_employee.DoB = null;
            }

            Eng360DB.Entry(_db_employee).State = EntityState.Modified;
            var domainAddress = Eng360DB.eng_address_master.First(a => a.AddressID == employee.AddressID);
            Eng360DB.Entry(domainAddress).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }

        public int SaveEmployeeContact(EmployeeViewModel employee)
        {
            var editemp = Eng360DB.eng_employee_profile.Find(employee.UserID);
            var _db_employee = Mapper.Map<eng_employee_profile>(editemp);
            _db_employee.Gender = editemp.Gender;
            _db_employee.FirstName = editemp.FirstName;
            _db_employee.LastName = editemp.LastName;
            _db_employee.GroupID = editemp.GroupID;
            _db_employee.ReportManager = editemp.ReportManager;
            _db_employee.ClientID = editemp.ClientID;
            _db_employee.Report_Manager = editemp.Report_Manager;
            _db_employee.Designation = editemp.Designation;
            _db_employee.Nationality = editemp.Nationality;
            _db_employee.eng_address_master.Mobile = editemp.eng_address_master.Mobile;
            _db_employee.MaritalStatus = employee.MaritalStatus;
            _db_employee.Country = employee.Country;
            _db_employee.Salary = editemp.Salary;
            _db_employee.eng_address_master.Postal_Code = employee.eng_address_master.Postal_Code;
            _db_employee.eng_address_master.Address1 = employee.eng_address_master.Address1;
            _db_employee.eng_address_master.Address2 = employee.eng_address_master.Address2;
            _db_employee.eng_address_master.City = employee.eng_address_master.City;
            _db_employee.eng_address_master.Country = employee.eng_address_master.Country;
            if (employee.DoJ != null)
            {
                var Jdt = editemp.DoJ;
                DateTime dt1 = Convert.ToDateTime(Jdt);
                _db_employee.DoJ = dt1;
            }
            else
            {
                _db_employee.DoJ = null;
            }
            if (employee.DoB != null)
            {
                var bdt = editemp.DoB;
                DateTime dt2 = Convert.ToDateTime(bdt);
                _db_employee.DoB = dt2;
            }
            else
            {
                _db_employee.DoB = null;
            }


            _db_employee.BankName = editemp.BankName;
            _db_employee.IFSCCode = editemp.IFSCCode;
            _db_employee.AccountNo = editemp.AccountNo;

            Eng360DB.Entry(_db_employee).State = EntityState.Modified;
            var domainAddress = Eng360DB.eng_address_master.First(a => a.AddressID == employee.AddressID);
            Eng360DB.Entry(domainAddress).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }

        public int SaveEmployeeProfileEmergency(EmployeeViewModel employee)
        {
            var editemp = Eng360DB.eng_employee_profile.Find(employee.UserID);
            var _db_employee = Mapper.Map<eng_employee_profile>(editemp);
            _db_employee.Gender = editemp.Gender;
            _db_employee.FirstName = editemp.FirstName;
            _db_employee.LastName = editemp.LastName;
            _db_employee.GroupID = editemp.GroupID;
            _db_employee.Report_Manager = editemp.Report_Manager;
            _db_employee.ReportManager = editemp.ReportManager;
            _db_employee.ClientID = editemp.ClientID;
            _db_employee.Designation = editemp.Designation;
            _db_employee.Nationality = editemp.Nationality;
            _db_employee.eng_address_master.Mobile = editemp.eng_address_master.Mobile;
            _db_employee.MaritalStatus = editemp.MaritalStatus;
            _db_employee.Country = editemp.Country;
            _db_employee.Salary = editemp.Salary;
            _db_employee.eng_address_master.Postal_Code = editemp.eng_address_master.Postal_Code;
            _db_employee.eng_address_master.Address1 = editemp.eng_address_master.Address1;
            _db_employee.eng_address_master.Address2 = editemp.eng_address_master.Address2;
            _db_employee.eng_address_master.City = editemp.eng_address_master.City;
            _db_employee.RelName = employee.RelName;
            _db_employee.Relationship = employee.Relationship;
            _db_employee.Phone = employee.Phone;
            _db_employee.Phone2 = employee.Phone2;
            _db_employee.BankName = editemp.BankName;
            _db_employee.IFSCCode = editemp.IFSCCode;
            _db_employee.AccountNo = editemp.AccountNo;
            _db_employee.eng_address_master.Country = editemp.eng_address_master.Country;
            if (employee.DoJ != null)
            {
                var Jdt = editemp.DoJ;
                DateTime dt1 = Convert.ToDateTime(Jdt);
                _db_employee.DoJ = dt1;
            }
            else
            {
                _db_employee.DoJ = null;
            }
            if (employee.DoB != null)
            {
                var bdt = editemp.DoB;
                DateTime dt2 = Convert.ToDateTime(bdt);
                _db_employee.DoB = dt2;
            }
            else
            {
                _db_employee.DoB = null;
            }
            _db_employee.AccountNo = editemp.AccountNo;
            Eng360DB.Entry(_db_employee).State = EntityState.Modified;
            var domainAddress = Eng360DB.eng_address_master.First(a => a.AddressID == employee.AddressID);
            Eng360DB.Entry(domainAddress).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }

        public int DeleteEmployee(int empID)
        {


            var _db_employee = Eng360DB.eng_employee_profile.First(a => a.UserID == empID);

            _db_employee.UpdatedBy = AppSession.GetCurrentUserId();
            _db_employee.UpdatedDate = DateTime.Now;
            _db_employee.IsActive = 0;


            Eng360DB.Entry(_db_employee).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public int ActivateEmployee(int empID)
        {


            var _db_employee = Eng360DB.eng_employee_profile.First(a => a.UserID == empID);

            _db_employee.UpdatedBy = AppSession.GetCurrentUserId();
            _db_employee.UpdatedDate = DateTime.Now;
            _db_employee.IsActive = 1;


            Eng360DB.Entry(_db_employee).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public int DeactivateEmployee(int empID)
        {


            var _db_employee = Eng360DB.eng_employee_profile.First(a => a.UserID == empID);

            _db_employee.UpdatedBy = AppSession.GetCurrentUserId();
            _db_employee.UpdatedDate = DateTime.Now;
            _db_employee.IsActive = 0;


            Eng360DB.Entry(_db_employee).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }
        public EmployeeViewModel getEmployee(int empID)
        {
            eng_employee_profile eng_employee_profile = Eng360DB.eng_employee_profile.Find(empID);

            return Mapper.Map<EmployeeViewModel>(eng_employee_profile);
        }

        public List<EmployeeViewModel> getAllEmployees()
        {
            return getAllEmployees(false);
        }

        public List<EmployeeViewModel> getAllEmployees(bool includeInactive)
        {
            var query = Eng360DB.eng_employee_profile.AsQueryable();
            if (!includeInactive)
            {
                query = query.Where(a => a.IsActive == 1);
            }

            var eng_employee_profile = query.OrderBy(a => a.FirstName).ToList();

            var lstEmployeeView = Mapper.Map<List<EmployeeViewModel>>(eng_employee_profile);

            foreach (var emps in lstEmployeeView)
            {
                emps.FullName = emps.FirstName + ' ' + emps.LastName;
            }

            return lstEmployeeView;
        }

        public List<EmployeeViewModel> getFilterEmployees(FilterViewModel filter)
        {
            var sql = "select * from eng_employee_profile ";
            var conditions = new List<string>();
            var parameters = new List<System.Data.SqlClient.SqlParameter>();

            if (filter.UserID > 0)
            {
                conditions.Add("UserID = @userId");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@userId", filter.UserID));
            }

            if (filter.dateFrom != null)
            {
                conditions.Add("DoJ >= @dateFrom");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@dateFrom", filter.dateFrom));
            }

            if (filter.dateTo != null)
            {
                conditions.Add("DoJ <= @dateTo");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@dateTo", filter.dateTo));
            }

            if (!string.IsNullOrEmpty(filter.OpBranch) && filter.OpBranch != "Select")
            {
                conditions.Add("OpBranch = @opBranch");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@opBranch", filter.OpBranch));
            }

            if (conditions.Count > 0)
                sql = sql + "Where " + string.Join(" and ", conditions);

            var data = Eng360DB.eng_employee_profile.SqlQuery(sql, parameters.ToArray()).ToList();

            var lstEmployeeView = Mapper.Map<List<EmployeeViewModel>>(data);
            return lstEmployeeView;
        }


        public List<GroupViewModel> getUsergroups()
        {
            var eng_usergroup = Eng360DB.eng_usergroup.ToList();
            var lstGroupView = Mapper.Map<List<GroupViewModel>>(eng_usergroup);
            return lstGroupView;
        }

        public List<AddressViewModel> getAddresses()
        {
            var eng_address_master = Eng360DB.eng_address_master.ToList();
            var lstAddressView = Mapper.Map<List<AddressViewModel>>(eng_address_master);
            return lstAddressView;
        }

        public List<DashBoardHREmpViewModel> getHREmpDashBoardResults()
        {
            var hrdashboard = Eng360DB.DB_Emp(1).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardHREmpViewModel>>(hrdashboard);
            return lstDashBoardView;
        }

        public List<DashBoardCompanyViewModel> getCompanyDashBoardResults()
        {
            var cpydashboard = Eng360DB.DB_Company(1).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardCompanyViewModel>>(cpydashboard);
            return lstDashBoardView;
        }

        public List<DashBoardVehicleViewModel> getVehicleDashBoardResults()
        {
            var vehdashboard = Eng360DB.DB_Vehicle(1).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardVehicleViewModel>>(vehdashboard);
            return lstDashBoardView;
        }

        public List<DashBoardPayableViewModel> getPayableDashBoardResults()
        {
            var paydashboard = Eng360DB.DB_Payable(1).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardPayableViewModel>>(paydashboard);
            return lstDashBoardView;
        }

        public List<DashBoardReceivableViewModel> getReceivableDashBoardResults()
        {
            var recdashboard = Eng360DB.DB_Receivable(1).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardReceivableViewModel>>(recdashboard);
            return lstDashBoardView;
        }

        public List<DashBoardOperationViewModel> getOperationDashBoardResults(int groupid, int userid)
        {
            var opdashboard = Eng360DB.DB_Operation(groupid, userid).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardOperationViewModel>>(opdashboard);
            return lstDashBoardView;
        }

        public List<DashBoardDirectorProjectViewModel> getDirectorProjectDashBoardResults()
        {
            var dirdashboard = Eng360DB.DB_Director_Project(1).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardDirectorProjectViewModel>>(dirdashboard);
            return lstDashBoardView;
        }

        public List<DashBoardSVManProjectViewModel> getSVManProjectDashBoardResults(int groupid, int userid)
        {
            var svmandashboard = Eng360DB.DB_SVMan_Project(groupid, userid).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardSVManProjectViewModel>>(svmandashboard);
            return lstDashBoardView;
        }

        public List<DashBoardSVManDTTRViewModel> getSVManDTTRDashBoardResults(int groupid, int userid)
        {
            var dttrdashboard = Eng360DB.DB_SVMan_DTTR(groupid, userid).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardSVManDTTRViewModel>>(dttrdashboard);
            return lstDashBoardView;
        }

        public List<DashBoardSVManQualityViewModel> getSVManQualityDashBoardResults(int groupid, int userid)
        {
            var qlydashboard = Eng360DB.DB_SVMan_Quality(groupid, userid).ToList();
            var lstDashBoardView = Mapper.Map<List<DashBoardSVManQualityViewModel>>(qlydashboard);
            return lstDashBoardView;
        }

    }
}