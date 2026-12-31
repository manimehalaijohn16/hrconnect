using Eng360Web.Models.Domain;
using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize]
    public class EmployeeController : SuperBaseController
    {

        private Eng360DemoEntities db = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();
        private readonly IEmployeeServices employeeService;
        private readonly ISupplierServices supplierService;
        private readonly IUserServices userServices;
        private readonly IClientServices clientService;


        public EmployeeController(IEmployeeServices _employeeService, ISupplierServices _supplierService, IUserServices _userServices, IClientServices _clientService)
        {
            employeeService = _employeeService;
            supplierService = _supplierService;
            userServices = _userServices;
            clientService = _clientService;


        }
        // GET: Employee
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult Index()
        {
            // Step 1: Retrieve all employees (active and inactive) for directory KPIs & status filtering.
            var employees = employeeService.getAllEmployees(true).ToList();

            // Step 2: Pre-aggregate active document counts in one query to avoid N+1 database calls.
            var fileCounts = employeeService.getAllFiles()
                .Where(rec => rec.IsActive == 1 && rec.EmpID.HasValue)
                .GroupBy(rec => rec.EmpID.Value)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (var item in employees)
            {
                int count;
                item.fileCount = fileCounts.TryGetValue(item.UserID, out count) ? count : 0;
            }

            // Step 3: Return the list of employees to the view.
            return View(employees);
        }


        // GET: Employee


        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult ReportIndex()
        {
            // Step 1: Get current user ID from session
            var userid = AppSession.GetCurrentUserId();

            // Step 2: Get corresponding employee ID for the user
            var actualempid = userServices.getAllUsers()
                .Where(a => a.UserID == userid)
                .Select(a => a.EmpID)
                .FirstOrDefault();

            // Step 3: Get user's role/group ID
            var userRole = userServices.getAllUsers()
                .Where(a => a.UserID == userid)
                .Select(a => a.GroupID)
                .FirstOrDefault();

            // Step 4: Initialize filter model and employee list
            var fil = new FilterViewModel();
            var employeeList = new List<EmployeeViewModel>();

            // Step 5: Get list of all active employees
            var allEmployees = employeeService.getAllEmployees()
                .Where(a => a.IsActive == 1)
                .ToList();

            // Step 6: Role-based logic for employee dropdown and table content

            if (userRole == 1023 || userRole == 1030 || userRole == 5) // CEO or HR or Admin
            {
                // Prepare employee dropdown (FullName - EmpID)
                var empName = allEmployees.Select(e => new
                {
                    UserID = e.UserID,
                    FullName = e.FullName + " - " + e.EmpID
                }).ToList();

                // Insert default "Select" option at the top
                empName.Insert(0, new { UserID = 0, FullName = "Select" });

                // Bind dropdown to ViewBag
                ViewBag.EmpID = new SelectList(empName, "UserID", "FullName");

                // Show all employees in the report table
                fil.eng_employee_profile = allEmployees;
            }
            else
            {
                // For other users: Filter employees reporting to the current user
                var employee = allEmployees
                    .Where(a => a.IsActive == 1 && a.Report_Manager == actualempid)
                    .ToList();

                // Build dropdown for reporting employees
                var empName = employee.Select(e => new
                {
                    UserID = e.UserID,
                    FullName = e.FullName + " - " + e.EmpID
                }).ToList();

                // Insert default "Select" option
                empName.Insert(0, new { UserID = 0, FullName = "Select" });

                // Bind dropdown and filtered list to ViewModel
                ViewBag.EmpID = new SelectList(empName, "UserID", "FullName");
                fil.eng_employee_profile = employee;
            }

            // Step 7: Return view with populated filter model
            return View(fil);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult ReportIndex(FilterViewModel filter)
        {
            // Step 1: Get current user's ID from session
            var userid = AppSession.GetCurrentUserId();

            // Step 2: Get corresponding employee ID for the current user
            var actualempid = userServices.getAllUsers()
                .Where(a => a.UserID == userid)
                .Select(a => a.EmpID)
                .FirstOrDefault();

            // Step 3: Get user's role/group ID
            var userRole = userServices.getAllUsers()
                .Where(a => a.UserID == userid)
                .Select(a => a.GroupID)
                .FirstOrDefault();

            // Step 4: Initialize view model for passing data to the view
            var fil = new FilterViewModel();

            // Step 5: Retrieve all active employees from the service
            var allEmployees = employeeService.getAllEmployees()
                .Where(a => a.IsActive == 1)
                .ToList();

            // Step 6: Declare list to hold filtered employees based on logic
            List<EmployeeViewModel> filteredEmployees;

            // Step 7: Role-based logic — if user is CEO (1023), HR (1030), or Admin (5)
            if (userRole == 1023 || userRole == 1030 || userRole == 5)
            {
                // Prepare employee dropdown with "FullName - EmpID" format
                var empName = allEmployees.Select(e => new
                {
                    UserID = e.UserID,
                    FullName = e.FullName + " - " + e.EmpID
                }).ToList();

                // Insert default "--Select--" option at the top
                empName.Insert(0, new { UserID = 0, FullName = "--Select--" });

                // Bind dropdown to ViewBag (preserve selected EmpID)
                ViewBag.EmpID = new SelectList(empName, "UserID", "FullName", filter.EmpID);

                // Initially show all employees in the table
                filteredEmployees = allEmployees;

                // Apply EmpID filter if provided in the request
                if (filter.EmpID != null && filter.EmpID != 0)
                {
                    filteredEmployees = filteredEmployees
                        .Where(e => e.UserID == filter.EmpID)
                        .ToList();
                }
            }
            else // Step 8: Logic for other roles (e.g., managers)
            {
                // Filter employees who report to the current user
                filteredEmployees = allEmployees
                    .Where(a => a.Report_Manager == actualempid)
                    .ToList();

                // Prepare dropdown with only reporting employees
                var empName = filteredEmployees.Select(e => new
                {
                    UserID = e.UserID,
                    FullName = e.FullName + " - " + e.EmpID
                }).ToList();

                // Insert default "--Select--" option at the top
                empName.Insert(0, new { UserID = 0, FullName = "--Select--" });

                // Bind dropdown to ViewBag (preserve selected EmpID)
                ViewBag.EmpID = new SelectList(empName, "UserID", "FullName", filter.EmpID);

                // Apply EmpID filter if provided in the request
                if (filter.EmpID != null && filter.EmpID != 0)
                {
                    filteredEmployees = filteredEmployees
                        .Where(e => e.UserID == filter.EmpID)
                        .ToList();
                }
            }

            // Step 9: Assign the filtered employees list and selected EmpID to the view model
            fil.EmpID = filter.EmpID;
            fil.eng_employee_profile = filteredEmployees;

            // Step 10: Return the view with the populated view model
            return View(fil);
        }





        public ActionResult EMPDetails(int emp)
        {
            var targetEmp = employeeService.getEmployee(emp);
            if (targetEmp == null)
            {
                return HttpNotFound();
            }
            if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), targetEmp.UserID, targetEmp.Report_Manager))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }
            string fname = (string)targetEmp.FirstName;
            //   eng_product_master eng_product_master = db.eng_product_master.Find(id);
            string lname = (string)employeeService.getEmployee(emp).LastName;
            string mail = (string)employeeService.getEmployee(emp).eng_address_master.Email;
            int group = (int)employeeService.getEmployee(emp).GroupID;
            var GRPDetails = supplierService.getGroup(group);
            string groupname = GRPDetails.GroupName;

            return Json(new
            {
                value = "OK",
                fname = fname,
                lname = lname,
                mail = mail,
                groupid = groupname

            });
        }



        // GET: Employee/Details/5
        public ActionResult Details(int? id)
        {
            // Check if ID is null; return BadRequest if so
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve the employee record using the provided ID
            var employee = employeeService.getEmployee(id ?? default(int));

            // If employee not found, return 404
            if (employee == null)
            {
                return HttpNotFound();
            }

            if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), employee.UserID, employee.Report_Manager))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            // Populate ViewBag with address/contact info for dropdown selection
            ViewBag.ContactID = new SelectList(
                employeeService.getAddresses(),     // All addresses
                "ContactID",                        // Value field
                "Email1",                           // Display field
                employee.AddressID                  // Selected value
            );

            // Fetch and assign group name for display using GroupID
            ViewBag.JobGroup = supplierService.getAllGroups()
                .Where(a => a.GroupID == employee.GroupID)
                .Select(a => a.GroupName)
                .FirstOrDefault();

            // Return the view with the employee model
            return View(employee);
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult Create()
        {
            // Fetch active user groups excluding GroupID 1 (possibly admin/system group)
            var Group = employeeService.getUsergroups()
                .Where(a => a.GroupID != 1 && a.IsActive == 1)
                .ToList();

            // Add default selection option to group list
            Group.Insert(0, new GroupViewModel() { GroupID = 0, GroupName = "-Select-" });

            // Bind group list to dropdown in the view
            ViewBag.GroupID = new SelectList(Group, "GroupID", "GroupName");

            // Fetch active employees with specific roles (2 = RM, 1023 = CEO, 1030 = HR)
            var Employee = employeeService.getAllEmployees()
                .Where(a => a.IsActive == 1 && (a.GroupID == 2 || a.GroupID == 1023 || a.GroupID == 1030))
                .ToList();

            // Add default selection option to employee list
            Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

            // Bind Report Manager dropdown by combining FullName with Company Name from Client
            ViewBag.ReportManager = new SelectList(
                from s in Employee
                select new
                {
                    UserID = s.UserID,
                    FullName = s.FullName + "-" + clientService.getAllClients()
                        .Where(a => a.ClientID == s.ClientID)
                        .Select(a => a.Company_Name)
                        .SingleOrDefault()
                },
                "UserID",
                "FullName"
            );

            // Fetch active clients for dropdown
            var clname_list = clientService.getAllClients()
                .Where(a => a.IsActive == 1)
                .ToList();

            // Add default selection option to client list
            clname_list.Insert(0, new ClientViewModel() { ClientID = 0, Company_Name = "-Select-" });

            // Bind client list to dropdown
            ViewBag.ClientID = new SelectList(clname_list, "ClientID", "Company_Name");

            // Commented: Country dropdown population (for future use)
            // var country_list = supplierService.getAllcountry().ToList();
            // country_list.Insert(0, new countryViewModel() { id = 0, name = "-Select-" });
            // ViewBag.Country = new SelectList(country_list, "id", "name");

            // Return the unified reusable EmployeeForm view in Add Mode
            ViewBag.IsEditMode = false;
            return View("EmployeeForm", new EmployeeViewModel { IsActive = 1 });
        }


        // POST: Employee/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult Create(EmployeeViewModel eng_employee_profile)
        {
            // Get current logged-in user's ID
            var userid = AppSession.GetCurrentUserId();

            // Get actual employee ID mapped to logged-in user
            var actualempid = userServices.getAllUsers().Where(a => a.UserID == userid && a.IsActive==1).Select(a => a.EmpID).FirstOrDefault();

            logger.Info("test1");


            //var reportManagerId = eng_employee_profile.ReportManager;

            var reportManagerId = employeeService.getAllEmployees().Where(a => a.UserID == Int16.Parse(eng_employee_profile.ReportManager) && a.IsActive==1).Select(a=>a.AddressID).FirstOrDefault();

            var reportManagerMail = employeeService.getAddresses().FirstOrDefault(a => a.AddressID == reportManagerId).Email;            // Check if email already exists for another user
            var emailExists = userServices.getAllUsers().Where(a => a.UserName == eng_employee_profile.Email && a.IsActive==1).ToList();
            if (emailExists.Count != 0)
            {
                return getFailedOperation("emailExist");
            }

            // Check if employee code already exists (case-insensitive)
            var empcode = employeeService.getAllEmployees().Where(a => a.EmpID.ToLower() == eng_employee_profile.EmpID.ToLower() && a.IsActive==1).ToList();
            if (empcode.Count != 0)
            {
                return getFailedOperation("EMPcodeexist");
            }

            // Check if mobile number is already registered
            var mblNumberExists = employeeService.getAddresses().Any(a => a.Mobile == eng_employee_profile.eng_address_master.Mobile);
            if (mblNumberExists)
            {
                return getFailedOperation("MblNumberexist");
            }

            // Parse and format various date fields (if not empty)
            if (!string.IsNullOrEmpty(eng_employee_profile.DoB))
            {
                eng_employee_profile.DoB = DateTime.ParseExact(eng_employee_profile.DoB, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            }
            else
            {
                eng_employee_profile.DoB = null;
            }

            if (!string.IsNullOrEmpty(eng_employee_profile.DoJ))
                eng_employee_profile.DoJ = DateTime.ParseExact(eng_employee_profile.DoJ, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.DoR))
                eng_employee_profile.DoR = DateTime.ParseExact(eng_employee_profile.DoR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Passport_Valid_Till))
                eng_employee_profile.Passport_Valid_Till = DateTime.ParseExact(eng_employee_profile.Passport_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Permit_Valid_From))
                eng_employee_profile.Permit_Valid_From = DateTime.ParseExact(eng_employee_profile.Permit_Valid_From, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Permit_Valid_To))
                eng_employee_profile.Permit_Valid_To = DateTime.ParseExact(eng_employee_profile.Permit_Valid_To, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Licence_Valid_Till))
                eng_employee_profile.Licence_Valid_Till = DateTime.ParseExact(eng_employee_profile.Licence_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Insurance_Valid_Till))
                eng_employee_profile.Insurance_Valid_Till = DateTime.ParseExact(eng_employee_profile.Insurance_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.License_Boom_Lift_ExpiryDate))
                eng_employee_profile.License_Boom_Lift_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_Boom_Lift_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.License_WorkatHeight_ExpiryDate))
                eng_employee_profile.License_WorkatHeight_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_WorkatHeight_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.License_IslandPass_ExpiryDate))
                eng_employee_profile.License_IslandPass_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_IslandPass_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.License_Course_Expiry_Date))
                eng_employee_profile.License_Course_Expiry_Date = DateTime.ParseExact(eng_employee_profile.License_Course_Expiry_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            logger.Info("test2");

            // Audit metadata
            eng_employee_profile.CreatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
            eng_employee_profile.CreatedDate = DateTime.Now;

            logger.Info("test3");

            // Salary validation
            var salary = eng_employee_profile.Salary;
            if (salary <= 0)
            {
                return getFailedOperation("salaryshouldbemorethanzero");
            }

            // Copy email into address master
            eng_employee_profile.eng_address_master.Email = eng_employee_profile.Email;

            // Assign IsActive status
            eng_employee_profile.IsActive = 1;

            // Report manager logic
            if (eng_employee_profile.ReportManager == "0" || eng_employee_profile.ReportManager == null)
            {
                eng_employee_profile.Report_Manager = null;
                eng_employee_profile.ReportManager = null;
            }
            else
            {
                var id = Int16.Parse(eng_employee_profile.ReportManager);
                eng_employee_profile.Report_Manager = id;
                var Report = employeeService.getEmployee(id);
                Report.FullName = Report.FirstName + " " + Report.LastName;
                eng_employee_profile.ReportManager = Report.FullName;
            }

            // Validate DoB ≠ DoJ
            DateTime? dob = null;
            if (eng_employee_profile.DoB != null)
            {
                dob = Convert.ToDateTime(eng_employee_profile.DoB);
            }

            DateTime? doj = null;
            if (eng_employee_profile.DoJ != null)
            {
                doj = Convert.ToDateTime(eng_employee_profile.DoJ);
            }

            if (dob.HasValue && doj.HasValue && dob.Value == doj.Value)
            {
                return getFailedOperation("Dobanddojshouldnotbesame");
            }

            // Mandatory field validation
            if (eng_employee_profile.Gender == "" || eng_employee_profile.FirstName == "" || eng_employee_profile.LastName == "" || eng_employee_profile.Designation == "" || eng_employee_profile.DoJ == "" || eng_employee_profile.ReportManager == "0" || eng_employee_profile.GroupID == null || eng_employee_profile.eng_address_master.Email == null || eng_employee_profile.eng_address_master.Mobile == null)
            {
                return getFailedOperation("NULLValue");
            }

            // File upload path setup
            string halfPath = "/Documents/Files/" + AppSession.GetCurrentUserId() + "/";
            string path = Path.Combine(Server.MapPath("~/Documents/Files/" + AppSession.GetCurrentUserId() + "/"));

            logger.Info("test4");

            // Save employee
            var reuslt = employeeService.CreateEmployee(eng_employee_profile);

            if (reuslt > 0)
            {
                // Prepare user credentials
                var user = new UserViewModel();
                logger.Info("test5");
                user.UserName = eng_employee_profile.Email;
                user.Password = eng_employee_profile.Password;

                // Encrypt password using adaptive one-way PBKDF2-SHA256 hash
                var encWord = PasswordSecurityHelper.HashPassword(user.Password);

                // Determine new user’s EmpID
                var list = employeeService.getAllEmployees().Select(a => a.UserID).ToList();
                var empid = list.Max(z => z);

                user.Password = encWord;
                user.DisplayName = eng_employee_profile.FirstName + " " + eng_employee_profile.LastName;
                user.EmpID = empid;
                user.GroupID = eng_employee_profile.GroupID;
                user.CreatedBy = eng_employee_profile.CreatedBy;
                user.CreatedDate = eng_employee_profile.CreatedDate;
                user.IsActive = 1;

                // Handle file uploads
                if (eng_employee_profile.files != null && eng_employee_profile.files.Count > 0)
                {
                    int i = 0;
                    foreach (var file in eng_employee_profile.files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileErr;
                            if (!ValidationHelper.IsValidFileUpload(file, ValidationHelper.DocumentExtensions, 10 * 1024 * 1024, out fileErr))
                            {
                                return getFailedOperation(fileErr);
                            }
                            var filename = Path.GetFileName(file.FileName);
                            var rn = empid;

                            Directory.CreateDirectory(path);
                            var finalPath = path + filename;
                            var halfPathEach = halfPath + rn + Path.GetExtension(filename);
                            file.SaveAs(finalPath);

                            var empdetails = employeeService.getEmployee(empid);
                            empdetails.FileFlag = 1;
                            employeeService.SaveEmployee(empdetails);

                            ProjectReportFilesViewModel _files = new ProjectReportFilesViewModel();
                            _files.EmpID = empid;
                            _files.FIleCaption = finalPath;
                            _files.FilePath = halfPathEach;
                            _files.FileName = file.FileName;
                            _files.IsActive = 1;
                            employeeService.CreateFiles(_files);
                            i++;
                        }
                        else
                        {
                            eng_employee_profile.FileFlag = 0;
                        }
                    }
                }

                // Create new user in system
                var usercreate = userServices.CreateUser(user);

                // Prepare and send welcome email
                var sub = "";
                var to = "";
                var cc =new List<string>();
                var body = "";
                var hrmail = employeeService.getAllEmployees().Where(a => a.GroupID == 1030 && a.IsActive == 1 ).Select(a => a.eng_address_master.Email).FirstOrDefault();
                //var directormail = employeeService.getAllEmployees().Where(a => a.GroupID == 1023).Select(a => a.eng_address_master.Email).FirstOrDefault();

                sub = sub + "User Creation For: " + eng_employee_profile.FirstName + " " + eng_employee_profile.LastName;
                var cpy = "Smart Timesheet System Admin";

                logger.Info("test6");

                if (eng_employee_profile.eng_address_master.Email != null && eng_employee_profile.eng_address_master.Email != "")
                {
                    to = eng_employee_profile.eng_address_master.Email;
                }

                cc.Add( hrmail); /*+ "," + directormail*/
                cc.Add(reportManagerMail);
                body = "Dear " + eng_employee_profile.FirstName + " " + eng_employee_profile.LastName + "," + "<br><br>";
                body = body + "<div>A user account has  been created for you</div><br>";
                body = body + "<div>Please follow the instructions for logging in to system.</div><br>";
                body = body + "<div>1)Browse to http://smartdigitalbuild360.com/smarttimesheet/Login/Index </div><br>";
                body = body + "<div>2)Enter Your Credentials<div>";
                body = body + "<div>User Name :" + user.UserName + "</div>";
                body = body + "<div>Password: " + eng_employee_profile.Password + "</div>  <br><br><br>";
                body = body + "<div>Thanks & Regards,</div>";
                body = body + cpy + "<br><br>";
                body = body + " **Please don't reply to this email and this is auto generated email from system.** ";

                logger.Info("test7");
                //AppSettings.sendEmail(sub, body, to, cc);
                logger.Info("test8");
                var mailService = new MailService();
                //await mailService.SendEmailAsync("r.sachinkumarsk2000@gmail.com", "Test Email", "<h1>Hello from MVC 5 + MailKit!</h1>");
                mailService.SendMailUsingMailKit(to, sub, body, cc, true);
                //return Content("Email Sent!");
                return getSuccessfulOperation();
            }
            else
            {
                logger.Info("test9");
                return getFailedOperation();
            }
        }

        // GET: Employee/Edit/5
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult Edit(int? id)
        {
            // Check if id is null; return HTTP 400 Bad Request if so
            if (id == null) { return new HttpStatusCodeResult(HttpStatusCode.BadRequest); }

            // Fetch complete employee data using custom service
            var employee = employeeService.getEmployee(id.Value);
            if (employee == null)
            {
                return HttpNotFound();
            }

            // Set email and username for display
            if (employee.eng_address_master != null)
            {
                employee.Email = employee.eng_address_master.Email;
                employee.UserName = employee.eng_address_master.Email;
            }

            // Do not decrypt one-way PBKDF2 hashes; only decrypt legacy AES entries if needed
            var userPass = userServices.getAllUsers().FirstOrDefault(a => a.EmpID == id);
            if (userPass != null && !string.IsNullOrEmpty(userPass.Password) && !PasswordSecurityHelper.IsPbkdf2Hash(userPass.Password))
            {
                var sKey = ConfigurationManager.AppSettings["PtStK"];
                SecurityController Scon = new SecurityController();
                employee.Password = Scon.Decrypt(sKey, userPass.Password);
            }

            // Map GroupID to LoginType label
            employee.LoginType = supplierService.getAllGroups()
                .Where(a => a.GroupID == employee.GroupID)
                .Select(a => a.GroupName)
                .FirstOrDefault();

            // Get associated client ID
            var client = employee.ClientID;

            // Bind AddressID dropdown for contact info
            ViewBag.ContactID = new SelectList(employeeService.getAddresses(), "ContactID", "Email1", employee.AddressID);

            // Bind GroupID dropdown only for active user groups
            ViewBag.GroupID = new SelectList(employeeService.getUsergroups().Where(a => a.IsActive == 1).ToList(), "GroupID", "GroupName", employee.GroupID);

            //// Get list of potential report managers (only certain group IDs allowed)
            //var ReportMan = employeeService.getAllEmployees().Where(a => (a.GroupID == 2 || a.GroupID == 1023 || a.GroupID == 1030) && a.IsActive == 1).ToList();

            //// Handle ReportManager dropdown binding based on whether it's set
            //if (employee.Report_Manager == null)
            //{
            //    ReportMan.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });
            //    ViewBag.Report_Manager = new SelectList(from s in ReportMan
            //                                           select new
            //                                           {
            //                                               UserID = s.UserID,
            //                                               FullName = s.FullName + "-" + clientService.getAllClients().Where(a => a.ClientID == s.ClientID).Select(a => a.Company_Name).SingleOrDefault()
            //                                           }, "UserID", "FullName");
            //}
            //else
            //{
            //    ReportMan.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });
            //    ViewBag.Report_Manager = new SelectList(from s in ReportMan
            //                                           select new
            //                                           {
            //                                               UserID = s.UserID,
            //                                               FullName = s.FullName + "-" + clientService.getAllClients().Where(a => a.ClientID == s.ClientID).Select(a => a.Company_Name).SingleOrDefault()
            //                                           }, "UserID", "FullName", employee.Report_Manager);
            //}

            var reportManList = employeeService.getAllEmployees()
                             .Where(a => (a.GroupID == 2 || a.GroupID == 1023 || a.GroupID == 1030) && a.IsActive == 1)
                                .Select(s => new
                                {
                                Id = s.UserID,
                                Name = s.FullName + "-" + clientService.getAllClients()
                                            .Where(c => c.ClientID == s.ClientID)
                                            .Select(c => c.Company_Name)
                                            .FirstOrDefault()
                            }).ToList();

            // Add default "-Select-" option
            reportManList.Insert(0, new { Id = 0, Name = "-Select-" });

            ViewBag.Report_Manager = new SelectList(reportManList, "Id", "Name", employee.Report_Manager ?? 0);


            // Optional: Country dropdown binding code is commented out

            // Populate ClientID dropdown
            var clname = clientService.getAllClients().Where(a => a.IsActive == 1).ToList();
            if (employee.ClientID == null)
            {
                clname.Insert(0, new ClientViewModel() { ClientID = 0, Company_Name = "-Select-" });
                ViewBag.ClientID = new SelectList(clname, "ClientID", "Company_Name");
            }
            else
            {
                clname.Insert(0, new ClientViewModel() { ClientID = 0, Company_Name = "-Select-" });
                ViewBag.ClientID = new SelectList(clname, "ClientID", "Company_Name", client);
            }

            // Store gender and existing documents for Edit Mode
            ViewBag.gender = employee.Gender;
            ViewBag.ExistingDocuments = employeeService.getAllFiles()
                .Where(a => a.EmpID == id && a.IsActive == 1)
                .ToList();
            ViewBag.IsEditMode = true;

            // Return unified reusable EmployeeForm view in Edit Mode
            return View("EmployeeForm", employee);
        }


        // POST: Employee/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult Edit(EmployeeViewModel eng_employee_profile)
        {
            //if (ModelState.IsValid)
            //{
            logger.Info("Edit trace:1");
            var userid = AppSession.GetCurrentUserId();
            var actualempid = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

            if (!string.IsNullOrEmpty(eng_employee_profile.DoB))
            {
                eng_employee_profile.DoB = DateTime.ParseExact(eng_employee_profile.DoB, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            }
            else
            {
                eng_employee_profile.DoB = null;
            }
            if (!string.IsNullOrEmpty(eng_employee_profile.DoJ))
                eng_employee_profile.DoJ = DateTime.ParseExact(eng_employee_profile.DoJ, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.DoR))
                eng_employee_profile.DoR = DateTime.ParseExact(eng_employee_profile.DoR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.Passport_Valid_Till))
                eng_employee_profile.Passport_Valid_Till = DateTime.ParseExact(eng_employee_profile.Passport_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.Permit_Valid_From))
                eng_employee_profile.Permit_Valid_From = DateTime.ParseExact(eng_employee_profile.Permit_Valid_From, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.Permit_Valid_To))
                eng_employee_profile.Permit_Valid_To = DateTime.ParseExact(eng_employee_profile.Permit_Valid_To, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.Licence_Valid_Till))
                eng_employee_profile.Licence_Valid_Till = DateTime.ParseExact(eng_employee_profile.Licence_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.Insurance_Valid_Till))
                eng_employee_profile.Insurance_Valid_Till = DateTime.ParseExact(eng_employee_profile.Insurance_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.License_Scissor_Lift_ExpiryDate))
                eng_employee_profile.License_Scissor_Lift_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_Scissor_Lift_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.License_Boom_Lift_ExpiryDate))
                eng_employee_profile.License_Boom_Lift_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_Boom_Lift_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.License_WorkatHeight_ExpiryDate))
                eng_employee_profile.License_WorkatHeight_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_WorkatHeight_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.License_IslandPass_ExpiryDate))
                eng_employee_profile.License_IslandPass_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_IslandPass_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_employee_profile.License_Course_Expiry_Date))
                eng_employee_profile.License_Course_Expiry_Date = DateTime.ParseExact(eng_employee_profile.License_Course_Expiry_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
          
            eng_employee_profile.UpdatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

            eng_employee_profile.UpdatedDate = DateTime.Now;
            var salary = eng_employee_profile.Salary;
            if (salary <= 0)
            {
                return getFailedOperation("salaryshouldbemorethanzero");
            }

            eng_employee_profile.eng_address_master.Email = eng_employee_profile.Email;
            logger.Info("Edit trace:2");
            //if (eng_employee_profile.ReportManager == "0" || eng_employee_profile.ReportManager == null)
            //{
            //    eng_employee_profile.Report_Manager = null;
            //    eng_employee_profile.ReportManager = null;
            //}
            //else
            //{
            //    var id = eng_employee_profile.Report_Manager;
            //    eng_employee_profile.Report_Manager = id;
             
            //    var Report = employeeService.getEmployee(id??0);
            //    Report.FullName = Report.FirstName + " " + Report.LastName;
            //    //var reportManager = eng_employee_profile.ReportManager;
            //    eng_employee_profile.ReportManager = Report.FullName;
            //}

            if (eng_employee_profile.Report_Manager.HasValue && eng_employee_profile.Report_Manager.Value > 0)
            {
                var report = employeeService.getEmployee(eng_employee_profile.Report_Manager.Value);
                eng_employee_profile.ReportManager = report.FirstName + " " + report.LastName;
            }
            else
            {
                eng_employee_profile.ReportManager = null;
                eng_employee_profile.Report_Manager = null;
            }


            logger.Info("Edit trace:3");


            //var filesCount = employeeService.getAllFiles().Where(rec => rec.EmpID == actualempid && rec.IsActive == 1).Select(res=> res.FileName == eng_project_report_files.).Count();

            //if (filesCount >= 1)
            //{
            //    return getFailedOperation("FileAlreadyExists");
            //}
            DateTime? dob = null;

            if (eng_employee_profile.DoB != null)
            {
                dob = Convert.ToDateTime(eng_employee_profile.DoB);
            }

            DateTime? doj = null;

            if (eng_employee_profile.DoJ != null)
            {
                doj = Convert.ToDateTime(eng_employee_profile.DoJ);
            }

            // Ensure both dob and doj are not null before comparison
            if (dob.HasValue && doj.HasValue && dob.Value == doj.Value)
            {
                return getFailedOperation("Dobanddojshouldnotbesame");
            }

            //var employeeDetails = employeeService.getAllEmployees().FirstOrDefault(rec => rec.UserID == eng_employee_profile.UserID && rec.IsActive == 1);


            //if(employeeDetails.eng_address_master.Mobile != eng_employee_profile.eng_address_master.Mobile)
            //{
            //    return getFailedOperation("MblNumberexist");

            //}
            var email = employeeService.getAllEmployees().Where(a => a.UserID == eng_employee_profile.UserID).Select(a => a.eng_address_master.Email).SingleOrDefault();
            var emailExists = userServices.getAllUsers().Where(a => a.UserName == eng_employee_profile.Email).ToList();
            var empcodeexist = employeeService.getAllEmployees().Where(a => a.EmpID == eng_employee_profile.EmpID).ToList();
            var empcode = employeeService.getAllEmployees().Where(a => a.UserID == eng_employee_profile.UserID).Select(a => a.EmpID).SingleOrDefault();
            
            

           
           
            if (empcode.ToLower() != eng_employee_profile.EmpID.ToLower())
            {
                if (empcodeexist.Count != 0)
                {
                    return getFailedOperation("EMPcodeexist");

                }
            }

            if (email != eng_employee_profile.Email)
            {
                if (emailExists.Count != 0)
                {
                    return getFailedOperation("emailExist");
                }
                else
                {
                    var sub = "";
                    var to = "";
                    sub = sub + "Email Updation For: " + " " + eng_employee_profile.FirstName + " " + eng_employee_profile.LastName;
                    var body = "";
                    body = body + "<p>The requested email has been successfully updated.</p>";
                    body = body + "<p>We appreciate your prompt action in keeping employee records up to date. Maintaining accurate contact information ensures smooth communication and workflow.</p>";
                    body = body + "<p>Thank you for your cooperation!</p>";
                    body = body + "<br>";
                    body = body + "Thanks & Regards,<br>";
                    body = body + "<b>SubaShree Kannan | HR</b><br>";
                    to = eng_employee_profile.Email;

                    var mailService = new MailService();
                    mailService.SendMailUsingMailKit(to, sub, body, null, true);
                    ////AppSettings.sendEmailPassword(sub, body, to);
                }
            }

            var mblNumberExists = employeeService.getAddresses().Any(a => a.Mobile == eng_employee_profile.eng_address_master.Mobile && a.AddressID != eng_employee_profile.eng_address_master.AddressID);

            if (mblNumberExists)
            {
                return getFailedOperation("MblNumberexist");
            }
            logger.Info("Edit trace:4");
            string halfPath = "/Documents/Files/" + AppSession.GetCurrentUserId() + "/";
            string path = Path.Combine(Server.MapPath("~/Documents/Files/" + AppSession.GetCurrentUserId() + "/"));
            logger.Info("Edit trace:5");
            var result = employeeService.SaveEmployee(eng_employee_profile);
            if (result > 0)
            {
                var user = new UserViewModel();


                var empid = eng_employee_profile.UserID;

                user.UserName = eng_employee_profile.eng_address_master.Email;
                user.UserID = userServices.getAllUsers().Where(a => a.EmpID == empid).Select(a => a.UserID).SingleOrDefault();
                user.Password = userServices.getAllUsers().Where(a => a.EmpID == empid).Select(a => a.Password).SingleOrDefault();
                user.DisplayName = eng_employee_profile.FirstName + " " + eng_employee_profile.LastName;
                user.EmpID = empid;
                user.GroupID = eng_employee_profile.GroupID;
                //user.CreatedBy = eng_employee_profile.CreatedBy;
                //user.UpdatedDate = eng_employee_profile.UpdatedDate ;
                user.Otp_generate_time = null;
                user.UpdatedBy = eng_employee_profile.UpdatedBy;
                user.CreatedDate = eng_employee_profile.CreatedDate;
                user.IsActive = 1;
                logger.Info("Edit trace:6");
                var empdet = employeeService.getAllEmployees().Where(a => a.UserID == eng_employee_profile.UserID).SingleOrDefault();
                if (eng_employee_profile.files != null && eng_employee_profile.files.Count > 0)
                {
                    int i = 0;
                    foreach (var file in eng_employee_profile.files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileErr;
                            if (!ValidationHelper.IsValidFileUpload(file, ValidationHelper.DocumentExtensions, 10 * 1024 * 1024, out fileErr))
                            {
                                return getFailedOperation(fileErr);
                            }
                            var filename = Path.GetFileName(file.FileName);
                            var rn = eng_employee_profile.UserID;

                            Directory.CreateDirectory(path);
                            var finalPath = path + filename;
                            var halfPathEach = halfPath + rn + Path.GetExtension(filename);
                            file.SaveAs(finalPath);
                            eng_employee_profile.FileFlag = 1;
                            employeeService.SaveEmployee(eng_employee_profile);
                            ProjectReportFilesViewModel _files = new ProjectReportFilesViewModel();

                            _files.EmpID = eng_employee_profile.UserID;
                            _files.FIleCaption = finalPath;
                            _files.FilePath = halfPathEach;
                            _files.FileName = file.FileName;
                            _files.IsActive = 1;
                            employeeService.CreateFiles(_files);

                            i++;
                        }
                        else
                        {
                            if (empdet.FileFlag == 1)
                            {
                                eng_employee_profile.FileFlag = 1;
                                employeeService.SaveEmployee(eng_employee_profile);
                            }
                            else
                            {
                                eng_employee_profile.FileFlag = 0;
                                employeeService.SaveEmployee(eng_employee_profile);

                            }
                        }
                    }
                }
                logger.Info("Edit trace:11");
                var usercreate = userServices.SaveUser(user);
                logger.Info("Edit trace:17");
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }


        }

        public ActionResult documentIndex(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var targetEmp = employeeService.getEmployee(id.Value);
            if (targetEmp == null)
            {
                return HttpNotFound();
            }
            if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), targetEmp.UserID, targetEmp.Report_Manager))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }
            // Fetch all document records from the service where:
            // - EmpID matches the provided `id`
            // - Document is marked as active (IsActive == 1)
            var doc = employeeService.getAllFiles()
                         .Where(a => a.EmpID == id && a.IsActive == 1)
                         .ToList();

            // Return the list of documents to the corresponding view for rendering
            return View(doc);
        }


        public ActionResult DownloadDoc(int id)
        {
            var fileRecord = employeeService.getAllFiles()
                .FirstOrDefault(a => a.ProjectSupportFileID == id && a.IsActive == 1);

            if (fileRecord == null)
            {
                return HttpNotFound("Document record not found.");
            }

            if (fileRecord.EmpID.HasValue)
            {
                var targetEmp = employeeService.getEmployee(fileRecord.EmpID.Value);
                int? rmId = targetEmp != null ? targetEmp.Report_Manager : (int?)null;
                if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), fileRecord.EmpID.Value, rmId))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
                }
            }

            string resolvedPath = null;
            if (!string.IsNullOrWhiteSpace(fileRecord.FIleCaption) && System.IO.File.Exists(fileRecord.FIleCaption))
            {
                resolvedPath = fileRecord.FIleCaption;
            }
            else if (!string.IsNullOrWhiteSpace(fileRecord.FilePath))
            {
                var mapped = Server.MapPath("~" + (fileRecord.FilePath.StartsWith("/") ? fileRecord.FilePath : "/" + fileRecord.FilePath));
                if (System.IO.File.Exists(mapped))
                {
                    resolvedPath = mapped;
                }
            }

            if (string.IsNullOrEmpty(resolvedPath))
            {
                return HttpNotFound("Document file could not be located on the server.");
            }

            byte[] bytes = System.IO.File.ReadAllBytes(resolvedPath);
            var filename = !string.IsNullOrWhiteSpace(fileRecord.FileName)
                ? Path.GetFileName(fileRecord.FileName)
                : Path.GetFileName(resolvedPath);

            return File(bytes, "application/octet-stream", filename);
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeDocDelete(int? id)
        {
            // Step 1: Check if the incoming document ID is null
            // - If null, return HTTP 400 Bad Request to indicate invalid input
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Step 2: Attempt to find the file record in the database using the ID
            // - Assumes EF context `db` has a table named eng_project_report_files
            eng_project_report_files files = db.eng_project_report_files.Find(id);

            // Step 3: If no file is found, return HTTP 404 Not Found
            if (files == null)
            {
                return HttpNotFound();
            }

            // Step 4: Pass the file record to the view for confirmation or deletion
            return View(files);
        }



        // POST: Supplier/Delete/5

        [HttpPost, ActionName("EmployeeDocDelete")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR)]
        // POST: Called after user confirms the document deletion
        public ActionResult EmployeeDocDeleteConfirmed(int id)
        {
            // Attempt to delete the document using the service layer
            // This should handle DB removal and any associated file logic
            var result = employeeService.DeleteEmployeeDoc(id);

            // If the deletion was successful (indicated by result > 0), return a success response
            if (result > 0)
            {
                return getSuccessfulOperation(); // Typically returns JSON or redirects with success
            }
            else
            {
                return getFailedOperation(); // Returns appropriate failure response
            }
        }


        // GET: Displays the edit profile view with preloaded employee data
        public ActionResult EditProfileIndex()
        {
            // Get the currently logged-in user's ID from the session
            var userid = AppSession.GetCurrentUserId();

            // Get the current user record and linked EmpID
            var currentUser = userServices.getAllUsers()
                                          .Where(a => a.UserID == userid)
                                          .FirstOrDefault();
            var actualempid = currentUser != null ? currentUser.EmpID : 0;

            // Fetch the complete employee details based on EmpID if available
            var employee = actualempid > 0
                ? employeeService.getEmployee(actualempid)
                : null;

            if (employee == null)
            {
                var grpId = AppSession.GetCurrentUserGroup();
                var grpName = grpId > 0
                    ? supplierService.getAllGroups().Where(g => g.GroupID == grpId).Select(g => g.GroupName).FirstOrDefault()
                    : "";

                employee = new EmployeeViewModel
                {
                    UserID = 0,
                    FirstName = currentUser != null && !string.IsNullOrWhiteSpace(currentUser.DisplayName)
                        ? currentUser.DisplayName
                        : AppSession.GetCurrentUserName(),
                    LastName = "",
                    EmpID = currentUser != null ? currentUser.UserName : "",
                    GroupID = currentUser != null ? currentUser.GroupID : grpId,
                    IsActive = currentUser != null ? currentUser.IsActive : 1
                };
                ViewBag.Name = employee.FirstName;
                ViewBag.id = employee.EmpID;
                ViewBag.grp = grpName;
                return View(employee);
            }

            // Populate ViewBag with employee details to pass data to the View
            ViewBag.Name = (employee.FirstName ?? "") + " " + (employee.LastName ?? "");
            ViewBag.id = employee.EmpID;
            ViewBag.grp = employee.eng_usergroup != null ? employee.eng_usergroup.GroupName : "";
            ViewBag.Desingnation = employee.Designation;
            ViewBag.mobile = employee.eng_address_master != null ? employee.eng_address_master.Mobile : "";
            ViewBag.doj = employee.DoJ;
            ViewBag.mail = employee.eng_address_master != null ? employee.eng_address_master.Email : "";
            ViewBag.dob = employee.DoB;

            ViewBag.gender = employee.Gender;
            ViewBag.addr1 = employee.eng_address_master != null ? employee.eng_address_master.Address1 : "";
            ViewBag.addr2 = employee.eng_address_master != null ? employee.eng_address_master.Address2 : "";
            ViewBag.city = employee.eng_address_master != null ? employee.eng_address_master.City : "";

            // Optional: check and set country and postal code if they exist
            if (employee.Country != null || (employee.eng_address_master != null && employee.eng_address_master.Postal_Code != null))
            {
                ViewBag.country = employee.Country;
                ViewBag.postalcode = employee.eng_address_master != null ? employee.eng_address_master.Postal_Code : "";
            }

            // Additional personal and financial details
            ViewBag.salary = employee.Salary;
            ViewBag.maritalstatus = employee.MaritalStatus;
            ViewBag.nationality = employee.Nationality;
            ViewBag.BankName = employee.BankName;
            ViewBag.ifsc = employee.IFSCCode;
            ViewBag.accno = employee.AccountNo;
            ViewBag.relname = employee.RelName;
            ViewBag.relation = employee.Relationship;
            ViewBag.Phone = employee.Phone;
            ViewBag.phone2 = employee.Phone2;

            // Return the view with the employee model
            return View(employee);
        }


        // GET: Displays the editable employee profile form pre-filled with current data
        public ActionResult EditProfile()
        {
            // Get the currently logged-in user's ID
            var userid = AppSession.GetCurrentUserId();

            // Retrieve the actual employee ID linked to the user
            var actualempid = userServices.getAllUsers()
                                          .Where(a => a.UserID == userid)
                                          .Select(a => a.EmpID)
                                          .FirstOrDefault();

            // Fetch full employee profile by ID
            var employee = employeeService.getEmployee(actualempid);

            // If employee record is not found, return 404
            if (employee == null)
            {
                return HttpNotFound();
            }

            // Populate contact address dropdown for the form (pre-selecting current address)
            ViewBag.ContactID = new SelectList(
                employeeService.getAddresses(),
                "ContactID",
                "Email1",
                employee.AddressID
            );

            // Populate user group dropdown (excluding admin group, assuming GroupID 1 is admin)
            ViewBag.GroupID = new SelectList(
                employeeService.getUsergroups()
                               .Where(a => a.GroupID != 1 && a.IsActive == 1)
                               .ToList(),
                "GroupID",
                "GroupName",
                employee.GroupID
            );

            // Prepare country list dropdown
            var Country = supplierService.getAllcountry().ToList();
            Country.Insert(0, new countryViewModel() { id = 0, name = "-Select-" });

            // If country is set, pre-select it; otherwise, show "-Select-"
            if (employee.Country == null)
            {
                ViewBag.Country = new SelectList(Country, "id", "name");
            }
            else
            {
                ViewBag.Country = new SelectList(Country, "id", "name", employee.Country);
            }

            // Get complete employee details for report manager and group info
            var EmpDetails = employeeService.getAllEmployees()
                                            .Where(a => a.UserID == actualempid)
                                            .ToList();

            // Assign reporting manager's ID to ViewBag
            ViewBag.rep_manager = EmpDetails[0].ReportManager;

            // Get group name of the employee and assign to ViewBag
            var grpname = supplierService.getAllGroups()
                                         .Where(a => a.GroupID == EmpDetails[0].GroupID)
                                         .Select(a => a.GroupName)
                                         .SingleOrDefault();
            ViewBag.jobgrp = grpname;

            // Gender selection
            ViewBag.gender = employee.Gender;

            // Pre-fill email field from address master
            employee.Email = employee.eng_address_master.Email;

            // Return the employee model to the view
            return View(employee);
        }

        // POST: Employee/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        // POST: Save the edited employee profile details
        public ActionResult EditProfile(EmployeeViewModel eng_employee_profile)
        {
            logger.Info("Edit profile 1");

            // Convert date strings from "dd/MM/yyyy" to "MM/dd/yyyy" format
            if (!string.IsNullOrEmpty(eng_employee_profile.DoB))
                eng_employee_profile.DoB = DateTime.ParseExact(eng_employee_profile.DoB, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            logger.Info("Edit profile 2");

            if (!string.IsNullOrEmpty(eng_employee_profile.DoJ))
                eng_employee_profile.DoJ = DateTime.ParseExact(eng_employee_profile.DoJ, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            logger.Info("Edit profile 3");

            if (!string.IsNullOrEmpty(eng_employee_profile.DoR))
                eng_employee_profile.DoR = DateTime.ParseExact(eng_employee_profile.DoR, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            // Format all other date fields as required
            if (!string.IsNullOrEmpty(eng_employee_profile.Passport_Valid_Till))
                eng_employee_profile.Passport_Valid_Till = DateTime.ParseExact(eng_employee_profile.Passport_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Permit_Valid_From))
                eng_employee_profile.Permit_Valid_From = DateTime.ParseExact(eng_employee_profile.Permit_Valid_From, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Permit_Valid_To))
                eng_employee_profile.Permit_Valid_To = DateTime.ParseExact(eng_employee_profile.Permit_Valid_To, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Licence_Valid_Till))
                eng_employee_profile.Licence_Valid_Till = DateTime.ParseExact(eng_employee_profile.Licence_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.Insurance_Valid_Till))
                eng_employee_profile.Insurance_Valid_Till = DateTime.ParseExact(eng_employee_profile.Insurance_Valid_Till, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            // Format license expiry dates for various certifications
            if (!string.IsNullOrEmpty(eng_employee_profile.License_Scissor_Lift_ExpiryDate))
                eng_employee_profile.License_Scissor_Lift_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_Scissor_Lift_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.License_Boom_Lift_ExpiryDate))
                eng_employee_profile.License_Boom_Lift_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_Boom_Lift_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.License_WorkatHeight_ExpiryDate))
                eng_employee_profile.License_WorkatHeight_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_WorkatHeight_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.License_IslandPass_ExpiryDate))
                eng_employee_profile.License_IslandPass_ExpiryDate = DateTime.ParseExact(eng_employee_profile.License_IslandPass_ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_employee_profile.License_Course_Expiry_Date))
                eng_employee_profile.License_Course_Expiry_Date = DateTime.ParseExact(eng_employee_profile.License_Course_Expiry_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            // Set the ID of the currently logged-in user as the one who updated this profile
            var userid = AppSession.GetCurrentUserId();
            eng_employee_profile.UpdatedBy = userServices.getAllUsers()
                                                          .Where(a => a.UserID == userid)
                                                          .Select(a => a.EmpID)
                                                          .FirstOrDefault();

            logger.Info("Edit profile 4");

            // Record the current time as the update timestamp
            eng_employee_profile.UpdatedDate = DateTime.Now;

            // Again fetch the actual employee ID for reference
            var actualempid = userServices.getAllUsers()
                                          .Where(a => a.UserID == userid)
                                          .Select(a => a.EmpID)
                                          .FirstOrDefault();

            logger.Info("Edit profile 5");

            // Get employee details to populate report manager and group ID
            var EmpDetails = employeeService.getAllEmployees()
                                            .Where(a => a.UserID == actualempid)
                                            .ToList();

            eng_employee_profile.ReportManager = EmpDetails[0].ReportManager;
            eng_employee_profile.GroupID = EmpDetails[0].GroupID;

            logger.Info("Edit profile 6");

            // Save the updated profile to the database
            var result = employeeService.SaveEmployeeProfile(eng_employee_profile);

            logger.Info("Edit profile 7");

            // Return appropriate status view based on save result
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }


        // GET: Displays the contact details form for the logged-in employee
        public ActionResult EditContactDetails()
        {
            // Retrieve the currently logged-in user's ID from the session
            var userid = AppSession.GetCurrentUserId();

            // Get the actual employee ID associated with the user
            var actualempid = userServices.getAllUsers()
                                          .Where(a => a.UserID == userid)
                                          .Select(a => a.EmpID)
                                          .FirstOrDefault();

            // Fetch the employee's complete profile data
            var employee = employeeService.getEmployee(actualempid);

            // If the employee is not found, return a 404 error page
            if (employee == null)
            {
                return HttpNotFound();
            }

            // Populate dropdown list for contact selection using contact ID and primary email
            ViewBag.ContactID = new SelectList(
                employeeService.getAddresses(),
                "ContactID",
                "Email1",
                employee.AddressID
            );

            // Populate dropdown list for active user groups, excluding admin group (GroupID 1)
            ViewBag.GroupID = new SelectList(
                employeeService.getUsergroups()
                               .Where(a => a.GroupID != 1 && a.IsActive == 1)
                               .ToList(),
                "GroupID",
                "GroupName",
                employee.GroupID
            );

            // Pass address and personal details to the view via ViewBag
            ViewBag.addr1 = employee.eng_address_master.Address1;
            ViewBag.addr2 = employee.eng_address_master.Address2;
            ViewBag.city = employee.eng_address_master.City;
            ViewBag.postalcode = employee.eng_address_master.Postal_Code;
            ViewBag.salary = employee.Salary;
            ViewBag.maritalstatus = employee.MaritalStatus;

            // Return the view with the employee model pre-filled
            return View(employee);
        }

        // POST: Employee/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        // POST: Updates the contact details for the logged-in employee
        public ActionResult EditContactDetails(EmployeeViewModel eng_employee_profile)
        {
            // Log entry point for contact update process
            logger.Info("Edit profile Contact 1");

            // Get current user's ID from session
            var userid = AppSession.GetCurrentUserId();

            // Set UpdatedBy field with the corresponding employee ID
            eng_employee_profile.UpdatedBy = userServices.getAllUsers()
                                                         .Where(a => a.UserID == userid)
                                                         .Select(a => a.EmpID)
                                                         .FirstOrDefault();

            logger.Info("Edit profile Contact 2");

            // Set the current timestamp as the update time
            eng_employee_profile.UpdatedDate = DateTime.Now;

            // Get actual employee ID linked to the user
            var actualempid = userServices.getAllUsers()
                                          .Where(a => a.UserID == userid)
                                          .Select(a => a.EmpID)
                                          .FirstOrDefault();

            logger.Info("Edit profile Contact 3");

            // Fetch detailed employee info to extract report manager and group ID
            var EmpDetails = employeeService.getAllEmployees()
                                            .Where(a => a.UserID == actualempid)
                                            .ToList();

            // Update report manager and group ID in the profile
            eng_employee_profile.ReportManager = EmpDetails[0].ReportManager;
            eng_employee_profile.GroupID = EmpDetails[0].GroupID;

            // Convert the selected country name to its corresponding ID and assign it
            var conName = supplierService.getAllcountry()
                                         .Where(a => a.name == eng_employee_profile.Country)
                                         .Select(a => a.id)
                                         .SingleOrDefault();

            // Store country ID as string in the address object
            eng_employee_profile.eng_address_master.Country = conName.ToString();

            logger.Info("Edit profile Contact 4");

            // Save the updated contact details
            var result = employeeService.SaveEmployeeContact(eng_employee_profile);

            // Return success/failure operation response
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }

        public ActionResult ProfileImage()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
       // POST: Handles employee profile image upload and saves the path in DB
        public ActionResult ProfileImage(EmployeeViewModel eng_employee_profile)
        {
            try
            {
                logger.Info("Profile image upload started");

                var userId = AppSession.GetCurrentUserId();
                if (userId <= 0 || eng_employee_profile.profile == null || eng_employee_profile.profile.Count == 0)
                    return getFailedOperation();

                var empId = userServices.getAllUsers()
                                        .Where(a => a.UserID == userId)
                                        .Select(a => a.EmpID)
                                        .FirstOrDefault();

                var employee = employeeService.getEmployee(empId);
                if (employee == null) return getFailedOperation();

                // === Local-friendly and staging-safe upload location ===
                var uploadRoot = Path.Combine(Server.MapPath("~/UploadedFiles/ProfilePictures"), userId.ToString());
                Directory.CreateDirectory(uploadRoot);

                string uploadedFileName = null;

                foreach (var file in eng_employee_profile.profile)
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        string fileErr;
                        if (!ValidationHelper.IsValidFileUpload(file, ValidationHelper.ImageExtensions, 5 * 1024 * 1024, out fileErr))
                        {
                            return getFailedOperation(fileErr);
                        }
                        var extension = Path.GetExtension(file.FileName);
                        var safeFileName = $"{userId}{extension}";
                        var fullPath = Path.Combine(uploadRoot, safeFileName);

                        file.SaveAs(fullPath);
                        uploadedFileName = safeFileName;
                    }
                }
                if (string.IsNullOrEmpty(uploadedFileName))
                {
                    return getFailedOperation("Please select a valid image file (.jpg, .jpeg, .png, .gif, .webp).");
                }

                // === Public path to show in browser ===
                var publicPath = Url.Content($"~/UploadedFiles/ProfilePictures/{userId}/{uploadedFileName}");
                employee.Image_Path = publicPath;

                var result = employeeService.SaveEmployeeProfile(employee);
                return result > 0 ? getSuccessfulOperation() : getFailedOperation();
            }
            catch (Exception ex)
            {
                logger.Error("Error uploading profile image", ex);
                return getFailedOperation();
            }
        }

        //public ActionResult ProfileImage(EmployeeViewModel eng_employee_profile)
        //{
        //    logger.Info("pro 1");

        //    // Construct relative and server paths for image upload
        //    string halfPath = "/images/ProfilePictures/" + AppSession.GetCurrentUserId() + "/";
        //    string path = Path.Combine(Server.MapPath("~/images/ProfilePictures/" + AppSession.GetCurrentUserId() + "/"));

        //    // Get current user and corresponding employee ID
        //    var userid = AppSession.GetCurrentUserId();
        //    var actualempid = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

        //    // Retrieve full employee details
        //    var employee = employeeService.getEmployee(actualempid);

        //    logger.Info("pro 1");

        //    int i = 0;
        //    var finalPath = " ";
        //    var halfPathEach = "";

        //    // Loop through uploaded profile images (should ideally be one)
        //    foreach (var file in eng_employee_profile.profile)
        //    {
        //        logger.Info("pro 1");
        //        if (file != null)
        //        {
        //            // Extract filename and prepare full/relative paths
        //            var filename = Path.GetFileName(file.FileName);
        //            var rn = employee.UserID;

        //            logger.Info("pro 2");

        //            // Ensure upload directory exists
        //            Directory.CreateDirectory(path);

        //            // Final image storage path and its web-accessible path
        //            finalPath = path + rn + Path.GetExtension(filename);
        //            halfPathEach = halfPath + rn + Path.GetExtension(filename);

        //            // Build image metadata (not persisted here)
        //            EmployeeImageFilesViewModel Image = new EmployeeImageFilesViewModel();
        //            Image.EmpID = employee.UserID;
        //            Image.File_Path = halfPathEach;
        //            Image.File_Caption = finalPath;

        //            // Save file to server
        //            file.SaveAs(finalPath);

        //            i++;
        //        }
        //    }

        //    logger.Info("pro 3");

        //    // Store image path in employee profile
        //    employee.Image_Path = halfPathEach;

        //    logger.Info("pro 4");

        //    // Save updated employee profile to DB
        //    var result = employeeService.SaveEmployeeProfile(employee);

        //    // Return response based on save result
        //    if (result > 0)
        //    {
        //        return getSuccessfulOperation();
        //    }
        //    else
        //    {
        //        return getFailedOperation();
        //    }
        //}


        public ActionResult DownloadOffer(int id)

        {
            var targetEmp = employeeService.getEmployee(id);
            int? rmId = targetEmp != null ? targetEmp.Report_Manager : (int?)null;
            if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), id, rmId))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            var Files = employeeService.getAllFiles().Where(a => a.EmpID == id && a.IsActive == 1).ToList();

            if (Files != null && Files.Count > 0)

            {

                // Compress all the bill files into a zip archive

                byte[] zipFileBytes;

                using (var memoryStream = new MemoryStream())

                {

                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))

                    {

                        foreach (var File in Files)

                        {

                            // Add each bill file to the zip archive

                            var entry = archive.CreateEntry(File.FileName);

                            using (var entryStream = entry.Open())

                            using (var fileStream = new FileStream(File.FIleCaption, FileMode.Open, FileAccess.Read))

                            {

                                fileStream.CopyTo(entryStream);

                            }

                        }

                    }

                    zipFileBytes = memoryStream.ToArray();

                }

                return File(zipFileBytes, "application/zip", "Files.zip");

            }

            else

            {

                return getFailedOperation("File Test");

            }

            // Handle error case, e.g., file not found or not associated with a bill file

            return HttpNotFound();

        }



        public ActionResult EditProfileEmergencyDetails()
        {
            var userid = AppSession.GetCurrentUserId();
            var actualempid = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
            var employee = employeeService.getEmployee(actualempid);

            //var Report = employeeService.getAllEmployees().Where(a => a.UserID == employee.Report_Manager).Select(a => a.UserID).SingleOrDefault();
            if (employee == null)
            {
                return HttpNotFound();
            }



            return View(employee);
        }

        // POST: Employee/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfileEmergencyDetails(EmployeeViewModel eng_employee_profile)
        {
            if (eng_employee_profile == null || !ValidationHelper.IsNonEmpty(eng_employee_profile.RelName) || !ValidationHelper.IsNonEmpty(eng_employee_profile.Phone))
            {
                return getFailedOperation("Emergency contact name and phone number are required.");
            }


            var userid = AppSession.GetCurrentUserId();
            eng_employee_profile.UpdatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

            eng_employee_profile.UpdatedDate = DateTime.Now;
            var actualempid = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

            var EmpDetails = employeeService.getAllEmployees().Where(a => a.UserID == actualempid).ToList();
            eng_employee_profile.ReportManager = EmpDetails[0].ReportManager;
            eng_employee_profile.GroupID = EmpDetails[0].GroupID;

            var actualgrpid = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.GroupID).FirstOrDefault();



            var result = employeeService.SaveEmployeeProfileEmergency(eng_employee_profile);
            if (result > 0)
            {
                if (actualgrpid != 1023)
                {
                    var sub = "";
                    var to = "";
                    var body = "";
                    var cc = new List<string>();
                    sub = sub + eng_employee_profile.FirstName + " " + eng_employee_profile.LastName;
                    var cpy = "Smart Timesheet System Admin";
                    var repmanager = eng_employee_profile.Report_Manager;
                    var repmngr = employeeService.getAllEmployees().Where(a => a.UserID == repmanager).Select(a => a.eng_address_master.Email).SingleOrDefault();


                    if (eng_employee_profile.eng_address_master.Email != null && eng_employee_profile.eng_address_master.Email != "")
                    {
                        to = repmngr;
                        //to = "project_moe@propell.com.sg";
                    }

                    sub = sub + " " + "Emergency Contact Update ";

                    cc.Add(eng_employee_profile.eng_address_master.Email);
                    body = "Dear " + eng_employee_profile.FirstName + " " + eng_employee_profile.LastName + "," + "<br><br>";

                    body = body + eng_employee_profile.FirstName + " " + eng_employee_profile.LastName + " " + "has updated their emergency contact details.";
                    body = body + "<div>Please login to know more details about the update.</div><br>";
                    body = body + "<div>Thanks & Regards,</div>";
                    body = body + cpy + "<br><br>";

                    body = body + " **Please don't reply to this email and this is auto generated email from system.** ";

                    //AppSettings.sendEmail(sub, body, to, cc);

                    var mailService = new MailService();
                    mailService.SendMailUsingMailKit(to, sub, body, cc, true);
                }
               
                
               


                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }

            // db.Entry(eng_employee_profile).State = EntityState.Modified;
            // db.SaveChanges();

            //}

            ViewBag.ContactID = new SelectList(employeeService.getAddresses(), "ContactID", "Email1", eng_employee_profile.AddressID);
            //ViewBag.GroupID = new SelectList(employeeService.getUsergroups(), "GroupID", "GroupName", eng_employee_profile.GroupID);
            return View(eng_employee_profile);
        }





        // GET: Employee/Delete/5
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            eng_employee_profile eng_employee_profile = db.eng_employee_profile.Find(id);
            if (eng_employee_profile == null)
            {
                return HttpNotFound();
            }
            return View(eng_employee_profile);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult DeleteConfirmed(int id)
        {

            var result = employeeService.DeleteEmployee(id);

            if (result > 0)
            {
                var user = userServices.getAllUsers().Where(a => a.EmpID == id).Select(a => a.UserID).SingleOrDefault();
                var deleteuser = userServices.DeleteUser(user);
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
            // return RedirectToAction("Index");
        }
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult Activate(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            eng_employee_profile eng_employee_profile = db.eng_employee_profile.Find(id);
            if (eng_employee_profile == null)
            {
                return HttpNotFound();
            }
            return View(eng_employee_profile);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Activate")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult ActivateConfirmed(int id)
        {


            var result = employeeService.ActivateEmployee(id);

            if (result > 0)
            {
                var user = userServices.getAllUsers().Where(a => a.EmpID == id).Select(a => a.UserID).SingleOrDefault();
                var activateuser = userServices.ActivateUser(user);
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
            // return RedirectToAction("Index");
        }
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult Deactivate(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            eng_employee_profile eng_employee_profile = db.eng_employee_profile.Find(id);
            if (eng_employee_profile == null)
            {
                return HttpNotFound();
            }
            return View(eng_employee_profile);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Deactivate")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult DeactivateConfirmed(int id)
        {


            var result = employeeService.DeactivateEmployee(id);

            if (result > 0)
            {
                var user = userServices.getAllUsers().Where(a => a.EmpID == id).Select(a => a.UserID).SingleOrDefault();
                var deactivateuser = userServices.DeactivateUser(user);
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
            // return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult GetEmployeeProfileJson(int id)
        {
            var employee = employeeService.getEmployee(id);
            if (employee == null)
            {
                return Json(new { success = false, message = "Employee not found." }, JsonRequestBehavior.AllowGet);
            }
            if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), employee.UserID, employee.Report_Manager))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            var groupName = supplierService.getAllGroups()
                .Where(a => a.GroupID == employee.GroupID)
                .Select(a => a.GroupName)
                .FirstOrDefault();

            var docs = employeeService.getAllFiles()
                .Where(a => a.EmpID == id && a.IsActive == 1)
                .Select(d => new
                {
                    id = d.ProjectSupportFileID,
                    fileName = d.FileName,
                    filePath = d.FilePath
                })
                .ToList();

            return Json(new
            {
                success = true,
                employee = new
                {
                    userId = employee.UserID,
                    empId = employee.EmpID,
                    firstName = employee.FirstName,
                    lastName = employee.LastName,
                    fullName = (employee.FirstName + " " + employee.LastName).Trim(),
                    designation = employee.Designation,
                    groupId = employee.GroupID,
                    groupName = groupName,
                    reportManager = employee.ReportManager,
                    doJ = employee.DoJ,
                    doB = employee.DoB,
                    gender = employee.Gender,
                    nationality = employee.Nationality,
                    email = employee.eng_address_master != null ? employee.eng_address_master.Email : employee.Email,
                    mobile = employee.eng_address_master != null ? employee.eng_address_master.Mobile : null,
                    address = employee.eng_address_master != null ? employee.eng_address_master.Address1 : null,
                    city = employee.eng_address_master != null ? employee.eng_address_master.City : null,
                    bankName = employee.BankName,
                    accountNo = employee.AccountNo,
                    ifscCode = employee.IFSCCode,
                    relName = employee.RelName,
                    relationship = employee.Relationship,
                    relPhone = employee.Phone,
                    isActive = employee.IsActive ?? 0,
                    createdDate = employee.CreatedDate.HasValue ? employee.CreatedDate.Value.ToString("dd/MM/yyyy hh:mm tt") : null,
                    updatedDate = employee.UpdatedDate.HasValue ? employee.UpdatedDate.Value.ToString("dd/MM/yyyy hh:mm tt") : null,
                    createdBy = employee.CreatedBy,
                    updatedBy = employee.UpdatedBy
                },
                documents = docs
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult BulkUpdateStatus(int[] ids, int status)
        {
            if (ids == null || ids.Length == 0)
            {
                return Json(new { value = "No employees selected." });
            }

            if (status != 0 && status != 1)
            {
                return Json(new { value = "Invalid status value." });
            }

            try
            {
                int updatedCount = 0;
                var allUsers = userServices.getAllUsers().ToList();

                foreach (var empId in ids.Distinct())
                {
                    int res = status == 1
                        ? employeeService.ActivateEmployee(empId)
                        : employeeService.DeactivateEmployee(empId);

                    if (res > 0)
                    {
                        updatedCount++;
                        var user = allUsers.FirstOrDefault(a => a.EmpID == empId);
                        if (user != null)
                        {
                            if (status == 1)
                                userServices.ActivateUser(user.UserID);
                            else
                                userServices.DeactivateUser(user.UserID);
                        }
                    }
                }

                return Json(new { value = "OK", updatedCount = updatedCount });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error in BulkUpdateStatus");
                return getFailedOperation("Failed to update selected employee statuses.");
            }
        }
        [ValidateAntiForgeryToken]
        public ActionResult getAllEmployees()
        {
            var empNames = employeeService.getAllEmployees().Where(a => a.IsActive == 1).ToList().Select(e => e.FirstName + ' ' + e.LastName).ToList();
            return Json(empNames);

        }

        // GET: Employee/Dashboard
        //public ActionResult GetHRDashBoard()
        //{
        //    var EmpReminder = employeeService.getHREmpDashBoardResults().ToList();
        //    return View(EmpReminder);
        //}

        // GET: Employee/Dashboard
        //public ActionResult GetCompanyDashBoard()
        //{
        //    var CpyReminder = employeeService.getCompanyDashBoardResults().ToList();
        //    return View(CpyReminder);
        //}

        // GET: Employee/Dashboard
        //public ActionResult GetVehicleDashBoard()
        //{
        //    var VehReminder = employeeService.getVehicleDashBoardResults().ToList();
        //    return View(VehReminder);
        //}

        // GET: Payable/Dashboard
        //public ActionResult GetPayableDashBoard()
        //{
        //    var PayReminder = employeeService.getPayableDashBoardResults().ToList();
        //    return View(PayReminder);
        //}

        // GET: Receivable/Dashboard
        //public ActionResult GetReceivableDashBoard()
        //{
        //    var RecReminder = employeeService.getReceivableDashBoardResults().ToList();
        //    return View(RecReminder);
        //}

        // GET: Operation/Dashboard
        //public ActionResult GetOperationDashBoard()
        //{
        //    var OpReminder = employeeService.getOperationDashBoardResults().ToList();
        //    return View(OpReminder);
        //}

        public ActionResult Info(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var targetEmp = employeeService.getEmployee(id.Value);
            int? rmId = targetEmp != null ? targetEmp.Report_Manager : (int?)null;
            if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), id.Value, rmId))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }
            var Companylist = new List<EmployeeViewModel>();

            var empname = employeeService.getAllEmployees().Where(a => a.UserID == id).Select(a => a.FullName).SingleOrDefault();
            ViewBag.fullname = empname;

            var prjid = supplierService.getAllPermissions().Where(a => a.EmployeeID == id).Select(a => a.ProjectID).ToList();

            var i = 0;

            foreach (int item in prjid)
            {
                var pname = new List<string>();

                int clientid = supplierService.getAllProjects().Where(a => a.ProjectId == item).Select(a => a.ClientId).SingleOrDefault();

                var clientname = clientService.getAllClients().Where(a => a.ClientID == clientid).Select(a => a.Company_Name).SingleOrDefault();
                pname.Add(clientname);

                Companylist.Insert(i, new EmployeeViewModel() { pjname = supplierService.getAllProjects().Where(a => a.ProjectId == item).Select(a => a.ProjectName).SingleOrDefault(), clientname = pname });
                i += 1;

            }

            return View(Companylist);
        }

    

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}