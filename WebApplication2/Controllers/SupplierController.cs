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
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;



namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize]
    public class SupplierController : SuperBaseController
    {
        private Eng360DemoEntities db = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();
        private readonly ISupplierServices supplierService;
        private readonly IEmployeeServices employeeService;
        private readonly IClientServices clientService;
        private readonly IUserServices userServices;

        public SupplierController(ISupplierServices _supplierService, IEmployeeServices _employeeService, IClientServices _clientService, IUserServices _userServices)
        {
            supplierService = _supplierService;
            employeeService = _employeeService;
            clientService = _clientService;
            userServices = _userServices;
        }

        // GET: Supplier
        // Controller action method to load the Index view
        public ActionResult Index()
        {
            // Fetch all suppliers from the service, filter only active ones (IsActive == 1), and convert to list
            return View(supplierService.getAllSuppliers().Where(a => a.IsActive == 1).ToList());
        }


        // Controller action method to render the Create Supplier form
        public ActionResult Create()
        {
            // Populate the IndustryID dropdown in the view using all industries from clientService
            // Each option will use "Id" as the value and "Industry_Title" as the display text
            ViewBag.IndustryID = new SelectList(clientService.getAllIndustries(), "Id", "Industry_Title");

            // Return the Create view to the user
            return View();
        }


        // POST: Supplier/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        // Handles form submission for creating a new supplier
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SupplierViewModel eng_supplier_master)
        {
            // Validate incoming model data
            if (ModelState.IsValid)
            {
                // Set metadata fields before persisting
                eng_supplier_master.CreatedBy = AppSession.GetCurrentUserId(); // Track creator
                eng_supplier_master.CreatedDate = DateTime.Now;                // Timestamp creation
                eng_supplier_master.IsActive = 1;                              // Mark supplier as active

                // Attempt to create supplier via service
                var result = supplierService.CreateSupplier(eng_supplier_master);

                // Return appropriate response based on service result
                if (result > 0)
                {
                    return getSuccessfulOperation(); // Redirect or show success feedback
                }
                else
                {
                    return getFailedOperation();     // Handle failure case
                }
            }

            // If model validation fails, return view with original data for correction
            return View(eng_supplier_master);
        }


        // GET: Supplier/Edit/5
        public ActionResult Edit(int? id)
        {
            // Check if the supplier ID is null; return a 400 Bad Request if not provided
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve supplier details using the provided ID
            var supplier = supplierService.getSupplier(id ?? default(int));

            // If no supplier found with the given ID, return 404 Not Found
            if (supplier == null)
            {
                return HttpNotFound();
            }

            // Populate dropdowns for Address and Industry with pre-selected values
            ViewBag.AddressID = new SelectList(employeeService.getAddresses(), "AddressID", "Email", supplier.AddressID);
            ViewBag.IndustryID = new SelectList(clientService.getAllIndustries(), "Id", "Industry_Title", supplier.IndustryID);

            // Return the Edit view with the supplier data
            return View(supplier);
        }


        // POST: Supplier/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        // Handles form submission for editing an existing supplier
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SupplierViewModel eng_supplier_master)
        {
            // Proceed only if the submitted model passes validation
            if (ModelState.IsValid)
            {
                // Update metadata fields before persisting changes
                eng_supplier_master.UpdatedBy = AppSession.GetCurrentUserId(); // Track updater
                eng_supplier_master.UpdatedDate = DateTime.Now;               // Timestamp update

                // Attempt to save updated supplier details
                var result = supplierService.SaveSupplier(eng_supplier_master);

                // Return success or failure response based on operation result
                if (result > 0)
                {
                    return getSuccessfulOperation(); // Show success feedback or redirect
                }
                else
                {
                    return getFailedOperation();     // Show failure message
                }
            }

            // If model validation fails, redisplay form with original data for correction
            return View(eng_supplier_master);
        }

        // GET: Supplier/Delete/5
        public ActionResult Delete(int? id)
        {
            // Validate that an ID was provided; if not, return a 400 Bad Request
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Attempt to find the supplier by ID from the database
            eng_supplier_master eng_supplier_master = db.eng_supplier_master.Find(id);

            // If no supplier found with the given ID, return 404 Not Found
            if (eng_supplier_master == null)
            {
                return HttpNotFound();
            }

            // Render the Delete confirmation view with supplier details
            return View(eng_supplier_master);
        }
        // POST: Supplier/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Attempt to delete the supplier by ID using the service layer
            var result = supplierService.DeleteSupplier(id);

            // Return success or failure response based on operation result
            if (result > 0)
            {
                return getSuccessfulOperation(); // Deletion succeeded
            }
            else
            {
                return getFailedOperation();     // Deletion failed
            }
        }

        #region Leave settings

        // Loads the leave settings index view with only active leave configurations
        public ActionResult LevIndex()
        {
            // Retrieve all leave settings, filter to include only active ones, and pass to the view
            return View(supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).ToList());
        }


        // GET: Renders the leave setting creation form
        public ActionResult LevCreate()
        {
            // (Optional) Populate dropdowns or other ViewBag data here if needed in the future

            // Return the view for creating a new leave setting
            return View();
        }


        // POST: Handles submission of the leave setting creation form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LevCreate(LeaveSettingViewModel eng_leave_setting)
        {
            // Proceed only if the model passes validation
            if (ModelState.IsValid)
            {
                // Set audit metadata: CreatedBy and CreatedDate
                eng_leave_setting.CreatedBy = userServices.getAllUsers()
                    .Where(a => a.UserID == AppSession.GetCurrentUserId())
                    .Select(a => a.EmpID)
                    .FirstOrDefault();

                eng_leave_setting.CreatedDate = DateTime.Now;
                eng_leave_setting.IsActive = 1; // Mark as active

                // Prevent duplicate leave names (case- and space-insensitive)
                var leavenamelist = supplierService.getAllLeaveSettings()
                    .Where(a => a.IsActive == 1)
                    .Select(a => a.LeaveName)
                    .ToList();

                foreach (var item in leavenamelist)
                {
                    if (item.Replace(" ", "").ToUpper() == eng_leave_setting.LeaveName.Replace(" ", "").ToUpper())
                    {
                        return getFailedOperation("nameexist"); // Leave name already exists
                    }
                }

                // Validate leave duration
                var no_of_days = eng_leave_setting.Days;
                if (no_of_days < 0)
                {
                    return getFailedOperation("DaysShouldbeGreaterThanZero"); // Invalid leave duration
                }

                // Attempt to create the new leave setting
                var result = supplierService.CreateLeaveSetting(eng_leave_setting);

                // Return appropriate response
                if (result > 0)
                {
                    return getSuccessfulOperation(); // Success feedback
                }
                else
                {
                    return getFailedOperation();     // Generic failure feedback
                }
            }

            // If model is invalid, return view with original data for correction
            return View(eng_leave_setting);
        }

        // GET: Leave/Delete/5 — Renders the delete confirmation view for a leave setting
        public ActionResult LevDelete(int? id)
        {
            // Validate that an ID was provided; return 400 Bad Request if missing
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Attempt to retrieve the leave setting by ID from the database
            eng_leave_settings eng_leave_settings = db.eng_leave_settings.Find(id);

            // If no leave setting is found, return 404 Not Found
            if (eng_leave_settings == null)
            {
                return HttpNotFound();
            }

            // Render the confirmation view with the leave setting details
            return View(eng_leave_settings);
        }


        // POST: Leave/Delete/5 — Handles the actual deletion of a leave setting after confirmation
        [HttpPost, ActionName("LevDelete")]
        [ValidateAntiForgeryToken]
        public ActionResult LevDeleteConfirmed(int id)
        {
            // Attempt to delete the leave setting by ID via service layer
            var result = supplierService.DeleteLeaveSetting(id);

            // Return appropriate response based on operation result
            if (result > 0)
            {
                return getSuccessfulOperation(); // Deletion successful
            }
            else
            {
                return getFailedOperation();     // Deletion failed
            }
        }


        // GET: Leave/Details/5 — Displays detailed view of a specific leave setting
        public ActionResult LevDetails(int? id)
        {
            // Ensure the leave ID is provided; return 400 Bad Request if missing
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Fetch leave setting from the service using the provided ID
            var Leave = supplierService.getLeaveSetting(id ?? default(int));

            // Return 404 if no matching leave setting is found
            if (Leave == null)
            {
                return HttpNotFound();
            }

            // Format the FullName for the creator (eng_employee_profile1) if available
            if (Leave.eng_employee_profile1 != null)
            {
                Leave.eng_employee_profile1.FullName =
                    Leave.eng_employee_profile1.FirstName + ' ' +
                    Leave.eng_employee_profile1.LastName +
                    "(" + Leave.eng_employee_profile1.EmpID + ")";
            }

            // Format the FullName for the last modifier (eng_employee_profile) if available
            if (Leave.eng_employee_profile != null)
            {
                Leave.eng_employee_profile.FullName =
                    Leave.eng_employee_profile.FirstName + ' ' +
                    Leave.eng_employee_profile.LastName +
                    "(" + Leave.eng_employee_profile.EmpID + ")";
            }

            // Return the view with enriched leave setting data
            return View(Leave);
        }

        // GET: Leave/Edit/5 — Loads the edit form for a specific leave setting
        public ActionResult LevEdit(int? id)
        {
            // Check if leave ID is provided; if not, return 400 Bad Request
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve leave setting from service based on provided ID
            var leave = supplierService.getLeaveSetting(id ?? default(int));

            // If no matching leave setting is found, return 404 Not Found
            if (leave == null)
            {
                return HttpNotFound();
            }

            // Render the edit form with the fetched leave setting data
            return View(leave);
        }


        // POST: Leave/Edit — Handles updating an existing leave setting
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LevEdit(LeaveSettingViewModel eng_leave_setting)
        {
            // Set metadata for auditing
            eng_leave_setting.UpdatedBy = userServices.getAllUsers()
                .Where(a => a.UserID == AppSession.GetCurrentUserId())
                .Select(a => a.EmpID)
                .FirstOrDefault();

            eng_leave_setting.UpdatedDate = DateTime.Now;

            // Fetch the current version of the leave setting from DB by ID
            var levlist = supplierService.getAllLeaveSettings()
                .Where(a => a.IsActive == 1 && a.LeaveId == eng_leave_setting.LeaveId)
                .SingleOrDefault();

            // Fetch all active leave names to check for duplicates
            var leavenamelist = supplierService.getAllLeaveSettings()
                .Where(a => a.IsActive == 1)
                .Select(a => a.LeaveName)
                .ToList();

            // If the name was changed, validate against existing leave names (case/space insensitive)
            if (levlist.LeaveName != eng_leave_setting.LeaveName)
            {
                foreach (var item in leavenamelist)
                {
                    if (item.Replace(" ", "").ToUpper() == eng_leave_setting.LeaveName.Replace(" ", "").ToUpper())
                    {
                        return getFailedOperation("nameexist"); // Leave name already exists
                    }
                }
            }

            // Validate number of leave days
            var no_of_days = eng_leave_setting.Days;
            if (no_of_days < 0)
            {
                return getFailedOperation("DaysShouldbeGreaterThanZero"); // Invalid input
            }

            // Attempt to save the updated leave setting
            var result = supplierService.SaveLeaveSetting(eng_leave_setting);

            // Return success or failure feedback
            if (result > 0)
            {
                return getSuccessfulOperation(); // Update successful
            }
            else
            {
                return getFailedOperation();     // Update failed
            }
        }

        #endregion
        #region User Group

        public ActionResult GroupIndex()
        {
            return View(supplierService.getAllGroups().Where(a => a.IsActive == 1).ToList());
        }


        public ActionResult GroupDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            eng_usergroup eng_usergroup = db.eng_usergroup.Find(id);
            if (eng_usergroup == null)
            {
                return HttpNotFound();
            }
            return View(eng_usergroup);
        }

        // POST: Supplier/Delete/5
        [HttpPost, ActionName("GroupDelete")]
        [ValidateAntiForgeryToken]
        public ActionResult GroupDeleteConfirmed(int id)
        {

            var result = supplierService.DeleteGroup(id);

            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }

        public ActionResult GroupDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //eng_supplier_master eng_supplier_master = db.eng_supplier_master.Find(id);
            var Group = supplierService.getGroup(id ?? default(int));
            if (Group == null)
            {
                return HttpNotFound();
            }
            var update = employeeService.getAllEmployees().Where(a => a.UserID == Group.UpdatedBy).FirstOrDefault();
            if (update != null)
            {
                Group.UpdatedByName = update.FirstName + ' ' + update.LastName + "(" + update.EmpID + ")";
            }


            var create = employeeService.getAllEmployees().Where(a => a.UserID == Group.CreatedBy).FirstOrDefault();
            if (create != null)
            {
                Group.CreatedByName = create.FirstName + ' ' + create.LastName + "(" + create.EmpID + ")";

            }
            return View(Group);
        }
        public ActionResult GroupCreate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GroupCreate(GroupViewModel eng_usergroup)

        {

            if (ModelState.IsValid)
            {
                eng_usergroup.CreatedBy = userServices.getAllUsers().Where(a => a.UserID == AppSession.GetCurrentUserId()).Select(a => a.EmpID).FirstOrDefault();
                eng_usergroup.CreateDate = DateTime.Now;

                eng_usergroup.IsActive = 1;
                var grpname = supplierService.getAllGroups().Where(a => a.IsActive == 1).Select(a => a.GroupName).ToList();
                foreach (var item in grpname)
                {
                    if (item.Replace(" ", "").ToUpper() == eng_usergroup.GroupName.Replace(" ", "").ToUpper())
                    {
                        return getFailedOperation("nameexist");
                    }
                }

                var result = supplierService.CreateGroup(eng_usergroup);

                if (result > 0)
                {
                    return getSuccessfulOperation();
                }
                else
                {
                    return getFailedOperation();
                }

            }


            return View(eng_usergroup);
        }

        public ActionResult GroupEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //  eng_supplier_master eng_supplier_master = db.eng_supplier_master.Find(id);
            var group = supplierService.getGroup(id ?? default(int));
            if (group == null)
            {
                return HttpNotFound();
            }

            return View(group);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GroupEdit(GroupViewModel eng_usergroup)
        {
            //if (ModelState.IsValid)
            //{
            eng_usergroup.UpdatedBy = userServices.getAllUsers().Where(a => a.UserID == AppSession.GetCurrentUserId()).Select(a => a.EmpID).FirstOrDefault(); ;
            eng_usergroup.UpdatedDate = DateTime.Now;
            var grplist = supplierService.getAllGroups().Where(a => a.IsActive == 1 && a.GroupID == eng_usergroup.GroupID).SingleOrDefault();
            var grpname = supplierService.getAllGroups().Where(a => a.IsActive == 1).Select(a => a.GroupName).ToList();
            if (grplist.GroupName != eng_usergroup.GroupName)
            {
                foreach (var item in grpname)
                {
                    if (item.Replace(" ", "").ToUpper() == eng_usergroup.GroupName.Replace(" ", "").ToUpper())
                    {
                        return getFailedOperation("nameexist");
                    }
                    else
                    {
                        continue;
                    }
                }
            }

            var result = supplierService.SaveGroup(eng_usergroup);
            if (result > 0)
            {

                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }

            //}
            //return View(eng_leave_setting);
        }

        #endregion
        #region Project
        // GET: Project/Index — Loads and displays all active projects except the default/system project (ID = 1)
        public ActionResult ProjectIndex()
        {
            // Fetch all active projects from the service, excluding the project with ID 1
            var project = supplierService.getAllProjects()
                .Where(a => a.IsActive == 1 && a.ProjectId != 1)
                .ToList();

            // Render the view with the filtered project list
            return View(project);
        }

        // GET: Project/Create — Renders the project creation form with client and manager dropdowns
        public ActionResult ProjectCreate()
        {
            // Fetch all active clients and add a default "-Select-" option
            var clients = clientService.getAllClients()
                .Where(a => a.IsActive == 1)
                .ToList();
            clients.Insert(0, new ClientViewModel() { ClientID = 0, Company_Name = "-Select-" });

            // Bind client list to dropdown in the view
            ViewBag.ClientId = new SelectList(clients, "ClientID", "Company_Name");

            // Fetch all active managers (GroupID == 2) and add a default "-Select-" option
            var managers = employeeService.getAllEmployees()
                .Where(a => a.GroupID == 2 && a.IsActive == 1)
                .ToList();
            managers.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

            // Bind manager list to dropdown in the view
            ViewBag.UserID = new SelectList(managers, "UserID", "FullName");

            // Render the project creation view
            return View();
        }


        // POST: Quote/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Project/Create — Handles submission for creating a new project
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProjectCreate(ProjectNewViewModel eng_project)
        {
            // Convert StartDate and EndDate from "dd/MM/yyyy" to "MM/dd/yyyy" format if not null or empty
            if (!string.IsNullOrEmpty(eng_project.StartDate))
                eng_project.StartDate = DateTime.ParseExact(
                    eng_project.StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture
                ).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_project.EndDate))
                eng_project.EndDate = DateTime.ParseExact(
                    eng_project.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture
                ).ToString("MM/dd/yyyy");

            // Audit metadata: set creator and creation timestamp
            eng_project.CreatedBy = userServices.getAllUsers()
                .Where(a => a.UserID == AppSession.GetCurrentUserId())
                .Select(a => a.EmpID)
                .FirstOrDefault();

            eng_project.CreatedDate = DateTime.Now;
            eng_project.IsActive = 1; // Mark project as active

            // Handle null values for optional project leader
            if (eng_project.UserID == 0)
            {
                eng_project.UserID = null;
                eng_project.ProjectLeader = null;
            }
            else
            {
                eng_project.ProjectLeader = eng_project.UserID ?? default(int);
            }

            // Check if a project with the same name (case-insensitive) already exists
            var project_list = supplierService.getAllProjects()
                .Where(a => a.ProjectName.ToLower() == eng_project.ProjectName.ToLower() && a.IsActive == 1)
                .ToList();

            if (project_list.Count != 0)
            {
                return getFailedOperation("ProjectNameAlreadyExist"); // Prevent duplicates
            }

            // Convert validated string dates into DateTime for comparison
            DateTime sd = Convert.ToDateTime(eng_project.StartDate);
            DateTime ed = Convert.ToDateTime(eng_project.EndDate);

            // Business rules: End date must be after start date, and not equal
            if (ed < sd)
            {
                return getFailedOperation("DatesNotValid"); // End date before start date
            }
            else if (sd == ed)
            {
                return getFailedOperation("DatesNotEqual"); // Start and end date can't be same
            }

            // Attempt to create the project using the service layer
            var result = supplierService.CreateProject(eng_project);

            // Return appropriate feedback based on result
            if (result > 0)
            {
                return getSuccessfulOperation(); // Creation successful
            }
            else
            {
                return getFailedOperation();     // Creation failed
            }
        }


        // GET: Project/Delete/5 — Renders the confirmation view for deleting a project
        public ActionResult ProjectDelete(int? id)
        {
            // Validate that a project ID is provided; return 400 Bad Request if missing
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Attempt to find the project by ID in the database
            eng_project eng_project = db.eng_project.Find(id);

            // If project is not found, return 404 Not Found
            if (eng_project == null)
            {
                return HttpNotFound();
            }

            // Render the delete confirmation view with project details
            return View(eng_project);
        }

        // POST: Supplier/Delete/5
        // POST: Project/Delete/5 — Executes the deletion of the specified project after confirmation
        [HttpPost, ActionName("ProjectDelete")]
        [ValidateAntiForgeryToken]
        public ActionResult ProjectDeleteConfirmed(int id)
        {
            // Attempt to delete the project using the service layer
            var result = supplierService.DeleteProject(id);

            // Return appropriate response based on the result of the delete operation
            if (result > 0)
            {
                return getSuccessfulOperation(); // Deletion successful
            }
            else
            {
                return getFailedOperation();     // Deletion failed
            }
        }

        // GET: Project/Details/5 — Displays detailed view of a specific project
        public ActionResult ProjectDetails(int? id)
        {
            // Validate that a project ID was provided; return 400 if missing
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "ID is required.");
            }

            try
            {
                // Retrieve the project by ID using the service layer
                var project = supplierService.getProject(id ?? default(int));

                // Return 404 if project is not found
                if (project == null)
                {
                    return HttpNotFound("Project not found.");
                }

                // Format full name for the project manager (eng_employee_profile2), if available
                if (project.eng_employee_profile2 != null)
                {
                    project.eng_employee_profile2.FullName =
                        $"{project.eng_employee_profile2.FirstName ?? "N/A"} " +
                        $"{project.eng_employee_profile2.LastName ?? "N/A"} " +
                        $"({project.eng_employee_profile2.EmpID ?? "N/A"})";
                }

                // Get and display the name of the employee who created the project
                var employeeCreated = employeeService.getAllEmployees()
                    ?.FirstOrDefault(a => a.UserID == project.CreatedBy);
                ViewBag.createdby = employeeCreated?.FirstName ?? "Unknown";

                // Get and display the name of the employee who last updated the project
                var employeeUpdated = employeeService.getAllEmployees()
                    ?.FirstOrDefault(a => a.UserID == project.UpdatedBy);
                ViewBag.updatedby = employeeUpdated?.FirstName ?? "Unknown";

                // Render the details view with enriched project data
                return View(project);
            }
            catch (Exception ex)
            {
                // Log the exception and throw a 500 Internal Server Error
                ExceptionHelper.LogExceptionToDB("SupplierController", "ProjectDetails", ex);
                throw new HttpException(500, $"A database error occurred: {ex.Message}");
            }
        }

        // GET: Project/Edit/5 — Loads the edit form for a specific project
        public ActionResult ProjectEdit(int? id)
        {
            // Validate that a project ID is provided; return 400 Bad Request if missing
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve project details by ID
            var project = supplierService.getProject(id ?? default(int));

            // Return 404 if project is not found
            if (project == null)
            {
                return HttpNotFound();
            }

            // Fetch active clients and bind to ClientID dropdown, with selected value pre-selected
            var clients = clientService.getAllClients()
                .Where(a => a.IsActive == 1)
                .ToList();
            ViewBag.ClientID = new SelectList(clients, "ClientID", "Company_Name", project.ClientId);

            // Fetch all active managers (GroupID == 2)
            var managers = employeeService.getAllEmployees()
                .Where(a => a.GroupID == 2 && a.IsActive == 1)
                .ToList();

            // Add "-Select-" placeholder and bind manager list to UserID dropdown with conditional selection
            managers.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });
            ViewBag.UserID = project.ProjectLeader == null
                ? new SelectList(managers, "UserID", "FullName")
                : new SelectList(managers, "UserID", "FullName", project.ProjectLeader);

            // Render the edit view with the populated project model
            return View(project);
        }

        // POST: Project/Edit — Handles update of an existing project
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProjectEdit(ProjectNewViewModel eng_project)
        {
            // Convert StartDate and EndDate from "dd/MM/yyyy" to "MM/dd/yyyy" for consistency
            if (!string.IsNullOrEmpty(eng_project.StartDate))
                eng_project.StartDate = DateTime.ParseExact(
                    eng_project.StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture
                ).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_project.EndDate))
                eng_project.EndDate = DateTime.ParseExact(
                    eng_project.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture
                ).ToString("MM/dd/yyyy");

            // Set audit metadata
            eng_project.UpdatedBy = userServices.getAllUsers()
                .Where(a => a.UserID == AppSession.GetCurrentUserId())
                .Select(a => a.EmpID)
                .FirstOrDefault();
            eng_project.UpdatedDate = DateTime.Now;

            // Handle optional project leader logic
            if (eng_project.UserID == 0)
            {
                eng_project.UserID = null;
                eng_project.ProjectLeader = null;
            }
            else
            {
                eng_project.ProjectLeader = eng_project.UserID ?? default(int);
            }

            // Validate logical date order
            DateTime sd = Convert.ToDateTime(eng_project.StartDate);
            DateTime ed = Convert.ToDateTime(eng_project.EndDate);

            if (ed < sd)
            {
                return getFailedOperation("DatesNotValid"); // End date can't be before start date
            }
            else if (sd == ed)
            {
                return getFailedOperation("DatesNotEqual"); // Start and end date can't be same
            }

            // Check for name duplication only if the name has been changed
            var projectlist = supplierService.getAllProjects()
                .Where(a => a.IsActive == 1 && a.ProjectId == eng_project.ProjectId)
                .SingleOrDefault();

            var projectname = supplierService.getAllProjects()
                .Where(a => a.IsActive == 1)
                .Select(a => a.ProjectName)
                .ToList();

            if (projectlist.ProjectName != eng_project.ProjectName)
            {
                foreach (var item in projectname)
                {
                    if (item.Replace(" ", "").ToUpper() == eng_project.ProjectName.Replace(" ", "").ToUpper())
                    {
                        return getFailedOperation("ProjectNameAlreadyExist"); // Enforce name uniqueness
                    }
                }
            }

            // Attempt to update the project via service layer
            var result = supplierService.SaveProject(eng_project);

            // Return operation status based on result
            if (result > 0)
            {
                return getSuccessfulOperation(); // Update successful
            }
            else
            {
                return getFailedOperation();     // Update failed
            }
        }

        #endregion
        #region Holiday Setting

        // GET: Holiday/Index — Loads and displays all active holidays
        public ActionResult HolidayIndex()
        {
            // Fetch all active holidays from the service layer
            var holidays = supplierService.getAllHoliday()
                .Where(a => a.IsActive == 1)
                .ToList();

            // Render the holiday index view with the filtered list
            return View(holidays);
        }



        // GET: Holiday/Delete/5 — Renders the confirmation view for deleting a holiday
        public ActionResult HolidayDelete(int? id)
        {
            // Validate that a holiday ID is provided; return 400 Bad Request if missing
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Attempt to find the holiday by ID in the database
            eng_holiday eng_holiday = db.eng_holiday.Find(id);

            // Return 404 if the holiday record is not found
            if (eng_holiday == null)
            {
                return HttpNotFound();
            }

            // Render the delete confirmation view with holiday details
            return View(eng_holiday);
        }


        // POST: Supplier/Delete/5
        // POST: Holiday/Delete/5 — Executes the deletion of a holiday after user confirmation
        [HttpPost, ActionName("HolidayDelete")]
        [ValidateAntiForgeryToken]
        public ActionResult HolidayDeleteConfirmed(int id)
        {
            // Call the service to delete the holiday by ID
            var result = supplierService.DeleteHoliday(id);

            // Return operation status based on deletion result
            if (result > 0)
            {
                return getSuccessfulOperation(); // Deletion successful
            }
            else
            {
                return getFailedOperation();     // Deletion failed
            }
        }


        // GET: Holiday/Details/5 — Displays detailed information about a specific holiday
        public ActionResult HolidayDetails(int? id)
        {
            // Validate that a holiday ID is provided; return 400 Bad Request if missing
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve holiday details by ID from the service layer
            var Holiday = supplierService.getHoliday(id ?? default(int));

            // Return 404 if holiday not found
            if (Holiday == null)
            {
                return HttpNotFound();
            }

            // Format and assign full name of the creator (eng_employee_profile)
            Holiday.eng_employee_profile.FullName =
                Holiday.eng_employee_profile.FirstName + ' ' +
                Holiday.eng_employee_profile.LastName +
                "(" + Holiday.eng_employee_profile.EmpID + ")";

            // If the holiday was updated, format updater's full name
            if (Holiday.eng_employee_profile1 != null)
            {
                Holiday.eng_employee_profile1.FullName =
                    Holiday.eng_employee_profile1.FirstName + ' ' +
                    Holiday.eng_employee_profile1.LastName +
                    "(" + Holiday.eng_employee_profile1.EmpID + ")";
            }

            // Render the detailed view of the holiday
            return View(Holiday);
        }

        //GET: Holiday/Create — Renders the form to create a new holiday
        public ActionResult HolidayCreate()
        {
            // (Optional) Setup for country dropdown list, if needed in future
            // var country_list = supplierService.getAllcountry().ToList();
            // country_list.Insert(0, new countryViewModel() { id = 0, name = "-Select-" });
            // ViewBag.Country = new SelectList(country_list, "id", "name");

            // Render the empty holiday creation form
            return View();
        }


        // POST: Holiday/Create — Processes the submission of a new holiday
        //[HttpPost]
        //[ValidateAntiForgeryToken]

        //public ActionResult HolidayCreate(HolidayMasterViewModel eng_holiday)
        //{
        //    // Convert date from "dd/MM/yyyy" to "MM/dd/yyyy" if present
        //    if (!string.IsNullOrEmpty(eng_holiday.Date))
        //        eng_holiday.Date = DateTime.ParseExact(
        //            eng_holiday.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture
        //        ).ToString("MM/dd/yyyy");

        //    // Set audit metadata
        //    eng_holiday.CreatedBy = userServices.getAllUsers()
        //        .Where(a => a.UserID == AppSession.GetCurrentUserId())
        //        .Select(a => a.EmpID)
        //        .FirstOrDefault();
        //    eng_holiday.CreatedDate = DateTime.Now;
        //    eng_holiday.IsActive = 1;

        //    // Prevent duplicate date entries for active holidays
        //    var unique_date = supplierService.getAllHoliday()
        //        .Where(a => Convert.ToDateTime(a.Date) == Convert.ToDateTime(eng_holiday.Date) && a.IsActive == 1)
        //        .ToList();

        //    if (unique_date.Count != 0)
        //    {
        //        return getFailedOperation("HolidayAlreadyExists"); // Duplicate date
        //    }

        //    // Prevent duplicate holiday name within the same year
        //    var year = Convert.ToDateTime(eng_holiday.Date).Year;
        //    var unique_year_desc = supplierService.getAllHoliday()
        //        .Where(a => Convert.ToDateTime(a.Date).Year == year && a.IsActive == 1)
        //        .Select(a => a.Description)
        //        .ToList();

        //    foreach (var item in unique_year_desc)
        //    {
        //        if ((eng_holiday.Description).ToLower() == item.ToLower())
        //        {
        //            return getFailedOperation("HolidayNameAlreadyExists"); // Duplicate name in same year
        //        }
        //    }

        //    // Extract and assign day of the week from holiday date
        //    string sDate = eng_holiday.Date;
        //    string[] Words = sDate.Split('/');
        //    int Day = Convert.ToInt16(Words[1]);
        //    int Month = Convert.ToInt16(Words[0]);
        //    int Year = Convert.ToInt16(Words[2]);

        //    DateTime dateValue = new DateTime(Year, Month, Day);
        //    eng_holiday.Day = dateValue.ToString("dddd");

        //    // Save holiday via service layer
        //    var result = supplierService.CreateHoliday(eng_holiday);

        //    // Return result status
        //    if (result > 0)
        //    {
        //        return getSuccessfulOperation(); // Creation successful
        //    }
        //    else
        //    {
        //        return getFailedOperation();     // Creation failed
        //    }

        //    // In case of invalid state, re-render form with model data
        //    return View(eng_holiday);
        //}

        public ActionResult UploadHolidayCSV()
        {
            return View("HolidayCreate"); // Use the correct view name
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadHolidayCSV(HttpPostedFileBase csvFile)
        {
            try
            {
                if (csvFile == null || csvFile.ContentLength == 0)
                {
                    TempData["ErrorMessage"] = "Please upload a valid CSV file.";
                    return RedirectToAction("HolidayIndex");
                }
                string uploadedCSVContent;
                var result = 0;
                var HolidayList = new List<HolidayMasterViewModel>();// creating a new list
                using (var reader = new StreamReader(csvFile.InputStream))
                {
                    uploadedCSVContent = reader.ReadToEnd();
                    reader.BaseStream.Position = 0;
                    reader.DiscardBufferedData();

                    string headerLine = reader.ReadLine(); // Skip header

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = line.Split(',');

                        if (values.Length < 3)
                        {
                            continue;
                        }

                        string[] formats = { "dd/MM/yyyy", "MM/dd/yyyy", "dd-MMM-yy" };

                        DateTime dt;
                        if (!DateTime.TryParseExact(values[1].Trim(), formats,
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                        {
                            continue; // skip invalid rows
                        }

                        var holiday = new HolidayMasterViewModel
                        {
                            Date = dt.ToString("MM/dd/yyyy"),
                            Description = values[0].Trim(),
                            Day = values[2].Trim(),
                            Country = values[3].Trim(),
                            FlexiLeave = values[4].Trim() == "Flexi Holiday" ? "True" : "False",
                            CreatedBy = userServices.getAllUsers()
                                .FirstOrDefault(a => a.UserID == AppSession.GetCurrentUserId())?.EmpID,
                            CreatedDate = DateTime.Now,
                            IsActive = 1
                        };
                        HolidayList.Add(holiday);



                    }
                }
                // Avoid duplicates
                bool isDuplicate = false;
                foreach (var item in HolidayList)
                {
                    isDuplicate = supplierService.getAllHoliday().Any(h =>
                    h.Description.Equals(item.Description, StringComparison.OrdinalIgnoreCase) &&
                    Convert.ToDateTime(h.Date).Date == Convert.ToDateTime(item.Date) &&
                    h.IsActive == 1);

                }

                if (!isDuplicate)
                {
                    result = supplierService.CreateHoliday(HolidayList);

                }

                if (result > 0)
                {
                    return getSuccessfulOperation();
                }
                else
                {
                    return getFailedOperation();
                }
                //// Save full CSV text for logging
                //var csvLog = new CsvUploadLogViewModel
                //{
                //    UploadedCSV = uploadedCSVContent,
                //    UploadedBy = AppSession.GetCurrentUserName(),
                //    UploadedDate = DateTime.Now
                //};

                //supplierService.SaveCSVUploadLog(csvLog);

                //TempData["SuccessMessage"] = "CSV uploaded and logged successfully!";
                //return RedirectToAction("HolidayIndex");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error processing CSV: " + ex.Message;
                return RedirectToAction("HolidayIndex");
            }


        }

        // GET: Holiday/Edit/5 — Loads the holiday edit form for the given holiday ID
        public ActionResult HolidayEdit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var holiday = supplierService.getHoliday(id ?? default(int));
            if (holiday == null) return HttpNotFound();


            return View(holiday);
        }

        // POST: Holiday/Edit — Handles update of an existing holiday
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HolidayEdit(HolidayMasterViewModel eng_holiday)
        {
            // Convert holiday date from "dd/MM/yyyy" to "MM/dd/yyyy"
            if (!string.IsNullOrEmpty(eng_holiday.Date))
                eng_holiday.Date = DateTime.ParseExact(
                    eng_holiday.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture
                ).ToString("MM/dd/yyyy");

            // Audit fields
            eng_holiday.UpdatedBy = userServices.getAllUsers()
                .Where(a => a.UserID == AppSession.GetCurrentUserId())
                .Select(a => a.EmpID)
                .FirstOrDefault();
            eng_holiday.UpdatedDate = DateTime.Now;

            // Extract day, month, year for day-of-week computation
            string[] Words = eng_holiday.Date.Split('/');
            int Month = Convert.ToInt16(Words[0]);
            int Day = Convert.ToInt16(Words[1]);
            int Year = Convert.ToInt16(Words[2]);

            // Assign the day of the week
            DateTime dateValue = new DateTime(Year, Month, Day);
            eng_holiday.Day = dateValue.ToString("dddd");

            // Fetch current holiday record for comparison
            var holidaydetails = supplierService.getAllHoliday()
                .Where(a => a.HolidayId == eng_holiday.HolidayId)
                .SingleOrDefault();

            // Validate for name duplication only if the description was changed
            var holidayname = supplierService.getAllHoliday()
                .Where(a => a.IsActive == 1)
                .Select(a => a.Description)
                .ToList();

            if (holidaydetails.Description != eng_holiday.Description)
            {
                foreach (var item in holidayname)
                {
                    if (item.Replace(" ", "").ToUpper() == eng_holiday.Description.Replace(" ", "").ToUpper())
                    {
                        return getFailedOperation("HolidayNameAlreadyExists"); // Name duplication
                    }
                }
            }

            // Validate for date duplication only if the date was changed
            string submittedDate = Convert.ToDateTime(eng_holiday.Date).ToString();
            var unique_date = supplierService.getAllHoliday()
                .Where(a => Convert.ToDateTime(a.Date) == Convert.ToDateTime(eng_holiday.Date))
                .ToList();

            if (holidaydetails.Date != submittedDate)
            {
                if (unique_date.Count != 0)
                {
                    return getFailedOperation("HolidayAlreadyExists"); // Date duplication
                }
            }

            // Persist updated holiday data
            var result = supplierService.SaveHoliday(eng_holiday);

            // Return status based on result
            if (result > 0)
            {
                return getSuccessfulOperation(); // Update successful
            }
            else
            {
                return getFailedOperation();     // Update failed
            }

            // Fallback return (not reached if above logic completes)
            // return View(eng_holiday);
        }

        #endregion
        #region Leave Master

        // GET: LeaveMas/Index — Displays the list of active leave applications for the logged-in employee
        public ActionResult LeaveMasIndex()
        {
            // Fetch current user ID and group ID from session
            var userid = AppSession.GetCurrentUserId();
            var groupid = AppSession.GetCurrentUserGroup();

            // Retrieve employee profile based on user ID
            var emp = userServices.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();
            var actualempid = emp.EmpID;

            // Fetch all active leave master records specific to the employee and their group
            var Leavemas = supplierService.getAllLeaveMas(actualempid, groupid)
                .Where(a => a.IsActive == 1)
                .ToList();

            // Prepare view model list to be sent to the UI
            var leavemas = new List<LeaveMasViewModel>();
            var i = 0;

            foreach (LeaveMasViewModel item in Leavemas)
            {
                leavemas.Insert(i, new LeaveMasViewModel()
                {
                    EmpID = item.EmpID,
                    LeaveMasId = item.LeaveMasId,
                    status = item.status,
                    LeaveMasCode = item.LeaveMasCode,

                    // Dynamically resolve client company name using nested user and employee lookup
                    ClientID = clientService.getAllClients()
                        .Where(a => a.ClientID == employeeService.getAllEmployees()
                            .Where(b => b.UserID == item.EmpID)
                            .Select(b => b.ClientID)
                            .SingleOrDefault())
                        .Select(a => a.Company_Name)
                        .SingleOrDefault(),

                    // Attach related leave name and employee name
                    LeaveName = item.eng_leave_settings.LeaveName,
                    EmployeeName = employeeService.getAllEmployees()
                        .Where(a => a.UserID == item.EmpID)
                        .Select(a => a.FullName)
                        .SingleOrDefault(),

                    // Assign dates and remarks
                    NoOfDays = item.NoOfDays,
                    SubmittedDate = item.SubmittedDate,
                    ApprovalDate = item.ApprovalDate,
                    RejectedDate = item.RejectedDate,
                    RejectedRemarks = item.RejectedRemarks
                });

                i += 1;
            }

            // Determine if the logged-in employee is a reporting manager
            ViewBag.RMCheck = (emp.eng_employee_profile.Report_Manager > 0 && emp.eng_employee_profile.Report_Manager != null) ? 1 : 0;

            // Pass current employee ID to the view
            ViewBag.userid = actualempid;

            // Render the view with processed leave master records
            return View(leavemas);
        }



        // GET: CalendarLeave/Index — Displays calendar view of approved/submitted annual or special leaves for current user
        public ActionResult CalendarLeaveIndex()
        {
            // Get current logged-in user's ID and employee ID
            var userid = AppSession.GetCurrentUserId();
            var emp = userServices.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();
            var actualempid = emp.EmpID;

            // Fetch all leave entries for the employee that are:
            // - Of type 'Annual' (1) or 'Special' (2)
            // - And are either Approved (2) or Submitted (1)
            var allAnnualLeave = supplierService.getAllLeaveMaster()
                .Where(a =>
                    a.EmpID == actualempid &&
                    (a.LeaveMasType == 1 || a.LeaveMasType == 2) &&
                    (a.status == 1 || a.status == 2)
                ).ToList();

            // Pass filtered leave records to calendar-enabled view
            return View(allAnnualLeave);
        }

        // GET: MedicalLeave/Index — Shows all approved or submitted medical leave requests for the logged-in employee
        public ActionResult MedicalLeaveIndex()
        {
            // Retrieve the currently logged-in user's ID and associated employee profile
            var userid = AppSession.GetCurrentUserId();
            var emp = userServices.getAllUsers().FirstOrDefault(a => a.UserID == userid);
            var actualempid = emp.EmpID;

            // Filter medical leave records where:
            // - Leave type is 'Medical' (LeaveMasType == 1)
            // - Status is either Submitted (1) or Approved (2)
            var allMedicalLeave = supplierService.getAllLeaveMaster()
                .Where(a => a.EmpID == actualempid && a.LeaveMasType == 1 && (a.status == 1 || a.status == 2))
                .ToList();

            // Render view with filtered medical leave data
            return View(allMedicalLeave);
        }

        // GET: AnnualLeave/Index — Displays submitted or approved annual leave records for the current employee
        public ActionResult AnnualLeaveIndex()
        {
            // Get current user's ID and associated employee ID
            var userid = AppSession.GetCurrentUserId();
            var emp = userServices.getAllUsers().FirstOrDefault(a => a.UserID == userid);
            var actualempid = emp.EmpID;

            // Fetch annual leave entries where:
            // - LeaveMasType == 2 (indicates annual/personal leave)
            // - status is either Submitted (1) or Approved (2)
            var allPersonalLeave = supplierService.getAllLeaveMaster()
                .Where(a => a.EmpID == actualempid && a.LeaveMasType == 2 && (a.status == 1 || a.status == 2))
                .ToList();

            // Return the filtered leave list to the view
            return View(allPersonalLeave);
        }


        // GET: MaternityLeave/Index — Displays all approved or submitted maternity leave records for the logged-in employee
        public ActionResult MaternityLeaveIndex()
        {
            // Retrieve current user ID from session and fetch associated employee profile
            var userid = AppSession.GetCurrentUserId();
            var emp = userServices.getAllUsers().FirstOrDefault(a => a.UserID == userid);
            var actualempid = emp.EmpID;

            // Filter leave records for:
            // - Employee-specific entries
            // - LeaveMasType == 3 (maternity leave)
            // - Status: Submitted (1) or Approved (2)
            var allMaternityLeave = supplierService.getAllLeaveMaster()
                .Where(a => a.EmpID == actualempid && a.LeaveMasType == 3 && (a.status == 1 || a.status == 2))
                .ToList();

            // Return the filtered list to the view
            return View(allMaternityLeave);
        }

        // GET: FlexiLeave/Index — Displays all submitted or approved flexi leave records for the current employee
        public ActionResult FlexiLeaveIndex()
        {
            // Retrieve the current user's ID and corresponding employee profile
            var userid = AppSession.GetCurrentUserId();
            var emp = userServices.getAllUsers().FirstOrDefault(a => a.UserID == userid);
            var actualempid = emp.EmpID;

            // Fetch flexi leave entries where:
            // - LeaveMasType == 6 (represents flexi leave)
            // - Status is either Submitted (1) or Approved (2)
            var allFlexiLeave = supplierService.getAllLeaveMaster()
                .Where(a => a.EmpID == actualempid && a.LeaveMasType == 6 && (a.status == 1 || a.status == 2))
                .ToList();

            // Render filtered leave data to the view
            return View(allFlexiLeave);
        }

        #region LeaveReport



        // GET: LeaveReportIndex — Generates leave consumption summary for all employees (excluding specific groups)
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director, SecurityRoles.ReportingManager)]
        public ActionResult LeaveReportIndex()
        {
            try
            {
                logger.Info("Trace 1 LeaveReport");

                // Step 1: Fetch all eligible employees (excluding system/admin roles)
                var employees = employeeService.getAllEmployees()
                    .Where(a => a.GroupID != 5 && a.GroupID != 1023)
                    .ToList();

                var employeelist = employees.Select(a => a.UserID).ToList();
                var leaveSettings = supplierService.getAllLeaveSettings(); // Master leave allocation data

                var leavereport = new List<LeaveMasViewModel>();
                int i = 0;

                logger.Info("Trace 2 LeaveReport");

                // Step 2: Loop through each employee to compute consumed & remaining leave
                foreach (int employee in employeelist)
                {
                    logger.Info("Trace 3 LeaveReport");

                    // Get only approved leaves for this employee
                    var leavecount = supplierService.getAllLeaveMaster()
                        .Where(a => a.EmpID == employee && a.status == 2)
                        .ToList();

                    // Initialize leave counters by category
                    decimal mlCon = 0.0M, alCon = 0.0M, matCon = 0.0M, flexiCon = 0.0M;

                    // Sum up leaves based on type
                    foreach (var days in leavecount)
                    {
                        logger.Info("Trace 4 LeaveReport");

                        switch (days.LeaveMasType)
                        {
                            case 1: mlCon += days.NoOfDays; break;       // Medical
                            case 2: alCon += days.NoOfDays; break;       // Annual
                            case 3: matCon += 84; break;                 // Maternity (fixed)
                            case 6: flexiCon += days.NoOfDays; break;    // Flexi
                        }
                    }

                    // Step 3: Pull actual entitled leave values from master settings
                    var actualAnnualLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim() == "Annual Leave")?.Days ?? 0;
                    var actualMedicalLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim() == "Medical Leave")?.Days ?? 0;
                    var actualFlexiLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim() == "Flexi Leave")?.Days ?? 0;
                    var actualMaternityLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim() == "Maternity Leave")?.Days ?? 0;

                    logger.Info("Trace 5 LeaveReport");

                    var employeeData = employees.FirstOrDefault(a => a.UserID == employee);
                    if (employeeData == null)
                    {
                        logger.Warn($"Employee with ID {employee} not found.");
                        continue;
                    }

                    // Step 4: Compute leave taken & remaining based on gender logic
                    decimal LeaveTaken, RemainLeaves;
                    if (employeeData.Gender == "Female")
                    {
                        LeaveTaken = matCon + alCon + mlCon + flexiCon;
                        RemainLeaves = Math.Max(0,
                            (matCon > 0 ? 0 : actualMaternityLeave) +
                            (alCon > 0 ? actualAnnualLeave - alCon : actualAnnualLeave) +
                            (mlCon > 0 ? actualMedicalLeave - mlCon : actualMedicalLeave) +
                            (flexiCon > 0 ? actualFlexiLeave - flexiCon : actualFlexiLeave));
                    }
                    else
                    {
                        LeaveTaken = alCon + mlCon + flexiCon;
                        RemainLeaves = Math.Max(0,
                            (alCon > 0 ? actualAnnualLeave - alCon : actualAnnualLeave) +
                            (mlCon > 0 ? actualMedicalLeave - mlCon : actualMedicalLeave) +
                            (flexiCon > 0 ? actualFlexiLeave - flexiCon : actualFlexiLeave));
                    }

                    logger.Info("Trace 6 LeaveReport");

                    // Step 5: Add computed record to the report list
                    leavereport.Add(new LeaveMasViewModel()
                    {
                        EmpID = employeeData.UserID,
                        EmployeeCode = employeeData.EmpID,
                        DOJ = employeeData.DoJ,
                        EmployeeName = employeeData.FullName,
                        LeaveTaken = LeaveTaken,
                        RLeaves = RemainLeaves.ToString()
                    });

                    i++;
                }

                // Step 6: Prepare the report filter wrapper for the view
                logger.Info("Trace 7 LeaveReport: " + Newtonsoft.Json.JsonConvert.SerializeObject(leavereport));
                var filter = new FilterViewModel { eng_leave_master = leavereport };
                logger.Info("Trace 8 LeaveReport: " + Newtonsoft.Json.JsonConvert.SerializeObject(filter));

                return View(filter);
            }
            catch (Exception ex)
            {
                // Log exception to DB for observability
                ExceptionHelper.LogExceptionToDB("Supplier", "LeaveReportIndex", ex);
                return RedirectToAction("LeaveReportIndex", "Supplier"); // fallback redirect
            }
        }

        [HttpPost]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director, SecurityRoles.ReportingManager)]
        public ActionResult LeaveReportIndex(FilterViewModel filter, string empType)
        {
            try
            {
                logger.Info("Trace 15 LeaveReport");

                // Cache employees & clients to avoid multiple DB hits
                var allEmployees = employeeService.getAllEmployees().Where(e => e.IsActive == 1).ToList();
                var allClients = clientService.getAllClients().ToList();

                var employeelist = new List<int>();
                string leaveFilter = filter.Leave_filter?.Trim().ToLower() ?? "all";

                if (leaveFilter == "internal")
                {
                    logger.Info("Trace 16 LeaveReport");
                    employeelist = allEmployees
                        .Where(a => a.GroupID != 5 && a.GroupID != 1023)
                        .Where(a =>
                        {
                            var company = allClients.FirstOrDefault(b => b.ClientID == a.ClientID)?.Company_Name?.Trim();
                            return string.Equals(company, "CIT", StringComparison.OrdinalIgnoreCase);
                        })
                        .Select(a => a.UserID)
                        .ToList();
                }
                else if (leaveFilter == "external")
                {
                    logger.Info("Trace 17 LeaveReport");
                    employeelist = allEmployees
                        .Where(a => a.GroupID != 5 && a.GroupID != 1023)
                        .Where(a =>
                        {
                            var company = allClients.FirstOrDefault(b => b.ClientID == a.ClientID)?.Company_Name?.Trim();
                            return !string.Equals(company, "CIT", StringComparison.OrdinalIgnoreCase);
                        })
                        .Select(a => a.UserID)
                        .ToList();
                }
                else // default to "all"
                {
                    logger.Info("Trace 18 LeaveReport");
                    employeelist = allEmployees
                        .Where(a => a.GroupID != 5 && a.GroupID != 1023)
                        .Select(a => a.UserID)
                        .ToList();
                }

                var leaveSettings = supplierService.getAllLeaveSettings().ToList();
                var actualAnnualLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim().Equals("Annual Leave", StringComparison.OrdinalIgnoreCase))?.Days ?? 0;
                var actualMedicalLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim().Equals("Medical Leave", StringComparison.OrdinalIgnoreCase))?.Days ?? 0;
                var actualFlexiLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim().Equals("Flexi Leave", StringComparison.OrdinalIgnoreCase))?.Days ?? 0;
                var actualMaternityLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim().Equals("Maternity Leave", StringComparison.OrdinalIgnoreCase))?.Days ?? 0;

                var leavereport = new List<LeaveMasViewModel>();

                foreach (var employee in employeelist)
                {
                    var leavecount = supplierService.getAllLeaveMaster()
                        .Where(a => a.EmpID == employee && a.status == 2)
                        .ToList();

                    decimal mlCon = leavecount.Where(l => l.LeaveMasType == 1).Sum(l => l.NoOfDays);
                    decimal alCon = leavecount.Where(l => l.LeaveMasType == 2).Sum(l => l.NoOfDays);
                    decimal matCon = leavecount.Any(l => l.LeaveMasType == 3) ? 84 : 0;
                    decimal flexiCon = leavecount.Where(l => l.LeaveMasType == 6).Sum(l => l.NoOfDays);

                    var emp = allEmployees.FirstOrDefault(e => e.UserID == employee);
                    if (emp == null) continue;

                    decimal leaveTaken, remainLeaves;

                    if (emp.Gender?.Equals("Female", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        leaveTaken = matCon + alCon + mlCon + flexiCon;
                        remainLeaves =
                            (matCon > 0 ? 0 : actualMaternityLeave) +
                            Math.Max(actualAnnualLeave - alCon, 0) +
                            Math.Max(actualMedicalLeave - mlCon, 0) +
                            Math.Max(actualFlexiLeave - flexiCon, 0);
                    }
                    else
                    {
                        leaveTaken = alCon + mlCon + flexiCon;
                        remainLeaves =
                            Math.Max(actualAnnualLeave - alCon, 0) +
                            Math.Max(actualMedicalLeave - mlCon, 0) +
                            Math.Max(actualFlexiLeave - flexiCon, 0);
                    }

                    leavereport.Add(new LeaveMasViewModel
                    {
                        EmpID = emp.UserID,
                        EmployeeCode = emp.EmpID,
                        DOJ = emp.DoJ,
                        EmployeeName = emp.FullName,
                        LeaveTaken = leaveTaken,
                        RLeaves = remainLeaves.ToString()
                    });
                }

                logger.Info("Trace 30 LeaveReport");
                filter.eng_leave_master = leavereport;
                logger.Info("Trace 31 LeaveReport");

                return View(filter);
            }
            catch (Exception ex)
            {
                ExceptionHelper.LogExceptionToDB("Supplier", "LeaveReportIndex", ex);
                return RedirectToAction("LeaveReportIndex", "Supplier");
            }
        }

        //public ActionResult LeaveReportIndex(FilterViewModel filter, string empType)
        //{
        //    try
        //    {
        //        logger.Info("Trace 15 LeaveReport");

        //        var employeelist = new List<int>();

        //        // Filter employees based on Leave_filter selection
        //        if (filter.Leave_filter.ToLower() == "internal")
        //        {
        //            logger.Info("Trace 16 LeaveReport");
        //            employeelist = employeeService.getAllEmployees()
        //                .Where(a => a.GroupID != 5 && a.GroupID != 1023 &&
        //                    (clientService.getAllClients()
        //                    .Where(b => b.ClientID == a.ClientID)
        //                    .Select(b => b.Company_Name)
        //                    .FirstOrDefault()) == "CIT")
        //                .Select(a => a.UserID)
        //                .ToList();
        //        }
        //        else if (filter.Leave_filter.ToLower() == "external")
        //        {
        //            logger.Info("Trace 17 LeaveReport");
        //            employeelist = employeeService.getAllEmployees()
        //                .Where(a => a.GroupID != 5 && a.GroupID != 1023 &&
        //                    (clientService.getAllClients()
        //                    .Where(b => b.ClientID == a.ClientID)
        //                    .Select(b => b.Company_Name)
        //                    .FirstOrDefault()) != "CIT")
        //                .Select(a => a.UserID)
        //                .ToList();
        //        }
        //        else if (filter.Leave_filter.ToLower() == "all")
        //        {
        //            logger.Info("Trace 18 LeaveReport");
        //            employeelist = employeeService.getAllEmployees()
        //                .Where(a => a.GroupID != 5 && a.GroupID != 1023)
        //                .Select(a => a.UserID)
        //                .ToList();
        //        }

        //        var leavereport = new List<LeaveMasViewModel>();
        //        var i = 0;

        //        foreach (int employee in employeelist)
        //        {
        //            // Get approved leave entries for each employee
        //            var leavecount = supplierService.getAllLeaveMaster()
        //                .Where(a => a.EmpID == employee && (a.status == 2))
        //                .ToList();

        //            // Initialize leave counters
        //            decimal total = 0;
        //            decimal mlCon = 0.0M;
        //            decimal alCon = 0.0M;
        //            decimal matCon = 0.0M;
        //            decimal lopCon = 0.0M;
        //            decimal flexiCon = 0.0M;

        //            // Tally leave usage by type
        //            foreach (var days in leavecount)
        //            {
        //                if (days.LeaveMasType == 1)
        //                {
        //                    mlCon += days.NoOfDays;
        //                }
        //                if (days.LeaveMasType == 2)
        //                {
        //                    alCon += days.NoOfDays;
        //                }
        //                if (days.LeaveMasType == 3)
        //                {
        //                    matCon += 84;
        //                }
        //                if (days.LeaveMasType == 6)
        //                {
        //                    flexiCon += days.NoOfDays;
        //                }

        //                total += mlCon + alCon + matCon + flexiCon;
        //            }

        //            // Get total allowed days from leave settings
        //            var leaveSettings = supplierService.getAllLeaveSettings();
        //            var actualAnnualLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim() == "Annual Leave")?.Days ?? 0;
        //            var actualMedicalLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim() == "Medical Leave")?.Days ?? 0;
        //            var actualFlexiLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim() == "Flexi Leave")?.Days ?? 0;
        //            var actualMaternityLeave = leaveSettings.FirstOrDefault(a => a.LeaveName.Trim() == "Maternity Leave")?.Days ?? 0;

        //            decimal LeaveTaken = 0.0M;
        //            decimal RemainLeaves = 0.0M;

        //            // Get employee gender
        //            var gender = employeeService.getAllEmployees().FirstOrDefault(rec => rec.UserID == employee && rec.IsActive == 1);

        //            // Calculate leave taken and remaining based on gender
        //            if (gender.Gender == "Female")
        //            {
        //                LeaveTaken = matCon + alCon + mlCon + flexiCon;
        //                RemainLeaves = (matCon > 0 ? 0 : actualMaternityLeave) +
        //                               (alCon > 0 ? actualAnnualLeave - alCon : actualAnnualLeave) +
        //                               (mlCon > 0 ? actualMedicalLeave - mlCon : actualMedicalLeave) +
        //                               (flexiCon > 0 ? actualFlexiLeave - flexiCon : actualFlexiLeave);
        //            }
        //            else
        //            {
        //                LeaveTaken = alCon + mlCon + flexiCon;
        //                RemainLeaves = (alCon > 0 ? actualAnnualLeave - alCon : actualAnnualLeave) +
        //                               (mlCon > 0 ? actualMedicalLeave - mlCon : actualMedicalLeave) +
        //                               (flexiCon > 0 ? actualFlexiLeave - flexiCon : actualFlexiLeave);
        //            }

        //            // Populate view model for report
        //            leavereport.Insert(i, new LeaveMasViewModel()
        //            {
        //                EmpID = employeeService.getAllEmployees().Where(a => a.UserID == employee).Select(a => a.UserID).SingleOrDefault(),
        //                EmployeeCode = employeeService.getAllEmployees().Where(a => a.UserID == employee).Select(a => a.EmpID).SingleOrDefault(),
        //                DOJ = employeeService.getAllEmployees().Where(a => a.UserID == employee).Select(a => a.DoJ).SingleOrDefault(),
        //                EmployeeName = employeeService.getAllEmployees().Where(a => a.UserID == employee).Select(a => a.FullName).SingleOrDefault(),
        //                LeaveTaken = LeaveTaken,
        //                RLeaves = RemainLeaves.ToString()
        //            });

        //            i += 1;
        //        }

        //        logger.Info("Trace 30 LeaveReport");

        //        // Pass data to view
        //        filter.eng_leave_master = leavereport;

        //        logger.Info("Trace 31 LeaveReport");
        //        return View(filter);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log and handle errors
        //        ExceptionHelper.LogExceptionToDB("Supplier", "LeaveReportIndex", ex);
        //        return RedirectToAction("LeaveReportIndex", "Supplier");
        //    }
        //}



        public ActionResult LeaveReportIndividual(int? id)
        {
            // Check if ID is null; return 400 Bad Request if so
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var targetEmp = employeeService.getEmployee(id.Value);
            if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), id.Value, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            // Initialize a new filter view model
            var filter = new FilterViewModel();

            // Fetch all approved (status == 2) leave records for the given employee ID
            var levapply = supplierService.getAllLeaveMaster()
                .Where(a => a.EmpID == id && a.status == 2)
                .ToList();

            // If no leave applications found, return 404 Not Found
            if (levapply == null)
            {
                return HttpNotFound();
            }

            // Set employee ID in the filter view model
            filter.EmpID = id ?? default(int);

            // Assign the filtered leave records to the view model
            filter.eng_leave_master = levapply;

            // Return the populated view
            return View(filter);
        }

        [HttpPost]
        public ActionResult LeaveReportIndividual(FilterViewModel filter)
        {
            var targetEmp = employeeService.getEmployee(filter.EmpID);
            if (!AuthorizationService.CanAccessEmployee(AuthorizationService.GetCurrentContext(), filter.EmpID, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }
            // Check if a specific year has been selected (not "-Select-")
            if (Convert.ToString(filter.SelectedYear) != "-Select-")
            {
                // Fetch leave records for the selected year and the given employee
                var levapply = supplierService.getAllLeaveMaster()
                    .Where(a => a.EmpID == filter.EmpID && Convert.ToDateTime(a.FromDate).Year == filter.SelectedYear)
                    .ToList();

                // Assign filtered list to the view model
                filter.eng_leave_master = levapply;
            }
            else
            {
                // If no specific year selected, fetch all leave records for the employee
                var levapply = supplierService.getAllLeaveMaster()
                    .Where(a => a.EmpID == filter.EmpID)
                    .ToList();

                // Assign full list to the view model
                filter.eng_leave_master = levapply;
            }

            // Return view with updated filter data
            return View(filter);
        }

        #endregion


        public ActionResult LeaveMasCreate()
        {
            // Get current user's ID from session
            var userid = AppSession.GetCurrentUserId();

            // Retrieve corresponding employee ID from user service
            var actualempid = userServices.getAllUsers()
                .Where(a => a.UserID == userid)
                .Select(a => a.EmpID)
                .FirstOrDefault();

            // Fetch full employee profile based on employee ID
            var empdetails = employeeService.getAllEmployees()
                .Where(a => a.UserID == actualempid)
                .ToList();

            // If employee is male, exclude maternity leave (LeaveId = 3) from dropdown
            if (empdetails[0].Gender == "Male")
            {
                var leave = supplierService.getAllLeaveSettings()
                    .Where(a => a.IsActive == 1 && a.LeaveId != 3)
                    .ToList();

                // Add default "-Select-" option
                leave.Insert(0, new LeaveSettingViewModel() { LeaveId = 0, LeaveName = "-Select-" });

                // Bind dropdown list to ViewBag
                ViewBag.LeaveId = new SelectList(leave, "LeaveId", "LeaveName");
            }
            else
            {
                // For female employees, include all leave types
                var leave = supplierService.getAllLeaveSettings()
                    .Where(a => a.IsActive == 1)
                    .ToList();

                // Add default "-Select-" option
                leave.Insert(0, new LeaveSettingViewModel() { LeaveId = 0, LeaveName = "-Select-" });

                // Bind dropdown list to ViewBag
                ViewBag.LeaveId = new SelectList(leave, "LeaveId", "LeaveName");
            }

            // Initialize and return the empty leave form model
            var leavemas = new LeaveMasViewModel();
            return View(leavemas);
        }




        // POST: Quote/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LeaveMasCreate(LeaveMasViewModel eng_leave_master)
        {

            // Get current user ID from session
            var userid = AppSession.GetCurrentUserId();

            logger.Info("trace0:");

            // Set CreatedBy and CreatedDate fields
            eng_leave_master.CreatedBy = userServices.getAllUsers()
                .Where(a => a.UserID == AppSession.GetCurrentUserId())
                .Select(a => a.EmpID).FirstOrDefault();
            eng_leave_master.CreatedDate = DateTime.Now;

            // Convert FromDate and ToDate from "dd/MM/yyyy" to "MM/dd/yyyy"
            if (!string.IsNullOrEmpty(eng_leave_master.FromDate))
                eng_leave_master.FromDate = DateTime.ParseExact(eng_leave_master.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_leave_master.ToDate))
                eng_leave_master.ToDate = DateTime.ParseExact(eng_leave_master.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            // Store parsed FromDate and ToDate
            string fromdate = eng_leave_master.FromDate;
            string todate = eng_leave_master.ToDate;
            DateTime dt1 = Convert.ToDateTime(fromdate);
            DateTime dt2 = Convert.ToDateTime(todate);

            // Get employee Date of Joining
            var Doj = employeeService.getAllEmployees()
                .Where(a => a.UserID == eng_leave_master.EmpID)
                .Select(a => a.DoJ).FirstOrDefault();

            // Retrieve employee ID again for consistency
            var actualempid = userServices.getAllUsers()
                .Where(a => a.UserID == userid)
                .Select(a => a.EmpID).FirstOrDefault();

            // Set current date as SubmittedDate in MM/dd/yyyy format
            DateTime mont1 = Convert.ToDateTime(DateTime.Now);
            String mn = mont1.Month.ToString();
            String yy = mont1.Year.ToString();
            String dd = mont1.Day.ToString();
            eng_leave_master.SubmittedDate = mn + '/' + dd + '/' + yy;

            // Mark leave as active and set the employee ID
            eng_leave_master.IsActive = 1;
            eng_leave_master.EmpID = actualempid;

            // Determine client ID for CIT company
            var clientID = clientService.getAllClients()
                .Where(a => a.Company_Name == "CIT")
                .Select(a => a.ClientID).FirstOrDefault();

            // Determine status based on whether the user belongs to CIT or not
            if ((employeeService.getAllEmployees().Where(a => a.UserID == eng_leave_master.EmpID).Select(a => a.ClientID).FirstOrDefault()) == clientID)
            {
                eng_leave_master.status = 1; // Pending approval
            }
            else
            {
                eng_leave_master.status = 2; // Auto-approved
                eng_leave_master.ApprovalDate = Convert.ToString(DateTime.Now);
            }

            // Set metadata
            eng_leave_master.SubmittedBy = eng_leave_master.EmpID;
            eng_leave_master.LeaveMasType = eng_leave_master.LeaveId ?? default(int);
            eng_leave_master.ManagerID = employeeService.getAllEmployees()
                .Where(a => a.UserID == eng_leave_master.EmpID)
                .Select(a => a.Report_Manager).SingleOrDefault() ?? default(int);

            var year = 0;

            // Date validation: End date must be after Start date
            if (dt2 < dt1)
            {
                return getFailedOperation("DatesNotValid");
            }
            else
            {
                year = dt1.Year;
            }

            logger.Info("trace1:");

            // Track overlapping leave dates
            var duplicate = new List<DateTime>();

            // Iterate each date between FromDate and ToDate
            for (var dt = dt1; dt <= dt2; dt = dt.AddDays(1))
            {
                var Alreadytaken = supplierService.getAllLeaveMaster()
                    .Where(a => a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId)
                    .ToList();

                foreach (LeaveMasViewModel item in Alreadytaken)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);

                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        if (dx == dt)
                        {
                            duplicate.Add(dt); // Mark as duplicate if dates overlap
                        }
                    }
                }
            }

            logger.Info("trace2:");

            // If all days are duplicates, block leave
            if (duplicate.Distinct().Count() == (int)((dt2 - dt1).TotalDays) + 1)
            {
                return getFailedOperation("Duplicatedays");
            }

            logger.Info("trace3:");

            // Prepare list of non-overlapping leave dates
            var duplicatedistinct = duplicate.Distinct().ToList();
            var withoutduplicate = new List<DateTime>();
            for (var dt = dt1; dt <= dt2; dt = dt.AddDays(1))
            {
                var s = 0;
                foreach (DateTime item in duplicatedistinct)
                {
                    if (dt == item)
                    {
                        s++;
                    }
                }

                if (s == 0)
                {
                    withoutduplicate.Add(dt); // Keep date if not a duplicate
                }
            }

            logger.Info("trace4:");

            // Remove weekends (Saturday & Sunday) from the selected leave dates
            var withoutsatandsunday = new List<DateTime>();
            foreach (var item in withoutduplicate)
            {
                if (item.DayOfWeek == DayOfWeek.Sunday || item.DayOfWeek == DayOfWeek.Saturday)
                {
                    continue;
                }
                else
                {
                    withoutsatandsunday.Add(item); // Keep only weekdays
                }
            }

            logger.Info("trace5:");

            // Remove public holidays (excluding Flexi holidays) from leave days
            var workingdays = new List<DateTime>();
            foreach (DateTime date in withoutsatandsunday)
            {
                var s = 0;
                var dates = supplierService.getAllHoliday()
                    .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                    .Select(a => a.Date)
                    .ToList();

                foreach (string day in dates)
                {
                    logger.Info(day);

                    DateTime sDate = DateTime.Parse(day);
                    if (date.Date == sDate.Date)
                    {
                        s++;
                    }
                }

                if (s == 0)
                {
                    workingdays.Add(date); // Only consider working days
                }
            }

            logger.Info("trace6:");

            // Calculate number of leave days considering Half Day selection
            if (eng_leave_master.HalfDay == "True")
            {
                if (workingdays.Count() > 1)
                {
                    // Reset to full day if more than one working day is selected
                    eng_leave_master.HalfDay = "False";
                    eng_leave_master.Meridiem = null;
                    eng_leave_master.NoOfDays = workingdays.Count();
                }
                else
                {
                    // Count as half day leave
                    eng_leave_master.NoOfDays = workingdays.Count() - Convert.ToDecimal(0.5);
                }
            }
            else
            {
                eng_leave_master.NoOfDays = workingdays.Count();
            }

            // Block submission if no valid leave days remain
            if (eng_leave_master.NoOfDays == 0)
            {
                return getFailedOperation("Noofday0");
            }

            // Fetch active Flexi holidays and user's used flexi leave
            var Flexiholiday = supplierService.getAllHoliday()
                .Where(a => a.FlexiLeave == "True" && a.IsActive == 1)
                .Select(a => a.Date)
                .ToList();

            var flexilevdays = supplierService.getAllLeaveMaster()
                .Where(a => a.LeaveId == 6 && a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId && a.status != 3)
                .ToList();

            var actualflexilevdays = supplierService.getAllLeaveSettings()
                .Where(a => a.IsActive == 1 && a.LeaveId == 6)
                .Select(a => a.Days)
                .FirstOrDefault();

            // Flexi leave tracking variables
            double flexicon = 0;
            decimal flexiRL = 0;

            if (eng_leave_master.LeaveMasType == 6) // If current leave is of Flexi type
            {
                var lev = new List<DateTime>();

                // Match selected working days with valid Flexi holidays
                foreach (DateTime workingday in workingdays)
                {
                    foreach (var flexiday in Flexiholiday)
                    {
                        if (workingday == Convert.ToDateTime(flexiday))
                        {
                            lev.Add(Convert.ToDateTime(flexiday));
                        }
                    }
                }

                // Count Flexi leaves already taken in the same year
                foreach (LeaveMasViewModel flexilevday in flexilevdays)
                {
                    if (Convert.ToDateTime(flexilevday.FromDate).Year == year)
                    {
                        if (flexilevday.HalfDay == "True")
                        {
                            flexicon += 0.5;
                        }
                        else
                        {
                            flexicon += 1;
                        }
                    }
                }

                // Allow only 1 or 2 Flexi holidays per year
                if (lev.Count() == 1 || lev.Count() == 2)
                {
                    eng_leave_master.RemainingLeaves = actualflexilevdays - lev.Count();
                }
                else
                {
                    return getFailedOperation("DatesNotFound");
                }

                // Total Flexi leaves after current request
                flexiRL = (decimal)(flexicon + Convert.ToDouble(eng_leave_master.NoOfDays));
                eng_leave_master.RemainingLeaves = actualflexilevdays - flexiRL;

                // Block if Flexi leave quota exceeded
                if ((actualflexilevdays - flexicon) <= -1)
                {
                    return getFailedOperation("NoFlexiLeaveRemaining");
                }
            }

            // Initialize total medical leave count
            double Medicalcount = 0;

            // Build a list to hold all individual days of existing medical leaves
            var MLBetweendays = new List<LeaveMasViewModel>();

            // Get all approved (not rejected) medical leaves for current user, excluding current request
            var medicallevdays = supplierService.getAllLeaveMaster()
                .Where(a => a.LeaveId == 1 && a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId && a.status != 3)
                .ToList();

            // Fetch allowed medical leave days from settings
            var actualleavemedical = supplierService.getAllLeaveSettings()
                .Where(a => a.IsActive == 1 && a.LeaveId == 1)
                .Select(a => a.Days)
                .FirstOrDefault();

            if (eng_leave_master.LeaveMasType == 1) // Check only for medical leave type
            {
                // Convert leave ranges into daily records (1 record per day)
                foreach (LeaveMasViewModel item in medicallevdays)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);

                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        LeaveMasViewModel newItem = new LeaveMasViewModel
                        {
                            // Clone properties of leave item
                            ApprovalDate = item.ApprovalDate,
                            ApprovalRemarks = item.ApprovalRemarks,
                            ApprovedBy = item.ApprovedBy,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ClientID = item.ClientID,
                            DOJ = item.DOJ,
                            EmpID = item.EmpID,
                            EmployeeCode = item.EmployeeCode,
                            EmployeeName = item.EmployeeName,
                            FromDate = item.FromDate,
                            HalfDay = item.HalfDay,
                            IsActive = item.IsActive,
                            LeaveId = item.LeaveId,
                            LeaveMasCode = item.LeaveMasCode,
                            LeaveMasId = item.LeaveMasId,
                            LeaveMasType = item.LeaveMasType,
                            LeaveName = item.LeaveName,
                            LeaveReason = item.LeaveReason,
                            LeaveTaken = item.LeaveTaken,
                            Leave_filter = item.Leave_filter,
                            ManagerID = item.ManagerID,
                            Meridiem = item.Meridiem,
                            Month = item.Month,
                            NoOfDays = item.NoOfDays,
                            RejectedBy = item.RejectedBy,
                            RejectedDate = item.RejectedDate,
                            RejectedRemarks = item.RejectedRemarks,
                            RemainingLeaves = item.RemainingLeaves,
                            ReportManager = item.ReportManager,
                            RLeaves = item.RLeaves,
                            status = item.status,
                            SubmittedDate = item.SubmittedDate,
                            SubmittedBy = item.SubmittedBy,
                            TotalLeaveHour = item.TotalLeaveHour,
                            ToDate = item.ToDate,
                            UpdatedBy = item.UpdatedBy,
                            UpdatedDate = item.UpdatedDate,
                            date = Convert.ToString(dx) // Store date as string for later checks
                        };

                        MLBetweendays.Add(newItem); // Add to list
                    }
                }

                // Remove weekends from medical leave days
                var MLwithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in MLBetweendays)
                {
                    if (Convert.ToDateTime(item.date).DayOfWeek != DayOfWeek.Saturday &&
                        Convert.ToDateTime(item.date).DayOfWeek != DayOfWeek.Sunday)
                    {
                        MLwithoutsatandsunday.Add(item);
                    }
                }

                // Filter out public holidays (non-flexi)
                var MLworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in MLwithoutsatandsunday)
                {
                    var s = 0;
                    var dates = supplierService.getAllHoliday()
                        .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                        .Select(a => a.Date)
                        .ToList();

                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);

                        if (Convert.ToDateTime(item.date).Date == sDate.Date)
                        {
                            s++;
                        }
                    }

                    if (s == 0)
                    {
                        MLworkingdays.Add(item);
                    }
                }

                // Count medical leave days in the current year
                var MLLeaveList = new List<LeaveMasViewModel>();
                double MLCount = 0;
                foreach (var item in MLworkingdays)
                {
                    if (Convert.ToDateTime(item.date).Year == year)
                    {
                        MLLeaveList.Add(item);
                        MLCount += item.HalfDay == "True" ? 0.5 : 1;
                    }
                }

                // Add current leave request days to total
                Medicalcount = MLCount + Convert.ToDouble(eng_leave_master.NoOfDays);

                // Calculate remaining medical leave
                eng_leave_master.RemainingLeaves = (decimal)(actualleavemedical - Medicalcount);

                // Block request if medical leave quota exceeded
                if (eng_leave_master.RemainingLeaves < 0)
                {
                    return getFailedOperation("NoMLRemaining");
                }
            }


            // List to hold each individual day of previously applied Annual Leaves
            var ALBetweendays = new List<LeaveMasViewModel>();
            double annualcount = 0;

            // Fetch approved annual leaves for current employee (excluding current request)
            var annuallevdays = supplierService.getAllLeaveMaster()
                .Where(a => a.LeaveId == 2 && a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId && a.status != 3)
                .ToList();

            // Fetch allowed annual leave days from settings
            var actualleaveannual = supplierService.getAllLeaveSettings()
                .Where(a => a.IsActive == 1 && a.LeaveId == 2)
                .Select(a => a.Days)
                .FirstOrDefault();

            if (eng_leave_master.LeaveMasType == 2) // Check only for Annual Leave type
            {
                // Expand date ranges into individual leave days
                foreach (LeaveMasViewModel item in annuallevdays)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);

                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        LeaveMasViewModel newItem = new LeaveMasViewModel
                        {
                            // Clone all properties from source item and assign current date
                            ApprovalDate = item.ApprovalDate,
                            ApprovalRemarks = item.ApprovalRemarks,
                            ApprovedBy = item.ApprovedBy,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ClientID = item.ClientID,
                            DOJ = item.DOJ,
                            EmpID = item.EmpID,
                            EmployeeCode = item.EmployeeCode,
                            EmployeeName = item.EmployeeName,
                            FromDate = item.FromDate,
                            HalfDay = item.HalfDay,
                            IsActive = item.IsActive,
                            LeaveId = item.LeaveId,
                            LeaveMasCode = item.LeaveMasCode,
                            LeaveMasId = item.LeaveMasId,
                            LeaveMasType = item.LeaveMasType,
                            LeaveName = item.LeaveName,
                            LeaveReason = item.LeaveReason,
                            LeaveTaken = item.LeaveTaken,
                            Leave_filter = item.Leave_filter,
                            ManagerID = item.ManagerID,
                            Meridiem = item.Meridiem,
                            Month = item.Month,
                            NoOfDays = item.NoOfDays,
                            RejectedBy = item.RejectedBy,
                            RejectedDate = item.RejectedDate,
                            RejectedRemarks = item.RejectedRemarks,
                            RemainingLeaves = item.RemainingLeaves,
                            ReportManager = item.ReportManager,
                            RLeaves = item.RLeaves,
                            status = item.status,
                            SubmittedDate = item.SubmittedDate,
                            SubmittedBy = item.SubmittedBy,
                            TotalLeaveHour = item.TotalLeaveHour,
                            ToDate = item.ToDate,
                            UpdatedBy = item.UpdatedBy,
                            UpdatedDate = item.UpdatedDate,
                            date = Convert.ToString(dx)
                        };

                        ALBetweendays.Add(newItem);
                    }
                }

                // Remove Saturday and Sunday from annual leave days
                var ALwithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in ALBetweendays)
                {
                    var day = Convert.ToDateTime(item.date).DayOfWeek;
                    if (day != DayOfWeek.Saturday && day != DayOfWeek.Sunday)
                    {
                        ALwithoutsatandsunday.Add(item);
                    }
                }

                // Remove public holidays (non-flexi) from remaining dates
                var ALworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in ALwithoutsatandsunday)
                {
                    var s = 0;
                    var holidays = supplierService.getAllHoliday()
                        .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                        .Select(a => a.Date)
                        .ToList();

                    foreach (string day in holidays)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);
                        DateTime checkDate = Convert.ToDateTime(item.date);

                        if (checkDate.Date == sDate.Date)
                        {
                            s++;
                        }
                    }

                    if (s == 0)
                    {
                        ALworkingdays.Add(item);
                    }
                }

                // Count total annual leave days already used in current year
                var ALLeaveList = new List<LeaveMasViewModel>();
                double ALCount = 0;
                foreach (var item in ALworkingdays)
                {
                    if (Convert.ToDateTime(item.date).Year == year)
                    {
                        ALLeaveList.Add(item);
                        ALCount += item.HalfDay == "True" ? 0.5 : 1;
                    }
                }

                // Total leave count = previously taken + newly applied days
                annualcount = ALCount + Convert.ToDouble(eng_leave_master.NoOfDays);

                // Calculate remaining leave balance
                eng_leave_master.RemainingLeaves = (decimal)(actualleaveannual - annualcount);

                // If exceeded quota, throw error
                if (eng_leave_master.RemainingLeaves < 0)
                {
                    return getFailedOperation("NoALRemaining");
                }
            }

            logger.Info("trace8:");

            double maternityCount = 0;

            // Holds expanded list of previously approved maternity leave dates
            var maternityBetweendays = new List<LeaveMasViewModel>();

            // Fetch all past maternity leaves excluding the current request
            var maternitylevdays = supplierService.getAllLeaveMaster()
                .Where(a => a.LeaveId == 3 && a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId && a.status != 3)
                .ToList();

            // Get allowed number of maternity leave days from settings
            var actualleaveMaternity = supplierService.getAllLeaveSettings()
                .Where(a => a.IsActive == 1 && a.LeaveId == 3)
                .Select(a => a.Days)
                .FirstOrDefault();

            if (eng_leave_master.LeaveMasType == 3) // Proceed only if applying for maternity leave
            {
                // Expand all existing maternity leaves into individual dates
                foreach (LeaveMasViewModel item in maternitylevdays)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);

                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        maternityBetweendays.Add(new LeaveMasViewModel
                        {
                            ApprovalDate = item.ApprovalDate,
                            ApprovalRemarks = item.ApprovalRemarks,
                            ApprovedBy = item.ApprovedBy,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ClientID = item.ClientID,
                            DOJ = item.DOJ,
                            EmpID = item.EmpID,
                            EmployeeCode = item.EmployeeCode,
                            EmployeeName = item.EmployeeName,
                            FromDate = item.FromDate,
                            HalfDay = item.HalfDay,
                            IsActive = item.IsActive,
                            LeaveId = item.LeaveId,
                            LeaveMasCode = item.LeaveMasCode,
                            LeaveMasId = item.LeaveMasId,
                            LeaveMasType = item.LeaveMasType,
                            LeaveName = item.LeaveName,
                            LeaveReason = item.LeaveReason,
                            LeaveTaken = item.LeaveTaken,
                            Leave_filter = item.Leave_filter,
                            ManagerID = item.ManagerID,
                            Meridiem = item.Meridiem,
                            Month = item.Month,
                            NoOfDays = item.NoOfDays,
                            RejectedBy = item.RejectedBy,
                            RejectedDate = item.RejectedDate,
                            RejectedRemarks = item.RejectedRemarks,
                            RemainingLeaves = item.RemainingLeaves,
                            ReportManager = item.ReportManager,
                            RLeaves = item.RLeaves,
                            status = item.status,
                            SubmittedDate = item.SubmittedDate,
                            SubmittedBy = item.SubmittedBy,
                            TotalLeaveHour = item.TotalLeaveHour,
                            ToDate = item.ToDate,
                            UpdatedBy = item.UpdatedBy,
                            UpdatedDate = item.UpdatedDate,
                            date = Convert.ToString(dx)
                        });
                    }
                }

                // Exclude weekends from leave dates
                var maternitywithoutsatandsunday = maternityBetweendays
                    .Where(item => Convert.ToDateTime(item.date).DayOfWeek != DayOfWeek.Saturday && Convert.ToDateTime(item.date).DayOfWeek != DayOfWeek.Sunday)
                    .ToList();

                // Remove official holidays (non-flexi) from maternity leave dates
                var maternityworkingdays = new List<LeaveMasViewModel>();
                var holidays = supplierService.getAllHoliday().Where(a => a.IsActive == 1 && a.FlexiLeave == "False").Select(a => a.Date).ToList();

                foreach (var item in maternitywithoutsatandsunday)
                {
                    var dateToCheck = Convert.ToDateTime(item.date);
                    bool isHoliday = holidays.Any(h => DateTime.Parse(h).Date == dateToCheck.Date);

                    if (!isHoliday)
                        maternityworkingdays.Add(item);
                }

                // Count applicable maternity leave days in the same year
                var itemsToAdd = maternityworkingdays.Where(item => Convert.ToDateTime(item.date).Year == year).ToList();
                maternityworkingdays.AddRange(itemsToAdd); // Optional: can be skipped if duplicates not intended

                // Total maternity days = existing + currently requested
                maternityCount = Convert.ToDouble(eng_leave_master.NoOfDays); // mCon unused, direct assign

                // Throw error if maternity leave quota is exceeded
                if (maternityCount > actualleaveMaternity)
                {
                    return getFailedOperation("MaternityLimitExceeded");
                }
            }

            // Generic validation: if any type of leave leaves you with negative balance, reject
            if (eng_leave_master.RemainingLeaves < 0)
            {
                return getFailedOperation("LimitExceed");
            }

            logger.Info("trace9:");

            // Persist the leave request to the database
            var result = supplierService.CreateLeaveMas(eng_leave_master);

            // Fetch employee name who applied for the leave
            var empname = employeeService.getAllEmployees()
                .Where(a => a.UserID == eng_leave_master.EmpID)
                .Select(a => a.FullName)
                .SingleOrDefault();
            //Fetch hrmail

            var hrMail = employeeService.getAllEmployees().Where(a => a.GroupID == 1030)
                .Select(a => a.eng_address_master.Email).ToList();

            // Fetch reporting manager ID and email
            var repmanager = eng_leave_master.ManagerID;
            var repmngr = employeeService.getAllEmployees()
                .Where(a => a.UserID == repmanager)
                .Select(a => a.eng_address_master.Email)
                .SingleOrDefault();

            // Get reporting manager's name
            var repmngrname = employeeService.getAllEmployees()
                .Where(a => a.UserID == repmanager)
                .Select(a => a.FullName)
                .SingleOrDefault();

            // Get name of the selected leave type
            var levtype = supplierService.getAllLeaveSettings()
                .Where(a => a.LeaveId == eng_leave_master.LeaveId)
                .Select(a => a.LeaveName)
                .SingleOrDefault();

            logger.Info("trace10:");

            if (result > 0) // If leave creation was successful
            {
                logger.Info("trace11:");

                // Initialize mail fields
                var sub = "Leave Application ";
                var to = repmngr;
                // Placeholder for additional recipients if needed
                var body = "";
                var cpy = "Smart Timesheet System Admin";

                // Format and construct email content
                string date = DateTime.Now.ToString("dd-MM-yyyy");
                body += "<div>Hi " + repmngrname + ", </div><br>";
                body += "<div> " + empname + " has requested for Leave Approval.</div><br>";
                body += "<div>How many Days: " + eng_leave_master.NoOfDays + "</div>";
                body += "<div>Date: " + eng_leave_master.FromDate + " - " + eng_leave_master.ToDate + "</div>";
                body += "<div>Leave Type: " + levtype + "</div><br><br>";
                body += "<div>Please login to your account to know more details about the leave application.</div><br><br>";
                body += "<div>Thanks & Regards,</div>";
                body += cpy + "<br><br>";
                body += "**Please don't reply to this email and this is auto generated email from system.**";

                // Send email using application settings
                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                return getSuccessfulOperation(); // Return success response

            }
            else
            {
                return getFailedOperation(); // Handle failure scenario
            }

        }
        private object moment(string fromdate, string v)
        {
            throw new NotImplementedException();
        }



        // Displays the details of a specific leave application
        public ActionResult LeaveApplyDetails(int? id)
        {
            // Validate if leave application ID is provided
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest); // Return 400 Bad Request
            }

            // Fetch leave application details by ID
            var levapply = supplierService.getLeaveApply(id ?? default(int));

            // If no record found, return 404
            if (levapply == null)
            {
                return HttpNotFound();
            }

            var targetEmp = employeeService.getEmployee(levapply.EmpID);
            if (!AuthorizationService.CanAccessLeave(AuthorizationService.GetCurrentContext(), levapply.EmpID, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            // Render the view with leave application details
            return View(levapply);
        }

        // Displays the edit view for a specific leave application
        public ActionResult LeaveApplyEdit(int? id)
        {
            // Ensure a valid leave application ID is provided
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest); // Return 400 for null ID
            }

            // Retrieve leave application by ID
            var levapply = supplierService.getLeaveApply(id ?? default(int));
            if (levapply == null)
            {
                return HttpNotFound();
            }

            var targetEmp = employeeService.getEmployee(levapply.EmpID);
            if (!AuthorizationService.CanAccessLeave(AuthorizationService.GetCurrentContext(), levapply.EmpID, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            // Populate the leave type dropdown with active leave settings
            var levname = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).ToList();
            levname.Insert(0, new LeaveSettingViewModel() { LeaveId = 0, LeaveName = "-Select-" });
            ViewBag.LeaveId = new SelectList(levname, "LeaveId", "LeaveName", levapply.LeaveId);

            // Return 404 if no matching leave application is found
            if (levapply == null)
            {
                return HttpNotFound();
            }

            // Render the edit view with the retrieved leave application
            return View(levapply);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LeaveApplyEdit(LeaveMasViewModel eng_leave_master)
        {
            // Retrieve the existing leave entry based on ID
            var check = supplierService.getAllLeaveMaster().Where(a => a.LeaveMasId == eng_leave_master.LeaveMasId).SingleOrDefault();

            // Set metadata for tracking update info
            eng_leave_master.UpdatedBy = userServices.getAllUsers().Where(a => a.UserID == AppSession.GetCurrentUserId()).Select(a => a.EmpID).FirstOrDefault();
            eng_leave_master.UpdatedDate = DateTime.Now;

            // Format FromDate and ToDate to MM/dd/yyyy format
            if (!string.IsNullOrEmpty(eng_leave_master.FromDate))
                eng_leave_master.FromDate = DateTime.ParseExact(eng_leave_master.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
            if (!string.IsNullOrEmpty(eng_leave_master.ToDate))
                eng_leave_master.ToDate = DateTime.ParseExact(eng_leave_master.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            // Parse formatted dates to DateTime
            string fromdate = eng_leave_master.FromDate;
            string todate = eng_leave_master.ToDate;
            DateTime dt1 = Convert.ToDateTime(fromdate);
            DateTime dt2 = Convert.ToDateTime(todate);

            // Get logged-in user's ID and corresponding employee ID
            var userid = AppSession.GetCurrentUserId();
            var actualempid = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

            // Build current submitted date string in MM/dd/yyyy
            DateTime mont1 = Convert.ToDateTime(DateTime.Now);
            String mn = mont1.Month.ToString();
            String yy = mont1.Year.ToString();
            String dd = mont1.Day.ToString();
            eng_leave_master.SubmittedDate = mn + '/' + dd + '/' + yy;

            // Set leave metadata
            eng_leave_master.IsActive = 1;
            eng_leave_master.EmpID = actualempid;

            // Check if employee belongs to CIT client for status handling
            var clientID = clientService.getAllClients().Where(a => a.Company_Name == "CIT").Select(a => a.ClientID).FirstOrDefault();
            if ((employeeService.getAllEmployees().Where(a => a.UserID == eng_leave_master.EmpID).Select(a => a.ClientID).FirstOrDefault()) == clientID)
            {
                eng_leave_master.status = 1;
            }
            else
            {
                eng_leave_master.status = 2;
                eng_leave_master.ApprovalDate = Convert.ToString(DateTime.Now);
            }

            // Set additional leave attributes
            eng_leave_master.SubmittedBy = eng_leave_master.EmpID;
            eng_leave_master.LeaveMasType = eng_leave_master.LeaveId ?? default(int);
            eng_leave_master.ManagerID = employeeService.getAllEmployees().Where(a => a.UserID == eng_leave_master.EmpID).Select(a => a.Report_Manager).SingleOrDefault() ?? default(int);

            // Validate date range and year consistency
            var year = 0;
            if (dt2 < dt1)
            {
                return getFailedOperation("DatesNotValid");
            }
            if (dt1.Year != dt2.Year)
            {
                return getFailedOperation("DatesNotValid");
            }
            else
            {
                year = dt1.Year;
            }

            // Check for overlapping leave dates
            logger.Info("trace1:");
            var duplicate = new List<DateTime>();
            for (var dt = dt1; dt <= dt2; dt = dt.AddDays(1))
            {
                var Alreadytaken = supplierService.getAllLeaveMaster().Where(a => a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId).ToList();
                foreach (LeaveMasViewModel item in Alreadytaken)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);
                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        if (dx == dt)
                        {
                            duplicate.Add(dt);
                        }
                    }
                }
            }

            // Validate complete date duplication
            logger.Info("trace2:");
            if (duplicate.Distinct().Count() == (int)((dt2 - dt1).TotalDays) + 1)
            {
                return getFailedOperation("Duplicatedays");
            }

            // Filter out duplicated days
            logger.Info("trace3:");
            var duplicatedistinct = duplicate.Distinct().ToList();
            var withoutduplicate = new List<DateTime>();
            for (var dt = dt1; dt <= dt2; dt = dt.AddDays(1))
            {
                var s = 0;
                foreach (DateTime item in duplicatedistinct)
                {
                    if (dt == item)
                    {
                        s = s + 1;
                    }
                }
                if (s == 0)
                {
                    withoutduplicate.Add(dt);
                }
            }

            // Exclude weekends from leave days
            logger.Info("trace4:");
            var withoutsatandsunday = new List<DateTime>();
            foreach (var item in withoutduplicate)
            {
                if (item.DayOfWeek == DayOfWeek.Sunday || item.DayOfWeek == DayOfWeek.Saturday)
                {
                    continue;
                }
                else
                {
                    withoutsatandsunday.Add(item);
                }
            }

            // Remove company holidays from the valid leave dates
            logger.Info("trace5:");
            var workingdays = new List<DateTime>();
            foreach (DateTime date in withoutsatandsunday)
            {
                var s = 0;
                var dates = supplierService.getAllHoliday().Where(a => a.IsActive == 1 && a.FlexiLeave == "False").Select(a => a.Date).ToList();
                foreach (string day in dates)
                {
                    logger.Info(day);
                    DateTime sDate = DateTime.Parse(day);
                    if (date.Month == sDate.Month && date.Year == sDate.Year && date.Day == sDate.Day)
                    {
                        s = s + 1;
                    }
                }
                if (s == 0)
                {
                    workingdays.Add(date);
                }
            }

            // Calculate NoOfDays considering HalfDay logic
            logger.Info("trace6:");
            if (eng_leave_master.HalfDay == "True")
            {
                if (workingdays.Count() > 1)
                {
                    eng_leave_master.HalfDay = "False";
                    eng_leave_master.Meridiem = null;
                    eng_leave_master.NoOfDays = workingdays.Count();
                }
                else
                {
                    eng_leave_master.NoOfDays = workingdays.Count() - Convert.ToDecimal(0.5);
                }
            }
            else
            {
                eng_leave_master.NoOfDays = workingdays.Count();
            }

            // Validate zero working day case
            if (eng_leave_master.NoOfDays == 0)
            {
                return getFailedOperation("Noofday0");
            }

            // Get all active Flexi holidays
            var Flexiholiday = supplierService.getAllHoliday().Where(a => a.FlexiLeave == "True" && a.IsActive == 1).Select(a => a.Date).ToList();

            // Get all applied Flexi leaves by employee except the current leave
            var flexilevdays = supplierService.getAllLeaveMaster().Where(a => a.LeaveId == 6 && a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId && a.status != 3).ToList();

            // Get total allowed Flexi leave days
            var actualflexilevdays = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId == 6).Select(a => a.Days).FirstOrDefault();

            double flexicon = 0;
            decimal flexiRL = 0;

            // Check if current leave type is Flexi
            if (eng_leave_master.LeaveMasType == 6)
            {
                var lev = new List<DateTime>();

                // Match selected working days against Flexi holiday list
                foreach (DateTime workingday in workingdays)
                {
                    foreach (var flexiday in Flexiholiday)
                    {
                        if (workingday == Convert.ToDateTime(flexiday))
                        {
                            lev.Add(Convert.ToDateTime(flexiday));
                        }
                    }
                }

                // Count all previous Flexi leaves taken by employee in the current year
                foreach (LeaveMasViewModel flexilevday in flexilevdays)
                {
                    if (Convert.ToDateTime(flexilevday.FromDate).Year == year)
                    {
                        if (flexilevday.HalfDay == "True")
                        {
                            flexicon = flexicon + 0.5;
                        }
                        else
                        {
                            flexicon = flexicon + 1;
                        }
                    }
                }

                // Ensure only one or two Flexi holidays are selected
                if (lev.Count() == 1 || lev.Count() == 2)
                {
                    eng_leave_master.RemainingLeaves = actualflexilevdays - lev.Count();
                }
                else
                {
                    return getFailedOperation("DatesNotFound");
                }

                // Compute remaining Flexi leave days after applying current leave
                flexiRL = (decimal)(flexicon + Convert.ToDouble(eng_leave_master.NoOfDays));
                eng_leave_master.RemainingLeaves = actualflexilevdays - flexiRL;

                // Reject if total Flexi leaves taken exceed allowance
                if ((actualflexilevdays - flexicon) <= -1)
                {
                    return getFailedOperation("NoFlexiLeaveRemaining");
                }
            }

            double Medicalcount = 0;
            decimal medicalrem = 0;

            // List to hold each day of previously applied medical leaves
            var MLBetweendays = new List<LeaveMasViewModel>();

            // Get previously applied medical leaves excluding current
            var medicallevdays = supplierService.getAllLeaveMaster().Where(a => a.LeaveId == 1 && a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId && a.status != 3).ToList();

            // Get total allowed medical leave days
            var actualleavemedical = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId == 1).Select(a => a.Days).FirstOrDefault();

            // If applying for medical leave
            if (eng_leave_master.LeaveMasType == 1)
            {
                // Break down each applied leave range into individual dates
                foreach (LeaveMasViewModel item in medicallevdays)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);

                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        // Clone existing leave and add individual date
                        LeaveMasViewModel newItem = new LeaveMasViewModel
                        {
                            ApprovalDate = item.ApprovalDate,
                            ApprovalRemarks = item.ApprovalRemarks,
                            ApprovedBy = item.ApprovedBy,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ClientID = item.ClientID,
                            DOJ = item.DOJ,
                            EmpID = item.EmpID,
                            EmployeeCode = item.EmployeeCode,
                            EmployeeName = item.EmployeeName,
                            FromDate = item.FromDate,
                            HalfDay = item.HalfDay,
                            IsActive = item.IsActive,
                            LeaveId = item.LeaveId,
                            LeaveMasCode = item.LeaveMasCode,
                            LeaveMasId = item.LeaveMasId,
                            LeaveMasType = item.LeaveMasType,
                            LeaveName = item.LeaveName,
                            LeaveReason = item.LeaveReason,
                            LeaveTaken = item.LeaveTaken,
                            Leave_filter = item.Leave_filter,
                            ManagerID = item.ManagerID,
                            Meridiem = item.Meridiem,
                            Month = item.Month,
                            NoOfDays = item.NoOfDays,
                            RejectedBy = item.RejectedBy,
                            RejectedDate = item.RejectedDate,
                            RejectedRemarks = item.RejectedRemarks,
                            RemainingLeaves = item.RemainingLeaves,
                            ReportManager = item.ReportManager,
                            RLeaves = item.RLeaves,
                            status = item.status,
                            SubmittedDate = item.SubmittedDate,
                            SubmittedBy = item.SubmittedBy,
                            TotalLeaveHour = item.TotalLeaveHour,
                            ToDate = item.ToDate,
                            UpdatedBy = item.UpdatedBy,
                            UpdatedDate = item.UpdatedDate,
                            date = Convert.ToString(dx)
                        };
                        MLBetweendays.Add(newItem);
                    }
                }

                // Exclude weekends from medical leave days
                var MLwithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in MLBetweendays)
                {
                    if (Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Sunday || Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Saturday)
                    {
                        continue;
                    }
                    else
                    {
                        MLwithoutsatandsunday.Add(item);
                    }
                }

                // Exclude holidays from medical leave days
                var MLworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in MLwithoutsatandsunday)
                {
                    var s = 0;
                    var dates = supplierService.getAllHoliday().Where(a => a.IsActive == 1 && a.FlexiLeave == "False").Select(a => a.Date).ToList();

                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);
                        if (Convert.ToDateTime(item.date).Month == sDate.Month && Convert.ToDateTime(item.date).Year == sDate.Year && Convert.ToDateTime(item.date).Day == sDate.Day)
                        {
                            s = s + 1;
                        }
                    }
                    if (s == 0)
                    {
                        MLworkingdays.Add(item);
                    }
                }

                // Count medical leaves within the current year
                var MLLeaveList = new List<LeaveMasViewModel>();
                double MLCount = 0;
                foreach (var item in MLworkingdays)
                {
                    if (Convert.ToDateTime(item.date).Year == year)
                    {
                        MLLeaveList.Add(item);
                        if (item.HalfDay == "True")
                        {
                            MLCount = MLCount + 0.5;
                        }
                        else
                        {
                            MLCount = MLCount + 1;
                        }
                    }
                }

                // Total medical leaves = previous + current
                Medicalcount = MLCount + Convert.ToDouble(eng_leave_master.NoOfDays);

                // Calculate remaining medical leaves
                eng_leave_master.RemainingLeaves = (decimal)(actualleavemedical - Medicalcount);

                // Reject if no balance medical leaves
                if (eng_leave_master.RemainingLeaves < 0)
                {
                    return getFailedOperation("NoMLRemaining");
                }
            }

            // List to store individual dates for previously taken Annual Leaves
            var ALBetweendays = new List<LeaveMasViewModel>();

            // Total annual leave count
            double annualcount = 0;

            // Variable to store remaining leaves (if needed elsewhere)
            decimal remaininglev = 0;

            // Fetch previously applied annual leaves for current employee, excluding current leave entry
            var annuallevdays = supplierService.getAllLeaveMaster().Where(a => a.LeaveId == 2 && a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId && a.status != 3).ToList();

            // Get total allowed annual leave days
            var actualleaveannual = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId == 2).Select(a => a.Days).FirstOrDefault();

            // Check if current leave is Annual Leave
            if (eng_leave_master.LeaveMasType == 2)
            {
                // Expand each applied leave range to individual days
                foreach (LeaveMasViewModel item in annuallevdays)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);

                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        // Clone leave entry and assign the specific date
                        LeaveMasViewModel newItem = new LeaveMasViewModel
                        {
                            ApprovalDate = item.ApprovalDate,
                            ApprovalRemarks = item.ApprovalRemarks,
                            ApprovedBy = item.ApprovedBy,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ClientID = item.ClientID,
                            DOJ = item.DOJ,
                            EmpID = item.EmpID,
                            EmployeeCode = item.EmployeeCode,
                            EmployeeName = item.EmployeeName,
                            FromDate = item.FromDate,
                            HalfDay = item.HalfDay,
                            IsActive = item.IsActive,
                            LeaveId = item.LeaveId,
                            LeaveMasCode = item.LeaveMasCode,
                            LeaveMasId = item.LeaveMasId,
                            LeaveMasType = item.LeaveMasType,
                            LeaveName = item.LeaveName,
                            LeaveReason = item.LeaveReason,
                            LeaveTaken = item.LeaveTaken,
                            Leave_filter = item.Leave_filter,
                            ManagerID = item.ManagerID,
                            Meridiem = item.Meridiem,
                            Month = item.Month,
                            NoOfDays = item.NoOfDays,
                            RejectedBy = item.RejectedBy,
                            RejectedDate = item.RejectedDate,
                            RejectedRemarks = item.RejectedRemarks,
                            RemainingLeaves = item.RemainingLeaves,
                            ReportManager = item.ReportManager,
                            RLeaves = item.RLeaves,
                            status = item.status,
                            SubmittedDate = item.SubmittedDate,
                            SubmittedBy = item.SubmittedBy,
                            TotalLeaveHour = item.TotalLeaveHour,
                            ToDate = item.ToDate,
                            UpdatedBy = item.UpdatedBy,
                            UpdatedDate = item.UpdatedDate,
                            date = Convert.ToString(dx)
                        };
                        ALBetweendays.Add(newItem);
                    }
                }

                // Remove weekends from annual leave dates
                var ALwithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in ALBetweendays)
                {
                    if (Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Sunday || Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Saturday)
                    {
                        continue;
                    }
                    else
                    {
                        ALwithoutsatandsunday.Add(item);
                    }
                }

                // Exclude non-flexible holidays from the dates
                var ALworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in ALwithoutsatandsunday)
                {
                    var s = 0;
                    var dates = supplierService.getAllHoliday().Where(a => a.IsActive == 1 && a.FlexiLeave == "False").Select(a => a.Date).ToList();

                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);
                        if (Convert.ToDateTime(item.date).Month == sDate.Month && Convert.ToDateTime(item.date).Year == sDate.Year && Convert.ToDateTime(item.date).Day == sDate.Day)
                        {
                            s = s + 1;
                        }
                    }
                    if (s == 0)
                    {
                        ALworkingdays.Add(item);
                    }
                }

                // Count annual leave days taken in current year
                var ALLeaveList = new List<LeaveMasViewModel>();
                double ALCount = 0;
                foreach (var item in ALworkingdays)
                {
                    if (Convert.ToDateTime(item.date).Year == year)
                    {
                        ALLeaveList.Add(item);
                        if (item.HalfDay == "True")
                        {
                            ALCount = ALCount + 0.5;
                        }
                        else
                        {
                            ALCount = ALCount + 1;
                        }
                    }
                }

                // Total annual leave taken = previously taken + currently requested
                annualcount = ALCount + Convert.ToDouble(eng_leave_master.NoOfDays);

                // Calculate remaining leave balance
                eng_leave_master.RemainingLeaves = (decimal)(actualleaveannual - annualcount);

                // Reject if remaining balance goes negative
                if (eng_leave_master.RemainingLeaves < 0)
                {
                    return getFailedOperation("NoALRemaining");
                }
            }

            logger.Info("trace8:");

            // Variable to store calculated maternity leave count
            double maternityCount = 0;

            // Collect each date from previous maternity leaves (excluding current edit)
            var maternityBetweendays = new List<LeaveMasViewModel>();

            // Fetch previously applied maternity leaves for the employee (excluding current leave)
            var maternitylevdays = supplierService.getAllLeaveMaster()
                .Where(a => a.LeaveId == 3 && a.EmpID == actualempid && a.LeaveMasId != eng_leave_master.LeaveMasId && a.status != 3)
                .ToList();

            // Get allowed number of maternity leave days from leave settings
            var actualleaveMaternity = supplierService.getAllLeaveSettings()
                .Where(a => a.IsActive == 1 && a.LeaveId == 3)
                .Select(a => a.Days)
                .FirstOrDefault();

            // Only proceed if current leave is of maternity type
            if (eng_leave_master.LeaveMasType == 3)
            {
                // Reject if already one maternity leave is applied
                if (maternitylevdays.Count == 1)
                {
                    return getFailedOperation("MaternityLeaveAlreadyApplied");
                }

                // Flatten existing maternity leaves into date-wise entries
                foreach (LeaveMasViewModel item in maternitylevdays)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);

                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        // Clone and assign the current date into 'date' field
                        LeaveMasViewModel newItem = new LeaveMasViewModel
                        {
                            ApprovalDate = item.ApprovalDate,
                            ApprovalRemarks = item.ApprovalRemarks,
                            ApprovedBy = item.ApprovedBy,
                            CreatedBy = item.CreatedBy,
                            CreatedDate = item.CreatedDate,
                            ClientID = item.ClientID,
                            DOJ = item.DOJ,
                            EmpID = item.EmpID,
                            EmployeeCode = item.EmployeeCode,
                            EmployeeName = item.EmployeeName,
                            FromDate = item.FromDate,
                            HalfDay = item.HalfDay,
                            IsActive = item.IsActive,
                            LeaveId = item.LeaveId,
                            LeaveMasCode = item.LeaveMasCode,
                            LeaveMasId = item.LeaveMasId,
                            LeaveMasType = item.LeaveMasType,
                            LeaveName = item.LeaveName,
                            LeaveReason = item.LeaveReason,
                            LeaveTaken = item.LeaveTaken,
                            Leave_filter = item.Leave_filter,
                            ManagerID = item.ManagerID,
                            Meridiem = item.Meridiem,
                            Month = item.Month,
                            NoOfDays = item.NoOfDays,
                            RejectedBy = item.RejectedBy,
                            RejectedDate = item.RejectedDate,
                            RejectedRemarks = item.RejectedRemarks,
                            RemainingLeaves = item.RemainingLeaves,
                            ReportManager = item.ReportManager,
                            RLeaves = item.RLeaves,
                            status = item.status,
                            SubmittedDate = item.SubmittedDate,
                            SubmittedBy = item.SubmittedBy,
                            TotalLeaveHour = item.TotalLeaveHour,
                            ToDate = item.ToDate,
                            UpdatedBy = item.UpdatedBy,
                            UpdatedDate = item.UpdatedDate,
                            date = Convert.ToString(dx)
                        };

                        maternityBetweendays.Add(newItem);
                    }
                }

                // Remove weekends from the maternity leave date list
                var maternitywithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in maternityBetweendays)
                {
                    if (Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Sunday || Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Saturday)
                    {
                        continue;
                    }
                    else
                    {
                        maternitywithoutsatandsunday.Add(item);
                    }
                }

                // Remove holidays (non-flexi) from the list
                var maternityworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in maternitywithoutsatandsunday)
                {
                    var s = 0;
                    var dates = supplierService.getAllHoliday()
                        .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                        .Select(a => a.Date)
                        .ToList();

                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);

                        if (Convert.ToDateTime(item.date).Month == sDate.Month &&
                            Convert.ToDateTime(item.date).Year == sDate.Year &&
                            Convert.ToDateTime(item.date).Day == sDate.Day)
                        {
                            s = s + 1;
                        }
                    }

                    if (s == 0)
                    {
                        maternityworkingdays.Add(item);
                    }
                }

                // Redundant list creation for working days (unused)
                var maternityLeaveList = new List<LeaveMasViewModel>();
                double mCon = 0;

                // Count only those dates falling in the current year
                foreach (var item in maternityworkingdays)
                {
                    if (Convert.ToDateTime(item.date).Year == year)
                    {
                        maternityworkingdays.Add(item); // NOTE: adds into same list—likely redundant
                    }
                }

                // Total maternity leave count = previously + current
                maternityCount = mCon + Convert.ToDouble(eng_leave_master.NoOfDays);

                // Reject if it exceeds policy allowance
                if (maternityCount > actualleaveMaternity)
                {
                    return getFailedOperation("MaternityLimitExceeded");
                }

                // Optional: If you need to show remaining leaves, uncomment below
                // eng_leave_master.RemainingLeaves = (decimal)(actualleaveMaternity - maternityCount);
                // if (eng_leave_master.RemainingLeaves < 0)
                // {
                //     return getFailedOperation("NoMLRemaining");
                // }
            }

            // Final check on any leave type for negative balance
            if (eng_leave_master.RemainingLeaves < 0)
            {
                return getFailedOperation("LimitExceed");
            }

            // Save the leave application to the database
            var result = supplierService.SaveLeave(eng_leave_master);

            // Fetch employee full name by ID
            var empname = employeeService.getAllEmployees()
                .Where(a => a.UserID == eng_leave_master.EmpID)
                .Select(a => a.FullName)
                .SingleOrDefault();

            // Get the reporting manager's user ID from the leave master
            var repmanager = eng_leave_master.ManagerID;

            // Get manager's email address
            var repmngr = employeeService.getAllEmployees()
                .Where(a => a.UserID == repmanager)
                .Select(a => a.eng_address_master.Email)
                .SingleOrDefault();

            // Fetch manager's name for email greeting (note: could be FullName instead of ReportManager)
            var repmngrname = employeeService.getAllEmployees()
                .Where(a => a.UserID == repmanager)
                .Select(a => a.ReportManager)
                .SingleOrDefault();

            // Fetch leave type name from leave settings
            var levtype = supplierService.getAllLeaveSettings()
                .Where(a => a.LeaveId == eng_leave_master.LeaveId)
                .Select(a => a.LeaveName)
                .SingleOrDefault();

            logger.Info("trace10:");

            // If leave was successfully saved
            if (result > 0)
            {
                logger.Info("trace11:");

                // Email subject and recipient
                var sub = "Leave Application ";
                var to = repmngr;

                // Static system sender name
                var cpy = "Smart Timesheet System Admin";

                // Format today's date
                string date = DateTime.Now.ToString("dd-MM-yyyy");

                // Construct HTML email body
                var body = "";
                body += "<div>Hi " + repmngrname + ", </div><br>";
                body += "<div> " + empname + " has requested for Leave Approval.</div><br>";
                body += "<div>How many Days :" + eng_leave_master.NoOfDays + "</div>";
                body += "<div>Date :" + date + "</div>";
                body += "<div>Leave Type :" + levtype + "</div><br><br>";
                body += "<div>Please login to your account to know more details about the leave application.</div><br><br>";
                body += "<div>Thanks & Regards,</div>";
                body += cpy + "<br><br>";
                body += " **Please don't reply to this email and this is auto generated email from system.** ";

                // Send email notification
                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                // Return success response to UI
                return getSuccessfulOperation();
            }
            else
            {
                // Return failure if save operation failed
                return getFailedOperation();
            }




        }
        // Controller action for displaying the leave approval page
        public ActionResult LeaveApprove(int? id)
        {
            // Check if the ID is not provided in the request
            if (id == null)
            {
                // Return HTTP 400 Bad Request if ID is missing
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Fetch the leave record from the database using the provided ID
            eng_leave_master eng_leave_master = db.eng_leave_master.Find(id);

            // If no record is found for the given ID, return HTTP 404 Not Found
            if (eng_leave_master == null)
            {
                return HttpNotFound();
            }

            // Return the leave record to the approval view
            return View(eng_leave_master);
        }



        // POST: Supplier/Delete/5
        // POST method for confirming leave approval
        [HttpPost, ActionName("LeaveApprove")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director, SecurityRoles.ReportingManager)]
        public ActionResult LeaveApproveConfirmed(int id)
        {
            var leaveRec = supplierService.getAllLeaveMaster().FirstOrDefault(a => a.LeaveMasId == id);
            if (leaveRec == null)
            {
                return HttpNotFound();
            }
            var targetEmp = employeeService.getEmployee(leaveRec.EmpID);
            if (!AuthorizationService.CanApproveForEmployee(AuthorizationService.GetCurrentContext(), leaveRec.EmpID, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }
            // Create a new leave view model to record approval details
            var eng_leave_master = new LeaveMasViewModel();

            // Set the approval date to current timestamp
            eng_leave_master.ApprovalDate = Convert.ToString(DateTime.Now);

            // Set the ID of the user who approved the leave
            eng_leave_master.ApprovedBy = userServices.getAllUsers()
                .Where(a => a.UserID == AppSession.GetCurrentUserId())
                .Select(a => a.EmpID)
                .FirstOrDefault();

            // Call service to mark the leave as approved
            var result = supplierService.ApproveLeave(id);

            // Get the employee ID for the approved leave
            var empid = supplierService.getAllLeaveMaster()
                .Where(a => a.LeaveMasId == id)
                .Select(a => a.EmpID)
                .SingleOrDefault();

            // Get employee name using employee ID
            var empname = employeeService.getAllEmployees()
                .Where(a => a.UserID == empid)
                .Select(a => a.FullName)
                .SingleOrDefault();

            // Get employee email ID
            var email = employeeService.getAllEmployees()
                .Where(a => a.UserID == empid)
                .Select(a => a.eng_address_master.Email)
                .SingleOrDefault();

            // If leave approved successfully
            if (result > 0)
            {
                logger.Info("trace11:");

                // Initialize subject, recipient, and body of email
                var sub = "";
                var to = "";
                var body = "";

                sub = sub + "Leave Application ";
                var cpy = "Smart Timesheet System Admin";
                to = email;

                // Construct email body content
                body = body + "<div>Hi " + empname + ",</div><br>";
                body = body + "<div> Your Leave has been Approved.</div><br>";
                body = body + "<div>Thanks & Regards,</div>";
                body = body + cpy + "<br><br>";

                // Send notification email
                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                // Return success response
                return getSuccessfulOperation();
            }
            else
            {
                // Return failure response if leave approval failed
                return getFailedOperation();
            }
        }

        // GET method to load the leave rejection page
        public ActionResult LeaveReject(int? id, string remark)
        {
            // If ID is null, return bad request
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Find the leave record by ID from the database
            eng_leave_master eng_leave_master = db.eng_leave_master.Find(id);

            // If no such leave exists, return 404
            if (eng_leave_master == null)
            {
                return HttpNotFound();
            }

            // Return the rejection view with the leave record
            return View(eng_leave_master);
        }



        // POST: LeaveRejectConfirmed
        [HttpPost, ActionName("LeaveReject")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director, SecurityRoles.ReportingManager)]
        public ActionResult LeaveRejectConfirmed(int id, string remark)
        {
            var leaveRec = supplierService.getAllLeaveMaster().FirstOrDefault(a => a.LeaveMasId == id);
            if (leaveRec == null)
            {
                return HttpNotFound();
            }
            var targetEmp = employeeService.getEmployee(leaveRec.EmpID);
            if (!AuthorizationService.CanApproveForEmployee(AuthorizationService.GetCurrentContext(), leaveRec.EmpID, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }
            // Create a new leave master view model
            var eng_leave_master = new LeaveMasViewModel();

            // Call service to reject leave with given ID and remark
            var result = supplierService.RejectLeave(id, remark);

            // Get employee ID based on leave ID
            var empid = supplierService.getAllLeaveMaster().Where(a => a.LeaveMasId == id).Select(a => a.EmpID).SingleOrDefault();

            // Get employee name and email
            var empname = employeeService.getAllEmployees().Where(a => a.UserID == empid).Select(a => a.FullName).SingleOrDefault();
            var email = employeeService.getAllEmployees().Where(a => a.UserID == empid).Select(a => a.eng_address_master.Email).SingleOrDefault();

            // If rejection succeeded
            if (result > 0)
            {
                logger.Info("trace11:");

                var sub = ""; // email subject
                var to = "";  // recipient email
                var body = ""; // email body

                sub = sub + "Leave Application ";
                var cpy = "Smart Timesheet System Admin";

                to = "email"; // ⚠️ NOTE: This line should probably be: `to = email;`

                // Build the email content
                body = body + "<div>Hi " + empname + ",</div><br>";
                body = body + "<div> Your Leave has been Rejected.</div><br>";
                body = body + "<div>Thanks & Regards,</div>";
                body = body + cpy + "<br><br>";

                // Send email
                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }


        #endregion
        public ActionResult IndexMenu(int proid)
        {
            // Initialize permission list
            var permissions = new List<ProjectPermissionViewModel>();

            // Fetch permissions for the selected project
            if (proid > 0)
            {
                permissions = supplierService.getAllPermissions().Where(a => a.ProjectID == proid).ToList();
            }

            // Fetch all active projects except the one with ID = 1
            var gname = supplierService.getAllProjects().Where(a => a.IsActive == 1 && a.ProjectId != 1).ToList();

            // Insert default "Select" option at the top
            gname.Insert(0, new ProjectNewViewModel() { ProjectId = 0, ProjectName = "Select" });

            // Bind project list to dropdown
            ViewBag.ProjectId = new SelectList(gname, "ProjectId", "ProjectName", proid);

            // Fetch all active employees excluding specific groups (1023, 1, 5)
            var module = employeeService.getAllEmployees().Where(a => a.IsActive == 1 && a.GroupID != 1023 && a.GroupID != 1 && a.GroupID != 5).ToList();

            // Prepare employee dropdown list
            List<SelectListItem> names = new List<SelectListItem>();
            foreach (var cnt in module)
            {
                names.Add(new SelectListItem { Text = cnt.FullName, Value = cnt.UserID.ToString() });
            }

            // Bind employee list to dropdown
            ViewBag.EmployeeList = names;

            // Return the permission list to the view
            return View(permissions);
        }

        [HttpPost]
        public ActionResult CreateMenu(int projectid, List<int> EmployeeList)
        {
            // Call service to create menu permissions for selected employees under the given project
            var result = supplierService.CreateMenu(projectid, EmployeeList);

            // Return success if operation succeeded
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation(); // Otherwise, return failure response
            }
        }


        public ActionResult TimeIndex()
        {
            try
            {
                var userid = AppSession.GetCurrentUserId();
                var groupid = AppSession.GetCurrentUserGroup();
                var actualempid = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
                var TimeCard = supplierService.getAllTimeEntry(actualempid, groupid).ToList();

                var timecard = new List<TimeEntryMasterViewModel>();
                var i = 0;

                foreach (TimeEntryMasterViewModel item in TimeCard)
                {

                    timecard.Insert(i, new TimeEntryMasterViewModel()
                    {
                        EmpID = item.EmpID,
                        Status = item.Status,
                        TEMasterID = item.TEMasterID,
                        TimeEntryCode = item.TimeEntryCode,
                        EmployeeName = employeeService.getAllEmployees().Where(a => a.UserID == item.EmpID).Select(a => a.FullName).SingleOrDefault(),
                        TotalWorkingHour = item.TotalWorkingHour,
                        ClientID = clientService.getAllClients().Where(a => a.ClientID == (employeeService.getAllEmployees().Where(b => b.UserID == item.EmpID).Select(b => b.ClientID).SingleOrDefault())).Select(a => a.Company_Name).SingleOrDefault(),
                        TotalLeaveHour = item.TotalLeaveHour,
                        Month = item.Month,
                        SubmittedDate = item.SubmittedDate,
                        ApprovalDate = item.ApprovalDate,
                        RejectedDate = item.RejectedDate,
                        RejectedRemarks = item.RejectedRemarks
                    }
                        );

                    i += 1;

                }
                ViewBag.userid = actualempid;
                return View(timecard);
            }
            catch (Exception ex)
            {
                ExceptionHelper.LogExceptionToDB("SupplierController", "TimeIndex", ex);
                return RedirectToAction("Dashboard", "Home");
            }
        }

        public ActionResult CreateTimeEntry()
        {


            var approvers = userServices.getAllUsers().Where(a => a.IsActive == 1 && a.GroupID == 2).ToList();
            ViewBag.ApprovedBy = new SelectList(approvers, "UserID", "DisplayName");

            var project = supplierService.getAllProjects().Where(a => a.IsActive == 1).ToList();
            ViewBag.ProjectID = new SelectList(project, "ProjectID", "ProjectName");
            var leave = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).ToList();
            ViewBag.LeaveID = new SelectList(leave, "LeaveID", "LeaveName", "--Select--");



            TimeEntrySubmitViewModel timeEntry = new TimeEntrySubmitViewModel();


            return View(timeEntry);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateTimeEntry(TimeEntrySubmitViewModel eng_time_entry_submit)
        {

            //if (ModelState.IsValid)
            //{
            if (!string.IsNullOrEmpty(eng_time_entry_submit.SubmittedDate))
                eng_time_entry_submit.SubmittedDate = DateTime.ParseExact(eng_time_entry_submit.SubmittedDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_time_entry_submit.ApprovedDate))
                eng_time_entry_submit.ApprovedDate = DateTime.ParseExact(eng_time_entry_submit.ApprovedDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");



            if (!string.IsNullOrEmpty(eng_time_entry_submit.WorkStartTime))
                eng_time_entry_submit.WorkStartTime =
                  DateTime.ParseExact(eng_time_entry_submit.WorkStartTime, "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture).ToString("HH:mm");

            if (!string.IsNullOrEmpty(eng_time_entry_submit.WorkEndTime))
                eng_time_entry_submit.WorkEndTime =
                  DateTime.ParseExact(eng_time_entry_submit.WorkEndTime, "yyyy/MM/dd HH:mm", CultureInfo.InvariantCulture).ToString("HH:mm");

            eng_time_entry_submit.ProjectName = eng_time_entry_submit.ProjectId;
            eng_time_entry_submit.Leave = eng_time_entry_submit.LeaveId;


            eng_time_entry_submit.SubmittedBy = AppSession.GetCurrentUserId();
            eng_time_entry_submit.Status = 0;
            //var User= AppSession.GetCurrentUserId();
            //var TM = userServices.getUser(User ?? default(int));
            eng_time_entry_submit.Employee = AppSession.GetCurrentUserId();
            var result = supplierService.CreateTimeEntrySubmit(eng_time_entry_submit);
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }

        }

        public ActionResult EditTimeEntrySubmit(int? id)
        {

            if (id == null)
            {

                return getFailedOperation();
            }

            var TM = supplierService.getTimeEntrySubmit(id ?? default(int));
            if (TM == null)
            {
                return getFailedOperation();
            }


            var approvers = userServices.getAllUsers().Where(a => a.IsActive == 1 && a.GroupID == 2).ToList();
            ViewBag.ApprovedBy = new SelectList(approvers, "UserID", "DisplayName", TM.ApprovedBy);

            var project = supplierService.getAllProjects().Where(a => a.IsActive == 1).ToList();
            ViewBag.ProjectID = new SelectList(project, "ProjectID", "ProjectName", TM.ProjectName);
            var leave = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).ToList();
            ViewBag.LeaveID = new SelectList(leave, "LeaveID", "LeaveName", TM.Leave);



            return View(TM);



        }

        // POST: Claim/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult EditTimeEntrySubmit(ClaimViewModel eng_claim)
        //{
        //    if (ModelState.IsValid)
        //    {

        //        foreach (var desc in eng_claim.eng_claim_description)
        //        {
        //            desc.ClaimID = eng_claim.ClaimID;
        //            desc.RecpDate = DateTime.ParseExact(desc.RecpDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
        //        }


        //        string halfPath = "/images/ClaimFiles/" + AppSession.GetCurrentUserId() + "/";

        //        if (AppSession.GetCurrentUserGroup() == 3)
        //        {
        //            eng_claim.Status = 0;
        //        }
        //        var result = claimService.SaveClaim(eng_claim, Path.Combine(Server.MapPath("~/images/ClaimFiles/" + AppSession.GetCurrentUserId() + "/")), halfPath);
        //        if (result > 0)
        //            return getSuccessfulOperation();
        //        else
        //            return getFailedOperation();
        //    }

        //    return View(eng_claim);
        //}

        [HttpPost, ActionName("ApproveOrRejectTimeEntry")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director, SecurityRoles.ReportingManager)]
        public ActionResult ApproveOrRejectTimeEntry(int id, string remarks, int flag)
        {
            var TM = supplierService.getTimeEntrySubmit(id);
            if (TM == null)
            {
                return HttpNotFound();
            }
            int teEmpId = TM.Employee ?? TM.SubmittedBy ?? TM.UserId;
            var targetEmp = employeeService.getEmployee(teEmpId);
            if (!AuthorizationService.CanApproveForEmployee(AuthorizationService.GetCurrentContext(), teEmpId, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            if (flag == 1)
            {
                TM.ApprovalRemarks = remarks;
                TM.ApprovedBy = AppSession.GetCurrentUserId();
                //claim.ApprovedDate = DateTime.Now;
                TM.ApprovedDate = DateTime.Now.ToString("MM/dd/yyyy");
                TM.Status = 1;


            }

            if (flag == 2)
            {
                TM.RejectedRemarks = remarks;
                TM.ApprovedBy = AppSession.GetCurrentUserId();
                //claim.ApprovedDate = DateTime.Now;;
                TM.ApprovedDate = DateTime.Now.ToString("MM/dd/yyyy");
                TM.Status = 2;

            }
            var result = supplierService.ApproveRejectTimeEntrySubmit(TM);

            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }


        }

        public ActionResult TimeEntryApprove(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            eng_time_entry_master eng_time_entry_master = db.eng_time_entry_master.Find(id);
            if (eng_time_entry_master == null)
            {
                return HttpNotFound();
            }
            return View(eng_time_entry_master);
        }

        // POST: Supplier/Delete/5
        [HttpPost, ActionName("TimeEntryApprove")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director, SecurityRoles.ReportingManager)]
        public ActionResult TimeEntryApproveConfirmed(int id)
        {
            var teRec = supplierService.getAllTimeEntries().FirstOrDefault(a => a.TEMasterID == id);
            if (teRec == null)
            {
                return HttpNotFound();
            }
            var targetEmp = employeeService.getEmployee(teRec.EmpID);
            if (!AuthorizationService.CanApproveForEmployee(AuthorizationService.GetCurrentContext(), teRec.EmpID, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            var result = supplierService.ApproveTimeEntry(id);

            var empid = supplierService.getAllTimeEntries().Where(a => a.TEMasterID == id).Select(a => a.EmpID).SingleOrDefault();
            var empname = employeeService.getAllEmployees().Where(a => a.UserID == empid).Select(a => a.FullName).SingleOrDefault();
            var email = employeeService.getAllEmployees().Where(a => a.UserID == empid).Select(a => a.eng_address_master.Email).SingleOrDefault();
            if (result > 0)
            {
                logger.Info("trace11:");
                var sub = "";
                var to = "";
                //var cc = "";
                var body = "";
                sub = sub + "TimeSheet Submission ";
                var cpy = "Smart Timesheet System Admin";
                to = email;


                body = body + "<div>Hi " + empname + ",</div><br>";
                body = body + "<div> Your TimeSheet has been Approved.</div><br>";

                body = body + "<div>Thanks & Regards,</div>";
                body = body + cpy + "<br><br>";
                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }
        public ActionResult TimeEntryReject(int? id, string remark)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            eng_time_entry_master eng_time_entry_master = db.eng_time_entry_master.Find(id);
            if (eng_time_entry_master == null)
            {
                return HttpNotFound();
            }
            return View(eng_time_entry_master);
        }

        // POST: Supplier/Delete/5
        [HttpPost, ActionName("TimeEntryReject")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director, SecurityRoles.ReportingManager)]
        public ActionResult TimeEntryRejectConfirmed(int id, string remark)
        {
            var teRec = supplierService.getAllTimeEntries().FirstOrDefault(a => a.TEMasterID == id);
            if (teRec == null)
            {
                return HttpNotFound();
            }
            var targetEmp = employeeService.getEmployee(teRec.EmpID);
            if (!AuthorizationService.CanApproveForEmployee(AuthorizationService.GetCurrentContext(), teRec.EmpID, targetEmp != null ? targetEmp.Report_Manager : (int?)null))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            var result = supplierService.RejectTimeEntry(id, remark);
            var empid = supplierService.getAllTimeEntries().Where(a => a.TEMasterID == id).Select(a => a.EmpID).SingleOrDefault();
            var empname = employeeService.getAllEmployees().Where(a => a.UserID == empid).Select(a => a.FullName).SingleOrDefault();
            var email = employeeService.getAllEmployees().Where(a => a.UserID == empid).Select(a => a.eng_address_master.Email).SingleOrDefault();
            if (result > 0)
            {
                logger.Info("trace11:");
                var sub = "";
                var to = "";
                //var cc = "";
                var body = "";
                sub = sub + "TimeSheet Submission ";
                var cpy = "Smart Timesheet System Admin";
                to = email;


                body = body + "<div>Hi " + empname + ",</div><br>";
                body = body + "<div> Your TimeSheet has been Rejected.</div><br>";

                body = body + "<div>Thanks & Regards,</div>";
                body = body + cpy + "<br><br>";

                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }

        public ActionResult TimeEntryDetails(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var TM = supplierService.getTimeEntry(id ?? default(int));

            var tevm = new TimeEntryMasterViewModel();
            DateTime mont = Convert.ToDateTime(TM.Month);
            var tevmnew = supplierService.getTEMaster(TM.EmpID, mont);

            var tegvm = new List<TimeEntryGridViewModel>();

            var PIDs = supplierService.getAllProjectIDs().Where(a => a.EmployeeID == TM.EmpID).ToList();

            PIDs.Insert(PIDs.Count(), new PEMappingViewModel() { ProjectID = 1 });

            var LVs = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).ToList();
            if (tevmnew == null)
            {
                foreach (var prj in PIDs)
                {
                    var prjname = supplierService.getProject(prj.ProjectID ?? default(int)).ProjectName;
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = prj.ProjectID ?? default(int);
                    newTEGVM.ProjectName = prjname;
                    tegvm.Add(newTEGVM);
                }


                foreach (var lv in LVs)
                {
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = 900000 + lv.LeaveId;
                    newTEGVM.ProjectName = lv.LeaveName;
                    tegvm.Add(newTEGVM);
                }

            }
            else
            {
                foreach (var prj in PIDs)
                {
                    var prjname = supplierService.getProject(prj.ProjectID ?? default(int)).ProjectName;
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = prj.ProjectID ?? default(int);
                    newTEGVM.ProjectName = prjname;

                    var exTEGVM = tevmnew.tegridvm.Where(a => a.ProjectID == newTEGVM.ProjectID && a.TEMasterID == tevmnew.TEMasterID).FirstOrDefault();
                    if (exTEGVM != null)
                    {
                        newTEGVM.TEGridID = exTEGVM.TEGridID;
                        newTEGVM.TEMasterID = exTEGVM.TEMasterID;

                        newTEGVM.Day1 = exTEGVM.Day1;
                        newTEGVM.Day2 = exTEGVM.Day2;
                        newTEGVM.Day3 = exTEGVM.Day3;
                        newTEGVM.Day4 = exTEGVM.Day4;
                        newTEGVM.Day5 = exTEGVM.Day5;
                        newTEGVM.Day6 = exTEGVM.Day6;
                        newTEGVM.Day7 = exTEGVM.Day7;
                        newTEGVM.Day8 = exTEGVM.Day8;
                        newTEGVM.Day9 = exTEGVM.Day9;
                        newTEGVM.Day10 = exTEGVM.Day10;

                        newTEGVM.Day11 = exTEGVM.Day11;
                        newTEGVM.Day12 = exTEGVM.Day12;
                        newTEGVM.Day13 = exTEGVM.Day13;
                        newTEGVM.Day14 = exTEGVM.Day14;
                        newTEGVM.Day15 = exTEGVM.Day15;
                        newTEGVM.Day16 = exTEGVM.Day16;
                        newTEGVM.Day17 = exTEGVM.Day17;
                        newTEGVM.Day18 = exTEGVM.Day18;
                        newTEGVM.Day19 = exTEGVM.Day19;
                        newTEGVM.Day20 = exTEGVM.Day20;

                        newTEGVM.Day21 = exTEGVM.Day21;
                        newTEGVM.Day22 = exTEGVM.Day22;
                        newTEGVM.Day23 = exTEGVM.Day23;
                        newTEGVM.Day24 = exTEGVM.Day24;
                        newTEGVM.Day25 = exTEGVM.Day25;
                        newTEGVM.Day26 = exTEGVM.Day26;
                        newTEGVM.Day27 = exTEGVM.Day27;
                        newTEGVM.Day28 = exTEGVM.Day28;
                        newTEGVM.Day29 = exTEGVM.Day29;
                        newTEGVM.Day30 = exTEGVM.Day30;
                        newTEGVM.Day31 = exTEGVM.Day31;
                    }

                    tegvm.Add(newTEGVM);
                }

                foreach (var lv in LVs)
                {
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = 900000 + lv.LeaveId;
                    newTEGVM.ProjectName = lv.LeaveName;

                    var exTEGVM = tevmnew.tegridvm.Where(a => a.ProjectID == newTEGVM.ProjectID && a.TEMasterID == tevmnew.TEMasterID).FirstOrDefault();
                    if (exTEGVM != null)
                    {
                        newTEGVM.TEGridID = exTEGVM.TEGridID;
                        newTEGVM.TEMasterID = exTEGVM.TEMasterID;

                        newTEGVM.Day1 = exTEGVM.Day1;
                        newTEGVM.Day2 = exTEGVM.Day2;
                        newTEGVM.Day3 = exTEGVM.Day3;
                        newTEGVM.Day4 = exTEGVM.Day4;
                        newTEGVM.Day5 = exTEGVM.Day5;
                        newTEGVM.Day6 = exTEGVM.Day6;
                        newTEGVM.Day7 = exTEGVM.Day7;
                        newTEGVM.Day8 = exTEGVM.Day8;
                        newTEGVM.Day9 = exTEGVM.Day9;
                        newTEGVM.Day10 = exTEGVM.Day10;

                        newTEGVM.Day11 = exTEGVM.Day11;
                        newTEGVM.Day12 = exTEGVM.Day12;
                        newTEGVM.Day13 = exTEGVM.Day13;
                        newTEGVM.Day14 = exTEGVM.Day14;
                        newTEGVM.Day15 = exTEGVM.Day15;
                        newTEGVM.Day16 = exTEGVM.Day16;
                        newTEGVM.Day17 = exTEGVM.Day17;
                        newTEGVM.Day18 = exTEGVM.Day18;
                        newTEGVM.Day19 = exTEGVM.Day19;
                        newTEGVM.Day20 = exTEGVM.Day20;

                        newTEGVM.Day21 = exTEGVM.Day21;
                        newTEGVM.Day22 = exTEGVM.Day22;
                        newTEGVM.Day23 = exTEGVM.Day23;
                        newTEGVM.Day24 = exTEGVM.Day24;
                        newTEGVM.Day25 = exTEGVM.Day25;
                        newTEGVM.Day26 = exTEGVM.Day26;
                        newTEGVM.Day27 = exTEGVM.Day27;
                        newTEGVM.Day28 = exTEGVM.Day28;
                        newTEGVM.Day29 = exTEGVM.Day29;
                        newTEGVM.Day30 = exTEGVM.Day30;
                        newTEGVM.Day31 = exTEGVM.Day31;
                    }

                    tegvm.Add(newTEGVM);
                }


                tevmnew.tegridvm = tegvm;

            }


            var EmpDetails = employeeService.getAllEmployees().Where(a => a.UserID == TM.EmpID).ToList();


            tevm.tegridvm = tegvm;



            ViewBag.FirstName = EmpDetails[0].FirstName;
            ViewBag.designation = supplierService.getAllGroups().Where(a => a.GroupID == EmpDetails[0].GroupID).Select(a => a.GroupName).FirstOrDefault();
            ViewBag.rep_manager = EmpDetails[0].ReportManager;


            if (tevmnew == null)
            {
                DateTime mont1 = Convert.ToDateTime(tevmnew.Month);
                String mn = mont1.Month.ToString();
                String yy = mont1.Year.ToString();
                ViewBag.month = Convert.ToInt16(mn);
                ViewBag.year = Convert.ToInt16(yy);
                return View(tevm);
            }
            else
            {
                DateTime mont1 = Convert.ToDateTime(tevmnew.Month);
                String mn = mont1.Month.ToString();
                String yy = mont1.Year.ToString();
                ViewBag.month = Convert.ToInt16(mn);
                ViewBag.year = Convert.ToInt16(yy);

                return View(tevmnew);
            }

        }
        public ActionResult EditTimeEntry(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var TM = supplierService.getTimeEntry(id ?? default(int));
            var tevm = new TimeEntryMasterViewModel();
            List<LeaveMasViewModel> returndays = new List<LeaveMasViewModel>();
            decimal leave = Convert.ToDecimal(0.0);
            DateTime mDate = DateTime.Parse(TM.Month);
            DateTime mont = Convert.ToDateTime(TM.Month);
            var index = 0;
            int leaveday = 0;
            var dates = supplierService.getAllHoliday().Where(a => a.IsActive == 1).ToList();
            var leavetype = new List<int>();
            leavetype = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).Select(a => a.LeaveId).ToList();
            foreach (HolidayMasterViewModel day in dates)
            {
                DateTime sDate = DateTime.Parse(day.Date);

                if (mont.Month == sDate.Month && mont.Year == sDate.Year)
                {
                    returndays.Insert(index, new LeaveMasViewModel() { date = sDate.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = day.Description });

                    index++;
                }
            }
            var index1 = returndays.Count();
            var first = new DateTime(mont.Year, mont.Month, 1);
            for (int i = 0; i <= DateTime.DaysInMonth(mont.Year, mont.Month); i++)
            {
                var nextDay = first.AddDays(i);
                if (nextDay.DayOfWeek == DayOfWeek.Saturday || nextDay.DayOfWeek == DayOfWeek.Sunday)
                {
                    var dayinholiday = 0;
                    for (var j = 0; j < index1; j++)
                    {
                        if (returndays[j].date != nextDay.Day.ToString())
                        {
                            dayinholiday++;
                        }
                    }
                    if (dayinholiday == returndays.Count() && nextDay.Month == mont.Month && nextDay.Year == mont.Year)
                    {

                        returndays.Insert(index1, new LeaveMasViewModel() { date = nextDay.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "" });

                        index1++;
                    }

                }
            }
            tevm.Returndays = returndays;
            leaveday = returndays.Count();


            var Alreadytaken = supplierService.getAllLeaveMaster().Where(a => a.EmpID == TM.EmpID).ToList();

            foreach (LeaveMasViewModel item in Alreadytaken)
            {
                DateTime FromDate = DateTime.Parse(item.FromDate);

                DateTime ToDate = DateTime.Parse(item.ToDate);
                var index2 = returndays.Count();
                for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                {
                    var dayinholidayorweekend = 0;
                    for (var i = 0; i < index2; i++)
                    {
                        if (returndays[i].date != dx.Day.ToString())
                        {
                            dayinholidayorweekend++;
                        }
                    }
                    if (dayinholidayorweekend == returndays.Count() && dx.Month == mont.Month)
                    {
                        if (item.HalfDay == "True")
                        {
                            returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "True", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
                            leave = leave + Convert.ToDecimal(0.5);

                        }
                        else
                        {
                            returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "False", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
                            leave = leave + 1;

                        }
                        index2++;

                    }
                }

            }



            var tevmnew = supplierService.getTEMaster(TM.EmpID, mont);

            var tegvm = new List<TimeEntryGridViewModel>();

            var PIDs = supplierService.getAllProjectIDs().Where(a => a.EmployeeID == TM.EmpID).ToList();
            PIDs.Insert(PIDs.Count(), new PEMappingViewModel() { ProjectID = 1 });
            var LVs = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).ToList();
            if (tevmnew == null)
            {
                foreach (var prj in PIDs)
                {
                    var prjname = supplierService.getProject(prj.ProjectID ?? default(int)).ProjectName;
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = prj.ProjectID ?? default(int);
                    newTEGVM.ProjectName = prjname;
                    tegvm.Add(newTEGVM);
                }

                foreach (var lv in LVs)
                {
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = 900000 + lv.LeaveId;
                    newTEGVM.ProjectName = lv.LeaveName;
                    tegvm.Add(newTEGVM);
                }

            }
            else
            {
                foreach (var prj in PIDs)
                {
                    var prjname = supplierService.getProject(prj.ProjectID ?? default(int)).ProjectName;
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = prj.ProjectID ?? default(int);
                    newTEGVM.ProjectName = prjname;

                    var exTEGVM = tevmnew.tegridvm.Where(a => a.ProjectID == newTEGVM.ProjectID && a.TEMasterID == tevmnew.TEMasterID).FirstOrDefault();
                    if (exTEGVM != null)
                    {
                        newTEGVM.TEGridID = exTEGVM.TEGridID;
                        newTEGVM.TEMasterID = exTEGVM.TEMasterID;

                        newTEGVM.Day1 = exTEGVM.Day1;
                        newTEGVM.Day2 = exTEGVM.Day2;
                        newTEGVM.Day3 = exTEGVM.Day3;
                        newTEGVM.Day4 = exTEGVM.Day4;
                        newTEGVM.Day5 = exTEGVM.Day5;
                        newTEGVM.Day6 = exTEGVM.Day6;
                        newTEGVM.Day7 = exTEGVM.Day7;
                        newTEGVM.Day8 = exTEGVM.Day8;
                        newTEGVM.Day9 = exTEGVM.Day9;
                        newTEGVM.Day10 = exTEGVM.Day10;

                        newTEGVM.Day11 = exTEGVM.Day11;
                        newTEGVM.Day12 = exTEGVM.Day12;
                        newTEGVM.Day13 = exTEGVM.Day13;
                        newTEGVM.Day14 = exTEGVM.Day14;
                        newTEGVM.Day15 = exTEGVM.Day15;
                        newTEGVM.Day16 = exTEGVM.Day16;
                        newTEGVM.Day17 = exTEGVM.Day17;
                        newTEGVM.Day18 = exTEGVM.Day18;
                        newTEGVM.Day19 = exTEGVM.Day19;
                        newTEGVM.Day20 = exTEGVM.Day20;

                        newTEGVM.Day21 = exTEGVM.Day21;
                        newTEGVM.Day22 = exTEGVM.Day22;
                        newTEGVM.Day23 = exTEGVM.Day23;
                        newTEGVM.Day24 = exTEGVM.Day24;
                        newTEGVM.Day25 = exTEGVM.Day25;
                        newTEGVM.Day26 = exTEGVM.Day26;
                        newTEGVM.Day27 = exTEGVM.Day27;
                        newTEGVM.Day28 = exTEGVM.Day28;
                        newTEGVM.Day29 = exTEGVM.Day29;
                        newTEGVM.Day30 = exTEGVM.Day30;
                        newTEGVM.Day31 = exTEGVM.Day31;
                    }

                    tegvm.Add(newTEGVM);
                }

                foreach (var lv in LVs)
                {
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = 900000 + lv.LeaveId;
                    newTEGVM.ProjectName = lv.LeaveName;

                    var exTEGVM = tevmnew.tegridvm.Where(a => a.ProjectID == newTEGVM.ProjectID && a.TEMasterID == tevmnew.TEMasterID).FirstOrDefault();
                    if (exTEGVM != null)
                    {
                        newTEGVM.TEGridID = exTEGVM.TEGridID;
                        newTEGVM.TEMasterID = exTEGVM.TEMasterID;

                        newTEGVM.Day1 = exTEGVM.Day1;
                        newTEGVM.Day2 = exTEGVM.Day2;
                        newTEGVM.Day3 = exTEGVM.Day3;
                        newTEGVM.Day4 = exTEGVM.Day4;
                        newTEGVM.Day5 = exTEGVM.Day5;
                        newTEGVM.Day6 = exTEGVM.Day6;
                        newTEGVM.Day7 = exTEGVM.Day7;
                        newTEGVM.Day8 = exTEGVM.Day8;
                        newTEGVM.Day9 = exTEGVM.Day9;
                        newTEGVM.Day10 = exTEGVM.Day10;

                        newTEGVM.Day11 = exTEGVM.Day11;
                        newTEGVM.Day12 = exTEGVM.Day12;
                        newTEGVM.Day13 = exTEGVM.Day13;
                        newTEGVM.Day14 = exTEGVM.Day14;
                        newTEGVM.Day15 = exTEGVM.Day15;
                        newTEGVM.Day16 = exTEGVM.Day16;
                        newTEGVM.Day17 = exTEGVM.Day17;
                        newTEGVM.Day18 = exTEGVM.Day18;
                        newTEGVM.Day19 = exTEGVM.Day19;
                        newTEGVM.Day20 = exTEGVM.Day20;

                        newTEGVM.Day21 = exTEGVM.Day21;
                        newTEGVM.Day22 = exTEGVM.Day22;
                        newTEGVM.Day23 = exTEGVM.Day23;
                        newTEGVM.Day24 = exTEGVM.Day24;
                        newTEGVM.Day25 = exTEGVM.Day25;
                        newTEGVM.Day26 = exTEGVM.Day26;
                        newTEGVM.Day27 = exTEGVM.Day27;
                        newTEGVM.Day28 = exTEGVM.Day28;
                        newTEGVM.Day29 = exTEGVM.Day29;
                        newTEGVM.Day30 = exTEGVM.Day30;
                        newTEGVM.Day31 = exTEGVM.Day31;
                    }

                    tegvm.Add(newTEGVM);
                }


                tevmnew.tegridvm = tegvm;

            }


            var EmpDetails = employeeService.getAllEmployees().Where(a => a.UserID == TM.EmpID).ToList();


            tevm.tegridvm = tegvm;



            ViewBag.FirstName = EmpDetails[0].FirstName;
            ViewBag.designation = supplierService.getAllGroups().Where(a => a.GroupID == EmpDetails[0].GroupID).Select(a => a.GroupName).FirstOrDefault();
            ViewBag.rep_manager = EmpDetails[0].ReportManager;


            if (tevmnew == null)
            {
                DateTime mont1 = Convert.ToDateTime(tevmnew.Month);
                String mn = mont1.Month.ToString();
                String yy = mont1.Year.ToString();
                ViewBag.month = Convert.ToInt16(mn);
                ViewBag.year = Convert.ToInt16(yy);
                tevm.LeaveDaysOfMonth = leaveday;

                tevm.WorkingDaysOfMonth = DateTime.DaysInMonth(mont.Year, mont.Month) - tevm.LeaveDaysOfMonth;
                tevm.LeaveDaysOfMonth = leave;
                tevm.Returndays = returndays;
                tevm.LeaveIds = leavetype;

                return View(tevm);
            }
            else
            {
                DateTime mont1 = Convert.ToDateTime(tevmnew.Month);
                String mn = mont1.Month.ToString();
                String yy = mont1.Year.ToString();
                ViewBag.month = Convert.ToInt16(mn);
                ViewBag.year = Convert.ToInt16(yy);
                tevmnew.LeaveDaysOfMonth = leaveday;
                tevmnew.Returndays = returndays;

                tevmnew.WorkingDaysOfMonth = DateTime.DaysInMonth(mont.Year, mont.Month) - tevmnew.LeaveDaysOfMonth;
                tevmnew.LeaveDaysOfMonth = leave;
                tevmnew.LeaveIds = leavetype;

                return View(tevmnew);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TimeEntryEdit(TimeEntrySubmitViewModel eng_time_entry_submit)
        {
            //if (ModelState.IsValid)
            //{


            if (!string.IsNullOrEmpty(eng_time_entry_submit.SubmittedDate))
                eng_time_entry_submit.SubmittedDate = DateTime.ParseExact(eng_time_entry_submit.SubmittedDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            if (!string.IsNullOrEmpty(eng_time_entry_submit.ApprovedDate))
                eng_time_entry_submit.ApprovedDate = DateTime.ParseExact(eng_time_entry_submit.ApprovedDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");



            if (!string.IsNullOrEmpty(eng_time_entry_submit.WorkStartTime))
                eng_time_entry_submit.WorkStartTime =
                  DateTime.ParseExact(eng_time_entry_submit.WorkStartTime, "HH:mm", CultureInfo.InvariantCulture).ToString("HH:mm");

            if (!string.IsNullOrEmpty(eng_time_entry_submit.WorkEndTime))
                eng_time_entry_submit.WorkEndTime =
                  DateTime.ParseExact(eng_time_entry_submit.WorkEndTime, "HH:mm", CultureInfo.InvariantCulture).ToString("HH:mm");


            eng_time_entry_submit.ProjectName = eng_time_entry_submit.ProjectId;
            eng_time_entry_submit.Leave = eng_time_entry_submit.LeaveId;


            eng_time_entry_submit.SubmittedBy = AppSession.GetCurrentUserId();
            eng_time_entry_submit.Status = 0;


            var result = supplierService.SaveTimeEntry(eng_time_entry_submit);
            if (result > 0)
            {

                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }

            //}
            //return View(eng_leave_setting);
        }

        //public ActionResult IndexTENEW(int? monthnum)
        //{
        //    logger.Info("Timesheet trace1");
        //    var tevm = new TimeEntryMasterViewModel();

        //    var empid = AppSession.GetCurrentUserId();
        //    var actualempid = userServices.getAllUsers().Where(a => a.UserID == empid).Select(a => a.EmpID).FirstOrDefault();
        //    var DOB = employeeService.getAllEmployees().Where(a => a.UserID == actualempid).Select(a => a.DoB).FirstOrDefault();
        //    var EmpDetails = employeeService.getAllEmployees().Where(a => a.UserID == actualempid).ToList();

        //    DateTime now = DateTime.Now;
        //    var startDate = new DateTime(now.Year, now.Month, 1);
        //    var endDate = startDate.AddMonths(-1);
        //    var doj = employeeService.getAllEmployees().Where(a => a.UserID == actualempid).Select(a => a.DoJ).SingleOrDefault();
        //    tevm.doj = doj;
        //    var cdt = DateTime.Now;
        //    var ctmonnum = cdt.Month;
        //    var ctyearnum = cdt.Year;



        //    var pvmonnum = cdt.AddMonths(-1).Month;
        //    var pvyearnum = cdt.AddMonths(-1).Year;



        //    var mon = DateTime.Now.ToString("MMM-yyyy");
        //    var mon1 = DateTime.Now.AddMonths(-1).ToString("MMM-yyyy");
        //    List<SelectListItem> monthYear = new List<SelectListItem>();

        //    if ((Convert.ToDateTime(doj).Month == ctmonnum && Convert.ToDateTime(doj).Year == ctyearnum))
        //    {
        //        monthYear.Add(new SelectListItem { Text = "-Select-", Value = "0" });
        //        monthYear.Add(new SelectListItem { Text = mon, Value = "1" });
        //    }
        //    else
        //    {
        //        monthYear.Add(new SelectListItem { Text = "-Select-", Value = "0" });
        //        monthYear.Add(new SelectListItem { Text = mon, Value = "1" });
        //        monthYear.Add(new SelectListItem { Text = mon1, Value = "2" });
        //    }





        //    ViewBag.MonthYear = monthYear;
        //    logger.Info("Timesheet trace2");
        //    DateTime temonth;
        //    temonth = new DateTime(now.Year, now.Month, 1);
        //    List<LeaveMasViewModel> returndays = new List<LeaveMasViewModel>();
        //    decimal leave = 0;
        //    int leaveday = 0;
        //    logger.Info("Timesheet trace3");
        //    if (monthnum == 2)
        //    {
        //        temonth = new DateTime(endDate.Year, endDate.Month, 1);

        //    }
        //    logger.Info("Timesheet trace4");
        //    if (monthnum == 1)
        //    {
        //        var index = 0;
        //        logger.Info("Timesheet trace5");
        //        if (now.Month == Convert.ToDateTime(DOB).Month && now.Day == Convert.ToDateTime(DOB).Day)
        //        {
        //            logger.Info("true");

        //            returndays.Insert(index, new LeaveMasViewModel() { date = Convert.ToDateTime(DOB).Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "Birthday Leave" });
        //            index++;

        //        }
        //        logger.Info("Timesheet trace6");
        //        var dates = supplierService.getAllHoliday().Where(a => a.IsActive == 1 && a.FlexiLeave == "False").ToList();

        //        foreach (HolidayMasterViewModel day in dates)
        //        {
        //            DateTime sDate = DateTime.Parse(day.Date);

        //            if (now.Month == sDate.Month && now.Year == sDate.Year)
        //            {
        //                returndays.Insert(index, new LeaveMasViewModel() { date = sDate.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = day.Description });

        //                index++;
        //            }
        //        }
        //        logger.Info("Timesheet trace8");
        //        var index1 = returndays.Count();
        //        var first = new DateTime(now.Year, now.Month, 1);
        //        for (int i = 0; i <= DateTime.DaysInMonth(now.Year, now.Month); i++)
        //        {
        //            var nextDay = first.AddDays(i);
        //            if (nextDay.DayOfWeek == DayOfWeek.Saturday || nextDay.DayOfWeek == DayOfWeek.Sunday)
        //            {
        //                var dayinholiday = 0;
        //                for (var j = 0; j < index1; j++)


        //                {
        //                    if (returndays[j].date != nextDay.Day.ToString())
        //                    {
        //                        dayinholiday++;
        //                    }
        //                }
        //                if (dayinholiday == returndays.Count() && nextDay.Month == now.Month && nextDay.Year == now.Year)
        //                {

        //                    returndays.Insert(index1, new LeaveMasViewModel() { date = nextDay.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "" });

        //                    index1++;
        //                }

        //            }
        //        }
        //        logger.Info("Timesheet trace9");
        //        tevm.Returndays = returndays;
        //        leaveday = returndays.Count();


        //        var Alreadytaken = supplierService.getAllLeaveMaster().Where(a => a.EmpID == actualempid).ToList();

        //        foreach (LeaveMasViewModel item in Alreadytaken)
        //        {
        //            DateTime FromDate = DateTime.Parse(item.FromDate);

        //            DateTime ToDate = DateTime.Parse(item.ToDate);
        //            var index2 = returndays.Count();
        //            for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
        //            {
        //                var dayinholidayorweekend = 0;
        //                for (var i = 0; i < index2; i++)
        //                {
        //                    if (returndays[i].date != dx.Day.ToString())
        //                    {
        //                        dayinholidayorweekend++;
        //                    }
        //                }
        //                if (dayinholidayorweekend == returndays.Count() && dx.Month == now.Month && dx.Year == now.Year)
        //                {
        //                    if (item.HalfDay == "True")
        //                    {
        //                        returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "True", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
        //                        leave = leave + Convert.ToDecimal(0.5);

        //                    }
        //                    else
        //                    {
        //                        returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "False", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
        //                        leave = leave + 1;

        //                    }
        //                    index2++;

        //                }
        //            }

        //        }

        //    }

        //    else if (monthnum == 2)
        //    {
        //        var index = 0;

        //        if (endDate.Month == Convert.ToDateTime(DOB).Month)
        //        {
        //            logger.Info("true");
        //            returndays.Insert(index, new LeaveMasViewModel() { date = Convert.ToDateTime(DOB).Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "Birthday Leave" });
        //            index++;

        //        }
        //        var dates = supplierService.getAllHoliday().Where(a => a.IsActive == 1 && a.FlexiLeave == "False").ToList();

        //        foreach (HolidayMasterViewModel day in dates)
        //        {
        //            DateTime sDate = DateTime.Parse(day.Date);

        //            if (endDate.Month == sDate.Month && endDate.Year == sDate.Year)
        //            {
        //                returndays.Insert(index, new LeaveMasViewModel() { date = sDate.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = day.Description });

        //                index++;
        //            }
        //        }
        //        var index1 = returndays.Count();
        //        var first = new DateTime(endDate.Year, endDate.Month, 1);
        //        for (int i = 0; i <= DateTime.DaysInMonth(endDate.Year, endDate.Month); i++)
        //        {
        //            var nextDay = first.AddDays(i);
        //            if (nextDay.DayOfWeek == DayOfWeek.Saturday || nextDay.DayOfWeek == DayOfWeek.Sunday)
        //            {
        //                var dayinholiday = 0;
        //                for (var j = 0; j < index1; j++)
        //                {
        //                    if (returndays[j].date != nextDay.Day.ToString())
        //                    {
        //                        dayinholiday++;
        //                    }
        //                }
        //                if (dayinholiday == returndays.Count() && nextDay.Month == endDate.Month && nextDay.Year == endDate.Year)
        //                {

        //                    returndays.Insert(index1, new LeaveMasViewModel() { date = nextDay.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "" });

        //                    index1++;
        //                }

        //            }
        //        }
        //        tevm.Returndays = returndays;
        //        leaveday = returndays.Count();



        //        var Alreadytaken = supplierService.getAllLeaveMaster().Where(a => a.EmpID == actualempid).ToList();

        //        foreach (LeaveMasViewModel item in Alreadytaken)
        //        {
        //            DateTime FromDate = DateTime.Parse(item.FromDate);

        //            DateTime ToDate = DateTime.Parse(item.ToDate);
        //            var index2 = returndays.Count();
        //            for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
        //            {
        //                var dayinholidayorweekend = 0;
        //                for (var i = 0; i < index2; i++)
        //                {
        //                    if (returndays[i].date != dx.Day.ToString())
        //                    {
        //                        dayinholidayorweekend++;
        //                    }
        //                }
        //                if (dayinholidayorweekend == returndays.Count() && dx.Month == endDate.Month && dx.Year == endDate.Year)
        //                {
        //                    if (item.HalfDay == "True")
        //                    {
        //                        returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "True", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
        //                        leave = leave + Convert.ToDecimal(0.5);

        //                    }
        //                    else
        //                    {
        //                        returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "False", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
        //                        leave = leave + 1;

        //                    }
        //                    index2++;

        //                }
        //            }

        //        }



        //    }
        //    var check = returndays;
        //    logger.Info("Timesheet trace10");
        //    var tevmnew = supplierService.getTEMaster(actualempid, temonth);

        //    var tegvm = new List<TimeEntryGridViewModel>();
        //    var leavetype = new List<int>();
        //    var LVs = new List<LeaveSettingViewModel>();
        //    var PIDs = supplierService.getAllProjectIDs().Where(a => a.EmployeeID == actualempid).ToList();
        //    PIDs.Insert(PIDs.Count(), new PEMappingViewModel() { ProjectID = 1 });
        //    logger.Info("Timesheet trace11");
        //    if (EmpDetails[0].Gender == "Male")
        //    {
        //        LVs = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId != 3).ToList();
        //    }
        //    else
        //    {
        //        LVs = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).ToList();

        //    }
        //    leavetype = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).Select(a => a.LeaveId).ToList();
        //    if (tevmnew == null)
        //    {
        //        foreach (var prj in PIDs)
        //        {
        //            logger.Info("Timesheet trace11.1");
        //            logger.Info(prj.ProjectID);

        //            var prjname = supplierService.getProject(prj.ProjectID ?? default(int)).ProjectName;
        //            logger.Info("Timesheet trace11.1.1");
        //            var newTEGVM = new TimeEntryGridViewModel();
        //            newTEGVM.ProjectID = prj.ProjectID ?? default(int);
        //            newTEGVM.ProjectName = prjname;
        //            tegvm.Add(newTEGVM);
        //        }

        //        foreach (var lv in LVs)
        //        {
        //            var newTEGVM = new TimeEntryGridViewModel();
        //            newTEGVM.ProjectID = 900000 + lv.LeaveId;
        //            newTEGVM.ProjectName = lv.LeaveName;
        //            tegvm.Add(newTEGVM);

        //        }

        //    }
        //    else
        //    {
        //        foreach (var prj in PIDs)
        //        {
        //            logger.Info("Timesheet trace11.2");
        //            var prjname = supplierService.getProject(prj.ProjectID ?? default(int)).ProjectName;
        //            var newTEGVM = new TimeEntryGridViewModel();
        //            newTEGVM.ProjectID = prj.ProjectID ?? default(int);
        //            newTEGVM.ProjectName = prjname;

        //            var exTEGVM = tevmnew.tegridvm.Where(a => a.ProjectID == newTEGVM.ProjectID && a.TEMasterID == tevmnew.TEMasterID).FirstOrDefault();
        //            if (exTEGVM != null)
        //            {
        //                newTEGVM.TEGridID = exTEGVM.TEGridID;
        //                newTEGVM.TEMasterID = exTEGVM.TEMasterID;

        //                newTEGVM.Day1 = exTEGVM.Day1;
        //                newTEGVM.Day2 = exTEGVM.Day2;
        //                newTEGVM.Day3 = exTEGVM.Day3;
        //                newTEGVM.Day4 = exTEGVM.Day4;
        //                newTEGVM.Day5 = exTEGVM.Day5;
        //                newTEGVM.Day6 = exTEGVM.Day6;
        //                newTEGVM.Day7 = exTEGVM.Day7;
        //                newTEGVM.Day8 = exTEGVM.Day8;
        //                newTEGVM.Day9 = exTEGVM.Day9;
        //                newTEGVM.Day10 = exTEGVM.Day10;

        //                newTEGVM.Day11 = exTEGVM.Day11;
        //                newTEGVM.Day12 = exTEGVM.Day12;
        //                newTEGVM.Day13 = exTEGVM.Day13;
        //                newTEGVM.Day14 = exTEGVM.Day14;
        //                newTEGVM.Day15 = exTEGVM.Day15;
        //                newTEGVM.Day16 = exTEGVM.Day16;
        //                newTEGVM.Day17 = exTEGVM.Day17;
        //                newTEGVM.Day18 = exTEGVM.Day18;
        //                newTEGVM.Day19 = exTEGVM.Day19;
        //                newTEGVM.Day20 = exTEGVM.Day20;

        //                newTEGVM.Day21 = exTEGVM.Day21;
        //                newTEGVM.Day22 = exTEGVM.Day22;
        //                newTEGVM.Day23 = exTEGVM.Day23;
        //                newTEGVM.Day24 = exTEGVM.Day24;
        //                newTEGVM.Day25 = exTEGVM.Day25;
        //                newTEGVM.Day26 = exTEGVM.Day26;
        //                newTEGVM.Day27 = exTEGVM.Day27;
        //                newTEGVM.Day28 = exTEGVM.Day28;
        //                newTEGVM.Day29 = exTEGVM.Day29;
        //                newTEGVM.Day30 = exTEGVM.Day30;
        //                newTEGVM.Day31 = exTEGVM.Day31;
        //            }

        //            tegvm.Add(newTEGVM);
        //        }

        //        foreach (var lv in LVs)
        //        {
        //            logger.Info("Timesheet trace11.3");
        //            var newTEGVM = new TimeEntryGridViewModel();
        //            newTEGVM.ProjectID = 900000 + lv.LeaveId;
        //            newTEGVM.ProjectName = lv.LeaveName;

        //            var exTEGVM = tevmnew.tegridvm.Where(a => a.ProjectID == newTEGVM.ProjectID && a.TEMasterID == tevmnew.TEMasterID).FirstOrDefault();
        //            if (exTEGVM != null)
        //            {
        //                newTEGVM.TEGridID = exTEGVM.TEGridID;
        //                newTEGVM.TEMasterID = exTEGVM.TEMasterID;

        //                newTEGVM.Day1 = exTEGVM.Day1;
        //                newTEGVM.Day2 = exTEGVM.Day2;
        //                newTEGVM.Day3 = exTEGVM.Day3;
        //                newTEGVM.Day4 = exTEGVM.Day4;
        //                newTEGVM.Day5 = exTEGVM.Day5;
        //                newTEGVM.Day6 = exTEGVM.Day6;
        //                newTEGVM.Day7 = exTEGVM.Day7;
        //                newTEGVM.Day8 = exTEGVM.Day8;
        //                newTEGVM.Day9 = exTEGVM.Day9;
        //                newTEGVM.Day10 = exTEGVM.Day10;

        //                newTEGVM.Day11 = exTEGVM.Day11;
        //                newTEGVM.Day12 = exTEGVM.Day12;
        //                newTEGVM.Day13 = exTEGVM.Day13;
        //                newTEGVM.Day14 = exTEGVM.Day14;
        //                newTEGVM.Day15 = exTEGVM.Day15;
        //                newTEGVM.Day16 = exTEGVM.Day16;
        //                newTEGVM.Day17 = exTEGVM.Day17;
        //                newTEGVM.Day18 = exTEGVM.Day18;
        //                newTEGVM.Day19 = exTEGVM.Day19;
        //                newTEGVM.Day20 = exTEGVM.Day20;

        //                newTEGVM.Day21 = exTEGVM.Day21;
        //                newTEGVM.Day22 = exTEGVM.Day22;
        //                newTEGVM.Day23 = exTEGVM.Day23;
        //                newTEGVM.Day24 = exTEGVM.Day24;
        //                newTEGVM.Day25 = exTEGVM.Day25;
        //                newTEGVM.Day26 = exTEGVM.Day26;
        //                newTEGVM.Day27 = exTEGVM.Day27;
        //                newTEGVM.Day28 = exTEGVM.Day28;
        //                newTEGVM.Day29 = exTEGVM.Day29;
        //                newTEGVM.Day30 = exTEGVM.Day30;
        //                newTEGVM.Day31 = exTEGVM.Day31;
        //            }

        //            tegvm.Add(newTEGVM);
        //        }


        //        tevmnew.tegridvm = tegvm;

        //    }

        //    logger.Info("Timesheet trace12");

        //    tevm.EmpID = actualempid;
        //    tevm.ManagerID = EmpDetails[0].Report_Manager ?? default(int);
        //    tevm.tegridvm = tegvm;


        //    logger.Info("Timesheet trace12.1");
        //    ViewBag.FirstName = EmpDetails[0].FirstName + " " + EmpDetails[0].LastName;
        //    ViewBag.designation = employeeService.getAllEmployees().Where(a => a.UserID == EmpDetails[0].UserID).Select(a => a.Designation).SingleOrDefault();
        //    ViewBag.rep_manager = EmpDetails[0].ReportManager;
        //    logger.Info("Timesheet trace12.2");
        //    if (monthnum == -1)
        //    {
        //        ViewBag.SelMonth = 0;
        //        tevm = new TimeEntryMasterViewModel();
        //    }
        //    else
        //    {
        //        ViewBag.SelMonth = monthnum;
        //    }

        //    if (tevmnew == null || monthnum == -1)
        //    {
        //        ViewBag.status = 0;
        //        tevm.Returndays = returndays;
        //        tevm.LeaveDaysOfMonth = leaveday;

        //        tevm.LeaveIds = leavetype;
        //        if (monthnum == 1)
        //        {
        //            tevm.WorkingDaysOfMonth = DateTime.DaysInMonth(now.Year, now.Month) - tevm.LeaveDaysOfMonth;
        //            tevm.LeaveDaysOfMonth = leave;
        //            if (Convert.ToDateTime(doj).Month == now.Month && Convert.ToDateTime(doj).Year == now.Year)
        //            {
        //                DateTime doj_date = Convert.ToDateTime(doj).Date;
        //                tevm.doj = int.Parse(doj_date.ToString("dd"));
        //                tevm.MonthYear = monthnum ?? default(int);
        //                // Now, doj_check holds an integer representation of the date in the format YYYYMMDD
        //            }


        //        }
        //        else if (monthnum == 2)
        //        {
        //            tevm.WorkingDaysOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month) - tevm.LeaveDaysOfMonth;
        //            tevm.LeaveDaysOfMonth = leave;


        //        }
        //        logger.Info(returndays);
        //        return View(tevm);

        //    }
        //    else
        //    {
        //        logger.Info("Timesheet trace12.4");
        //        ViewBag.status = tevmnew.Status;
        //        tevmnew.Returndays = returndays;
        //        tevmnew.LeaveDaysOfMonth = tevmnew.Returndays.Count();
        //        tevmnew.LeaveIds = leavetype;
        //        tevmnew.doj = doj;
        //        if (monthnum == 1)
        //        {
        //            tevmnew.WorkingDaysOfMonth = DateTime.DaysInMonth(now.Year, now.Month) - tevmnew.LeaveDaysOfMonth;
        //            tevmnew.LeaveDaysOfMonth = leave;


        //        }
        //        else if (monthnum == 2)
        //        {
        //            tevmnew.WorkingDaysOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month) - tevmnew.LeaveDaysOfMonth;
        //            tevmnew.LeaveDaysOfMonth = leave;


        //        }
        //        logger.Info(returndays);
        //        return View(tevmnew);
        //    }


        //}

        public ActionResult IndexTENEW(int? monthnum)
        {
            logger.Info("Timesheet trace1");
            var doj_check = 0;
            var tevm = new TimeEntryMasterViewModel();

            var empid = AppSession.GetCurrentUserId();
            var actualempid = userServices.getAllUsers().Where(a => a.UserID == empid).Select(a => a.EmpID).FirstOrDefault();
            var DOB = employeeService.getAllEmployees().Where(a => a.UserID == actualempid).Select(a => a.DoB).FirstOrDefault();
            var EmpDetails = employeeService.getAllEmployees().Where(a => a.UserID == actualempid).ToList();

            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(-1);
            var doj = employeeService.getAllEmployees().Where(a => a.UserID == actualempid).Select(a => a.DoJ).SingleOrDefault();

            var cdt = DateTime.Now;
            var ctmonnum = cdt.Month;
            var ctyearnum = cdt.Year;



            var pvmonnum = cdt.AddMonths(-1).Month;
            var pvyearnum = cdt.AddMonths(-1).Year;



            var mon = DateTime.Now.ToString("MMM-yyyy");
            var mon1 = DateTime.Now.AddMonths(-1).ToString("MMM-yyyy");
            List<SelectListItem> monthYear = new List<SelectListItem>();

            if ((Convert.ToDateTime(doj).Month == ctmonnum && Convert.ToDateTime(doj).Year == ctyearnum))
            {
                monthYear.Add(new SelectListItem { Text = "-Select-", Value = "0" });
                monthYear.Add(new SelectListItem { Text = mon, Value = "1" });
            }
            else
            {
                monthYear.Add(new SelectListItem { Text = "-Select-", Value = "0" });
                monthYear.Add(new SelectListItem { Text = mon, Value = "1" });
                monthYear.Add(new SelectListItem { Text = mon1, Value = "2" });
            }





            ViewBag.MonthYear = monthYear;
            logger.Info("Timesheet trace2");
            DateTime temonth;
            temonth = new DateTime(now.Year, now.Month, 1);
            List<LeaveMasViewModel> returndays = new List<LeaveMasViewModel>();
            decimal leave = 0;
            int leaveday = 0;
            logger.Info("Timesheet trace3");
            if (monthnum == 2)
            {
                temonth = new DateTime(endDate.Year, endDate.Month, 1);

            }
            logger.Info("Timesheet trace4");
            if (monthnum == 1)
            {


                var index = 0;
                logger.Info("Timesheet trace5");
                if (now.Month == Convert.ToDateTime(DOB).Month && now.Day == Convert.ToDateTime(DOB).Day)
                {
                    logger.Info("true");

                    returndays.Insert(index, new LeaveMasViewModel() { date = Convert.ToDateTime(DOB).Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "Birthday Leave" });
                    index++;

                }
                logger.Info("Timesheet trace6");

                var dates = supplierService.getAllHoliday().Where(a => a.IsActive == 1 && a.FlexiLeave == "False").ToList();

                foreach (HolidayMasterViewModel day in dates)
                {
                    DateTime sDate = DateTime.Parse(day.Date);

                    if (now.Month == sDate.Month && now.Year == sDate.Year)
                    {
                        returndays.Insert(index, new LeaveMasViewModel() { date = sDate.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = day.Description });

                        index++;
                    }
                }
                logger.Info("Timesheet trace8");

                var index1 = returndays.Count();
                var first = new DateTime(now.Year, now.Month, 1);
                for (int i = 0; i <= DateTime.DaysInMonth(now.Year, now.Month); i++)
                {
                    var nextDay = first.AddDays(i);
                    if (nextDay.DayOfWeek == DayOfWeek.Saturday || nextDay.DayOfWeek == DayOfWeek.Sunday)
                    {
                        var dayinholiday = 0;
                        for (var j = 0; j < index1; j++)


                        {
                            if (returndays[j].date != nextDay.Day.ToString())
                            {
                                dayinholiday++;
                            }
                        }
                        if (dayinholiday == returndays.Count() && nextDay.Month == now.Month && nextDay.Year == now.Year)
                        {

                            returndays.Insert(index1, new LeaveMasViewModel() { date = nextDay.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "" });

                            index1++;
                        }

                    }
                }
                logger.Info("Timesheet trace9");
                tevm.Returndays = returndays;
                leaveday = returndays.Count();


                var Alreadytaken = supplierService.getAllLeaveMaster().Where(a => a.EmpID == actualempid && a.status == 2).ToList();

                foreach (LeaveMasViewModel item in Alreadytaken)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);

                    DateTime ToDate = DateTime.Parse(item.ToDate);
                    var index2 = returndays.Count();
                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        var dayinholidayorweekend = 0;
                        for (var i = 0; i < index2; i++)
                        {
                            if (returndays[i].date != dx.Day.ToString())
                            {
                                dayinholidayorweekend++;
                            }
                        }
                        if (dayinholidayorweekend == returndays.Count() && dx.Month == now.Month && dx.Year == now.Year)
                        {
                            if (item.HalfDay == "True")
                            {
                                returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "True", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
                                leave = leave + Convert.ToDecimal(0.5);

                            }
                            else
                            {
                                returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "False", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
                                leave = leave + 1;

                            }
                            index2++;

                        }
                    }

                }

            }

            else if (monthnum == 2)
            {

                var index = 0;

                if (endDate.Month == Convert.ToDateTime(DOB).Month)
                {
                    logger.Info("true");
                    returndays.Insert(index, new LeaveMasViewModel() { date = Convert.ToDateTime(DOB).Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "Birthday Leave" });
                    index++;

                }
                var dates = supplierService.getAllHoliday().Where(a => a.IsActive == 1 && a.FlexiLeave == "False").ToList();

                foreach (HolidayMasterViewModel day in dates)
                {
                    DateTime sDate = DateTime.Parse(day.Date);

                    if (endDate.Month == sDate.Month && endDate.Year == sDate.Year)
                    {
                        returndays.Insert(index, new LeaveMasViewModel() { date = sDate.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = day.Description });

                        index++;
                    }
                }
                var index1 = returndays.Count();
                var first = new DateTime(endDate.Year, endDate.Month, 1);
                for (int i = 0; i <= DateTime.DaysInMonth(endDate.Year, endDate.Month); i++)
                {
                    var nextDay = first.AddDays(i);
                    if (nextDay.DayOfWeek == DayOfWeek.Saturday || nextDay.DayOfWeek == DayOfWeek.Sunday)
                    {
                        var dayinholiday = 0;
                        for (var j = 0; j < index1; j++)
                        {
                            if (returndays[j].date != nextDay.Day.ToString())
                            {
                                dayinholiday++;
                            }
                        }
                        if (dayinholiday == returndays.Count() && nextDay.Month == endDate.Month && nextDay.Year == endDate.Year)
                        {

                            returndays.Insert(index1, new LeaveMasViewModel() { date = nextDay.Day.ToString(), HalfDay = "", LeaveId = 0, status = 0, LeaveReason = "" });

                            index1++;
                        }

                    }
                }
                tevm.Returndays = returndays;
                leaveday = returndays.Count();



                var Alreadytaken = supplierService.getAllLeaveMaster().Where(a => a.EmpID == actualempid && a.status == 2).ToList();

                foreach (LeaveMasViewModel item in Alreadytaken)
                {
                    DateTime FromDate = DateTime.Parse(item.FromDate);

                    DateTime ToDate = DateTime.Parse(item.ToDate);
                    var index2 = returndays.Count();
                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        var dayinholidayorweekend = 0;
                        for (var i = 0; i < index2; i++)
                        {
                            if (returndays[i].date != dx.Day.ToString())
                            {
                                dayinholidayorweekend++;
                            }
                        }
                        if (dayinholidayorweekend == returndays.Count() && dx.Month == endDate.Month && dx.Year == endDate.Year)
                        {
                            if (item.HalfDay == "True")
                            {
                                returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "True", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
                                leave = leave + Convert.ToDecimal(0.5);

                            }
                            else
                            {
                                returndays.Insert(index2, new LeaveMasViewModel() { date = dx.Day.ToString(), HalfDay = "False", LeaveId = item.LeaveId, status = item.status, LeaveReason = item.LeaveReason });
                                leave = leave + 1;

                            }
                            index2++;

                        }
                    }

                }



            }
            var check = returndays;
            logger.Info("Timesheet trace10");
            var tevmnew = supplierService.getTEMaster(actualempid, temonth);

            var tegvm = new List<TimeEntryGridViewModel>();
            var leavetype = new List<int>();
            var LVs = new List<LeaveSettingViewModel>();
            var PIDs = supplierService.getAllProjectIDs().Where(a => a.EmployeeID == actualempid).ToList();
            PIDs.Insert(PIDs.Count(), new PEMappingViewModel() { ProjectID = 1 });
            logger.Info("Timesheet trace11");
            if (EmpDetails[0].Gender == "Male")
            {
                LVs = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1 && a.LeaveId != 3).ToList();
            }
            else
            {
                LVs = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).ToList();

            }
            leavetype = supplierService.getAllLeaveSettings().Where(a => a.IsActive == 1).Select(a => a.LeaveId).ToList();
            if (tevmnew == null)
            {
                foreach (var prj in PIDs)
                {
                    logger.Info("Timesheet trace11.1");
                    logger.Info(prj.ProjectID);

                    var prjname = supplierService.getProject(prj.ProjectID ?? default(int)).ProjectName;
                    logger.Info("Timesheet trace11.1.1");
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = prj.ProjectID ?? default(int);
                    newTEGVM.ProjectName = prjname;
                    tegvm.Add(newTEGVM);
                }

                foreach (var lv in LVs)
                {
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = 900000 + lv.LeaveId;
                    newTEGVM.ProjectName = lv.LeaveName;
                    tegvm.Add(newTEGVM);

                }

            }
            else
            {
                foreach (var prj in PIDs)
                {
                    logger.Info("Timesheet trace11.2");
                    var prjname = supplierService.getProject(prj.ProjectID ?? default(int)).ProjectName;
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = prj.ProjectID ?? default(int);
                    newTEGVM.ProjectName = prjname;

                    var exTEGVM = tevmnew.tegridvm.Where(a => a.ProjectID == newTEGVM.ProjectID && a.TEMasterID == tevmnew.TEMasterID).FirstOrDefault();
                    if (exTEGVM != null)
                    {
                        newTEGVM.TEGridID = exTEGVM.TEGridID;
                        newTEGVM.TEMasterID = exTEGVM.TEMasterID;

                        newTEGVM.Day1 = exTEGVM.Day1;
                        newTEGVM.Day2 = exTEGVM.Day2;
                        newTEGVM.Day3 = exTEGVM.Day3;
                        newTEGVM.Day4 = exTEGVM.Day4;
                        newTEGVM.Day5 = exTEGVM.Day5;
                        newTEGVM.Day6 = exTEGVM.Day6;
                        newTEGVM.Day7 = exTEGVM.Day7;
                        newTEGVM.Day8 = exTEGVM.Day8;
                        newTEGVM.Day9 = exTEGVM.Day9;
                        newTEGVM.Day10 = exTEGVM.Day10;

                        newTEGVM.Day11 = exTEGVM.Day11;
                        newTEGVM.Day12 = exTEGVM.Day12;
                        newTEGVM.Day13 = exTEGVM.Day13;
                        newTEGVM.Day14 = exTEGVM.Day14;
                        newTEGVM.Day15 = exTEGVM.Day15;
                        newTEGVM.Day16 = exTEGVM.Day16;
                        newTEGVM.Day17 = exTEGVM.Day17;
                        newTEGVM.Day18 = exTEGVM.Day18;
                        newTEGVM.Day19 = exTEGVM.Day19;
                        newTEGVM.Day20 = exTEGVM.Day20;

                        newTEGVM.Day21 = exTEGVM.Day21;
                        newTEGVM.Day22 = exTEGVM.Day22;
                        newTEGVM.Day23 = exTEGVM.Day23;
                        newTEGVM.Day24 = exTEGVM.Day24;
                        newTEGVM.Day25 = exTEGVM.Day25;
                        newTEGVM.Day26 = exTEGVM.Day26;
                        newTEGVM.Day27 = exTEGVM.Day27;
                        newTEGVM.Day28 = exTEGVM.Day28;
                        newTEGVM.Day29 = exTEGVM.Day29;
                        newTEGVM.Day30 = exTEGVM.Day30;
                        newTEGVM.Day31 = exTEGVM.Day31;
                    }

                    tegvm.Add(newTEGVM);
                }

                foreach (var lv in LVs)
                {
                    logger.Info("Timesheet trace11.3");
                    var newTEGVM = new TimeEntryGridViewModel();
                    newTEGVM.ProjectID = 900000 + lv.LeaveId;
                    newTEGVM.ProjectName = lv.LeaveName;

                    var exTEGVM = tevmnew.tegridvm.Where(a => a.ProjectID == newTEGVM.ProjectID && a.TEMasterID == tevmnew.TEMasterID).FirstOrDefault();
                    if (exTEGVM != null)
                    {
                        newTEGVM.TEGridID = exTEGVM.TEGridID;
                        newTEGVM.TEMasterID = exTEGVM.TEMasterID;

                        newTEGVM.Day1 = exTEGVM.Day1;
                        newTEGVM.Day2 = exTEGVM.Day2;
                        newTEGVM.Day3 = exTEGVM.Day3;
                        newTEGVM.Day4 = exTEGVM.Day4;
                        newTEGVM.Day5 = exTEGVM.Day5;
                        newTEGVM.Day6 = exTEGVM.Day6;
                        newTEGVM.Day7 = exTEGVM.Day7;
                        newTEGVM.Day8 = exTEGVM.Day8;
                        newTEGVM.Day9 = exTEGVM.Day9;
                        newTEGVM.Day10 = exTEGVM.Day10;

                        newTEGVM.Day11 = exTEGVM.Day11;
                        newTEGVM.Day12 = exTEGVM.Day12;
                        newTEGVM.Day13 = exTEGVM.Day13;
                        newTEGVM.Day14 = exTEGVM.Day14;
                        newTEGVM.Day15 = exTEGVM.Day15;
                        newTEGVM.Day16 = exTEGVM.Day16;
                        newTEGVM.Day17 = exTEGVM.Day17;
                        newTEGVM.Day18 = exTEGVM.Day18;
                        newTEGVM.Day19 = exTEGVM.Day19;
                        newTEGVM.Day20 = exTEGVM.Day20;

                        newTEGVM.Day21 = exTEGVM.Day21;
                        newTEGVM.Day22 = exTEGVM.Day22;
                        newTEGVM.Day23 = exTEGVM.Day23;
                        newTEGVM.Day24 = exTEGVM.Day24;
                        newTEGVM.Day25 = exTEGVM.Day25;
                        newTEGVM.Day26 = exTEGVM.Day26;
                        newTEGVM.Day27 = exTEGVM.Day27;
                        newTEGVM.Day28 = exTEGVM.Day28;
                        newTEGVM.Day29 = exTEGVM.Day29;
                        newTEGVM.Day30 = exTEGVM.Day30;
                        newTEGVM.Day31 = exTEGVM.Day31;
                    }

                    tegvm.Add(newTEGVM);
                }


                tevmnew.tegridvm = tegvm;

            }

            logger.Info("Timesheet trace12");

            tevm.EmpID = actualempid;
            tevm.ManagerID = EmpDetails[0].Report_Manager ?? default(int);
            tevm.tegridvm = tegvm;


            logger.Info("Timesheet trace12.1");
            ViewBag.FirstName = EmpDetails[0].FirstName + " " + EmpDetails[0].LastName;
            ViewBag.designation = employeeService.getAllEmployees().Where(a => a.UserID == EmpDetails[0].UserID).Select(a => a.Designation).SingleOrDefault();
            ViewBag.rep_manager = EmpDetails[0].ReportManager;
            logger.Info("Timesheet trace12.2");
            if (monthnum == -1)
            {
                ViewBag.SelMonth = 0;
                tevm = new TimeEntryMasterViewModel();
            }
            else
            {
                ViewBag.SelMonth = monthnum;
            }

            if (tevmnew == null || monthnum == -1)
            {
                ViewBag.status = 0;
                tevm.Returndays = returndays;
                tevm.LeaveDaysOfMonth = leaveday;

                tevm.LeaveIds = leavetype;
                if (monthnum == 1)
                {
                    tevm.WorkingDaysOfMonth = DateTime.DaysInMonth(now.Year, now.Month) - tevm.LeaveDaysOfMonth;
                    tevm.LeaveDaysOfMonth = leave;
                    tevm.MonthYear = 1;
                    if (Convert.ToDateTime(doj).Month == now.Month && Convert.ToDateTime(doj).Year == now.Year)
                    {
                        DateTime doj_date = Convert.ToDateTime(doj).Date;
                        tevm.doj = int.Parse(doj_date.ToString("dd"));

                        // Now, doj_check holds an integer representation of the date in the format YYYYMMDD
                    }




                }
                else if (monthnum == 2)
                {
                    tevm.WorkingDaysOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month) - tevm.LeaveDaysOfMonth;
                    tevm.LeaveDaysOfMonth = leave;
                    if (Convert.ToDateTime(doj).Month == endDate.Month && Convert.ToDateTime(doj).Year == endDate.Year)
                    {
                        DateTime doj_date = Convert.ToDateTime(doj).Date;
                        tevm.doj = int.Parse(doj_date.ToString("dd"));
                        // Now, doj_check holds an integer representation of the date in the format YYYYMMDD
                    }



                }
                logger.Info(returndays);
                return View(tevm);

            }
            else
            {
                logger.Info("Timesheet trace12.4");
                ViewBag.status = tevmnew.Status;
                tevmnew.Returndays = returndays;
                tevmnew.LeaveDaysOfMonth = tevmnew.Returndays.Count();
                tevmnew.LeaveIds = leavetype;

                if (monthnum == 1)
                {
                    tevmnew.WorkingDaysOfMonth = DateTime.DaysInMonth(now.Year, now.Month) - tevmnew.LeaveDaysOfMonth;
                    tevmnew.LeaveDaysOfMonth = leave;
                    tevmnew.MonthYear = 1;
                    if (Convert.ToDateTime(doj).Month == now.Month && Convert.ToDateTime(doj).Year == now.Year)
                    {
                        DateTime doj_date = Convert.ToDateTime(doj).Date;
                        tevmnew.doj = int.Parse(doj_date.ToString("dd"));

                        // Now, doj_check holds an integer representation of the date in the format YYYYMMDD
                    }


                }
                else if (monthnum == 2)
                {
                    tevmnew.WorkingDaysOfMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month) - tevmnew.LeaveDaysOfMonth;
                    tevmnew.LeaveDaysOfMonth = leave;
                    if (Convert.ToDateTime(doj).Month == endDate.Month && Convert.ToDateTime(doj).Year == endDate.Year)
                    {
                        DateTime doj_date = Convert.ToDateTime(doj).Date;
                        tevmnew.doj = int.Parse(doj_date.ToString("dd"));
                        // Now, doj_check holds an integer representation of the date in the format YYYYMMDD
                    }


                }
                logger.Info(returndays);
                return View(tevmnew);
            }


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveDraft(TimeEntryMasterViewModel tevm)
        {
            logger.Info("trace:0");
            logger.Info(tevm.TEMasterID);
            var EmpDetails = employeeService.getAllEmployees().Where(a => a.UserID == tevm.EmpID).ToList();
            tevm.ManagerID = EmpDetails[0].Report_Manager ?? default(int);
            logger.Info("trace:1");
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(-1);
            logger.Info("trace:2");
            var result = 0;
            logger.Info(tevm.Month);
            if (tevm.Month != null)
            {
                tevm.Month = Convert.ToDateTime(tevm.Month).ToString("dd/MM/yyyy");
                logger.Info("trace:3");
            }
            else
            {
                if (tevm.MonthYear == 1)
                {
                    tevm.Month = new DateTime(now.Year, now.Month, 1).ToString("dd/MM/yyyy");
                    logger.Info("trace:3.1");
                }
                else if (tevm.MonthYear == 2)
                {
                    tevm.Month = new DateTime(endDate.Year, endDate.Month, 1).ToString("dd/MM/yyyy");
                    logger.Info("trace:3.2");
                }
            }
            logger.Info("trace:4");
            logger.Info(tevm.TEMasterID);

            if (tevm.TEMasterID > 0)
            {
                logger.Info("trace:5");
                result = supplierService.SaveDraft(tevm);
            }
            else
            {
                result = supplierService.Creategrid(tevm);
            }


            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitFinal(TimeEntryMasterViewModel tevm)
        {
            try
            {

                if (tevm.ManagerID == 0)
                {
                    TempData["Message"] = "Please Assign Report Manager";

                }
                if (tevm.ReportManager != null && tevm.ManagerID == 0)
                {
                    tevm.ManagerID = (employeeService.getAllEmployees().Where(a => a.UserID == tevm.EmpID).Select(a => a.Report_Manager).SingleOrDefault()) ?? default(int);
                }
                var totalWorkingHour = 0;
                var totalLeaveHour = 0;
                var project = 0;
                var dt1 = 0;
                var dt2 = 0;
                var dt3 = 0;
                var dt4 = 0;
                var dt5 = 0;
                var dt6 = 0;
                var dt7 = 0;
                var dt8 = 0;
                var dt9 = 0;
                var dt10 = 0;
                var dt11 = 0;
                var dt12 = 0;
                var dt13 = 0;
                var dt14 = 0;
                var dt15 = 0;
                var dt16 = 0;
                var dt17 = 0;
                var dt18 = 0;
                var dt19 = 0;
                var dt20 = 0;
                var dt21 = 0;
                var dt22 = 0;
                var dt23 = 0;
                var dt24 = 0;
                var dt25 = 0;
                var dt26 = 0;
                var dt27 = 0;
                var dt28 = 0;
                var dt29 = 0;
                var dt30 = 0;
                var dt31 = 0;
                var dx1 = 0;
                var dx2 = 0;
                var dx3 = 0;
                var dx4 = 0;
                var dx5 = 0;
                var dx6 = 0;
                var dx7 = 0;
                var dx8 = 0;
                var dx9 = 0;
                var dx10 = 0;
                var dx11 = 0;
                var dx12 = 0;
                var dx13 = 0;
                var dx14 = 0;
                var dx15 = 0;
                var dx16 = 0;
                var dx17 = 0;
                var dx18 = 0;
                var dx19 = 0;
                var dx20 = 0;
                var dx21 = 0;
                var dx22 = 0;
                var dx23 = 0;
                var dx24 = 0;
                var dx25 = 0;
                var dx26 = 0;
                var dx27 = 0;
                var dx28 = 0;
                var dx29 = 0;
                var dx30 = 0;
                var dx31 = 0;
                foreach (TimeEntryGridViewModel grid in tevm.tegridvm)
                {
                    if (grid.ProjectID < 900000)
                    {

                        dt1 = dt1 + Convert.ToInt32(grid.Day1);
                        dt2 = dt2 + Convert.ToInt32(grid.Day2);
                        dt3 = dt3 + Convert.ToInt32(grid.Day3);
                        dt4 = dt4 + Convert.ToInt32(grid.Day4);
                        dt5 = dt5 + Convert.ToInt32(grid.Day5);
                        dt6 = dt6 + Convert.ToInt32(grid.Day6);
                        dt7 = dt7 + Convert.ToInt32(grid.Day7);
                        dt8 = dt8 + Convert.ToInt32(grid.Day8);
                        dt9 = dt9 + Convert.ToInt32(grid.Day9);
                        dt10 = dt10 + Convert.ToInt32(grid.Day10);
                        dt11 = dt11 + Convert.ToInt32(grid.Day11);
                        dt12 = dt12 + Convert.ToInt32(grid.Day12);
                        dt13 = dt13 + Convert.ToInt32(grid.Day13);
                        dt14 = dt14 + Convert.ToInt32(grid.Day14);
                        dt15 = dt15 + Convert.ToInt32(grid.Day15);
                        dt16 = dt16 + Convert.ToInt32(grid.Day16);
                        dt17 = dt17 + Convert.ToInt32(grid.Day17);
                        dt18 = dt18 + Convert.ToInt32(grid.Day18);
                        dt19 = dt19 + Convert.ToInt32(grid.Day19);
                        dt20 = dt20 + Convert.ToInt32(grid.Day20);
                        dt21 = dt21 + Convert.ToInt32(grid.Day21);
                        dt22 = dt22 + Convert.ToInt32(grid.Day22);
                        dt23 = dt23 + Convert.ToInt32(grid.Day23);
                        dt24 = dt24 + Convert.ToInt32(grid.Day24);
                        dt25 = dt25 + Convert.ToInt32(grid.Day25);
                        dt26 = dt26 + Convert.ToInt32(grid.Day26);
                        dt27 = dt27 + Convert.ToInt32(grid.Day27);
                        dt28 = dt28 + Convert.ToInt32(grid.Day28);
                        dt29 = dt29 + Convert.ToInt32(grid.Day29);
                        dt30 = dt30 + Convert.ToInt32(grid.Day30);
                        dt31 = dt31 + Convert.ToInt32(grid.Day31);




                        var day = Convert.ToInt32(grid.Day1) + Convert.ToInt32(grid.Day2) + Convert.ToInt32(grid.Day3) + Convert.ToInt32(grid.Day4) + Convert.ToInt32(grid.Day5) + Convert.ToInt32(grid.Day6) + Convert.ToInt32(grid.Day7) + Convert.ToInt32(grid.Day8) + Convert.ToInt32(grid.Day9) + Convert.ToInt32(grid.Day10) + Convert.ToInt32(grid.Day11) + Convert.ToInt32(grid.Day12) + Convert.ToInt32(grid.Day13) + Convert.ToInt32(grid.Day14) + Convert.ToInt32(grid.Day15) + Convert.ToInt32(grid.Day16) + Convert.ToInt32(grid.Day17) + Convert.ToInt32(grid.Day18) + Convert.ToInt32(grid.Day19) + Convert.ToInt32(grid.Day20) + Convert.ToInt32(grid.Day21) + Convert.ToInt32(grid.Day22) + Convert.ToInt32(grid.Day23) + Convert.ToInt32(grid.Day24) + Convert.ToInt32(grid.Day25) + Convert.ToInt32(grid.Day26) + Convert.ToInt32(grid.Day27) + Convert.ToInt32(grid.Day28) + Convert.ToInt32(grid.Day29) + Convert.ToInt32(grid.Day30) + Convert.ToInt32(grid.Day31);

                        totalWorkingHour = totalWorkingHour + day;
                        project = project + 1;
                    }
                    else
                    {

                        dx1 = dx1 + Convert.ToInt32(grid.Day1);
                        dx2 = dx2 + Convert.ToInt32(grid.Day2);
                        dx3 = dx3 + Convert.ToInt32(grid.Day3);
                        dx4 = dx4 + Convert.ToInt32(grid.Day4);
                        dx5 = dx5 + Convert.ToInt32(grid.Day5);
                        dx6 = dx6 + Convert.ToInt32(grid.Day6);
                        dx7 = dx7 + Convert.ToInt32(grid.Day7);
                        dx8 = dx8 + Convert.ToInt32(grid.Day8);
                        dx9 = dx9 + Convert.ToInt32(grid.Day9);
                        dx10 = dx10 + Convert.ToInt32(grid.Day10);
                        dx11 = dx11 + Convert.ToInt32(grid.Day11);
                        dx12 = dx12 + Convert.ToInt32(grid.Day12);
                        dx13 = dx13 + Convert.ToInt32(grid.Day13);
                        dx14 = dx14 + Convert.ToInt32(grid.Day14);
                        dx15 = dx15 + Convert.ToInt32(grid.Day15);
                        dx16 = dx16 + Convert.ToInt32(grid.Day16);
                        dx17 = dx17 + Convert.ToInt32(grid.Day17);
                        dx18 = dx18 + Convert.ToInt32(grid.Day18);
                        dx19 = dx19 + Convert.ToInt32(grid.Day19);
                        dx20 = dx20 + Convert.ToInt32(grid.Day20);
                        dx21 = dx21 + Convert.ToInt32(grid.Day21);
                        dx22 = dx22 + Convert.ToInt32(grid.Day22);
                        dx23 = dx23 + Convert.ToInt32(grid.Day23);
                        dx24 = dx24 + Convert.ToInt32(grid.Day24);
                        dx25 = dx25 + Convert.ToInt32(grid.Day25);
                        dx26 = dx26 + Convert.ToInt32(grid.Day26);
                        dx27 = dx27 + Convert.ToInt32(grid.Day27);
                        dx28 = dx28 + Convert.ToInt32(grid.Day28);
                        dx29 = dx29 + Convert.ToInt32(grid.Day29);
                        dx30 = dx30 + Convert.ToInt32(grid.Day30);
                        dx31 = dx31 + Convert.ToInt32(grid.Day31);

                    }

                }
                if (dt1 > 8)
                {
                    dt1 = 8;
                }
                if (dt2 > 8)
                {
                    dt2 = 8;
                }
                if (dt3 > 8)
                {
                    dt3 = 8;
                }
                if (dt4 > 8)
                {
                    dt4 = 8;
                }
                if (dt5 > 8)
                {
                    dt5 = 8;
                }
                if (dt6 > 8)
                {
                    dt6 = 8;
                }
                if (dt7 > 8)
                {
                    dt7 = 8;
                }
                if (dt8 > 8)
                {
                    dt8 = 8;
                }
                if (dt9 > 8)
                {
                    dt9 = 8;
                }
                if (dt10 > 8)
                {
                    dt10 = 8;
                }
                if (dt11 > 8)
                {
                    dt11 = 8;
                }
                if (dt12 > 8)
                {
                    dt12 = 8;
                }
                if (dt13 > 8)
                {
                    dt13 = 8;
                }
                if (dt14 > 8)
                {
                    dt14 = 8;
                }
                if (dt15 > 8)
                {
                    dt15 = 8;
                }
                if (dt16 > 8)
                {
                    dt16 = 8;
                }
                if (dt17 > 8)
                {
                    dt17 = 8;
                }
                if (dt18 > 8)
                {
                    dt18 = 8;
                }
                if (dt19 > 8)
                {
                    dt19 = 8;
                }
                if (dt20 > 8)
                {
                    dt20 = 8;
                }
                if (dt21 > 8)
                {
                    dt21 = 8;
                }
                if (dt22 > 8)
                {
                    dt22 = 8;
                }
                if (dt23 > 8)
                {
                    dt23 = 8;
                }
                if (dt24 > 8)
                {
                    dt24 = 8;
                }
                if (dt25 > 8)
                {
                    dt25 = 8;
                }
                if (dt26 > 8)
                {
                    dt26 = 8;
                }
                if (dt27 > 8)
                {
                    dt27 = 8;
                }
                if (dt28 > 8)
                {
                    dt28 = 8;
                }
                if (dt29 > 8)
                {
                    dt29 = 8;
                }
                if (dt30 > 8)
                {
                    dt30 = 8;
                }
                if (dt31 > 8)
                {
                    dt31 = 8;
                }
                if (dx1 > 8)
                {
                    dx1 = 8;
                }
                if (dx2 > 8)
                {
                    dx2 = 8;
                }
                if (dx3 > 8)
                {
                    dx3 = 8;
                }
                if (dx4 > 8)
                {
                    dx4 = 8;
                }
                if (dx5 > 8)
                {
                    dx5 = 8;
                }
                if (dx6 > 8)
                {
                    dx6 = 8;
                }
                if (dx7 > 8)
                {
                    dx7 = 8;
                }
                if (dx8 > 8)
                {
                    dx8 = 8;
                }
                if (dx9 > 8)
                {
                    dx9 = 8;
                }
                if (dx10 > 8)
                {
                    dx10 = 8;
                }
                if (dx11 > 8)
                {
                    dx11 = 8;
                }
                if (dx12 > 8)
                {
                    dx12 = 8;
                }
                if (dx13 > 8)
                {
                    dx13 = 8;
                }
                if (dx14 > 8)
                {
                    dx14 = 8;
                }
                if (dx15 > 8)
                {
                    dx15 = 8;
                }
                if (dx16 > 8)
                {
                    dx16 = 8;
                }
                if (dx17 > 8)
                {
                    dx17 = 8;
                }
                if (dx18 > 8)
                {
                    dx18 = 8;
                }
                if (dx19 > 8)
                {
                    dx19 = 8;
                }
                if (dx20 > 8)
                {
                    dx20 = 8;
                }
                if (dx21 > 8)
                {
                    dx21 = 8;
                }
                if (dx22 > 8)
                {
                    dx22 = 8;
                }
                if (dx23 > 8)
                {
                    dx23 = 8;
                }
                if (dx24 > 8)
                {
                    dx24 = 8;
                }
                if (dx25 > 8)
                {
                    dx25 = 8;
                }
                if (dx26 > 8)
                {
                    dx26 = 8;
                }
                if (dx27 > 8)
                {
                    dx27 = 8;
                }
                if (dx28 > 8)
                {
                    dx28 = 8;
                }
                if (dx29 > 8)
                {
                    dx29 = 8;
                }
                if (dx30 > 8)
                {
                    dx30 = 8;
                }
                if (dx31 > 8)
                {
                    dx31 = 8;
                }
                totalWorkingHour = dt1 + dt2 + dt3 + dt4 + dt5 + dt6 + dt7 + dt8 + dt9 + dt10 + dt11 + dt12 + dt13 + dt14 + dt15 + dt16 + dt17 + dt18 + dt19 + dt20 + dt21 + dt22 + dt23 + dt24 + dt25 + dt26 + dt27 + dt28 + dt29 + dt30 + dt31;
                totalLeaveHour = dx1 + dx2 + dx3 + dx4 + dx5 + dx6 + dx7 + dx8 + dx9 + dx10 + dx11 + dx12 + dx13 + dx14 + dx15 + dx16 + dx17 + dx18 + dx19 + dx20 + dx21 + dx22 + dx23 + dx24 + dx25 + dx26 + dx27 + dx28 + dx29 + dx30 + dx31;

                if (totalLeaveHour % 8 == 0)
                {
                    tevm.TotalLeaveHour = totalLeaveHour / 8 + "";
                }
                else if (totalLeaveHour == 0)
                {
                    tevm.TotalLeaveHour = "0";
                }
                else
                {
                    double check2 = (double)totalLeaveHour / 8;
                    tevm.TotalLeaveHour = check2.ToString("0.0");
                }
                if (totalWorkingHour % 8 == 0)
                {
                    tevm.TotalWorkingHour = totalWorkingHour / 8 + " / " + tevm.WorkingDaysOfMonth;
                }
                else if (totalWorkingHour == 0)
                {
                    tevm.TotalWorkingHour = "0";
                }
                else
                {
                    double check1 = (double)totalWorkingHour / 8;
                    tevm.TotalWorkingHour = check1.ToString("0.0") + " / " + tevm.WorkingDaysOfMonth;
                }



                tevm.ProjectCount = project;

                DateTime now = DateTime.Now;
                var startDate = new DateTime(now.Year, now.Month, 1);
                var endDate = startDate.AddMonths(-1);
                var userid = AppSession.GetCurrentUserId();
                var actualempid = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

                //var leavedates = supplierService.getAllLeaveMaster().Where(a => a.EmpID == actualempid && a.IsActive==1).ToList();
                //var dates = new List<DateTime>();
                //foreach (LeaveMasViewModel item in leavedates)
                //{
                //    DateTime FromDate = DateTime.Parse(item.FromDate);
                //    DateTime ToDate = DateTime.Parse(item.ToDate);
                //    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                //    {
                //        if (dx.Month.ToString() == Convert.ToDateTime(tevm.Month).Month.ToString() && dx.Year.ToString() == Convert.ToDateTime(tevm.Month).Year.ToString())

                //        {
                //            if (item.status == 2)
                //            {
                //                continue;
                //            }
                //            else
                //            {
                //                break;
                //            }
                //        }
                //    }

                //}
                var allleave = supplierService.getAllLeaveMaster().Where(a => a.EmpID == actualempid && a.IsActive == 1).ToList();
                foreach (var item in allleave)
                {
                    DateTime dy1 = Convert.ToDateTime(item.FromDate);
                    DateTime dy2 = Convert.ToDateTime(item.ToDate);
                    for (var dx = dy1; dx <= dy2; dx = dx.AddDays(1))
                    {


                        if (dx.Month.ToString() == Convert.ToDateTime(tevm.Month).Month.ToString() && dx.Year.ToString() == Convert.ToDateTime(tevm.Month).Year.ToString())

                        {
                            if (item.status == 1) // Pending
                            {
                                return getFailedOperation("pendingleaves");
                            }
                        }
                    }

                }

                var result = 0;

                if (tevm.MonthYear == 1)
                {
                    tevm.Month = new DateTime(now.Year, now.Month, 1).ToString("dd/MM/yyyy");
                }
                else if (tevm.MonthYear == 2)
                {
                    tevm.Month = new DateTime(endDate.Year, endDate.Month, 1).ToString("dd/MM/yyyy");
                }


                tevm.Status = 1;
                tevm.SubmittedBy = tevm.EmpID;
                DateTime mont1 = Convert.ToDateTime(DateTime.Now);
                String mn = mont1.Month.ToString();
                String yy = mont1.Year.ToString();
                String dd = mont1.Day.ToString();
                tevm.SubmittedDate = mn + '/' + dd + '/' + yy;
                if (tevm.TEMasterID > 0)
                {
                    result = supplierService.SaveDraft(tevm);
                }
                else
                {
                    result = supplierService.Creategrid(tevm);
                }
                var repmanager = tevm.ManagerID;
                var repmngr = employeeService.getAllEmployees().Where(a => a.UserID == repmanager).Select(a => a.eng_address_master.Email).SingleOrDefault();
                var repmngrname = employeeService.getAllEmployees().Where(a => a.UserID == repmanager).Select(a => a.FullName).SingleOrDefault();
                var empname = employeeService.getAllEmployees().Where(a => a.UserID == tevm.EmpID).Select(a => a.FullName).SingleOrDefault();
                //var director = userServices.getAllUsers().Where(a => a.GroupID == 1023).Select(a => a.UserName).SingleOrDefault();


                if (result > 0)
                {

                    var sub = "";
                    var to = "";
                    var cc = new List<string>();
                    var body = "";
                    sub = sub + "TimeSheet Submission ";
                    var cpy = "Smart Timesheet System Admin";
                    var hrmail = employeeService.getAllEmployees().Where(a => a.GroupID == 1030).Select(a => a.eng_address_master.Email).FirstOrDefault();

                    to = repmngr /*+ ";" + hrmail*/;
                    cc.Add(hrmail);
                    string date = DateTime.Now.ToString("dd-MM-yyyy");
                    var month = Convert.ToDateTime(tevm.Month).ToString("MMMM");
                    body = body + "<div>Hi " + repmngrname + ", </div><br>";
                    body = body + "<div> " + empname + " has Submitted their TimeSheet for " + month + "</div><br>";

                    body = body + "<div>Please login to your account to know more details about the TimeSheet Submission.</div><br><br>";
                    body = body + "<div>Thanks & Regards,</div>";
                    body = body + cpy + "<br><br>";
                    //AppSettings.sendEmail(sub, body, to, cc);

                    var mailService = new MailService();
                    mailService.SendMailUsingMailKit(to, sub, body, cc, true);
                    return getSuccessfulOperation();
                }
                else
                {
                    return getFailedOperation();
                }
            }
            catch (Exception ex)
            {
                ExceptionHelper.LogExceptionToDB("Supplier", "SubmitFinal", ex);
                return RedirectToAction("Supplier", "SubmitFinal");
            }



        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitEdit(TimeEntryMasterViewModel tevm)
        {
            try
            {
                DateTime mon = DateTime.ParseExact(tevm.Month, "MM/dd/yyyy HH:mm:ss", null);
                string formattedDate = mon.ToString("MM/dd/yyyy");
                tevm.Month = formattedDate;
                var totalWorkingHour = 0;
                var totalLeaveHour = 0;
                var project = 0;
                var dt1 = 0;
                var dt2 = 0;
                var dt3 = 0;
                var dt4 = 0;
                var dt5 = 0;
                var dt6 = 0;
                var dt7 = 0;
                var dt8 = 0;
                var dt9 = 0;
                var dt10 = 0;
                var dt11 = 0;
                var dt12 = 0;
                var dt13 = 0;
                var dt14 = 0;
                var dt15 = 0;
                var dt16 = 0;
                var dt17 = 0;
                var dt18 = 0;
                var dt19 = 0;
                var dt20 = 0;
                var dt21 = 0;
                var dt22 = 0;
                var dt23 = 0;
                var dt24 = 0;
                var dt25 = 0;
                var dt26 = 0;
                var dt27 = 0;
                var dt28 = 0;
                var dt29 = 0;
                var dt30 = 0;
                var dt31 = 0;
                var dx1 = 0;
                var dx2 = 0;
                var dx3 = 0;
                var dx4 = 0;
                var dx5 = 0;
                var dx6 = 0;
                var dx7 = 0;
                var dx8 = 0;
                var dx9 = 0;
                var dx10 = 0;
                var dx11 = 0;
                var dx12 = 0;
                var dx13 = 0;
                var dx14 = 0;
                var dx15 = 0;
                var dx16 = 0;
                var dx17 = 0;
                var dx18 = 0;
                var dx19 = 0;
                var dx20 = 0;
                var dx21 = 0;
                var dx22 = 0;
                var dx23 = 0;
                var dx24 = 0;
                var dx25 = 0;
                var dx26 = 0;
                var dx27 = 0;
                var dx28 = 0;
                var dx29 = 0;
                var dx30 = 0;
                var dx31 = 0;
                //foreach (TimeEntryGridViewModel grid in tevm.tegridvm)
                //{
                //    if (grid.ProjectID < 900000)
                //    {

                //        var day = Convert.ToInt32(grid.Day1) + Convert.ToInt32(grid.Day2) + Convert.ToInt32(grid.Day3) + Convert.ToInt32(grid.Day4) + Convert.ToInt32(grid.Day5) + Convert.ToInt32(grid.Day6) + Convert.ToInt32(grid.Day7) + Convert.ToInt32(grid.Day8) + Convert.ToInt32(grid.Day9) + Convert.ToInt32(grid.Day10) + Convert.ToInt32(grid.Day11) + Convert.ToInt32(grid.Day12) + Convert.ToInt32(grid.Day13) + Convert.ToInt32(grid.Day14) + Convert.ToInt32(grid.Day15) + Convert.ToInt32(grid.Day16) + Convert.ToInt32(grid.Day17) + Convert.ToInt32(grid.Day18) + Convert.ToInt32(grid.Day19) + Convert.ToInt32(grid.Day20) + Convert.ToInt32(grid.Day21) + Convert.ToInt32(grid.Day22) + Convert.ToInt32(grid.Day23) + Convert.ToInt32(grid.Day24) + Convert.ToInt32(grid.Day25) + Convert.ToInt32(grid.Day26) + Convert.ToInt32(grid.Day27) + Convert.ToInt32(grid.Day28) + Convert.ToInt32(grid.Day29) + Convert.ToInt32(grid.Day30) + Convert.ToInt32(grid.Day31);

                //        totalWorkingHour = totalWorkingHour + day;
                //        project = project + 1;
                //    }
                //    else
                //    {
                //        var day = Convert.ToInt32(grid.Day1) + Convert.ToInt32(grid.Day2) + Convert.ToInt32(grid.Day3) + Convert.ToInt32(grid.Day4) + Convert.ToInt32(grid.Day5) + Convert.ToInt32(grid.Day6) + Convert.ToInt32(grid.Day7) + Convert.ToInt32(grid.Day8) + Convert.ToInt32(grid.Day9) + Convert.ToInt32(grid.Day10) + Convert.ToInt32(grid.Day11) + Convert.ToInt32(grid.Day12) + Convert.ToInt32(grid.Day13) + Convert.ToInt32(grid.Day14) + Convert.ToInt32(grid.Day15) + Convert.ToInt32(grid.Day16) + Convert.ToInt32(grid.Day17) + Convert.ToInt32(grid.Day18) + Convert.ToInt32(grid.Day19) + Convert.ToInt32(grid.Day20) + Convert.ToInt32(grid.Day21) + Convert.ToInt32(grid.Day22) + Convert.ToInt32(grid.Day23) + Convert.ToInt32(grid.Day24) + Convert.ToInt32(grid.Day25) + Convert.ToInt32(grid.Day26) + Convert.ToInt32(grid.Day27) + Convert.ToInt32(grid.Day28) + Convert.ToInt32(grid.Day29) + Convert.ToInt32(grid.Day30) + Convert.ToInt32(grid.Day31);
                //        totalLeaveHour = totalLeaveHour + day;
                //    }

                //}

                foreach (TimeEntryGridViewModel grid in tevm.tegridvm)
                {
                    if (grid.ProjectID < 900000)
                    {

                        dt1 = dt1 + Convert.ToInt32(grid.Day1);
                        dt2 = dt2 + Convert.ToInt32(grid.Day2);
                        dt3 = dt3 + Convert.ToInt32(grid.Day3);
                        dt4 = dt4 + Convert.ToInt32(grid.Day4);
                        dt5 = dt5 + Convert.ToInt32(grid.Day5);
                        dt6 = dt6 + Convert.ToInt32(grid.Day6);
                        dt7 = dt7 + Convert.ToInt32(grid.Day7);
                        dt8 = dt8 + Convert.ToInt32(grid.Day8);
                        dt9 = dt9 + Convert.ToInt32(grid.Day9);
                        dt10 = dt10 + Convert.ToInt32(grid.Day10);
                        dt11 = dt11 + Convert.ToInt32(grid.Day11);
                        dt12 = dt12 + Convert.ToInt32(grid.Day12);
                        dt13 = dt13 + Convert.ToInt32(grid.Day13);
                        dt14 = dt14 + Convert.ToInt32(grid.Day14);
                        dt15 = dt15 + Convert.ToInt32(grid.Day15);
                        dt16 = dt16 + Convert.ToInt32(grid.Day16);
                        dt17 = dt17 + Convert.ToInt32(grid.Day17);
                        dt18 = dt18 + Convert.ToInt32(grid.Day18);
                        dt19 = dt19 + Convert.ToInt32(grid.Day19);
                        dt20 = dt20 + Convert.ToInt32(grid.Day20);
                        dt21 = dt21 + Convert.ToInt32(grid.Day21);
                        dt22 = dt22 + Convert.ToInt32(grid.Day22);
                        dt23 = dt23 + Convert.ToInt32(grid.Day23);
                        dt24 = dt24 + Convert.ToInt32(grid.Day24);
                        dt25 = dt25 + Convert.ToInt32(grid.Day25);
                        dt26 = dt26 + Convert.ToInt32(grid.Day26);
                        dt27 = dt27 + Convert.ToInt32(grid.Day27);
                        dt28 = dt28 + Convert.ToInt32(grid.Day28);
                        dt29 = dt29 + Convert.ToInt32(grid.Day29);
                        dt30 = dt30 + Convert.ToInt32(grid.Day30);
                        dt31 = dt31 + Convert.ToInt32(grid.Day31);




                        var day = Convert.ToInt32(grid.Day1) + Convert.ToInt32(grid.Day2) + Convert.ToInt32(grid.Day3) + Convert.ToInt32(grid.Day4) + Convert.ToInt32(grid.Day5) + Convert.ToInt32(grid.Day6) + Convert.ToInt32(grid.Day7) + Convert.ToInt32(grid.Day8) + Convert.ToInt32(grid.Day9) + Convert.ToInt32(grid.Day10) + Convert.ToInt32(grid.Day11) + Convert.ToInt32(grid.Day12) + Convert.ToInt32(grid.Day13) + Convert.ToInt32(grid.Day14) + Convert.ToInt32(grid.Day15) + Convert.ToInt32(grid.Day16) + Convert.ToInt32(grid.Day17) + Convert.ToInt32(grid.Day18) + Convert.ToInt32(grid.Day19) + Convert.ToInt32(grid.Day20) + Convert.ToInt32(grid.Day21) + Convert.ToInt32(grid.Day22) + Convert.ToInt32(grid.Day23) + Convert.ToInt32(grid.Day24) + Convert.ToInt32(grid.Day25) + Convert.ToInt32(grid.Day26) + Convert.ToInt32(grid.Day27) + Convert.ToInt32(grid.Day28) + Convert.ToInt32(grid.Day29) + Convert.ToInt32(grid.Day30) + Convert.ToInt32(grid.Day31);

                        totalWorkingHour = totalWorkingHour + day;
                        project = project + 1;
                    }
                    else
                    {

                        dx1 = dx1 + Convert.ToInt32(grid.Day1);
                        dx2 = dx2 + Convert.ToInt32(grid.Day2);
                        dx3 = dx3 + Convert.ToInt32(grid.Day3);
                        dx4 = dx4 + Convert.ToInt32(grid.Day4);
                        dx5 = dx5 + Convert.ToInt32(grid.Day5);
                        dx6 = dx6 + Convert.ToInt32(grid.Day6);
                        dx7 = dx7 + Convert.ToInt32(grid.Day7);
                        dx8 = dx8 + Convert.ToInt32(grid.Day8);
                        dx9 = dx9 + Convert.ToInt32(grid.Day9);
                        dx10 = dx10 + Convert.ToInt32(grid.Day10);
                        dx11 = dx11 + Convert.ToInt32(grid.Day11);
                        dx12 = dx12 + Convert.ToInt32(grid.Day12);
                        dx13 = dx13 + Convert.ToInt32(grid.Day13);
                        dx14 = dx14 + Convert.ToInt32(grid.Day14);
                        dx15 = dx15 + Convert.ToInt32(grid.Day15);
                        dx16 = dx16 + Convert.ToInt32(grid.Day16);
                        dx17 = dx17 + Convert.ToInt32(grid.Day17);
                        dx18 = dx18 + Convert.ToInt32(grid.Day18);
                        dx19 = dx19 + Convert.ToInt32(grid.Day19);
                        dx20 = dx20 + Convert.ToInt32(grid.Day20);
                        dx21 = dx21 + Convert.ToInt32(grid.Day21);
                        dx22 = dx22 + Convert.ToInt32(grid.Day22);
                        dx23 = dx23 + Convert.ToInt32(grid.Day23);
                        dx24 = dx24 + Convert.ToInt32(grid.Day24);
                        dx25 = dx25 + Convert.ToInt32(grid.Day25);
                        dx26 = dx26 + Convert.ToInt32(grid.Day26);
                        dx27 = dx27 + Convert.ToInt32(grid.Day27);
                        dx28 = dx28 + Convert.ToInt32(grid.Day28);
                        dx29 = dx29 + Convert.ToInt32(grid.Day29);
                        dx30 = dx30 + Convert.ToInt32(grid.Day30);
                        dx31 = dx31 + Convert.ToInt32(grid.Day31);
                        var day = Convert.ToInt32(grid.Day1) + Convert.ToInt32(grid.Day2) + Convert.ToInt32(grid.Day3) + Convert.ToInt32(grid.Day4) + Convert.ToInt32(grid.Day5) + Convert.ToInt32(grid.Day6) + Convert.ToInt32(grid.Day7) + Convert.ToInt32(grid.Day8) + Convert.ToInt32(grid.Day9) + Convert.ToInt32(grid.Day10) + Convert.ToInt32(grid.Day11) + Convert.ToInt32(grid.Day12) + Convert.ToInt32(grid.Day13) + Convert.ToInt32(grid.Day14) + Convert.ToInt32(grid.Day15) + Convert.ToInt32(grid.Day16) + Convert.ToInt32(grid.Day17) + Convert.ToInt32(grid.Day18) + Convert.ToInt32(grid.Day19) + Convert.ToInt32(grid.Day20) + Convert.ToInt32(grid.Day21) + Convert.ToInt32(grid.Day22) + Convert.ToInt32(grid.Day23) + Convert.ToInt32(grid.Day24) + Convert.ToInt32(grid.Day25) + Convert.ToInt32(grid.Day26) + Convert.ToInt32(grid.Day27) + Convert.ToInt32(grid.Day28) + Convert.ToInt32(grid.Day29) + Convert.ToInt32(grid.Day30) + Convert.ToInt32(grid.Day31);
                        totalLeaveHour = totalLeaveHour + day;

                    }

                }
                if (dt1 > 8)
                {
                    dt1 = 8;
                }
                if (dt2 > 8)
                {
                    dt2 = 8;
                }
                if (dt3 > 8)
                {
                    dt3 = 8;
                }
                if (dt4 > 8)
                {
                    dt4 = 8;
                }
                if (dt5 > 8)
                {
                    dt5 = 8;
                }
                if (dt6 > 8)
                {
                    dt6 = 8;
                }
                if (dt7 > 8)
                {
                    dt7 = 8;
                }
                if (dt8 > 8)
                {
                    dt8 = 8;
                }
                if (dt9 > 8)
                {
                    dt9 = 8;
                }
                if (dt10 > 8)
                {
                    dt10 = 8;
                }
                if (dt11 > 8)
                {
                    dt11 = 8;
                }
                if (dt12 > 8)
                {
                    dt12 = 8;
                }
                if (dt13 > 8)
                {
                    dt13 = 8;
                }
                if (dt14 > 8)
                {
                    dt14 = 8;
                }
                if (dt15 > 8)
                {
                    dt15 = 8;
                }
                if (dt16 > 8)
                {
                    dt16 = 8;
                }
                if (dt17 > 8)
                {
                    dt17 = 8;
                }
                if (dt18 > 8)
                {
                    dt18 = 8;
                }
                if (dt19 > 8)
                {
                    dt19 = 8;
                }
                if (dt20 > 8)
                {
                    dt20 = 8;
                }
                if (dt21 > 8)
                {
                    dt21 = 8;
                }
                if (dt22 > 8)
                {
                    dt22 = 8;
                }
                if (dt23 > 8)
                {
                    dt23 = 8;
                }
                if (dt24 > 8)
                {
                    dt24 = 8;
                }
                if (dt25 > 8)
                {
                    dt25 = 8;
                }
                if (dt26 > 8)
                {
                    dt26 = 8;
                }
                if (dt27 > 8)
                {
                    dt27 = 8;
                }
                if (dt28 > 8)
                {
                    dt28 = 8;
                }
                if (dt29 > 8)
                {
                    dt29 = 8;
                }
                if (dt30 > 8)
                {
                    dt30 = 8;
                }
                if (dt31 > 8)
                {
                    dt31 = 8;
                }
                if (dx1 > 8)
                {
                    dx1 = 8;
                }
                if (dx2 > 8)
                {
                    dx2 = 8;
                }
                if (dx3 > 8)
                {
                    dx3 = 8;
                }
                if (dx4 > 8)
                {
                    dx4 = 8;
                }
                if (dx5 > 8)
                {
                    dx5 = 8;
                }
                if (dx6 > 8)
                {
                    dx6 = 8;
                }
                if (dx7 > 8)
                {
                    dx7 = 8;
                }
                if (dx8 > 8)
                {
                    dx8 = 8;
                }
                if (dx9 > 8)
                {
                    dx9 = 8;
                }
                if (dx10 > 8)
                {
                    dx10 = 8;
                }
                if (dx11 > 8)
                {
                    dx11 = 8;
                }
                if (dx12 > 8)
                {
                    dx12 = 8;
                }
                if (dx13 > 8)
                {
                    dx13 = 8;
                }
                if (dx14 > 8)
                {
                    dx14 = 8;
                }
                if (dx15 > 8)
                {
                    dx15 = 8;
                }
                if (dx16 > 8)
                {
                    dx16 = 8;
                }
                if (dx17 > 8)
                {
                    dx17 = 8;
                }
                if (dx18 > 8)
                {
                    dx18 = 8;
                }
                if (dx19 > 8)
                {
                    dx19 = 8;
                }
                if (dx20 > 8)
                {
                    dx20 = 8;
                }
                if (dx21 > 8)
                {
                    dx21 = 8;
                }
                if (dx22 > 8)
                {
                    dx22 = 8;
                }
                if (dx23 > 8)
                {
                    dx23 = 8;
                }
                if (dx24 > 8)
                {
                    dx24 = 8;
                }
                if (dx25 > 8)
                {
                    dx25 = 8;
                }
                if (dx26 > 8)
                {
                    dx26 = 8;
                }
                if (dx27 > 8)
                {
                    dx27 = 8;
                }
                if (dx28 > 8)
                {
                    dx28 = 8;
                }
                if (dx29 > 8)
                {
                    dx29 = 8;
                }
                if (dx30 > 8)
                {
                    dx30 = 8;
                }
                if (dx31 > 8)
                {
                    dx31 = 8;
                }

                totalWorkingHour = dt1 + dt2 + dt3 + dt4 + dt5 + dt6 + dt7 + dt8 + dt9 + dt10 + dt11 + dt12 + dt13 + dt14 + dt15 + dt16 + dt17 + dt18 + dt19 + dt20 + dt21 + dt22 + dt23 + dt24 + dt25 + dt26 + dt27 + dt28 + dt29 + dt30 + dt31;
                totalLeaveHour = dx1 + dx2 + dx3 + dx4 + dx5 + dx6 + dx7 + dx8 + dx9 + dx10 + dx11 + dx12 + dx13 + dx14 + dx15 + dx16 + dx17 + dx18 + dx19 + dx20 + dx21 + dx22 + dx23 + dx24 + dx25 + dx26 + dx27 + dx28 + dx29 + dx30 + dx31;

                if (totalLeaveHour % 8 == 0)
                {
                    tevm.TotalLeaveHour = totalLeaveHour / 8 + "";
                }
                else if (totalLeaveHour == 0)
                {
                    tevm.TotalLeaveHour = "0";
                }
                else
                {
                    double check2 = (double)totalLeaveHour / 8;
                    tevm.TotalLeaveHour = check2.ToString("0.0");
                }
                if (totalWorkingHour % 8 == 0)
                {
                    tevm.TotalWorkingHour = totalWorkingHour / 8 + " / " + tevm.WorkingDaysOfMonth;
                }
                else if (totalWorkingHour == 0)
                {
                    tevm.TotalWorkingHour = "0";
                }
                else
                {
                    double check1 = (double)totalWorkingHour / 8;
                    tevm.TotalWorkingHour = check1.ToString("0.0") + " / " + tevm.WorkingDaysOfMonth;
                }

                tevm.ProjectCount = project;
                //tevm.Status = 1;
                tevm.SubmittedBy = tevm.EmpID;
                DateTime mont1 = Convert.ToDateTime(DateTime.Now);
                String mn = mont1.Month.ToString();
                String yy = mont1.Year.ToString();
                String dd = mont1.Day.ToString();
                logger.Info("trace0:");
                tevm.SubmittedDate = mn + '/' + dd + '/' + yy;
                logger.Info("trace1:");

                var result = 0;
                logger.Info("trace2:");

                logger.Info("trace3:");
                result = supplierService.SaveDraft(tevm);


                var repmanager = tevm.ManagerID;
                var repmngr = employeeService.getAllEmployees().Where(a => a.UserID == repmanager).Select(a => a.eng_address_master.Email).SingleOrDefault();
                var repmngrname = employeeService.getAllEmployees().Where(a => a.UserID == repmanager).Select(a => a.FullName).SingleOrDefault();
                var empname = employeeService.getAllEmployees().Where(a => a.UserID == tevm.EmpID).Select(a => a.FullName).SingleOrDefault();
                var director = userServices.getAllUsers().Where(a => a.GroupID == 1023).Select(a => a.UserName).SingleOrDefault();


                if (result > 0)
                {

                    var sub = "";
                    var to = "";
                    var cc = new List<String>();
                    var body = "";
                    var hrmail = employeeService.getAllEmployees().Where(a => a.GroupID == 1030).Select(a => a.eng_address_master.Email).FirstOrDefault();

                    sub = sub + "TimeSheet Submission ";
                    var cpy = "Smart Timesheet System Admin";
                    to = repmngr + ',' + hrmail;
                    cc.Add(director);
                    string date = DateTime.Now.ToString("dd-MM-yyyy");
                    var month = Convert.ToDateTime(tevm.Month).ToString("MMMM");
                    body = body + "<div>Hi " + repmngrname + ", </div><br>";
                    body = body + "<div> " + empname + " has Submitted their TimeSheet for " + month + "</div><br>";

                    body = body + "<div>Please login to your account to know more details about the leave application.</div><br><br>";
                    body = body + "<div>Thanks & Regards,</div>";
                    body = body + cpy + "<br><br>";
                    //AppSettings.sendEmail(sub, body, to, cc);
                    var mailService = new MailService();
                    mailService.SendMailUsingMailKit(to, sub, body, cc, true);


                    return getSuccessfulOperation();
                }
                else
                {
                    return getFailedOperation();
                }



            }
            catch (Exception ex)
            {
                logger.Debug("Time Entry Edit Error:");
                logger.Debug(ex.Message);
                logger.Debug(ex.StackTrace);
            }

            return View(tevm);
        }
        public ActionResult ProjectNewReportIndex()
        {
            var filter = new FilterViewModel(); // Initialize filter model

            // Fetch all active projects
            var project = supplierService.getAllProjects().Where(a => a.IsActive == 1).ToList();

            // Extract distinct project names for dropdown
            var prjname = supplierService.getAllProjects().Where(a => a.IsActive == 1).Select(a => a.ProjectName).Distinct().ToList();
            prjname.Insert(0, "Select"); // Add default option at top

            ViewBag.ProjectName = new SelectList(prjname); // Bind to dropdown in view

            filter.eng_project = project; // Assign project list to filter model

            return View(filter); // Return view with filter data
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProjectNewReportIndex(FilterViewModel filter)
        {
            if (ModelState.IsValid)
            {
                var fil = new FilterViewModel(); // Initialize a new filter view model

                // Fetch distinct project names for dropdown
                var prjname = supplierService.getAllProjects().Where(a => a.IsActive == 1).Select(a => a.ProjectName).Distinct().ToList();
                prjname.Insert(0, "Select"); // Add default option

                if (filter.ProjectName != "Select")
                {
                    // Filter projects by selected name
                    var project = supplierService.getAllProjects().Where(a => a.IsActive == 1 && a.ProjectName == filter.ProjectName).ToList();
                    fil.eng_project = project; // Assign filtered list
                    ViewBag.ProjectName = new SelectList(prjname, filter.ProjectName); // Maintain selected value in dropdown
                }
                else
                {
                    // If "Select" is chosen, return all active projects
                    var project = supplierService.getAllProjects().Where(a => a.IsActive == 1).ToList();
                    fil.eng_project = project;
                    ViewBag.ProjectName = new SelectList(prjname); // Reset dropdown
                }

                return View(fil); // Return view with filtered project data
            }
            return View(); // If model state is invalid, return default view
        }



        // GET: Supplier/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                // Return 400 Bad Request if ID is not provided
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Fetch project using the supplier service (based on provided ID or 0 if null)
            var project = supplierService.getProject(id ?? default(int));

            if (project == null)
            {
                // Return 404 Not Found if no project is found
                return HttpNotFound();
            }

            // Optional: dropdown lists commented out for future use
            // ViewBag.IndustryID = new SelectList(clientService.getAllIndustries(), "Id", "Fn_title", supplier.IndustryID);
            // ViewBag.AddressID = new SelectList(employeeService.getAddresses(), "AddressID", "Email", supplier.AddressID);

            return View(project); // Return project details to view
        }

        #region Payroll

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeSalaryIndex()
        {
            // Fetch all active payroll records and return them to the view
            return View(supplierService.getAllPayrolls().Where(a => a.IsActive == 1).ToList());
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeSalaryCreate()
        {
            // Fetch all active employees excluding groups 5, 1023, and 1
            var Employee = employeeService.getAllEmployees().Where(a => (a.GroupID != 5 && a.GroupID != 1) && a.IsActive == 1).ToList();

            // Insert a default "Select" option at the top of the employee list
            Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "--Select-" });

            // Prepare the employee dropdown list with concatenated FullName and EmpID
            ViewBag.EmpID = new SelectList(from s in Employee
                                           select new
                                           {
                                               UserID = s.UserID,
                                               FullName = s.FullName + "-" + s.EmpID
                                           }, "UserID", "FullName");

            // Fetch all currency types for currency dropdown
            var Currencytype = supplierService.getAllCurrency().ToList();
            ViewBag.Currencytype = new SelectList(Currencytype, "ID", "CurrencyCode", Currencytype);

            // Return the view for creating employee salary
            return View();
        }


        [HttpPost] 
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeSalaryCreate(PayrollViewModel eng_payroll)
        {
            logger.Info("return 1");

            // Convert StartDate to MM/dd/yyyy format
            if (!string.IsNullOrEmpty(eng_payroll.StartDate))
                eng_payroll.StartDate = DateTime.ParseExact(eng_payroll.StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            // Convert EndDate to MM/dd/yyyy format
            if (!string.IsNullOrEmpty(eng_payroll.EndDate))
                eng_payroll.EndDate = DateTime.ParseExact(eng_payroll.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            // Set metadata for audit
            eng_payroll.CreatedBy = userServices.getAllUsers().Where(a => a.UserID == AppSession.GetCurrentUserId()).Select(a => a.EmpID).FirstOrDefault();
            eng_payroll.CreatedDate = DateTime.Now;
            eng_payroll.IsActive = 1;

            logger.Info("return 2");

            // Parse EndDate and derive MonthYear field
            var month = DateTime.ParseExact(eng_payroll.EndDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
            logger.Info("return 3");
            var lastMonthDateTime = month.Month;
            var lastYearDateTime = month.Year;
            var temonth = lastMonthDateTime.ToString().PadLeft(2, '0') + "/01/" + lastYearDateTime;
            logger.Info("return 4");
            eng_payroll.MonthYear = temonth;

            // Get employee details
            var emp = employeeService.getAllEmployees().Where(a => a.UserID == eng_payroll.EmpID).SingleOrDefault();

            // Check if payroll dates are before DOJ
            if ((Convert.ToDateTime(eng_payroll.StartDate) < Convert.ToDateTime(emp.DoJ) || Convert.ToDateTime(eng_payroll.EndDate) < Convert.ToDateTime(emp.DoJ)) && Convert.ToDateTime(eng_payroll.PayDate) < Convert.ToDateTime(emp.DoJ))
            {
                return getFailedOperation("DOJCheck");
            }

            // Check for duplicate payroll entry
            var paydetails = supplierService.getAllPayrolls().Where(a => a.EmpID == eng_payroll.EmpID && a.IsActive == 1).ToList();
            foreach (var item in paydetails)
            {
                if (Convert.ToDateTime(item.StartDate) == Convert.ToDateTime(eng_payroll.StartDate) || Convert.ToDateTime(item.EndDate) == Convert.ToDateTime(eng_payroll.EndDate) && (Convert.ToDateTime(item.PayDate) == Convert.ToDateTime(eng_payroll.PayDate)))
                {
                    return getFailedOperation("payrollExist");
                }
            }

            // Validate start and end date range
            DateTime sd = Convert.ToDateTime(eng_payroll.StartDate);
            DateTime ed = Convert.ToDateTime(eng_payroll.EndDate);
            if (ed < sd)
            {
                return getFailedOperation("DatesNotValid");
            }

            // Check for excessive day range
            TimeSpan duration = Convert.ToDateTime(eng_payroll.EndDate) - Convert.ToDateTime(eng_payroll.StartDate);
            int days = duration.Days;
            if (days >= 31)
            {
                return getFailedOperation("Days");
            }

            // Calculate Net Salary
            var net = Convert.ToDecimal(eng_payroll.EarningAmount1) + Convert.ToDecimal(eng_payroll.EarningAmount2) + Convert.ToDecimal(eng_payroll.EarningAmount3) -
                      Convert.ToDecimal(eng_payroll.DeductionAmount1) - Convert.ToDecimal(eng_payroll.DeductionAmount2) - Convert.ToDecimal(eng_payroll.DeductionAmount3) +
                      Convert.ToDecimal(eng_payroll.ReimbursementAmount1) + Convert.ToDecimal(eng_payroll.ReimbursementAmount2);
            eng_payroll.NetSalary = Convert.ToString(net);

            logger.Info("return 5");

            // Save payroll record
            var result = supplierService.CreatePayroll(eng_payroll);
            logger.Info("return 6");

            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }

            return View(eng_payroll);
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeSalaryEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest); // Validate ID
            }

            var EmpSalary = supplierService.getEmployeeSalary(id ?? default(int)); // Get payroll details

            // Get eligible employees
            var Employee = employeeService.getAllEmployees()
                .Where(a => a.GroupID != 5 && a.GroupID != 1023 && a.GroupID != 1 && a.IsActive == 1)
                .ToList();

            // Bind employee dropdown
            Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "--Select-" });
            ViewBag.EmpID = new SelectList(
                from s in Employee
                select new
                {
                    UserID = s.UserID,
                    FullName = s.FullName + "-" + s.EmpID
                },
                "UserID",
                "FullName",
                EmpSalary.EmpID
            );

            // Bind currency dropdown
            var Currencytype = supplierService.getAllCurrency().ToList();
            Currencytype.Insert(0, new CurrencyViewModel() { ID = 0, CurrencyCode = "--Select--" });
            ViewBag.Currencytype = new SelectList(Currencytype, "ID", "CurrencyCode", EmpSalary.CurrencyType);

            // Get currency symbol
            EmpSalary.CurrencySymbol = supplierService.getAllCurrency()
                .Where(a => a.ID == EmpSalary.CurrencyType)
                .Select(a => a.CurrencySymbol)
                .SingleOrDefault();

            if (EmpSalary == null)
            {
                return HttpNotFound(); // Handle missing record
            }

            // Set employee group name
            EmpSalary.Groupname = EmpSalary.eng_employee_profile.eng_usergroup.GroupName;

            // Format DOJ to dd/MM/yyyy
            if (!string.IsNullOrEmpty(EmpSalary.eng_employee_profile.DoJ))
            {
                EmpSalary.doj = DateTime.ParseExact(
                    EmpSalary.eng_employee_profile.DoJ,
                    "dd/MM/yyyy hh:mm:ss",
                    CultureInfo.InvariantCulture
                ).ToString("dd/MM/yyyy");
            }

            return View(EmpSalary); // Return view with populated data
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeSalaryEdit(PayrollViewModel eng_payroll)
        {
            // Parse PayDate from "dd/MM/yyyy" to "MM/dd/yyyy" format for consistency
            if (!string.IsNullOrEmpty(eng_payroll.PayDate))
                eng_payroll.PayDate = DateTime.ParseExact(eng_payroll.PayDate, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                                           .ToString("MM/dd/yyyy");

            // Determine previous month and year for MonthYear field
            var month = DateTime.ParseExact(eng_payroll.PayDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
            var lastMonthDateTime = month.AddMonths(-1).Month;
            var lastYearDateTime = month.AddMonths(-1).Year;
            var temonth = lastMonthDateTime.ToString().PadLeft(2, '0') + "/01/" + lastYearDateTime;
            eng_payroll.MonthYear = temonth;

            // Calculate Net Salary: Total Earnings - Total Deductions + Total Reimbursements
            var net = Convert.ToDecimal(eng_payroll.EarningAmount1)
                    + Convert.ToDecimal(eng_payroll.EarningAmount2)
                    + Convert.ToDecimal(eng_payroll.EarningAmount3)
                    - Convert.ToDecimal(eng_payroll.DeductionAmount1)
                    - Convert.ToDecimal(eng_payroll.DeductionAmount2)
                    - Convert.ToDecimal(eng_payroll.DeductionAmount3)
                    + Convert.ToDecimal(eng_payroll.ReimbursementAmount1)
                    + Convert.ToDecimal(eng_payroll.ReimbursementAmount2);
            eng_payroll.NetSalary = Convert.ToString(net);

            // Set audit fields
            eng_payroll.UpdatedBy = userServices.getAllUsers()
                                                .Where(a => a.UserID == AppSession.GetCurrentUserId())
                                                .Select(a => a.EmpID)
                                                .FirstOrDefault();
            eng_payroll.UpdatedDate = DateTime.Now;

            // Update payroll record in the database
            var result = supplierService.SavePayroll(eng_payroll);

            // Return appropriate response based on operation success
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }

            // return View(eng_payroll); // In case of validation errors (currently commented out)
        }


        // GET: Displays salary details for a specific employee based on payroll ID
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeSalaryDetails(int? id)
        {
            // Check if ID is not provided
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest); // Return 400 Bad Request

            // Fetch payroll details using the provided ID
            var payroll = supplierService.getEmployeeSalary(id.Value);

            // If no payroll record is found, return 404 Not Found
            if (payroll == null)
                return HttpNotFound();

            // Render the view with payroll data
            return View(payroll);
        }


        // GET: Displays the salary record to confirm deletion
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeSalaryDelete(int? id)
        {
            // Check if the ID is null (invalid request)
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest); // Return 400 Bad Request
            }

            // Find the payroll record from the database by ID
            eng_payroll eng_payroll = db.eng_payroll.Find(id);

            // If the payroll record does not exist, return 404 Not Found
            if (eng_payroll == null)
            {
                return HttpNotFound();
            }

            // Render the delete confirmation view with payroll data
            return View(eng_payroll);
        }


        // POST: Supplier/Delete/5
        // POST: Confirms and processes the deletion of the employee's salary record
        [HttpPost, ActionName("EmployeeSalaryDelete")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EmployeeSalaryDeleteConfirmed(int id)
        {
            // Call the service method to delete the payroll record by ID
            var result = supplierService.DeleteEmployeeSalary(id);

            // If deletion was successful, return a success operation
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                // If deletion failed, return a failed operation
                return getFailedOperation();
            }
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult EMPWorkingDaysDetails(string EndDate)
        {
            Boolean result = EndDate.Contains('*');
            logger.Info(result);
            if (result)
            {
                // Split the EndDate string into two parts using '*' (e.g., "30/06/2025*101")
                string[] Parts = EndDate.Split('*');
                logger.Info(Parts[0] + Parts[1] + "date id");

                // Parse the date portion (first part) using "dd/MM/yyyy" format
                var month = DateTime.ParseExact(Parts[0], "dd/MM/yyyy", CultureInfo.InvariantCulture);

                // Extract month and year from parsed date
                var CurrentMonthDateTime = month.Month;
                var CurrentYearDateTime = month.Year;

                // Construct the first day of that month as a string in "MM/dd/yyyy HH:mm:ss" format
                var temonth = CurrentMonthDateTime.ToString().PadLeft(2, '0') + "/01/" + CurrentYearDateTime + " 00:00:00";

                // Convert the constructed string to DateTime
                DateTime dt2 = DateTime.ParseExact(temonth, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                logger.Info(dt2 + "monthconvertion");

                // Extract employee ID from second part
                var emp = Convert.ToInt16(Parts[1]);

                // Fetch Time Entry Master for the given employee and month
                var tevmnew = supplierService.getTEMaster(emp, dt2);

                // Get employee details by UserID
                var list = employeeService.getAllEmployees().Where(a => a.UserID == Convert.ToInt16(Parts[1])).SingleOrDefault();

                // Format the employee’s Date of Joining based on system's date format
                var dt = Convert.ToDateTime(list.DoJ).ToString(Eng360Web.Models.Utility.AppSettings.GetDateFormat());

                // Retrieve all leaves for the employee
                var leave = supplierService.getAllLeaveMaster().Where(a => a.EmpID == Convert.ToInt16(Parts[1])).ToList();

                // Prepare categorized leave lists
                var al = new List<LeaveMasViewModel>();  // Annual Leave
                var ml = new List<LeaveMasViewModel>();  // Medical Leave
                var lop = new List<LeaveMasViewModel>(); // Loss of Pay
                var fl = new List<LeaveMasViewModel>();  // Flexi Leave

                // Iterate over each leave entry
                foreach (LeaveMasViewModel item in leave)
                {
                    // Parse leave duration range
                    DateTime FromDate = DateTime.Parse(item.FromDate);
                    DateTime ToDate = DateTime.Parse(item.ToDate);

                    // Iterate over each day in the leave period
                    for (var dx = FromDate; dx <= ToDate; dx = dx.AddDays(1))
                    {
                        if (item.LeaveId == 1) // Medical Leave
                        {
                            item.date = Convert.ToString(dx);
                            ml.Add(item);
                        }
                        else if (item.LeaveId == 2) // Annual Leave
                        {
                            item.date = Convert.ToString(dx);
                            al.Add(item);
                        }
                        else if (item.LeaveId == 4) // Loss of Pay
                        {
                            item.date = Convert.ToString(dx);
                            lop.Add(item);
                        }
                        else if (item.eng_leave_settings.LeaveName == "Flexi Leave") // Flexi Leave
                        {
                            item.date = Convert.ToString(dx);
                            logger.Info("fl" + fl);
                            fl.Add(item);
                        }
                    }
                }

                // Filter Annual Leaves (AL) to exclude Saturdays and Sundays
                var ALwithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in al)
                {
                    // Skip weekends
                    if (Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Sunday || Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Saturday)
                    {
                        continue;
                    }
                    else
                    {
                        ALwithoutsatandsunday.Add(item);
                    }
                }

                // Filter Medical Leaves (ML) to exclude Saturdays and Sundays
                var MLwithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in ml)
                {
                    // Skip weekends
                    if (Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Sunday || Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Saturday)
                    {
                        continue;
                    }
                    else
                    {
                        MLwithoutsatandsunday.Add(item);
                    }
                }

                // Filter Loss of Pay (LOP) leaves to exclude Saturdays and Sundays
                var LOPwithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in lop)
                {
                    // Skip weekends
                    if (Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Sunday || Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Saturday)
                    {
                        continue;
                    }
                    else
                    {
                        LOPwithoutsatandsunday.Add(item);
                    }
                }

                // Filter Flexi Leaves (FL) to exclude Saturdays and Sundays
                var FLwithoutsatandsunday = new List<LeaveMasViewModel>();
                foreach (var item in fl)
                {
                    // Skip weekends
                    if (Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Sunday || Convert.ToDateTime(item.date).DayOfWeek == DayOfWeek.Saturday)
                    {
                        continue;
                    }
                    else
                    {
                        logger.Info(FLwithoutsatandsunday); // Log the filtered Flexi leave list
                        FLwithoutsatandsunday.Add(item);
                    }
                }

                // Final list of Annual Leave (AL) days excluding weekends and holidays
                var ALworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in ALwithoutsatandsunday)
                {
                    var s = 0;

                    // Fetch all active non-flexi holidays
                    var dates = supplierService.getAllHoliday()
                        .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                        .Select(a => a.Date).ToList();

                    // Check if the leave day is a holiday
                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);

                        if (Convert.ToDateTime(item.date).Month == sDate.Month &&
                            Convert.ToDateTime(item.date).Year == sDate.Year &&
                            Convert.ToDateTime(item.date).Day == sDate.Day)
                        {
                            s = s + 1;
                        }
                    }

                    // Add the date to working days if it's not a holiday
                    if (s == 0)
                    {
                        ALworkingdays.Add(item);
                    }
                }

                // Final list of Medical Leave (ML) working days
                var MLworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in MLwithoutsatandsunday)
                {
                    var s = 0;
                    var dates = supplierService.getAllHoliday()
                        .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                        .Select(a => a.Date).ToList();

                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);

                        if (Convert.ToDateTime(item.date).Month == sDate.Month &&
                            Convert.ToDateTime(item.date).Year == sDate.Year &&
                            Convert.ToDateTime(item.date).Day == sDate.Day)
                        {
                            s = s + 1;
                        }
                    }

                    if (s == 0)
                    {
                        MLworkingdays.Add(item);
                    }
                }

                // Final list of Loss of Pay (LOP) working days
                var LOPworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in LOPwithoutsatandsunday)
                {
                    var s = 0;
                    var dates = supplierService.getAllHoliday()
                        .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                        .Select(a => a.Date).ToList();

                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);

                        if (Convert.ToDateTime(item.date).Month == sDate.Month &&
                            Convert.ToDateTime(item.date).Year == sDate.Year &&
                            Convert.ToDateTime(item.date).Day == sDate.Day)
                        {
                            s = s + 1;
                        }
                    }

                    if (s == 0)
                    {
                        LOPworkingdays.Add(item);
                    }
                }

                // Final list of Flexi Leave (FL) working days
                var FLworkingdays = new List<LeaveMasViewModel>();
                foreach (var item in FLwithoutsatandsunday)
                {
                    var s = 0;
                    var dates = supplierService.getAllHoliday()
                        .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                        .Select(a => a.Date).ToList();

                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);

                        if (Convert.ToDateTime(item.date).Month == sDate.Month &&
                            Convert.ToDateTime(item.date).Year == sDate.Year &&
                            Convert.ToDateTime(item.date).Day == sDate.Day)
                        {
                            s = s + 1;
                        }
                    }

                    if (s == 0)
                    {
                        logger.Info(FLworkingdays); // Log current flexi leave working days
                        FLworkingdays.Add(item);
                    }
                }

                // Initialize AL leave list and counter
                var ALLeaveList = new List<LeaveMasViewModel>();
                double ALCount = 0;
                foreach (var item in ALworkingdays)
                {
                    // Filter only leaves for current month and year
                    if (Convert.ToDateTime(item.date).Month == CurrentMonthDateTime && Convert.ToDateTime(item.date).Year == CurrentYearDateTime)
                    {
                        ALLeaveList.Add(item); // Add to final list

                        // Count as 0.5 for half-day leave
                        if (item.HalfDay == "True")
                        {
                            ALCount = ALCount + 0.5;
                        }
                        else
                        {
                            ALCount = ALCount + 1;
                        }
                    }
                }

                // Initialize ML leave list and counter
                var MLLeaveList = new List<LeaveMasViewModel>();
                double MLCount = 0;
                foreach (var item in MLworkingdays)
                {
                    if (Convert.ToDateTime(item.date).Month == CurrentMonthDateTime && Convert.ToDateTime(item.date).Year == CurrentYearDateTime)
                    {
                        MLLeaveList.Add(item);
                        if (item.HalfDay == "True")
                        {
                            MLCount = MLCount + 0.5;
                        }
                        else
                        {
                            MLCount = MLCount + 1;
                        }
                    }
                }

                // Initialize LOP leave list and counter
                var LOPLeaveList = new List<LeaveMasViewModel>();
                double LOPCount = 0;
                foreach (var item in LOPworkingdays)
                {
                    if (Convert.ToDateTime(item.date).Month == CurrentMonthDateTime && Convert.ToDateTime(item.date).Year == CurrentYearDateTime)
                    {
                        LOPLeaveList.Add(item);
                        if (item.HalfDay == "True")
                        {
                            LOPCount = LOPCount + 0.5;
                        }
                        else
                        {
                            LOPCount = LOPCount + 1;
                        }
                    }
                }

                // Initialize Flexi Leave list and counter
                var FLLeaveList = new List<LeaveMasViewModel>();
                double FLCount = 0;
                foreach (var item in FLworkingdays)
                {
                    if (Convert.ToDateTime(item.date).Month == CurrentMonthDateTime && Convert.ToDateTime(item.date).Year == CurrentYearDateTime)
                    {
                        logger.Info(FLLeaveList);
                        FLLeaveList.Add(item);
                        if (item.HalfDay == "True")
                        {
                            FLCount = FLCount + 0.5;
                        }
                        else
                        {
                            FLCount = FLCount + 1;
                        }
                    }
                }

                // Get total number of days in the selected month
                int days = DateTime.DaysInMonth(CurrentYearDateTime, CurrentMonthDateTime);
                logger.Info(days);

                // Generate list of all dates in that month
                var ret = new List<DateTime>();
                for (int i = 1; i <= days; i++)
                {
                    ret.Add(new DateTime(CurrentYearDateTime, CurrentMonthDateTime, i));
                }

                // Filter out weekends (Saturday and Sunday)
                var withoutsatandsunday = new List<DateTime>();
                foreach (var item in ret)
                {
                    if (item.DayOfWeek == DayOfWeek.Sunday || item.DayOfWeek == DayOfWeek.Saturday)
                    {
                        continue;
                    }
                    else
                    {
                        withoutsatandsunday.Add(item);
                    }
                }

                // Now remove holidays from the working days
                var workingdays = new List<DateTime>();
                foreach (var item in withoutsatandsunday)
                {
                    var s = 0;
                    // Get all active holidays (excluding flexi leaves)
                    var dates = supplierService.getAllHoliday()
                                .Where(a => a.IsActive == 1 && a.FlexiLeave == "False")
                                .Select(a => a.Date).ToList();

                    foreach (string day in dates)
                    {
                        logger.Info(day);
                        DateTime sDate = DateTime.Parse(day);

                        // If holiday matches the current item date, mark it
                        if (item.Month == sDate.Month && item.Year == sDate.Year && item.Day == sDate.Day)
                        {
                            s = s + 1;
                        }
                    }

                    // Only keep dates that are not holidays
                    if (s == 0)
                    {
                        workingdays.Add(item);
                    }
                }

                // Capture final leave counts
                logger.Info(MLCount);
                var MlTaken = MLCount;
                logger.Info(ALCount);
                var AlTaken = ALCount;
                logger.Info(LOPCount);
                var LOP = LOPCount;
                logger.Info(FLCount);
                var FLTaken = FLCount;

                // Calculate attendance as: working days - total leaves taken
                var attendence = Convert.ToString(workingdays.Count() - (MlTaken + AlTaken + LOP + FLTaken)) + "/" + workingdays.Count();
                logger.Info(attendence);

                // If no AL data available, return default response
                if (ALLeaveList == null)
                {
                    logger.Info(" return true1");
                    return Json(new
                    {
                        value = "OK",
                        error = "Pay Date Error",
                        attendence = "",
                        MlTaken = "0",
                        AlTaken = "0",
                        LOP = "0",
                        FL = "0",
                        paiddays = "0",
                        DOJ = dt,
                        Group = list.Designation,
                    });
                }

                // Calculate paid days by subtracting LOP from working days
                var paiddays = Convert.ToString(workingdays.Count() - Convert.ToDecimal(LOP));
                logger.Info(" return true2");

                // Return complete JSON response
                return Json(new
                {
                    value = "OK",
                    attendence = attendence,
                    MlTaken = MlTaken,
                    AlTaken = AlTaken,
                    LOP = LOP,
                    paiddays = paiddays,
                    DOJ = dt,
                    Group = list.Designation,
                    salary = list.Salary
                });

            }
            // If EndDate equals "0", return basic OK response
            else if (EndDate == "0")
            {
                logger.Info(" return true3");
                return Json(new
                {
                    value = "OK",
                });
            }
            else
            {
                logger.Info(" return true4");

                // Check if EndDate contains a '/' indicating it's likely a valid date
                Boolean result1 = EndDate.Contains('/');
                if (result1)
                {
                    // If true, return OK response without extra data
                    return Json(new
                    {
                        value = "OK",
                    });
                }
                else
                {
                    // If EndDate is not a date, treat it as an employee ID
                    var list = employeeService.getAllEmployees()
                                .Where(a => a.UserID == Convert.ToInt16(EndDate))
                                .SingleOrDefault();

                    // Fetch and format Date of Joining
                    var dt = Convert.ToDateTime(list.DoJ)
                                    .ToString(Eng360Web.Models.Utility.AppSettings.GetDateFormat());

                    var DOJ = dt;
                    var Group = list.Designation;

                    // Log DOJ and Group details
                    logger.Info(DOJ);
                    logger.Info(Group);

                    // Return employee info as JSON
                    return Json(new
                    {
                        value = "OK",
                        DOJ = DOJ,
                        Group = Group,
                        salary = list.Salary
                    });
                }
            }


        }

        public ActionResult GeneratePayslipEmp(string yearMonth)
        {
            // Split the incoming 'yearMonth' string by '*' to separate year and month
            string[] Parts = yearMonth.Split('*');
            var year = Parts[0];
            var month = Parts[1];

            // Retrieve current user's ID from session
            var userid = AppSession.GetCurrentUserId();

            // Get user details based on userID
            var emp = userServices.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();

            logger.Info("check 1");

            // Extract employee ID from user record
            var actualempid = emp.EmpID;

            // Construct full date string using month and year, and convert to DateTime
            var temonth = month.ToString().PadLeft(2, '0') + "/01/" + year + " 00:00:00";
            DateTime dt2 = DateTime.ParseExact(temonth, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

            logger.Info("check 2");

            try
            {
                logger.Info("check 2.1");
                logger.Info(dt2);
                logger.Info(actualempid);

                // Retrieve payroll record for the employee for the specified month/year if active
                var payroll = supplierService.getAllPayrolls()
                    .Where(a => a.IsActive == 1 && Convert.ToDateTime(a.MonthYear) == dt2 && a.EmpID == actualempid)
                    .SingleOrDefault();

                logger.Info("check 2.2");
                logger.Info(payroll.PayrollID);
                logger.Info("check 2.3");

                // Get client name associated with the payroll’s employee
                var ClientID = clientService.getAllClients()
                    .Where(a => a.ClientID == (employeeService.getAllEmployees()
                        .Where(b => b.UserID == payroll.EmpID)
                        .Select(b => b.ClientID).SingleOrDefault()))
                    .Select(a => a.Company_Name)
                    .SingleOrDefault();

                logger.Info("check 2.4");

                // Attach client name to payroll object
                payroll.ClientID = ClientID;

                logger.Info("check 2.5");

                // Return success with payroll ID
                return Json(new
                {
                    value = "OK",
                    payrollid = payroll.PayrollID
                });
            }
            catch (Exception e)
            {
                // Log exception message
                logger.Info(e.Message);
            }

            logger.Info("check 3");

            // Return success even if payroll not found or exception occurred (no payroll ID)
            return Json(new
            {
                value = "OK",
            });
        }

        public ActionResult Payslip(int? id)
        {
            logger.Info("check pay 1");

            // Check if 'id' is null, return HTTP 400 Bad Request if true
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                logger.Info("check pay 2"); // This line will never be executed due to return above
            }

            // Get current user ID from session
            var userid = AppSession.GetCurrentUserId();

            // Retrieve user details from user ID
            var emp = userServices.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();

            // Extract actual employee ID
            var actualempid = emp.EmpID;

            logger.Info("check pay 2");

            // Get payroll data for the given payslip ID
            var payroll = supplierService.getEmployeeSalary(id ?? default(int));
            if (payroll == null)
            {
                return HttpNotFound();
            }
            if (!AuthorizationService.CanAccessSalaryOrPayslip(AuthorizationService.GetCurrentContext(), payroll.EmpID))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            logger.Info("check pay 5");

            // Retrieve client name associated with the employee in the payroll
            var ClientID = clientService.getAllClients()
                .Where(a => a.ClientID == (employeeService.getAllEmployees()
                    .Where(b => b.UserID == payroll.EmpID)
                    .Select(b => b.ClientID)
                    .SingleOrDefault()))
                .Select(a => a.Company_Name)
                .SingleOrDefault();

            // Attach client name to payroll object
            payroll.ClientID = ClientID;

            logger.Info("check pay 6");

            // Check if employee belongs to a specific group (e.g., internal vs external)
            if (employeeService.getAllEmployees()
                .Where(a => a.UserID == actualempid)
                .Select(a => a.GroupID)
                .SingleOrDefault() == 1030)
            {
                payroll.IsEmployee = 0; // Non-employee
            }
            else
            {
                payroll.IsEmployee = 1; // Regular employee
            }

            logger.Info("check pay 7");

            // Return the payroll object to the Payslip view
            return View(payroll);
        }

        private string RenderRazorViewToString(string viewName, object model)
        {
            // Assign the passed model to the ViewData
            ViewData.Model = model;

            // Use StringWriter to capture the rendered HTML
            using (var sw = new StringWriter())
            {
                // Find the partial view by name using the view engine
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);

                // Create a ViewContext for rendering the view
                var viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);

                // Render the view to the StringWriter
                viewResult.View.Render(viewContext, sw);

                // Release the view to free up resources
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);

                // Return the rendered view as a string
                return sw.GetStringBuilder().ToString();
            }
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult SendMailPayroll(int? id)
        {
            // Get payroll details for the given ID
            var payroll = supplierService.getEmployeeSalary(id ?? default(int));

            // Fetch client name associated with the employee and assign it to the payroll object
            var ClientID = clientService.getAllClients()
                .Where(a => a.ClientID == (employeeService.getAllEmployees()
                    .Where(b => b.UserID == payroll.EmpID)
                    .Select(b => b.ClientID).SingleOrDefault()))
                .Select(a => a.Company_Name)
                .SingleOrDefault();
            payroll.ClientID = ClientID;

            // Get current user ID from session and fetch employee details
            var userid = AppSession.GetCurrentUserId();
            var emp = userServices.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();
            var actualempid = emp.EmpID;

            // Get HR email of current user
            var hrEmail = employeeService.getAllEmployees()
                .Where(a => a.UserID == actualempid)
                .Select(a => a.eng_address_master.Email)
                .SingleOrDefault();

            // Render payslip view to HTML string
            var htmlstring = RenderRazorViewToString("PayslipPDF", payroll);

            // Convert rendered HTML to PDF
            var pdfObj = AppSettings.ConvertHTMLToPDF(htmlstring);

            // Format payslip month to "MMM-yyyy"
            DateTime mont = Convert.ToDateTime(payroll.MonthYear);
            var mon = mont.ToString("MMM-yyyy");

            // Static company name
            var cpy = "Cybervault innovations and technologies Pvt Ltd";

            // Email subject and body preparation
            var result = 1;
            var body = "";
            var sub = payroll.eng_employee_profile.FirstName + " " + payroll.eng_employee_profile.LastName + " - Payslip for " + mon;
            body = "Dear " + payroll.eng_employee_profile.FirstName + " " + payroll.eng_employee_profile.LastName + ", <br><br>";
            body = body + "Kindly find the attached payslip for the month of " + mon + "<br>";
            body = body + "If you have any queries feel free to contact us<br><br>";
            body = body + "Thanks & Regards,<br>";
            body = body + "Subashree Kannan | HR <br>";
            body = body + cpy + "<br><br>";

            var to = "";
            //var att = new List<string>();

            // Get employee's email address to send the payslip
            logger.Info(payroll.eng_employee_profile.eng_address_master.Email);
            if (payroll.eng_employee_profile.eng_address_master.Email != null && payroll.eng_employee_profile.eng_address_master.Email != "")
            {
                to = payroll.eng_employee_profile.eng_address_master.Email;
            }

            // Placeholder for attachment name (currently unused)
            //att.Add(att + " "); 

            // Send payslip email with subject, body, recipient, and PDF attachment
            //AppSettings.sendEmailPaySlip(sub, body, to, att, pdfObj.ToArray());

            var mailService = new MailService();
            mailService.SendPaySlipUsingMailKit(to, sub, body, pdfObj.ToArray(), null);

            // Return operation status based on result
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult PayslipReport()
        {
            // Initialize a new filter view model to pass data to the view
            var filter = new FilterViewModel();

            // Get current date
            var month = DateTime.Now;

            // Calculate last month and corresponding year
            var lastMonthDateTime = month.AddMonths(-1).Month;
            var lastYearDateTime = month.AddMonths(-1).Year;

            // Format the last month as "MM/01/YYYY 00:00:00" string (may be used for filtering)
            var temonth = lastMonthDateTime.ToString().PadLeft(2, '0') + "/01/" + lastYearDateTime + " 00:00:00";

            // Retrieve all active payroll records
            var payroll = supplierService.getAllPayrolls().Where(a => a.IsActive == 1).ToList();

            // Get active employees who are not part of GroupID 5, 1023, or 1
            var Employee = employeeService.getAllEmployees()
                .Where(a => (a.GroupID != 5 && a.GroupID != 1023 && a.GroupID != 1) && a.IsActive == 1)
                .ToList();

            // Add a default "--Select--" option at the beginning of employee dropdown
            Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "--Select-" });

            // Prepare the employee select list and assign to ViewBag for dropdown binding
            ViewBag.EmpID = new SelectList(from s in Employee
                                           select new
                                           {
                                               UserID = s.UserID,
                                               FullName = s.FullName + "-" + s.EmpID
                                           }, "UserID", "FullName");

            // Attach payroll data to the filter model
            filter.eng_payroll = payroll;

            // Render the view with the filter model
            return View(filter);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult PayslipReport(FilterViewModel filter)
        {
            // Check if model state is valid before proceeding
            if (ModelState.IsValid)
            {
                // Initialize a new filter model to populate the view
                var fil = new FilterViewModel();

                // Fetch all active employees who are not part of excluded GroupIDs
                var Employee = employeeService.getAllEmployees()
                    .Where(a => (a.GroupID != 5 && a.GroupID != 1023 && a.GroupID != 1) && a.IsActive == 1)
                    .ToList();

                // Insert default selection at the top of employee dropdown
                Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "--Select-" });

                // If a specific employee is selected
                if (filter.EmpID != 0)
                {
                    // If Month is not selected
                    if (filter.Monthpayslip == null)
                    {
                        // If Year is also not selected, filter only by employee
                        if (filter.Yearpayslip == null)
                        {
                            var payroll = supplierService.getAllPayrolls()
                                .Where(a => a.IsActive == 1 && a.EmpID == filter.EmpID)
                                .ToList();
                            fil.eng_payroll = payroll;
                        }
                        // Filter by employee and year
                        else
                        {
                            var payroll = supplierService.getAllPayrolls()
                                .Where(a => a.IsActive == 1 &&
                                            a.EmpID == filter.EmpID &&
                                            Convert.ToDateTime(a.MonthYear).Year == Convert.ToInt32(filter.Yearpayslip))
                                .ToList();
                            fil.eng_payroll = payroll;
                        }
                    }
                    // If Month is selected
                    else
                    {
                        // Filter by employee and month
                        if (filter.Yearpayslip == null)
                        {
                            var payroll = supplierService.getAllPayrolls()
                                .Where(a => a.IsActive == 1 &&
                                            a.EmpID == filter.EmpID &&
                                            Convert.ToDateTime(a.MonthYear).Month == Convert.ToInt32(filter.Monthpayslip))
                                .ToList();
                            fil.eng_payroll = payroll;
                        }
                        // Filter by employee, year, and month
                        else
                        {
                            var payroll = supplierService.getAllPayrolls()
                                .Where(a => a.IsActive == 1 &&
                                            a.EmpID == filter.EmpID &&
                                            Convert.ToDateTime(a.MonthYear).Year == Convert.ToInt32(filter.Yearpayslip) &&
                                            Convert.ToDateTime(a.MonthYear).Month == Convert.ToInt32(filter.Monthpayslip))
                                .ToList();
                            fil.eng_payroll = payroll;
                        }
                    }

                    // Set ViewBag with filtered employee selected
                    ViewBag.EmpID = new SelectList(from s in Employee
                                                   select new
                                                   {
                                                       UserID = s.UserID,
                                                       FullName = s.FullName + "-" + s.EmpID
                                                   }, "UserID", "FullName", filter.EmpID);
                }
                // If no employee is selected
                else
                {
                    // Month and Year not selected: get all active payrolls
                    if (filter.Monthpayslip == null)
                    {
                        if (filter.Yearpayslip == null)
                        {
                            var payroll = supplierService.getAllPayrolls()
                                .Where(a => a.IsActive == 1)
                                .ToList();
                            fil.eng_payroll = payroll;
                        }
                        // Filter by year only
                        else
                        {
                            var payroll = supplierService.getAllPayrolls()
                                .Where(a => a.IsActive == 1 &&
                                            Convert.ToDateTime(a.MonthYear).Year == Convert.ToInt32(filter.Yearpayslip))
                                .ToList();
                            fil.eng_payroll = payroll;
                        }
                    }
                    // Filter by month or month + year
                    else
                    {
                        if (filter.Yearpayslip == null)
                        {
                            var payroll = supplierService.getAllPayrolls()
                                .Where(a => a.IsActive == 1 &&
                                            Convert.ToDateTime(a.MonthYear).Month == Convert.ToInt32(filter.Monthpayslip))
                                .ToList();
                            fil.eng_payroll = payroll;
                        }
                        else
                        {
                            var payroll = supplierService.getAllPayrolls()
                                .Where(a => a.IsActive == 1 &&
                                            Convert.ToDateTime(a.MonthYear).Year == Convert.ToInt32(filter.Yearpayslip) &&
                                            Convert.ToDateTime(a.MonthYear).Month == Convert.ToInt32(filter.Monthpayslip))
                                .ToList();
                            fil.eng_payroll = payroll;
                        }
                    }

                    // Populate ViewBag with employee list without selection
                    ViewBag.EmpID = new SelectList(from s in Employee
                                                   select new
                                                   {
                                                       UserID = s.UserID,
                                                       FullName = s.FullName + "-" + s.EmpID
                                                   }, "UserID", "FullName");
                }

                // Return filtered view
                return View(fil);
            }

            // If model state is invalid, return default view
            return View();
        }




        public ActionResult PayslipReportEMP()
        {
            // Initialize a new instance of FilterViewModel to pass to the view
            var filter = new FilterViewModel();

            // Render the PayslipReportEMP view with the empty filter model
            return View(filter);
        }

        public ActionResult GetCurrency(int? currency)
        {
            // Retrieve currency object by its ID from the list of all currencies
            var symbol = supplierService.getAllCurrency()
                .Where(a => a.ID == currency)
                .SingleOrDefault();

            // Return the currency symbol in JSON format
            return Json(new
            {
                value = "OK",
                symbol = symbol.CurrencySymbol,
            });
        }

        public ActionResult DownloadPdf(int id)
        {
            // Fetch payroll record by PayrollID
            var payroll = supplierService.getAllPayrolls()
                .Where(a => a.PayrollID == id)
                .SingleOrDefault();
            if (payroll == null)
            {
                return HttpNotFound();
            }
            if (!AuthorizationService.CanAccessSalaryOrPayslip(AuthorizationService.GetCurrentContext(), payroll.EmpID))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            // Get associated client name using employee's ClientID
            var ClientID = clientService.getAllClients()
                .Where(a => a.ClientID == (employeeService.getAllEmployees()
                    .Where(b => b.UserID == payroll.EmpID)
                    .Select(b => b.ClientID)
                    .SingleOrDefault()))
                .Select(a => a.Company_Name)
                .SingleOrDefault();

            // Assign client name to payroll object
            payroll.ClientID = ClientID;

            // Render Razor view "PayslipPDF" as HTML using payroll data
            var htmlstring = RenderRazorViewToString("PayslipPDF", payroll);

            // Convert HTML content into a PDF object
            var pdfObj = AppSettings.ConvertHTMLToPDF(htmlstring);

            // Format month-year string from payroll date
            DateTime mont = Convert.ToDateTime(payroll.MonthYear);
            var mon = mont.ToString("MMM-yyyy");

            // Construct filename using employee name and payslip month
            var filename = "Payslip" + " " + payroll.eng_employee_profile.FirstName + " " + payroll.eng_employee_profile.LastName + " " + mon;

            // Return PDF file for download with appropriate MIME type and filename
            return File(pdfObj.ToArray(), "application/pdf", filename + ".pdf");
        }

        #endregion




        #region ChangePassword

        public ActionResult ChangePassword()

        {

            return View();

        }





        [HttpPost]

        [ValidateAntiForgeryToken]

        public ActionResult ChangePassword(ChangePasswordViewModel model)

        {

            var sKey = ConfigurationManager.AppSettings["PtStK"];

            SecurityController Scon = new SecurityController();

            var encWord = Scon.Encrypt(sKey, model.OldPassword);

            var userid = AppSession.GetCurrentUserId();

            var emp = userServices.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();

            var actualempid = emp.EmpID;

            var Password = userServices.getAllUsers().Where(a => a.EmpID == actualempid).Select(a => a.Password).SingleOrDefault();

            var returnUser = userServices.getAllUsers().Where(a => a.EmpID == actualempid).SingleOrDefault();

            if (Password == encWord)

            {

                var encnewWord = Scon.Encrypt(sKey, model.NewPassword);

                returnUser.Password = encnewWord;

                var result = userServices.SaveUser(returnUser);

                if (result > 0)

                {

                    return getSuccessfulOperation();

                }

                else

                {

                    return getFailedOperation();

                }

            }

            else

            {

                ViewBag.Password = encWord;



                return View();



            }







        }







        public static string GetRandomPassword(int length)

        {

            const string chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";



            StringBuilder sb = new StringBuilder();

            Random rnd = new Random();



            for (int i = 0; i < length; i++)

            {

                int index = rnd.Next(chars.Length);



                sb.Append(chars[index]);



            }

            return sb.ToString();

        }

        public ActionResult GeneratePassword()

        {

            int length = 8;

            string randompassword = GetRandomPassword(length);



            return Json(new

            {

                value = "OK",

                newpassword = randompassword,



            });

        }

        #endregion


        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult AssetInventoryIndex()
        {
            // Retrieve all asset records from the supplier service
            var asset = supplierService.getAllAssets().ToList();
            // Pass the asset list to the view for rendering
            return View(asset);
        }




        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult AssetCreate()
        {
            // Fetch all active employees excluding GroupID 1023 and 1
            var Employee = employeeService.getAllEmployees()
                .Where(a => (a.GroupID != 1023 && a.GroupID != 1) && a.IsActive == 1)
                .ToList();

            // Insert default "-Select-" option at the top of employee list
            Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

            // Populate employee dropdown in ViewBag with UserID and FullName-EmpID
            ViewBag.EmpID = new SelectList(from s in Employee
                                           select new
                                           {
                                               UserID = s.UserID,
                                               FullName = s.FullName + "-" + s.EmpID
                                           }, "UserID", "FullName");

            // Fetch all currencies
            var Currencytype = supplierService.getAllCurrency().ToList();

            // Insert default "-Select-" option for currencies
            Currencytype.Insert(0, new CurrencyViewModel() { ID = 0, CurrencyCode = "-Select-" });

            // Populate currency dropdown in ViewBag
            ViewBag.CurrencyType = new SelectList(Currencytype, "ID", "CurrencyCode", Currencytype);

            // Fetch list of all countries
            var country_list = supplierService.getAllcountry().ToList();

            // Insert default "-Select-" option for countries
            country_list.Insert(0, new countryViewModel() { id = 0, name = "-Select-" });

            // Populate country dropdown in ViewBag
            ViewBag.Country = new SelectList(country_list, "id", "name");

            // Return the AssetCreate view
            return View();
        }





        [HttpPost]

        [ValidateAntiForgeryToken]

        public ActionResult AssetCreate(AssetInventoryViewModel eng_asset)

        {



            var assetcodelist = supplierService.getAllAssets().Where(a => a.AssetCode == eng_asset.AssetCode).ToList();


            if (assetcodelist.Count == 0)
            {
                // Get current user ID from session
                var userid = AppSession.GetCurrentUserId();

                // Get employee name based on selected EmpID
                var employeename = employeeService.getAllEmployees().Where(a => a.UserID == eng_asset.EmpID).Select(a => a.FullName).FirstOrDefault();
                eng_asset.EmpName = employeename;

                // Set CreatedBy, CreatedDate, UpdatedBy, and UpdatedDate fields
                eng_asset.CreatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
                eng_asset.CreatedDate = DateTime.Now;
                eng_asset.UpdatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
                eng_asset.UpdatedDate = DateTime.Now;

                // Define path for saving uploaded asset files
                string halfPath = "/Asset/AssetBills/" + AppSession.GetCurrentUserId() + "/";
                string path = Path.Combine(Server.MapPath("~/Asset/AssetBills/" + AppSession.GetCurrentUserId() + "/"));

                // Format CostOfPurchase if it does not contain letters
                if (Regex.IsMatch(eng_asset.CostOfPurchase, ".*?[a-zA-Z].*?"))
                {
                    eng_asset.CostOfPurchase = eng_asset.CostOfPurchase;
                }
                else
                {
                    eng_asset.CostOfPurchase = Convert.ToDecimal(eng_asset.CostOfPurchase).ToString("0");
                }

                // Set ToDate based on Stock status and FromDate value
                if (eng_asset.Stock == true)
                {
                    if (eng_asset.FromDate == null)
                    {
                        eng_asset.ToDate = null;
                    }
                    else
                    {
                        eng_asset.ToDate = !string.IsNullOrEmpty(eng_asset.ToDate) ? eng_asset.ToDate : "Present";
                    }
                }
                else
                {
                    if (eng_asset.FromDate == null)
                    {
                        eng_asset.ToDate = null;
                    }
                    else
                    {
                        eng_asset.ToDate = !string.IsNullOrEmpty(eng_asset.ToDate) ? eng_asset.ToDate : "Present";
                    }
                }

                // Validation: Ensure employee is selected when Stock is false
                if (eng_asset.EmpID == 0 && eng_asset.Stock == false)
                {
                    return getFailedOperation("chooseone");
                }

                // Parse DateOfPurchase
                DateTime? dateOfPurchase = null;
                if (!string.IsNullOrEmpty(eng_asset.DateOfPurchase))
                {
                    string dateString = eng_asset.DateOfPurchase.Trim();
                    try
                    {
                        dateOfPurchase = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine("Invalid date format: " + ex.Message);
                        eng_asset.DateOfPurchase = null;
                    }
                }
                else
                {
                    Console.WriteLine("ToDate is null or empty.");
                    eng_asset.DateOfPurchase = null;
                }

                // Get asset details and employee DOJ (date of joining)
                var assetdetails = supplierService.getAllAssets().Where(a => a.AssetID == eng_asset.AssetID).SingleOrDefault();
                var Doj = employeeService.getAllEmployees().Where(a => a.UserID == eng_asset.EmpID).Select(a => a.DoJ).FirstOrDefault();
                var doj = Convert.ToDateTime(Doj).ToString("dd/MM/yyyy");
                DateTime dateofJoin = DateTime.ParseExact(doj, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                // Parse FromDate and ToDate
                DateTime? fromDate = null;
                DateTime? toDate = null;

                if (!string.IsNullOrEmpty(eng_asset.FromDate))
                {
                    fromDate = DateTime.ParseExact(eng_asset.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }

                if (!string.IsNullOrEmpty(eng_asset.ToDate))
                {
                    string dateString = eng_asset.ToDate.Trim();
                    try
                    {
                        DateTime parsedDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        eng_asset.ToDate = parsedDate.ToString("dd/MM/yyyy");
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine("Invalid date format: " + ex.Message);
                        eng_asset.ToDate = null;
                    }
                }
                else
                {
                    Console.WriteLine("ToDate is null or empty.");
                    eng_asset.ToDate = null;
                }

                // Final parse of ToDate
                if (!string.IsNullOrEmpty(eng_asset.ToDate))
                {
                    try
                    {
                        toDate = DateTime.ParseExact(eng_asset.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine("Parsing failed: " + ex.Message);
                        toDate = DateTime.MaxValue;
                    }
                }
                else
                {
                    Console.WriteLine("ToDate is null or empty after processing.");
                    toDate = DateTime.MaxValue;
                }

                // Validation rules for date integrity
                if (fromDate.HasValue && fromDate.Value == dateofJoin)
                {
                    return getFailedOperation("DateofJoinAndFromDateshouldnotbesame");
                }
                else if (fromDate.HasValue && fromDate.Value < dateofJoin)
                {
                    return getFailedOperation("FromDateshouldnotpriortotheDateofJoin");
                }
                else if (fromDate.HasValue && fromDate.Value < dateOfPurchase)
                {
                    return getFailedOperation("FromDateshouldnotpriortotheDateofPurchase");
                }
                else if (toDate.HasValue && toDate.Value < fromDate.Value)
                {
                    return getFailedOperation("ToDateshouldnotpriortotheFromDate");
                }

                // Create asset record in DB
                var result = supplierService.CreateAsset(eng_asset);

                if (result > 0)
                {
                    // Get latest AssetID
                    var list = supplierService.getAllAssets().Select(a => a.AssetID).ToList();
                    var assetId = list.Max(z => z);

                    // Get uploaded bill and label files
                    var billFiles = eng_asset.bill;
                    var labelFiles = eng_asset.label;

                    // Ensure upload directory exists
                    Directory.CreateDirectory(path);

                    int maxCount = Math.Max(billFiles.Count, labelFiles.Count);

                    // Save uploaded files if any
                    if ((eng_asset.bill != null && eng_asset.bill[0] == null) || (eng_asset.label != null && eng_asset.label.Count > 0))
                    {
                        for (int i = 0; i < maxCount; i++)
                        {
                            var billFilename = "";
                            var labelFilename = "";
                            var billFinalPath = "";
                            var labelFinalPath = "";
                            var billHalfPath = "";
                            var labelHalfPath = "";

                            if (i < billFiles.Count && billFiles[i] != null)
                            {
                                billFilename = Path.GetFileName(billFiles[i].FileName);
                                billFinalPath = path + billFilename;
                                billHalfPath = halfPath + billFilename;
                                eng_asset.AssetID = assetId;
                                eng_asset.FileflagBill = 1;
                                supplierService.SaveAsset(eng_asset);
                                billFiles[i].SaveAs(billFinalPath);
                            }

                            if (i < labelFiles.Count && labelFiles[i] != null)
                            {
                                labelFilename = Path.GetFileName(labelFiles[i].FileName);
                                labelFinalPath = path + labelFilename;
                                labelHalfPath = halfPath + labelFilename;
                                eng_asset.FileflagLabel = 1;
                                eng_asset.AssetID = assetId;
                                supplierService.SaveAsset(eng_asset);
                                labelFiles[i].SaveAs(labelFinalPath);
                            }

                            // Save file paths in asset file history
                            QualityDefectFilesViewModel files_ = new QualityDefectFilesViewModel();
                            files_.AssetID = assetId;
                            files_.BillFIleCaption = billFinalPath;
                            files_.BillFilePath = billHalfPath;
                            files_.BillFileName = billFilename;
                            files_.LabelFileCaption = labelFinalPath;
                            files_.LabelFilePath = labelHalfPath;
                            files_.LabelFileName = labelFilename;

                            supplierService.CreateAssetFiles(files_);
                        }
                    }

                    // Create asset history record
                    AssetHistoryViewModel assethistory = new AssetHistoryViewModel();
                    var assetid = list.Max(z => z);

                    assethistory.AssetCode = eng_asset.AssetCode;
                    assethistory.AssetDetails = eng_asset.AssetDetails;
                    assethistory.AssetID = assetid;
                    assethistory.AssetType = eng_asset.AssetType;
                    assethistory.CostOfPurchase = eng_asset.CostOfPurchase;
                    assethistory.DateOfPurchase = eng_asset.DateOfPurchase;
                    assethistory.Description = eng_asset.Description;
                    assethistory.Note = eng_asset.Note;
                    assethistory.EmpID = eng_asset.EmpID;
                    assethistory.EmpName = eng_asset.EmpName;
                    assethistory.Supplier_Name = eng_asset.Supplier_Name;
                    assethistory.Sup_mobilenumber = eng_asset.Sup_mobilenumber;
                    assethistory.Sup_Address = eng_asset.Sup_Address;
                    assethistory.Warrenty = eng_asset.Warrenty;
                    assethistory.Stock = eng_asset.Stock;
                    assethistory.From_Date = eng_asset.FromDate;
                    assethistory.To_Date = eng_asset.ToDate;

                    supplierService.CreateAssetHistory(assethistory);

                    // Success response
                    return getSuccessfulOperation();
                }
                else
                {
                    // Failure response
                    return getFailedOperation();
                }
            }

            else

            {

                return getFailedOperation("assetcodeexist");

            }





        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult AssetEdit(int? id)
        {
            // Check if the ID is null; return BadRequest if so
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve asset details by ID
            var assetlst = supplierService.getAsset(id ?? default(int));

            // Fetch all active employees except group 1023 and 1
            var Employee = employeeService.getAllEmployees()
                            .Where(a => (a.GroupID != 1023 && a.GroupID != 1) && a.IsActive == 1).ToList();

            // If no employee is assigned to asset
            if (assetlst.EmpID == 0)
            {
                // Insert a default "--Select--" option
                Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

                // Populate dropdown without selected value
                ViewBag.EmpID = new SelectList(from s in Employee
                                               select new
                                               {
                                                   UserID = s.UserID,
                                                   FullName = s.FullName + "-" + s.EmpID
                                               }, "UserID", "FullName");
            }
            else
            {
                // Insert default option and pre-select current EmpID
                Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

                ViewBag.EmpID = new SelectList(from s in Employee
                                               select new
                                               {
                                                   UserID = s.UserID,
                                                   FullName = s.FullName + "-" + s.EmpID
                                               }, "UserID", "FullName", assetlst.EmpID);
            }

            // Get list of all currencies
            var Currencytype = supplierService.getAllCurrency().ToList();

            // Determine stock status to show appropriate flag in view
            ViewBag.Instock = assetlst.Stock == true;

            // Populate currency dropdown with or without selected item
            if (assetlst.CurrencyType == 0)
            {
                Currencytype.Insert(0, new CurrencyViewModel() { ID = 0, CurrencyCode = "-Select-" });
                ViewBag.Currencytype = new SelectList(Currencytype, "ID", "CurrencyCode");
            }
            else
            {
                Currencytype.Insert(0, new CurrencyViewModel() { ID = 0, CurrencyCode = "-Select-" });
                ViewBag.Currencytype = new SelectList(Currencytype, "ID", "CurrencyCode", assetlst.CurrencyType);
            }

            // Set currency symbol for display purposes
            assetlst.CurrencySymbol = supplierService.getAllCurrency()
                                          .Where(a => a.ID == assetlst.CurrencyType)
                                          .Select(a => a.CurrencySymbol).SingleOrDefault();

            // Get country list (likely for view rendering)
            var Country = supplierService.getAllcountry().ToList();

            // If no asset found, return 404
            if (assetlst == null)
            {
                return HttpNotFound();
            }

            // Render the view with populated asset data
            return View(assetlst);
        }



        [HttpPost]

        [ValidateAntiForgeryToken]



        public ActionResult AssetEdit(AssetInventoryViewModel eng_asset)

        {
            if (!string.IsNullOrEmpty(eng_asset.DateOfPurchase))
            {
                string dateString = eng_asset.DateOfPurchase.Trim(); // Trim spaces if any

                try
                {
                    // Try parsing the date using the 'MM/dd/yyyy' format
                    DateTime parsedDate = DateTime.ParseExact(dateString, "MM/dd/yyyy", CultureInfo.InvariantCulture);

                    // After successful parsing, format the date to 'dd/MM/yyyy'
                    eng_asset.DateOfPurchase = parsedDate.ToString("dd/MM/yyyy");
                }
                catch (FormatException ex)
                {
                    // Handle the error, e.g., log it or show an error message to the user
                    Console.WriteLine("Invalid date format: " + ex.Message);
                    // Optionally, you can set a default value or notify the user
                }
            }

            //eng_asset.DateOfPurchase = DateTime.ParseExact(eng_asset.DateOfPurchase, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

            var userid = AppSession.GetCurrentUserId();


            var employeename = employeeService.getAllEmployees().Where(a => a.UserID == eng_asset.EmpID).Select(a => a.FullName).FirstOrDefault();

            eng_asset.EmpName = employeename;


            eng_asset.CreatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

            eng_asset.CreatedDate = DateTime.Now;

            eng_asset.UpdatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();



            eng_asset.UpdatedDate = DateTime.Now;



            string halfPath = "/Asset/AssetBills/" + AppSession.GetCurrentUserId() + "/";

            string path = Path.Combine(Server.MapPath("~/Asset/AssetBills/" + AppSession.GetCurrentUserId() + "/"));





            if (Regex.IsMatch(eng_asset.CostOfPurchase, ".*?[a-zA-Z].*?"))
            {
                // If CostOfPurchase contains letters, leave it as is
                eng_asset.CostOfPurchase = eng_asset.CostOfPurchase;
            }
            else
            {
                // Remove decimals and format as an integer without commas
                eng_asset.CostOfPurchase = Convert.ToDecimal(eng_asset.CostOfPurchase).ToString("0");
            }



            var assetdetails = supplierService.getAllAssets().Where(a => a.AssetID == eng_asset.AssetID).SingleOrDefault();
            if (assetdetails.EmpID != eng_asset.EmpID || assetdetails.Stock != eng_asset.Stock)
            {
                if (assetdetails.ToDate == "Present")
                {
                    assetdetails.ToDate = eng_asset.FromDate;
                    eng_asset.ToDate = !string.IsNullOrEmpty(eng_asset.ToDate) ? eng_asset.ToDate : "Present";

                }

            }
            else if (assetdetails.FromDate != eng_asset.FromDate)
            {
                if (assetdetails.ToDate == "Present")
                {

                    eng_asset.ToDate = !string.IsNullOrEmpty(eng_asset.ToDate) ? eng_asset.ToDate : "Present";

                }
            }
            if (eng_asset.EmpID == 0 && eng_asset.Stock == false)
            {
                return getFailedOperation("chooseone");
            }

            var Doj = employeeService.getAllEmployees().Where(a => a.UserID == eng_asset.EmpID).Select(a => a.DoJ).FirstOrDefault();


            var doj = Convert.ToDateTime(Doj).ToString("dd/MM/yyyy");
            DateTime dateofJoin = DateTime.ParseExact(doj, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            // Parse DateOfPurchase to DateTime
            DateTime dateOfPurchase = DateTime.ParseExact(eng_asset.DateOfPurchase, "MM/dd/yyyy", CultureInfo.InvariantCulture);

            // Parse FromDate and ToDate to DateTime (if they are not null or empty)
            DateTime? fromDate = null;
            DateTime? toDate = null;

            if (!string.IsNullOrEmpty(eng_asset.FromDate))
            {
                fromDate = DateTime.ParseExact(eng_asset.FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }

            if (!string.IsNullOrEmpty(eng_asset.ToDate))
            {
                string dateString = eng_asset.ToDate.Trim(); // Trim spaces if any

                try
                {
                    // Parse the date using the 'MM/dd/yyyy' format
                    DateTime parsedDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                    // Convert and update to 'dd/MM/yyyy' format
                    eng_asset.ToDate = parsedDate.ToString("dd/MM/yyyy");
                }
                catch (FormatException ex)
                {
                    // Handle invalid date format and log the error
                    Console.WriteLine("Invalid date format: " + ex.Message);
                    eng_asset.ToDate = null; // Reset the value to null on error
                }
            }
            else
            {
                // Handle the case where ToDate is null or empty
                Console.WriteLine("ToDate is null or empty.");
                eng_asset.ToDate = null; // Explicitly set to null if not already
            }

            // Parse only if ToDate is not null or empty

            if (!string.IsNullOrEmpty(eng_asset.ToDate))
            {
                try
                {
                    toDate = DateTime.ParseExact(eng_asset.ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    // Use 'td' for further operations
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("Parsing failed: " + ex.Message);
                    toDate = DateTime.MaxValue; // Assign a default value
                }
            }
            else
            {
                // Handle the case where ToDate is null or empty after validation
                Console.WriteLine("ToDate is null or empty after processing.");
                toDate = DateTime.MaxValue; // Default value when parsing cannot proceed
            }

            // Compare dates to apply the necessary logic
            if (fromDate.HasValue && fromDate.Value == dateofJoin)
            {
                return getFailedOperation("DateofJoinAndFromDateshouldnotbesame");
            }
            else if (fromDate.HasValue && fromDate.Value < dateofJoin)
            {
                return getFailedOperation("FromDateshouldnotpriortotheDateofJoin");
            }
            else if (fromDate.HasValue && fromDate.Value < dateOfPurchase)
            {
                return getFailedOperation("FromDateshouldnotpriortotheDateofPurchase");
            }
            else if (toDate.HasValue && toDate.Value < fromDate.Value)
            {
                return getFailedOperation("ToDateshouldnotpriortotheFromDate");
            }


            var result = supplierService.SaveAsset(eng_asset);

            if (result > 0)

            {

                var billFiles = eng_asset.bill;
                var labelFiles = eng_asset.label;



                Directory.CreateDirectory(path);

                int maxCount = Math.Max(billFiles.Count, labelFiles.Count);

                for (int i = 0; i < maxCount; i++)
                {

                    var billFilename = "";
                    var labelFilename = "";
                    var billFinalPath = "";
                    var labelFinalPath = "";
                    var billHalfPath = "";
                    var labelHalfPath = "";
                    if (i < billFiles.Count && billFiles[i] != null)
                    {
                        billFilename = Path.GetFileName(billFiles[i].FileName);
                        billFinalPath = path + billFilename;
                        billHalfPath = halfPath + billFilename;
                        eng_asset.FileflagBill = 1;

                        supplierService.SaveAsset(eng_asset);
                        billFiles[i].SaveAs(billFinalPath);
                    }
                    else
                    {
                        if (assetdetails.FileflagBill == 1)
                        {
                            eng_asset.FileflagBill = 1;
                            supplierService.SaveAsset(eng_asset);
                        }
                        else
                        {
                            eng_asset.FileflagBill = 0;
                            supplierService.SaveAsset(eng_asset);
                        }
                    }
                    if (i < labelFiles.Count && labelFiles[i] != null)
                    {
                        labelFilename = Path.GetFileName(labelFiles[i].FileName);
                        labelFinalPath = path + labelFilename;
                        labelHalfPath = halfPath + labelFilename;
                        eng_asset.FileflagLabel = 1;

                        supplierService.SaveAsset(eng_asset);
                        labelFiles[i].SaveAs(labelFinalPath);
                    }
                    else
                    {
                        if (assetdetails.FileflagLabel == 1)
                        {
                            eng_asset.FileflagLabel = 1;
                            supplierService.SaveAsset(eng_asset);
                        }
                        else
                        {
                            eng_asset.FileflagLabel = 0;
                            supplierService.SaveAsset(eng_asset);
                        }
                    }
                    QualityDefectFilesViewModel files_ = new QualityDefectFilesViewModel();
                    files_.AssetID = eng_asset.AssetID;
                    files_.BillFIleCaption = billFinalPath;
                    files_.BillFilePath = billHalfPath;
                    files_.BillFileName = billFilename;
                    files_.LabelFileCaption = labelFinalPath;
                    files_.LabelFilePath = labelHalfPath;
                    files_.LabelFileName = labelFilename;

                    supplierService.CreateAssetFiles(files_);

                }
                var assethistorydetails = supplierService.getAllHistory().Where(a => a.AssetID == eng_asset.AssetID).LastOrDefault();

                if (assetdetails.EmpID != eng_asset.EmpID || assetdetails.Stock != eng_asset.Stock)

                {


                    if (assethistorydetails.To_Date == "Present")
                    {
                        assethistorydetails.To_Date = eng_asset.FromDate;

                        supplierService.SaveAssetHistory(assethistorydetails);
                    }

                    AssetHistoryViewModel assethistory = new AssetHistoryViewModel();


                    assethistory.AssetCode = eng_asset.AssetCode;

                    assethistory.AssetDetails = eng_asset.AssetDetails;

                    assethistory.AssetID = eng_asset.AssetID;

                    assethistory.AssetType = eng_asset.AssetType;

                    assethistory.CostOfPurchase = eng_asset.CostOfPurchase;

                    assethistory.DateOfPurchase = eng_asset.DateOfPurchase;


                    assethistory.EmpID = eng_asset.EmpID;

                    assethistory.EmpName = eng_asset.EmpName;
                    assethistory.Supplier_Name = eng_asset.Supplier_Name;
                    assethistory.Sup_mobilenumber = eng_asset.Sup_mobilenumber;
                    assethistory.Sup_Address = eng_asset.Sup_Address;
                    assethistory.Warrenty = eng_asset.Warrenty;
                    assethistory.Stock = eng_asset.Stock;
                    assethistory.Description = eng_asset.Description;
                    assethistory.Note = eng_asset.Note;
                    assethistory.From_Date = eng_asset.FromDate;
                    assethistory.To_Date = eng_asset.ToDate;

                    supplierService.CreateAssetHistory(assethistory);

                }
                else if (assetdetails.Description != eng_asset.Description)
                {

                    assethistorydetails.Description = eng_asset.Description;
                    supplierService.SaveAssetHistory(assethistorydetails);

                }
                else if (assetdetails.FromDate != eng_asset.FromDate)
                {
                    assethistorydetails.From_Date = eng_asset.FromDate;
                    supplierService.SaveAssetHistory(assethistorydetails);
                }
                else
                {
                    assethistorydetails.AssetCode = eng_asset.AssetCode;
                    assethistorydetails.AssetDetails = eng_asset.AssetDetails;
                    assethistorydetails.AssetID = eng_asset.AssetID;
                    assethistorydetails.AssetType = eng_asset.AssetType;
                    assethistorydetails.CostOfPurchase = eng_asset.CostOfPurchase;
                    assethistorydetails.DateOfPurchase = eng_asset.DateOfPurchase;
                    assethistorydetails.EmpID = eng_asset.EmpID;
                    assethistorydetails.EmpName = eng_asset.EmpName;
                    assethistorydetails.Supplier_Name = eng_asset.Supplier_Name;
                    assethistorydetails.Sup_mobilenumber = eng_asset.Sup_mobilenumber;
                    assethistorydetails.Sup_Address = eng_asset.Sup_Address;
                    assethistorydetails.Warrenty = eng_asset.Warrenty;
                    assethistorydetails.Stock = eng_asset.Stock;
                    assethistorydetails.Note = eng_asset.Note;
                    assethistorydetails.To_Date = eng_asset.ToDate;
                    supplierService.SaveAssetHistory(assethistorydetails);


                }
                return getSuccessfulOperation();

            }

            else

            {

                return getFailedOperation();

            }

        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult AssetDetails(int? id)
        {
            // Validate that an asset ID was provided
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest); // Return 400 Bad Request if ID is missing
            }

            // Retrieve asset details using the provided ID
            var asset = supplierService.getAsset(id ?? default(int));

            // Set the corresponding currency symbol for display using the asset's CurrencyType
            asset.CurrencySymbol = supplierService.getAllCurrency()
                                     .Where(a => a.ID == asset.CurrencyType)
                                     .Select(a => a.CurrencyCode).SingleOrDefault();

            // If asset not found, return 404 Not Found
            if (asset == null)
            {
                return HttpNotFound();
            }

            // Pass the asset object to the view for rendering
            return View(asset);
        }




        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult DownloadBill(int id)
        {
            // Retrieve all bill file records for the given AssetID where a bill filename exists
            var billFiles = supplierService.getAllAssetFiles()
                              .Where(a => a.AssetID == id && a.BillFileName != "").ToList();

            // Proceed only if bill files are found
            if (billFiles != null && billFiles.Count > 0)
            {
                byte[] zipFileBytes; // Byte array to hold the compressed ZIP file

                // Create a memory stream to hold the ZIP archive in memory
                using (var memoryStream = new MemoryStream())
                {
                    // Initialize the ZIP archive in Create mode
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        // Iterate through each bill file record
                        foreach (var billFile in billFiles)
                        {
                            // Create a new ZIP entry using the original filename
                            var entry = archive.CreateEntry(billFile.BillFileName);

                            // Open the entry stream and copy the actual file contents into it
                            using (var entryStream = entry.Open())
                            using (var fileStream = new FileStream(billFile.BillFIleCaption, FileMode.Open, FileAccess.Read))
                            {
                                fileStream.CopyTo(entryStream); // Copy file content into ZIP
                            }
                        }
                    }

                    // Convert the memory stream to a byte array to be returned as a file
                    zipFileBytes = memoryStream.ToArray();
                }

                // Return the ZIP file to the client with appropriate content type and filename
                return File(zipFileBytes, "application/zip", "BillFiles.zip");
            }

            // If no bill files found, return a 404 Not Found
            return HttpNotFound();
        }


        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult DownloadLabel(int id)
        {
            // Retrieve all label file records for the given AssetID where a label filename exists
            var labelFiles = supplierService.getAllAssetFiles()
                                .Where(a => a.AssetID == id && a.LabelFileName != "").ToList();

            // Proceed only if label files are found
            if (labelFiles != null && labelFiles.Count > 0)
            {
                byte[] zipFileBytes; // Byte array to hold the compressed ZIP file

                // Create a memory stream to hold the ZIP archive in memory
                using (var memoryStream = new MemoryStream())
                {
                    // Initialize the ZIP archive in Create mode
                    using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        // Iterate through each label file record
                        foreach (var labelFile in labelFiles)
                        {
                            // Create a new ZIP entry using the original label filename
                            var entry = archive.CreateEntry(labelFile.LabelFileName);

                            // Open the entry stream and copy the actual file contents into it
                            using (var entryStream = entry.Open())
                            using (var fileStream = new FileStream(labelFile.LabelFileCaption, FileMode.Open, FileAccess.Read))
                            {
                                fileStream.CopyTo(entryStream); // Copy file content into ZIP entry
                            }
                        }
                    }

                    // Convert the memory stream to a byte array to be returned as a downloadable file
                    zipFileBytes = memoryStream.ToArray();
                }

                // Return the ZIP file to the client with appropriate MIME type and download filename
                return File(zipFileBytes, "application/zip", "LabelFiles.zip");
            }

            // If no label files are found, return 404 Not Found
            return HttpNotFound();
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult AssetInventoryReportIndex()
        {
            // Initialize the filter view model to pass data to the view
            var filter = new FilterViewModel();

            // Retrieve the complete list of assets
            var assetlist = supplierService.getAllAssets().ToList();

            // Initialize a list to hold asset report entries
            var assetreport = new List<AssetInventoryViewModel>();

            var i = 0; // Index to insert into the assetreport list

            // Iterate over each asset and populate its report view model
            foreach (AssetInventoryViewModel asset in assetlist)
            {
                // Retrieve the currency type for the current asset
                var currency = supplierService.getAllAssets()
                                .Where(a => a.AssetID == asset.AssetID)
                                .Select(a => a.CurrencyType).SingleOrDefault();

                // Retrieve the corresponding currency code
                var curCode = supplierService.getAllCurrency()
                                .Where(a => a.ID == currency)
                                .Select(a => a.CurrencyCode).SingleOrDefault();

                // Insert a new entry into the asset report list with detailed fields
                assetreport.Insert(i, new AssetInventoryViewModel()
                {
                    AssetID = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.AssetID).SingleOrDefault(),
                    AssetType = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.AssetType).SingleOrDefault(),
                    AssetCode = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.AssetCode).SingleOrDefault(),
                    DateOfPurchase = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.DateOfPurchase).SingleOrDefault(),
                    CostOfPurchase = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.CostOfPurchase).SingleOrDefault(),
                    SerialNumber = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.SerialNumber).SingleOrDefault(),
                    AssetDetails = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.AssetDetails).SingleOrDefault(),
                    Description = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.Description).SingleOrDefault(),
                    CurrencySymbol = curCode, // Set currency code as symbol
                    Note = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.Note).SingleOrDefault(),
                    EmpName = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.EmpName).SingleOrDefault(),
                    EmpID = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.EmpID).SingleOrDefault(),
                    Country = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.Country).SingleOrDefault(),
                    Stock = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.Stock).SingleOrDefault(),
                    Supplier_Name = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.Supplier_Name).SingleOrDefault(),
                    Sup_Address = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.Sup_Address).SingleOrDefault(),
                    Sup_mobilenumber = supplierService.getAllAssets().Where(a => a.AssetID == asset.AssetID).Select(a => a.Sup_mobilenumber).SingleOrDefault(),
                });

                i += 1; // Increment index for the next insert
            }

            // Assign the populated report to the filter model
            filter.eng_asset = assetreport;

            // Return the view with the populated filter model
            return View(filter);
        }




        [HttpPost]
        public ActionResult AssetInventoryReportIndex(FilterViewModel filter)
        {
            // Initialize a list to store filtered asset IDs
            var assetlist = new List<int>();

            // Case 1: No AssetType selected
            if (filter.AssetType == null)
            {
                // Filter: Only in-stock assets, no country filter
                if (filter.Instock == true && filter.Asset_filter == null)
                {
                    assetlist = supplierService.getAllAssets()
                                .Where(a => a.Stock == true)
                                .Select(a => a.AssetID).ToList();
                }
                // Filter: Country filter applied, not in-stock
                else if (filter.Asset_filter != null && (filter.Instock == false))
                {
                    assetlist = supplierService.getAllAssets()
                                .Where(a => a.Country == filter.Asset_filter)
                                .Select(a => a.AssetID).ToList();
                }
                // Filter: Both country and in-stock filters applied
                else if (filter.Asset_filter != null && filter.Instock == true)
                {
                    assetlist = supplierService.getAllAssets()
                                .Where(a => a.Country == filter.Asset_filter && a.Stock == true)
                                .Select(a => a.AssetID).ToList();
                }
                // Default: No filters
                else if (filter.Asset_filter == null || filter.Instock == false)
                {
                    assetlist = supplierService.getAllAssets().Select(a => a.AssetID).ToList();
                }
            }
            // Case 2: AssetType selected
            else
            {
                // Filter: AssetType only
                if (filter.Instock == false && filter.Asset_filter == null)
                {
                    assetlist = supplierService.getAllAssets()
                                .Where(a => a.AssetType == filter.AssetType)
                                .Select(a => a.AssetID).ToList();
                }
                // Filter: AssetType + in-stock
                else if (filter.Asset_filter == null && filter.Instock == true)
                {
                    assetlist = supplierService.getAllAssets()
                                .Where(a => a.Stock == true && a.AssetType == filter.AssetType)
                                .Select(a => a.AssetID).ToList();
                }
                // Filter: AssetType + country
                else if (filter.Asset_filter != null && (filter.Instock == false))
                {
                    assetlist = supplierService.getAllAssets()
                                .Where(a => a.Country == filter.Asset_filter && a.AssetType == filter.AssetType)
                                .Select(a => a.AssetID).ToList();
                }
                // Filter: AssetType + country + in-stock
                else if (filter.Asset_filter != null && filter.Instock == true)
                {
                    assetlist = supplierService.getAllAssets()
                                .Where(a => a.Country == filter.Asset_filter && a.AssetType == filter.AssetType && a.Stock == true)
                                .Select(a => a.AssetID).ToList();
                }
            }

            // Initialize report model and total tracker
            var assetreport = new List<AssetInventoryViewModel>();
            var i = 0;
            decimal GrandTotal = 0;

            // Loop through each asset ID and populate full report model
            foreach (var asset in assetlist)
            {
                var currency = supplierService.getAllAssets()
                                .Where(a => a.AssetID == asset)
                                .Select(a => a.CurrencyType).SingleOrDefault();

                var curCode = supplierService.getAllCurrency()
                                .Where(a => a.ID == currency)
                                .Select(a => a.CurrencyCode).SingleOrDefault();

                // Build and insert report row with all properties fetched per asset
                assetreport.Insert(i, new AssetInventoryViewModel()
                {
                    AssetID = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.AssetID).SingleOrDefault(),
                    AssetType = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.AssetType).SingleOrDefault(),
                    AssetCode = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.AssetCode).SingleOrDefault(),
                    DateOfPurchase = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.DateOfPurchase).SingleOrDefault(),
                    CostOfPurchase = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.CostOfPurchase).SingleOrDefault(),
                    SerialNumber = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.SerialNumber).SingleOrDefault(),
                    AssetDetails = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.AssetDetails).SingleOrDefault(),
                    Description = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.Description).SingleOrDefault(),
                    CurrencySymbol = curCode,
                    Note = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.Note).SingleOrDefault(),
                    EmpName = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.EmpName).SingleOrDefault(),
                    EmpID = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.EmpID).SingleOrDefault(),
                    Country = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.Country).SingleOrDefault(),
                    Stock = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.Stock).SingleOrDefault(),
                    Supplier_Name = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.Supplier_Name).SingleOrDefault(),
                    Sup_Address = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.Sup_Address).SingleOrDefault(),
                    Sup_mobilenumber = supplierService.getAllAssets().Where(a => a.AssetID == asset).Select(a => a.Sup_mobilenumber).SingleOrDefault(),
                });

                i += 1; // Increment report index
            }

            // Compute grand total of asset costs
            foreach (AssetInventoryViewModel item in assetreport)
            {
                if (Regex.IsMatch(item.CostOfPurchase, ".*?[a-zA-Z].*?"))
                {
                    item.CostOfPurchase = "0"; // Sanitize invalid cost input
                    GrandTotal += Convert.ToDecimal(item.CostOfPurchase);
                }
                else
                {
                    GrandTotal += Convert.ToDecimal(item.CostOfPurchase); // Add valid cost
                }
            }

            ViewBag.GrandTotal = GrandTotal; // Pass total cost to view

            filter.eng_asset = assetreport;  // Attach report to filter model

            return View(filter);             // Render view with data
        }



        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult AssetHistoryIndex()
        {
            // Create an empty filter model to pass to the view
            var filter = new FilterViewModel();

            // Fetch all asset records from the database
            var assetcode = supplierService.getAllAssets().ToList();

            // Insert a default "-Select-" option at the beginning of the asset code list
            assetcode.Insert(0, new AssetInventoryViewModel() { AssetID = 0, AssetCode = "-Select-" });

            // Prepare the dropdown list for asset code filtering in the view
            ViewBag.AssetCode_filter = new SelectList(assetcode, "AssetID", "AssetCode");

            // Retrieve full asset history data from the database
            var assethistory = supplierService.getAllHistory().ToList();

            // Bind the history data to the filter model
            filter.eng_assethistory = assethistory;

            // Return the view with the populated filter model
            return View(filter);
        }




        [HttpPost]

        public ActionResult AssetHistoryIndex(FilterViewModel filter)
        {
            // Fetch all assets to populate the asset code dropdown
            var assetcode = supplierService.getAllAssets().ToList();

            // Insert a default "-Select-" option for the dropdown
            assetcode.Insert(0, new AssetInventoryViewModel() { AssetID = 0, AssetCode = "-Select-" });

            // Pass the asset list to the view using ViewBag for dropdown rendering
            ViewBag.AssetCode_filter = new SelectList(assetcode, "AssetID", "AssetCode");

            // Initialize the filtered asset history list
            var assetlist = new List<AssetHistoryViewModel>();

            // Case 1: No filters applied (all history records)
            if (filter.AssetCode_filter == "0" && Convert.ToString(filter.SelectedYear) == "0")
            {
                assetlist = supplierService.getAllHistory().ToList();
            }
            // Case 2: Filtered by asset code only
            else if (filter.AssetCode_filter != "0" && filter.SelectedYear == 0)
            {
                assetlist = supplierService.getAllHistory()
                              .Where(a => Convert.ToString(a.AssetID) == filter.AssetCode_filter)
                              .ToList();
            }
            // Case 3: Filtered by year only
            else if (filter.AssetCode_filter == "0" && Convert.ToString(filter.SelectedYear) != "0")
            {
                assetlist = supplierService.getAllHistory()
                              .Where(a => Convert.ToDateTime(a.DateOfPurchase).Year == filter.SelectedYear)
                              .ToList();
            }
            // Case 4: Filtered by both asset code and year
            else if (filter.AssetCode_filter != "0" && Convert.ToString(filter.SelectedYear) != "0")
            {
                assetlist = supplierService.getAllHistory()
                              .Where(a => Convert.ToString(a.AssetID) == filter.AssetCode_filter &&
                                          Convert.ToDateTime(a.DateOfPurchase).Year == filter.SelectedYear)
                              .ToList();
            }

            // Bind the filtered list to the view model
            filter.eng_assethistory = assetlist;

            // Return the view with the filtered data
            return View(filter);
        }

        public ActionResult HelpPage()
        {
            return View();
        }
        public ActionResult DownloadManual()
        {
            // Get the current logged-in user ID
            var userid = AppSession.GetCurrentUserId();

            // Get the user's group ID (role identifier)
            var actualgrpid = userServices.getAllUsers()
                                .Where(a => a.UserID == userid)
                                .Select(a => a.GroupID)
                                .FirstOrDefault();

            // If user is a Director (GroupID: 1023), download Director manual
            if (actualgrpid == 1023)
            {
                string path = Path.Combine(Server.MapPath("~/Documents/UserManual/User Manual for Director.pdf"));
                byte[] fileBytes = System.IO.File.ReadAllBytes(path);
                string fileName = "User Manual for Director.pdf";
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }

            // If user is an Admin (GroupID: 5), download Admin manual
            if (actualgrpid == 5)
            {
                string path = Path.Combine(Server.MapPath("~/Documents/UserManual/User Manual for Admin.pdf"));
                byte[] fileBytes = System.IO.File.ReadAllBytes(path);
                string fileName = "User Manual for Admin.pdf";
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }

            // If user is a Report Manager (GroupID: 2), download Report Manager manual
            if (actualgrpid == 2)
            {
                string path = Path.Combine(Server.MapPath("~/Documents/UserManual/User Manual for Report Manager.pdf"));
                byte[] fileBytes = System.IO.File.ReadAllBytes(path);
                string fileName = "User Manual for Report Manager.pdf";
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }

            // If user is in HR group (GroupID: 1030), download HR manual
            if (actualgrpid == 1030)
            {
                string path = Path.Combine(Server.MapPath("~/Documents/UserManual/User Manual for HR.pdf"));
                byte[] fileBytes = System.IO.File.ReadAllBytes(path);
                string fileName = "User Manual for HR.pdf";
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }

            // Default case: download Employee manual for all other users
            else
            {
                string path = Path.Combine(Server.MapPath("~/Documents/UserManual/User Manual for Employee.pdf"));
                byte[] fileBytes1 = System.IO.File.ReadAllBytes(path);
                string fileName1 = "User Manual for Employee.pdf";
                return File(fileBytes1, System.Net.Mime.MediaTypeNames.Application.Octet, fileName1);
            }

            // Redundant return (unreachable), retained for structure
            return View();
        }



        #region ///////////OFFBOARDING/////////////////

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult OffboardingIndex()
        {
            // Retrieve all active offboarding records from the database
            var offboarding = supplierService.getAllOffboarding()
                                 .Where(a => a.IsActive == 1) // Filter to only active records
                                 .ToList();

            // Pass the filtered list to the view
            return View(offboarding);
        }





        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult OffboardingCreate()
        {
            // Fetch all active employees excluding specific groups (e.g., Admin/Director)
            var Employee = employeeService.getAllEmployees()
                             .Where(a => (a.GroupID != 1023 && a.GroupID != 1) && a.IsActive == 1)
                             .ToList();

            // Insert a default "--Select--" option at the top of the employee dropdown
            Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

            // Prepare the SelectList for the ViewBag to be used in a dropdown in the view
            ViewBag.EmpID = new SelectList(
                from s in Employee
                select new
                {
                    UserID = s.UserID,
                    FullName = s.FullName + "-" + s.EmpID
                },
                "UserID", "FullName"
            );

            // Return the view for creating an offboarding record
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult offboardingCreate(OffboardingViewModel eng_offboarding)
        {
            // Get the current user's ID from session
            var userid = AppSession.GetCurrentUserId();

            // Check if an offboarding record already exists for this employee
            var existoff = supplierService.getAllOffboarding()
                                          .Where(a => a.EmpID == eng_offboarding.EmpID)
                                          .LastOrDefault();

            // Allow creation only if no record exists or last record was rejected
            if (existoff == null || existoff.Status == "Rejected")
            {
                // Fetch employee's full name to store in the offboarding record
                var employeename = employeeService.getAllEmployees()
                                                  .Where(a => a.UserID == eng_offboarding.EmpID)
                                                  .Select(a => a.FullName)
                                                  .FirstOrDefault();
                eng_offboarding.EmployeeName = employeename;

                DateTime resignationDate, salaryClearanceDate;

                // Validate and format the Resignation Date (dd/MM/yyyy)
                if (!string.IsNullOrEmpty(eng_offboarding.ResignationDate))
                {
                    if (DateTime.TryParseExact(eng_offboarding.ResignationDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out resignationDate))
                    {
                        eng_offboarding.ResignationDate = resignationDate.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        return getFailedOperation("Invalid Resignation Date Format");
                    }
                }

                // Validate and format the Salary Clearance Date (dd/MM/yyyy)
                if (!string.IsNullOrEmpty(eng_offboarding.SalaryClearance))
                {
                    if (DateTime.TryParseExact(eng_offboarding.SalaryClearance, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out salaryClearanceDate))
                    {
                        eng_offboarding.SalaryClearance = salaryClearanceDate.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        return getFailedOperation("Invalid Salary Clearance Date Format");
                    }
                }

                // Set audit fields
                eng_offboarding.CreatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
                eng_offboarding.CreatedDate = DateTime.Now;
                eng_offboarding.IsActive = 1;

                eng_offboarding.UpdatedBy = eng_offboarding.CreatedBy;
                eng_offboarding.UpdatedDate = DateTime.Now;
                eng_offboarding.Status = "In Progress";

                // Create the offboarding record
                var result = supplierService.CreateOffboarding(eng_offboarding);

                // Return success/failure response
                if (result > 0)
                {
                    return getSuccessfulOperation();
                }
                else
                {
                    return getFailedOperation();
                }
            }
            else
            {
                // If an active or pending offboarding already exists, reject creation
                return getFailedOperation("OffboardingExist");
            }
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult OffboardingEdit(int? id)
        {
            // Check if the ID parameter is null; return 400 Bad Request if so
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Fetch the offboarding record by ID
            var offboarding = supplierService.getOffboarding(id ?? default(int));

            // Get list of active employees who are not in restricted groups (e.g., Director or Admin)
            var Employee = employeeService.getAllEmployees()
                                          .Where(a => (a.GroupID != 1023 && a.GroupID != 1) && a.IsActive == 1)
                                          .ToList();

            // If no employee is associated yet, prepare dropdown with default "-Select-"
            if (offboarding.EmpID == 0)
            {
                Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

                ViewBag.EmpID = new SelectList(from s in Employee
                                               select new
                                               {
                                                   UserID = s.UserID,
                                                   FullName = s.FullName + "-" + s.EmpID
                                               }, "UserID", "FullName");
            }
            else // Pre-select the associated employee in the dropdown
            {
                Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

                ViewBag.EmpID = new SelectList(from s in Employee
                                               select new
                                               {
                                                   UserID = s.UserID,
                                                   FullName = s.FullName + "-" + s.EmpID
                                               }, "UserID", "FullName", offboarding.EmpID);
            }

            // Set the status based on presence of feedback
            if (offboarding.Feedback == null)
            {
                offboarding.Status = "In Progress";
            }
            else
            {
                offboarding.Status = "Done";
            }

            // Return 404 if the record still doesn’t exist
            if (offboarding == null)
            {
                return HttpNotFound();
            }

            // Render the view with populated offboarding data
            return View(offboarding);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OffboardingEdit(OffboardingViewModel eng_offboarding)
        {
            // Retrieve current user's ID
            var userid = AppSession.GetCurrentUserId();

            // Get employee's full name from their UserID and assign to view model
            var employeename = employeeService.getAllEmployees()
                                              .Where(a => a.UserID == eng_offboarding.EmpID)
                                              .Select(a => a.FullName)
                                              .FirstOrDefault();
            eng_offboarding.EmployeeName = employeename;

            // Parse and normalize Resignation Date if provided
            if (!string.IsNullOrEmpty(eng_offboarding.ResignationDate))
                eng_offboarding.ResignationDate = DateTime.ParseExact(eng_offboarding.ResignationDate, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                                                          .ToString("dd/MM/yyyy");

            // Parse and normalize Salary Clearance Date if provided
            if (!string.IsNullOrEmpty(eng_offboarding.SalaryClearance))
                eng_offboarding.SalaryClearance = DateTime.ParseExact(eng_offboarding.SalaryClearance, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                                                           .ToString("dd/MM/yyyy");

            // Audit trail: set created/updated by and date
            eng_offboarding.CreatedBy = userServices.getAllUsers()
                                                    .Where(a => a.UserID == userid)
                                                    .Select(a => a.EmpID)
                                                    .FirstOrDefault();
            eng_offboarding.CreatedDate = DateTime.Now;

            eng_offboarding.UpdatedBy = userServices.getAllUsers()
                                                    .Where(a => a.UserID == userid)
                                                    .Select(a => a.EmpID)
                                                    .FirstOrDefault();
            eng_offboarding.UpdatedDate = DateTime.Now;

            // Set status depending on whether feedback is given
            eng_offboarding.Status = (eng_offboarding.Feedback == null) ? "In Progress" : "Done";

            // If Asset Clearance is not required, save and return response
            if (eng_offboarding.AssetClearance == false)
            {
                var result = supplierService.SaveOffboarding(eng_offboarding);

                return (result > 0) ? getSuccessfulOperation() : getFailedOperation();
            }
            else
            {
                // Fetch employee email for notification
                var emp = employeeService.getAllEmployees()
                                         .Where(a => a.UserID == eng_offboarding.EmpID)
                                         .SingleOrDefault();

                // Prepare email contents
                var sub = "FeedBack Form &  Project & Task List Report Submission ";
                var to = "";
                var cpy = "Smart Timesheet System Admin";
                var body = "";

                if (emp.eng_address_master.Email != null && emp.eng_address_master.Email != "")
                {
                    to = emp.eng_address_master.Email;
                }

                string date = DateTime.Now.ToString("dd-MM-yyyy");

                // Build email body
                body += "<div>Hi " + emp.FullName + ", </div><br>";
                body += "<div>We are sad to see you leave but we wish you good luck and thanks for all the good work that you have contributed during your tenure with Cybervault Innovations and Technologies Pvt. Ltd.</div><br>";
                body += "<div>We would kindly request your assistance in submitting the feedback and in preparing a Project & Task List Report. Please login to your account to complete the form and to submit the Project & Task List Report to ensure a smooth transition of your projects and tasks to other team members.</div><br>";
                body += "<div>The purpose of this report is to provide a comprehensive overview of the projects you have been involved in and the associated tasks. By documenting this information, we can effectively transfer your responsibilities and ensure that ongoing work continues seamlessly.</div><br><br>";
                body += "<div>Thanks & Regards,</div>";
                body += cpy + "<br><br>";
                body += "**Please don't reply to this email and this is auto generated email from system.**";

                // Send the email
                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                // Save offboarding record
                var result = supplierService.SaveOffboarding(eng_offboarding);

                return (result > 0) ? getSuccessfulOperation() : getFailedOperation();
            }
        }


        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult OffboardingDetails(int? id)
        {
            // Fetch all active employees who are not in excluded groups (e.g., Director or Admin)
            var Employee = employeeService.getAllEmployees()
                                          .Where(a => (a.GroupID != 1023 && a.GroupID != 1) && a.IsActive == 1)
                                          .ToList();

            // Insert a default "-Select-" option at the top of the list
            Employee.Insert(0, new EmployeeViewModel() { UserID = 0, FullName = "-Select-" });

            // Create a SelectList to be used in the view (EmployeeID dropdown)
            ViewBag.EmpID = new SelectList(
                from s in Employee
                select new
                {
                    UserID = s.UserID,
                    FullName = s.FullName + "-" + s.EmpID
                },
                "UserID",
                "FullName"
            );

            // Return BadRequest if no ID was provided
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Fetch offboarding record based on given ID
            var offboarding = supplierService.getOffboarding(id ?? default(int));

            // Return 404 if no such record exists
            if (offboarding == null)
            {
                return HttpNotFound();
            }

            // Return the offboarding details to the view
            return View(offboarding);
        }


        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult DownloadOffboarding(int id)
        {
            // Retrieve the file path of the project list document for the specified employee
            var document = supplierService.getAllOffDocuments()
                                          .Where(a => a.EmpID == id)
                                          .Select(a => a.ProjectlistDoc)
                                          .SingleOrDefault();

            // Extract the file name from the full path
            var filename = Path.GetFileName(document);

            // Read the file contents into a byte array
            byte[] bytes = System.IO.File.ReadAllBytes(document);

            // Return the file as a downloadable response
            return File(bytes, "application/octet-stream", filename);
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult DeactivateOff(int? id)
        {
            // Check if the ID parameter is null
            if (id == null)
            {
                // Return HTTP 400 Bad Request if no ID is provided
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Attempt to retrieve the employee profile based on the given ID
            eng_employee_profile eng_employee_profile = db.eng_employee_profile.Find(id);

            // If the profile doesn't exist, return HTTP 404 Not Found
            if (eng_employee_profile == null)
            {
                return HttpNotFound();
            }

            // Return the view with the retrieved employee profile for deactivation
            return View(eng_employee_profile);
        }






        // POST: Employee/Delete/5

        [HttpPost, ActionName("DeactivateOff")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult DeactivateConfirmed(int id)
        {
            // Deactivate the employee in the system using their ID
            var result = employeeService.DeactivateEmployee(id);

            if (result > 0)
            {
                // Retrieve the corresponding user ID linked to the employee
                var user = userServices.getAllUsers().Where(a => a.EmpID == id).Select(a => a.UserID).SingleOrDefault();

                // Deactivate the user account associated with the employee
                var deactivateuser = userServices.DeactivateUser(user);

                // Retrieve the offboarding details for the employee
                var offboardingdetails = supplierService.getAllOffboarding().Where(a => a.EmpID == id).SingleOrDefault();

                // Mark the offboarding status as "Approved"
                offboardingdetails.Status = "Approved";

                // Save the updated offboarding details
                var offboardingresult = supplierService.SaveOffboarding(offboardingdetails);

                // If offboarding update is successful, return success
                if (offboardingresult > 0)
                {
                    return getSuccessfulOperation();
                }
                else
                {
                    return getFailedOperation();
                }
            }
            else
            {
                // If employee deactivation fails, return failure
                return getFailedOperation();
            }

            // return RedirectToAction("Index"); // (Commented out — optional redirection)
        }







        // POST: Supplier/Delete/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult RejectOffboarding(int id)
        {
            // Retrieve the offboarding record for the given employee ID
            var offboradingdetails = supplierService.getOffboarding(id);

            // Set the status of the offboarding request to "Rejected"
            offboradingdetails.Status = "Rejected";

            // Save the updated offboarding details back to the database
            var result = supplierService.SaveOffboarding(offboradingdetails);

            // Return success or failure based on the result of the save operation
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }






        public ActionResult EMPDetails(int emp)
        {
            // Retrieve employee details based on the given UserID
            var employee = employeeService.getAllEmployees().Where(a => a.UserID == emp).SingleOrDefault();

            // Get the company name of the client associated with the employee
            var Clientname = clientService.getAllClients()
                                          .Where(a => a.ClientID == employee.ClientID)
                                          .Select(a => a.Company_Name)
                                          .SingleOrDefault();

            // Fetch the list of asset types assigned to the employee
            var assetdetails = supplierService.getAllAssets()
                                              .Where(a => a.EmpID == employee.UserID)
                                              .Select(a => a.AssetType)
                                              .ToList();

            // Return the employee's designation, client name, and asset types as JSON
            return Json(new
            {
                value = "OK",
                Group = employee.Designation,
                clientname = Clientname,
                Assetdetails = assetdetails
            });
        }




        #endregion



        #region //////////EXITFEEDBACK////////////

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult ExitFeedbackIndex()
        {
            // Get the current user's ID from the session
            var userid = AppSession.GetCurrentUserId();

            // Retrieve the user record to get the associated employee ID
            var emp = userServices.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();
            var actualempid = emp.EmpID;

            // Check if an exit feedback already exists for this employee
            var existfeedback = supplierService.getAllExitfeedback()
                                               .Where(a => a.EmpID == actualempid)
                                               .SingleOrDefault();

            // If feedback does not exist, set flag to 0 (new feedback allowed)
            if (existfeedback == null)
            {
                ViewBag.FeedbackFlag = 0;
            }
            else
            {
                // If feedback exists, set flag to 1 (feedback already submitted)
                ViewBag.Feedback = 1;
            }

            // Return the Exit Feedback view
            return View();
        }





        public ActionResult ExitFeedbackCreate()

        {
            return View();

        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExitFeedbackCreate(ExitFeedbackViewModel eng_exitfeedback)
        {
            // Get the current user ID from session
            var userid = AppSession.GetCurrentUserId();

            // Fetch user and employee information
            var emp = userServices.getAllUsers().Where(a => a.UserID == userid).FirstOrDefault();
            var actualempid = emp.EmpID;

            // Get the employee's UserID for feedback mapping
            var employeeID = employeeService.getAllEmployees()
                                            .Where(a => a.UserID == actualempid)
                                            .Select(a => a.UserID)
                                            .SingleOrDefault();

            eng_exitfeedback.EmpID = employeeID;

            // Check if feedback already exists
            var existfeedback = supplierService.getAllExitfeedback()
                                               .Where(a => a.EmpID == eng_exitfeedback.EmpID)
                                               .SingleOrDefault();

            // If no existing feedback, create new
            if (existfeedback == null)
            {
                // Set audit fields
                eng_exitfeedback.CreatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
                eng_exitfeedback.CreatedDate = DateTime.Now;
                eng_exitfeedback.UpdatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
                eng_exitfeedback.UpdatedDate = DateTime.Now;

                // Construct combined feedback text for offboarding record
                var feedback = supplierService.getAllOffboarding().Where(a => a.EmpID == eng_exitfeedback.EmpID).SingleOrDefault();
                feedback.Feedback =
                    "1. Your experience on your journey with us?:" + eng_exitfeedback.Question1 + Environment.NewLine +
                    "2. What new skills did you learn here?:" + eng_exitfeedback.Question2 + Environment.NewLine +
                    "3. Client side working experience , if any ?:" + eng_exitfeedback.Question3 + Environment.NewLine +
                    "4. Work life balance and organization culture?:" + eng_exitfeedback.Question4 + Environment.NewLine +
                    "5. Any other specific suggestions?:" + eng_exitfeedback.Question5;

                feedback.Status = "Done";

                // Prepare path for uploading feedback document
                string halfPath = "/Offboarding/Documents/" + AppSession.GetCurrentUserId() + "/";
                string path = Path.Combine(Server.MapPath("~/Offboarding/Documents/" + AppSession.GetCurrentUserId() + "/"));

                int i1 = 0;
                var finalPath1 = "";
                var halfPathEach1 = "";

                // Save uploaded document(s) to server
                foreach (var file in eng_exitfeedback.OffboardDocuments)
                {
                    if (file != null)
                    {
                        var filename = Path.GetFileName(file.FileName);
                        Directory.CreateDirectory(path);
                        finalPath1 = path + filename;
                        halfPathEach1 = halfPath + filename;
                        file.SaveAs(finalPath1);
                        i1++;
                    }
                }

                // Link document path to feedback and offboarding models
                eng_exitfeedback.ProjectlistDoc = finalPath1;
                feedback.ProjectDoc = finalPath1;

                // Save updated offboarding data
                supplierService.SaveOffboarding(feedback);

                // Save new feedback
                var result = supplierService.CreateExitfeedback(eng_exitfeedback);

                // Prepare email notification details
                var empname = employeeService.getAllEmployees().Where(a => a.UserID == eng_exitfeedback.EmpID).Select(a => a.FullName).SingleOrDefault();
                var hrname = employeeService.getAllEmployees().Where(a => a.GroupID == 1030).Select(a => a.FullName).FirstOrDefault();
                var hrmail = employeeService.getAllEmployees().Where(a => a.GroupID == 1030).Select(a => a.eng_address_master.Email).FirstOrDefault();

                logger.Info("trace10:");

                if (result > 0)
                {
                    logger.Info("trace11:");
                    var sub = "FeedBack Form";
                    var to = hrmail;
                    var cpy = "Smart Timesheet System Admin";
                    string date = DateTime.Now.ToString("dd-MM-yyyy");

                    // Compose email body
                    var body = $"<div>Hi {hrname}, </div><br>" +
                               $"<div>{empname} has submitted their Exit Feedback & Project Task Report.</div><br>" +
                               "<div>Please login to your account to know more details about the Feedback and Project Report.</div><br><br>" +
                               "<div>Thanks & Regards,</div>" +
                               $"{cpy}<br><br>" +
                               "**Please don't reply to this email and this is auto generated email from system.**";

                    // Send email to HR
                    //AppSettings.sendEmailPassword(sub, body, to);

                    var mailService = new MailService();
                    mailService.SendMailUsingMailKit(to, sub, body, null, true);

                    return getSuccessfulOperation();
                }
                else
                {
                    return getFailedOperation();
                }
            }
            else
            {
                // If feedback already exists, reject creation
                return getFailedOperation("FeedbackExist");
            }
        }

        #endregion
        #region


        /////Expense//////
        public ActionResult ExpenseIndex()
        {
            // Get current user ID and corresponding employee ID
            var userid = AppSession.GetCurrentUserId();
            var actualempid = userServices.getAllUsers()
                                          .Where(a => a.UserID == userid)
                                          .Select(a => a.EmpID)
                                          .FirstOrDefault();

            // Get the group ID to determine access level
            var groupId = userServices.getAllUsers()
                                      .Where(a => a.EmpID == actualempid)
                                      .Select(a => a.GroupID)
                                      .FirstOrDefault();

            // Fetch all expenses by default
            var expense = supplierService.getAllExpenses().ToList();

            // Restrict to user's own expenses unless user is Director (1023) or HR (1030)
            if (groupId != 1023 && groupId != 1030)
            {
                expense = supplierService.getAllExpenses()
                                         .Where(a => a.CreatedBy == actualempid)
                                         .ToList();
            }

            // Attach employee name to each expense for display
            foreach (var item in expense)
            {
                item.EmployeeName = employeeService.getAllEmployees()
                                                   .Where(rec => rec.UserID == item.CreatedBy)
                                                   .Select(rec => rec.FirstName)
                                                   .FirstOrDefault();
            }

            // Pass employee ID to view
            ViewBag.EmpId = actualempid;

            return View(expense);
        }

        public ActionResult CreateExpense()

        {
            logger.Info("expense1");

            return View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateExpense(ExpenseViewModel eng_expense)
        {
            logger.Info("expense2");

            // Parse and reformat the expense date to MM/dd/yyyy
            if (!string.IsNullOrEmpty(eng_expense.Expense_Date))
                eng_expense.Expense_Date = DateTime.ParseExact(eng_expense.Expense_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            var userid = AppSession.GetCurrentUserId();
            var empId = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();

            // Set metadata fields
            eng_expense.CreatedBy = empId;
            eng_expense.CreatedDate = DateTime.Now;
            eng_expense.SubmittedBy = empId;
            eng_expense.SubmittedDate = DateTime.Now;
            eng_expense.Expense_status = 1;

            // Fetch and set employee name
            eng_expense.EmployeeName = employeeService.getAllEmployees()
                .Where(rec => rec.UserID == eng_expense.CreatedBy)
                .Select(rec => rec.FirstName)
                .FirstOrDefault();

            // Prepare server-side folder and path for bill upload
            string halfPath = "/Expense/images/" + userid + "/";
            string serverFolderPath = Server.MapPath(halfPath);
            List<string> fileNames = new List<string>();
            var finalPath = "";

            logger.Info("expense3");

            // Handle file uploads
            if (eng_expense.files != null && eng_expense.files.Count > 0)
            {
                foreach (var file in eng_expense.files)
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(file.FileName);
                        finalPath = Path.Combine(serverFolderPath, fileName);
                        Directory.CreateDirectory(serverFolderPath);
                        file.SaveAs(finalPath);
                        fileNames.Add(fileName);
                    }
                }

                // Assign last file path if files exist
                eng_expense.Bill_path = fileNames.Count > 0 ? finalPath : null;
            }
            else
            {
                eng_expense.Bill_path = null;
            }

            logger.Info("expense4");

            // Persist expense
            var result = supplierService.CreateNewExpenses(eng_expense);

            return result > 0 ? getSuccessfulOperation() : getFailedOperation();
        }

        public ActionResult EditExpense(int? id)
        {
            // Check if ID is null, return bad request status
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve the expense details using the given ID
            var expense = supplierService.getExpense(id ?? default(int));

            // If expense record is not found, return HTTP 404
            if (expense == null)
            {
                return HttpNotFound();
            }
            if (!AuthorizationService.CanAccessExpense(AuthorizationService.GetCurrentContext(), expense.CreatedBy))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }




            try
            {
                logger.Info("Expense Date: ", expense.Expense_Date);
                // Check if Expense_Date is not null or empty
                if (!string.IsNullOrEmpty(expense.Expense_Date))
                {
                    DateTime parsedDate;

                    if (DateTime.TryParseExact(
                            expense.Expense_Date,
                            new[] { "MM/dd/yyyy hh:mm:ss tt", "MM/dd/yyyy HH:mm:ss", "M/d/yyyy hh:mm:ss tt" },
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out parsedDate))
                    {
                        expense.Expense_Date = parsedDate.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        ModelState.AddModelError("Expense_Date", "Expense date format is invalid. Please provide a valid date in 'dd/MM/yyyy' format.");
                    }
                    // Parse the date string assuming it's in "MM/dd/yyyy hh:mm:ss tt" format
                    //expense.Expense_Date = DateTime.ParseExact(expense.Expense_Date, "MM/dd/yyyy hh:mm:ss", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

                }
                else
                {
                    // Add model error if date is missing or invalid
                    ModelState.AddModelError("Expense_Date", "Expense date is not valid.");
                }
            }
            catch (FormatException)
            {
                // Catch format exceptions and log model error for incorrect format
                ModelState.AddModelError("Expense_Date", "Expense date format is invalid. Please provide a valid date in 'dd/MM/yyyy' format.");
            }

            // Return the view with the expense data
            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditExpense(ExpenseViewModel eng_expense)
        {
            // Convert submitted date from "dd/MM/yyyy" to "MM/dd/yyyy" for DB compatibility
            if (!string.IsNullOrEmpty(eng_expense.Expense_Date))
                eng_expense.Expense_Date = DateTime.ParseExact(eng_expense.Expense_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

            // Get current user ID from session
            var userid = AppSession.GetCurrentUserId();

            // Set UpdatedBy and SubmittedBy using employee ID
            eng_expense.UpdatedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
            eng_expense.UpdatedDate = DateTime.Now;
            eng_expense.SubmittedBy = userServices.getAllUsers().Where(a => a.UserID == userid).Select(a => a.EmpID).FirstOrDefault();
            eng_expense.SubmittedDate = DateTime.Now;

            // Set expense status to 1 (possibly "Submitted" or "Pending")
            eng_expense.Expense_status = 1;

            // Construct file paths
            string halfPath = "/Expense/images/" + AppSession.GetCurrentUserId() + "/";
            string path = Path.Combine(Server.MapPath("~/Expense/images/" + AppSession.GetCurrentUserId() + "/"));

            var finalPath = " ";
            var halfPathEach = "";

            // Save uploaded files to server and construct path
            if (eng_expense.files != null && eng_expense.files.Count > 0)
            {
                foreach (var file in eng_expense.files)
                {
                    int i = 0;
                    if (file != null)
                    {
                        var filename = Path.GetFileName(file.FileName);
                        Directory.CreateDirectory(path);
                        finalPath = path + filename;
                        halfPathEach = halfPath + filename;
                        file.SaveAs(finalPath);
                        i++;
                    }
                }

                // Save path to bill in the model
                eng_expense.Bill_path = finalPath;
            }
            else
            {
                // No file uploaded
                eng_expense.Bill_path = null;
            }

            // Persist changes to the database
            var result = supplierService.SaveExpense(eng_expense);

            // Return success or failure message
            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }
        }


        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult completeClaim(int? id)
        {
            // Validate if ID is null
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            // Fetch the expense entry by ID
            var expense = supplierService.getExpense(id ?? default(int));

            // Only update if claim is approved (status 2) and still in progress
            if (expense.Expense_status == 2 && expense.Status == "In Progress")
            {
                expense.Status = "Completed";
                supplierService.SaveExpense(expense); // Persist the status change
            }

            return View(expense); // Show updated claim data
        }


        public ActionResult BillDownload(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var expenseRec = supplierService.getExpense(id.Value);
            if (expenseRec == null)
            {
                return HttpNotFound();
            }
            if (!AuthorizationService.CanAccessExpense(AuthorizationService.GetCurrentContext(), expenseRec.CreatedBy))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }
            // Retrieve the file path for the bill based on the Expense ID
            var offerletter = supplierService.getAllExpenses()
                .Where(a => a.ExpenseID == id)
                .Select(a => a.Bill_path)
                .SingleOrDefault();

            // Read the file as a byte array from the server
            byte[] bytes = System.IO.File.ReadAllBytes(offerletter);

            // Extract the file name from the path
            var filename = Path.GetFileName(offerletter);

            // Return the file as a download to the browser
            return File(bytes, "application/octet-stream", filename);
        }


        public ActionResult ExpenseReportIndex()
        {
            // Get the current logged-in user's ID
            var userid = AppSession.GetCurrentUserId();

            // Fetch the employee ID associated with the user
            var actualempid = userServices.getAllUsers()
                .Where(a => a.UserID == userid)
                .Select(a => a.EmpID)
                .FirstOrDefault();

            // Fetch the group ID to determine the user's role
            var groupId = userServices.getAllUsers()
                .Where(a => a.EmpID == actualempid)
                .Select(a => a.GroupID)
                .FirstOrDefault();

            // Fetch all expense records
            var expense = supplierService.getAllExpenses().ToList();

            // If the user is not Director (1023) or HR (1030), filter expenses to only their own
            if (groupId != 1023 && groupId != 1030)
            {
                expense = supplierService.getAllExpenses()
                    .Where(a => a.CreatedBy == actualempid)
                    .ToList();
            }

            // Populate each expense with the corresponding employee's first name
            foreach (var item in expense)
            {
                item.EmployeeName = employeeService.getAllEmployees()
                    .Where(rec => rec.UserID == item.CreatedBy)
                    .Select(rec => rec.FirstName)
                    .FirstOrDefault();
            }

            // Create a filter view model to pass data to the view
            var filter = new FilterViewModel
            {
                eng_expense = expense
            };

            // Return the populated view
            return View(filter);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ExpenseReportIndex(FilterViewModel filter)
        {
            // Get the logged-in user ID
            var userid = AppSession.GetCurrentUserId();

            // Get the employee ID and group ID of the logged-in user
            var actualempid = userServices.getAllUsers()
                .Where(a => a.UserID == userid)
                .Select(a => a.EmpID)
                .FirstOrDefault();

            var groupId = userServices.getAllUsers()
                .Where(a => a.EmpID == actualempid)
                .Select(a => a.GroupID)
                .FirstOrDefault();

            // Fetch all expense records
            var expense = supplierService.getAllExpenses().ToList();

            // Initialize a new FilterViewModel to populate the filtered results
            var fil = new FilterViewModel();

            // If the user is not Director (1023) or HR (1030), show only their own expenses
            if (groupId != 1023 && groupId != 1030)
            {
                if (filter.expMonth == 0 && filter.expYear == 0)
                {
                    // No filters applied, fetch all expenses of the employee
                    expense = supplierService.getAllExpenses()
                        .Where(a => a.CreatedBy == actualempid)
                        .ToList();
                }
                else
                {
                    // Apply month and/or year filters on employee-specific data
                    expense = supplierService.getAllExpenses()
                        .Where(a => a.CreatedBy == actualempid &&
                            (filter.expYear == 0 || Convert.ToDateTime(a.Expense_Date).Year == filter.expYear) &&
                            (filter.expMonth == 0 || Convert.ToDateTime(a.Expense_Date).Month == filter.expMonth))
                        .ToList();
                }

                fil.eng_expense = expense;
            }
            else
            {
                // For Director and HR, show all expenses or apply filters
                if (filter.expMonth == 0 && filter.expYear == 0)
                {
                    expense = supplierService.getAllExpenses().ToList();
                }
                else
                {
                    expense = supplierService.getAllExpenses()
                        .Where(a =>
                            (filter.expYear == 0 || Convert.ToDateTime(a.Expense_Date).Year == filter.expYear) &&
                            (filter.expMonth == 0 || Convert.ToDateTime(a.Expense_Date).Month == filter.expMonth))
                        .ToList();
                }

                fil.eng_expense = expense;
            }

            // Enrich expense data with employee names for display
            foreach (var item in expense)
            {
                item.EmployeeName = employeeService.getAllEmployees()
                    .Where(rec => rec.UserID == item.CreatedBy)
                    .Select(rec => rec.FirstName)
                    .FirstOrDefault();
            }

            // Return the filtered view
            return View(fil);
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult ExpenseReject(int? id, string remark)
        {
            // Validate that the expense ID is provided
            if (id == null)
            {
                // Return HTTP 400 Bad Request if ID is missing
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve the expense record from the database using the ID
            var eng_expense = db.eng_expense.Find(id);

            // If no matching expense is found, return HTTP 404 Not Found
            if (eng_expense == null)
            {
                return HttpNotFound();
            }

            // Return the view with the fetched expense data for rejection confirmation
            return View(eng_expense);
        }


        // POST: Supplier/Delete/5

        [HttpPost, ActionName("ExpenseReject")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult ExpenseRejectConfirmed(int id, string remark)
        {
            // Initialize an empty ViewModel (not used here, may be redundant)
            var eng_expense = new ExpenseViewModel();

            // Attempt to reject the expense by updating the DB with the provided remark
            var result = supplierService.RejectExpense(id, remark);

            // If rejection was successful
            if (result > 0)
            {
                logger.Info("trace11:");

                // Email components
                var sub = "Expense Claim"; // Email subject
                var to = "subahr@cybervault.in"; // Recipient
                var cpy = "Smart Timesheet System Admin"; // Signature
                var body = "";

                // Construct HTML email body
                body += "<div>Hi Subashree Kannan,</div><br>";
                body += "<div> Your Expense has been Rejected.</div><br>";
                body += "<div>Thanks & Regards,</div>";
                body += cpy + "<br><br>";
                body += "**Please don't reply to this email. This is an auto-generated notification.**";

                // Send notification email
                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                // Return success result
                return getSuccessfulOperation();
            }
            else
            {
                // Return failure if DB update failed
                return getFailedOperation();
            }
        }

        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult ExpenseApprove(int? id)
        {
            // Check if 'id' parameter is null (bad request if true)
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Fetch the expense record from the database by ID
            var eng_expense = db.eng_expense.Find(id);

            // If no matching expense is found, return HTTP 404
            if (eng_expense == null)
            {
                return HttpNotFound();
            }

            // Pass the expense model to the view for approval display
            return View(eng_expense);
        }



        // POST: Supplier/Delete/5

        [HttpPost, ActionName("ExpenseApprove")]
        [ValidateAntiForgeryToken]
        [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
        public ActionResult ExpenseApproveConfirmed(int id)
        {
            // Initialize a new expense view model
            var eng_expense = new ExpenseViewModel();

            // Set current date-time as approval date
            eng_expense.ApprovalDate = Convert.ToString(DateTime.Now);

            // Fetch current user's employee ID and assign as approver
            eng_expense.ApprovedBy = userServices.getAllUsers()
                .Where(a => a.UserID == AppSession.GetCurrentUserId())
                .Select(a => a.EmpID)
                .FirstOrDefault();

            // Call service to approve the expense by ID
            var result = supplierService.ApproveExpense(id);

            if (result > 0)
            {
                logger.Info("trace11:");

                // Email subject and content preparation
                var sub = "Expense Claim ";
                var to = "subahr@cybervault.in"; // Recipient email
                var cpy = "Smart Timesheet System Admin";

                var body = "";
                body += "<div>Hi  Subashree Kannan,</div><br>";
                body += "<div> Your Expense has been Approved.</div><br>";
                body += "<div>Thanks & Regards,</div>";
                body += cpy + "<br><br>";

                // Send approval notification email
                //AppSettings.sendEmailPassword(sub, body, to);

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(to, sub, body, null, true);

                return getSuccessfulOperation();
            }
            else
            {
                // Return failure result if approval fails
                return getFailedOperation();
            }
        }

        public ActionResult ExpenseDetails(int? id)
        {
            // Check if ID parameter is null
            if (id == null)
            {
                // Return 400 Bad Request if ID is not provided
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Fetch the expense details using the provided ID
            var expense = supplierService.getExpense(id ?? default(int));
            if (expense == null)
            {
                return HttpNotFound();
            }
            if (!AuthorizationService.CanAccessExpense(AuthorizationService.GetCurrentContext(), expense.CreatedBy))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Access Denied");
            }

            // Get the employee details who submitted the expense and is currently active
            var empDetails = employeeService.getAllEmployees()
                .FirstOrDefault(rec => rec.UserID == expense.SubmittedBy && rec.IsActive == 1);

            // Combine first and last name for display
            expense.EmployeeName = empDetails.FirstName + " " + empDetails.LastName;

            // If no expense found, return 404
            if (expense == null)
            {
                return HttpNotFound();
            }

            // Return the populated expense object to the view
            return View(expense);
        }


        /////////////////////
        #endregion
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
