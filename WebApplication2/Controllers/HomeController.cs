using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize]
    public class HomeController : Controller
    {
        private readonly IUserServices userService;
        private readonly IEmployeeServices employeeService;
        private readonly IQuoteServices quoteService;
        private readonly ISupplierServices supplierService;
        private readonly IClientServices clientService;
        Logger logger = LogManager.GetCurrentClassLogger();





        public HomeController(UserServices _userService, IEmployeeServices _employeeService, IQuoteServices _quoteService, ISupplierServices _supplierService, IClientServices _clientService)
        {
            userService = _userService;
            employeeService = _employeeService;
            quoteService = _quoteService;
            supplierService = _supplierService;
            clientService = _clientService;
        }
        public ActionResult Index()
        {
            logger.Info("Home-trace:0");
            var groupid = Models.Utility.AppSession.GetCurrentUserGroup();
            var userid = Models.Utility.AppSession.GetCurrentUserId();

            if (userid == 0)
            {
                return RedirectToAction("Index", "Login");
            }

            var Ivm = new IndexViewModel();

            logger.Info("Home-trace:1");

            if (groupid == 1 || groupid == 5)
            {
                var HrDbd = employeeService.getHREmpDashBoardResults().ToList();
                Ivm.DB_Emp = HrDbd;



                var CpyDbd = employeeService.getCompanyDashBoardResults().ToList();
                Ivm.DB_Company = CpyDbd;



                var VehDbd = employeeService.getVehicleDashBoardResults().ToList();
                Ivm.DB_Vehicle = VehDbd;
            }



            if (groupid == 1 || groupid == 4 || groupid == 5)
            {
                var PayDbd = employeeService.getPayableDashBoardResults().ToList();
                Ivm.DB_Payable = PayDbd;



                var RecDbd = employeeService.getReceivableDashBoardResults().ToList();
                Ivm.DB_Receivable = RecDbd;



            }



            if (groupid == 1 || groupid == 2 || groupid == 3 || groupid == 5)
            {
                var OpDbd = employeeService.getOperationDashBoardResults(groupid, userid).ToList();
                Ivm.DB_Operation = OpDbd;
            }



            if (groupid == 4)
            {
                var DirProjDbd = employeeService.getDirectorProjectDashBoardResults().ToList();
                Ivm.DB_Director_Project = DirProjDbd;
            }



            if (groupid == 2 || groupid == 3)
            {
                var projDbd = employeeService.getSVManProjectDashBoardResults(groupid, userid).ToList();
                Ivm.DB_SVMan_Project = projDbd;



                var dttrDbd = employeeService.getSVManDTTRDashBoardResults(groupid, userid).ToList();
                Ivm.DB_SVMan_DTTR = dttrDbd;



                var qlyDbd = employeeService.getSVManQualityDashBoardResults(groupid, userid).ToList();
                Ivm.DB_SVMan_Quality = qlyDbd;



                var HrDbd = employeeService.getHREmpDashBoardResults().ToList();
                Ivm.DB_Emp = HrDbd;
            }
            logger.Info("Home-trace:2");
            var actualempid = userService.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
            var gender = employeeService.getAllEmployees().Where(a => a.UserID == actualempid).Select(a => a.Gender).FirstOrDefault();

            Ivm.Gender = gender;

            logger.Info("Home-trace:3");
            var projectcount = supplierService.getAllProjects().Where(a => a.IsActive == 1).ToList();
            Ivm.ProjectCount = projectcount.Count;
            var client_count = clientService.getAllClients().Where(a => a.IsActive == 1).ToList();
            Ivm.ClientCount = client_count.Count;
            var empCount = employeeService.getAllEmployees().Where(a => a.IsActive == 1).ToList();
            Ivm.EmpCount = empCount.Count;
            var userCount = userService.getAllUsers().Where(a => a.IsActive == 1 && a.UserName != "admin").ToList();
            Ivm.UserCount = userCount.Count;
            var managerempcount = employeeService.getAllEmployees().Where(a => a.IsActive == 1 && a.Report_Manager == actualempid).ToList();
            Ivm.ManagerEmpCount = managerempcount.Count;
            var pending = supplierService.getAllTimeEntries().Where(a => (a.Status == 1 && a.ManagerID == actualempid) || (a.Status == 1 && a.SubmittedBy == actualempid)).ToList();
            var pendinglev = supplierService.getAllLeaveMaster().Where(a => (a.status == 1 && a.ManagerID == actualempid) || (a.status == 1 && a.SubmittedBy == actualempid)).ToList();
            var Rejected = supplierService.getAllTimeEntries().Where(a => (a.Status == 3 && a.ManagerID == actualempid) || (a.Status == 3 && a.SubmittedBy == actualempid)).ToList();
            Ivm.PendingCount = pending.Count;
            Ivm.PendingLevCount = pendinglev.Count;
            Ivm.RejectedCount = Rejected.Count;
            var pendingDir = supplierService.getAllTimeEntries().Where(a => a.Status == 1).ToList();
            var pendingDirlev = supplierService.getAllLeaveMaster().Where(a => a.status == 1).ToList();
            //var Rejected = supplierService.getAllTimeEntries().Where(a => (a.Status == 3 && a.ManagerID == actualempid) || (a.Status == 3 && a.SubmittedBy == actualempid)).ToList();
            Ivm.PendingDirCount = pendingDir.Count;
            Ivm.PendingDirLevCount = pendingDirlev.Count;
            Ivm.RejectedCount = Rejected.Count;
            decimal Mcon = 0.0M;
            logger.Info("Home-trace:4");
            var medicallevdays = supplierService.getAllLeaveMaster().Where(a => a.LeaveId == 1 && a.EmpID == actualempid && a.status != 3).ToList();
            var actualleavemedical = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId == 1).Select(a => a.Days).FirstOrDefault();
            var MLLeaveList = new List<LeaveMasViewModel>();

            foreach (var item in medicallevdays)
            {
                if (Convert.ToDateTime(item.FromDate).Year == DateTime.Now.Year)
                {
                    Mcon = Mcon + item.NoOfDays;
                }
            }
            var RLM = actualleavemedical - Mcon;
            Ivm.MedicalCount = actualleavemedical;
            //var RLMStr=Convert.ToString()
            Ivm.RLMCount = (decimal)RLM;
            var rlmParts = RLM.ToString().Split('.');
            logger.Info("Home-trace:5");
            if (rlmParts.Length > 1 && rlmParts[1].StartsWith("5"))
            {
                Ivm.RLMCount = (decimal)RLM;
            }
            else
            {
                Ivm.RLMCount = (int)RLM;
            }

            decimal annualcount = 0.0M;
            var annuallevdays = supplierService.getAllLeaveMaster().Where(a => a.LeaveId == 2 && a.EmpID == actualempid && a.status != 3).ToList();
            var actualleaveannual = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId == 2).Select(a => a.Days).FirstOrDefault();
            foreach (var item in annuallevdays)
            {
                if (Convert.ToDateTime(item.FromDate).Year == DateTime.Now.Year)
                {
                    annualcount = annualcount + item.NoOfDays;
                }
            }
            var RLannual = Convert.ToDecimal(actualleaveannual) - annualcount;
            Ivm.AnnualCount = actualleaveannual;
            Ivm.RLAnnualCount = (decimal)RLannual;
            var rlaParts = RLannual.ToString().Split('.');

            if (rlaParts.Length > 1 && rlaParts[1].StartsWith("5"))
            {
                Ivm.RLAnnualCount = (decimal)RLannual;
            }
            else
            {
                Ivm.RLAnnualCount = (int)RLannual;
            }
            var totalcalendarleave = actualleavemedical + actualleaveannual;
            var calendarremainlev = (decimal)(RLannual + RLM);
            Ivm.CalendarCount = totalcalendarleave;
            Ivm.RLCalCount = calendarremainlev;
            var rlcParts = calendarremainlev.ToString().Split('.');

            if (rlcParts.Length > 1 && rlcParts[1].StartsWith("5"))
            {
                Ivm.RLCalCount = (decimal)calendarremainlev;
            }
            else
            {
                Ivm.RLCalCount = (int)calendarremainlev;
            }
            var actualmaternitylev = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId == 3).Select(a => a.Days).FirstOrDefault();

            var maternitylevdays = supplierService.getAllLeaveMaster().Where(a => a.LeaveId == 3 && a.EmpID == actualempid && a.status != 3).ToList();

            if (maternitylevdays.Count == 1)
            {
                Ivm.RLMaternity = 0;
            }
            else
            {
                Ivm.RLMaternity = actualmaternitylev;
            }

            Ivm.maternitycount = actualmaternitylev;

            decimal flexicount = 0.0M;

            var flexilevdays = supplierService.getAllLeaveMaster().Where(a => a.LeaveId == 6 && a.EmpID == actualempid && a.status != 3).ToList();

            var actualleaveflexi = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId == 6).Select(a => a.Days).FirstOrDefault();

            foreach (var item in flexilevdays)
            {
                if (Convert.ToDateTime(item.FromDate).Year == DateTime.Now.Year)
                {
                    flexicount = flexicount + item.NoOfDays;
                }
            }

            var RLflexi = Convert.ToDecimal(actualleaveflexi) - flexicount;

            Ivm.flexileavecount = actualleaveflexi;

            Ivm.RLFlexi = (decimal)RLflexi;

            var rlfParts = RLflexi.ToString().Split('.');

            if (rlfParts.Length > 1 && rlfParts[1].StartsWith("5"))
            {
                Ivm.RLFlexi = (decimal)RLflexi;
            }
            else
            {
                Ivm.RLFlexi = (int)RLflexi;
            }
            var holiday = supplierService.getAllHoliday().Where(a => Convert.ToDateTime(a.Date).Month == DateTime.Now.Month && Convert.ToDateTime(a.Date).Year == DateTime.Now.Year).ToList();
            Ivm.eng_holiday = holiday;
            logger.Info("Home-trace:6");
            return View(Ivm);
        }



        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";



            return View();
        }
        public ActionResult About1()
        {
            ViewBag.Message = "Your application description page.";



            return Json(new
            {
                value = string.Format("{0}", "OK")
            },
            JsonRequestBehavior.AllowGet);
        }
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult LeftMenu()
        {
            var userid = AppSession.GetCurrentUserId();
            if (userid <= 0)
            {
                return PartialView(new List<ModuleViewModel>());
            }

            var emp = userService.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();
            if (emp == null)
            {
                return PartialView(new List<ModuleViewModel>());
            }

            var actualempid = emp.EmpID;
            var offboarding = supplierService.getAllOffboarding().Where(a => a.IsActive == 1 && a.EmpID == actualempid && a.AssetClearance == true).ToList();
            var offboardingflag = 0;

            if (offboarding != null && offboarding.Count != 0)
            {
                offboardingflag = 1;
            }

            List<ModuleViewModel> lstModules = userService.GetModuleNames(userid, offboardingflag);
            if (lstModules != null)
            {
                lstModules = lstModules.OrderBy(o => o.order_by).ToList();
                foreach (var mod in lstModules)
                {
                    if (mod.eng_screens != null)
                    {
                        mod.eng_screens = mod.eng_screens.OrderBy(s => s.order_by).ToList();
                    }
                }
            }
            return PartialView(lstModules ?? new List<ModuleViewModel>());
        }

        [HttpGet]
        [AccessDeniedAuthorize(SecurityRoles.HR, SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.Director)]
        public ActionResult GetHrDashboardData(int? clientId = null, int? month = null, int? year = null)
        {
            try
            {
                var svc = new HrDashboardService();
                var data = svc.GetDashboardData(clientId, month, year);
                return Json(new { success = true, data = data }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to load HR dashboard data");
                Response.StatusCode = 500;
                return Json(new { success = false, message = "Unable to load HR dashboard metrics. Please try again." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}