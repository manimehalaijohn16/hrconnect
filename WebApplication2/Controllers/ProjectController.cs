using Eng360Web.Models.Domain;
using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize]
    public class ProjectController : SuperBaseController
    {
        private Eng360DemoEntities db = new Eng360DemoEntities();

        private readonly IProjectServices projectService;
        private readonly IClientServices clientService;
        private readonly IQuoteServices quoteService;

        public ProjectController(IProjectServices _projectService, IClientServices _clientService, IQuoteServices _quoteService)
        {
            projectService = _projectService;
            clientService = _clientService;
            quoteService = _quoteService;

        }



        // GET: Project
        public ActionResult Index()
        {
            // var eng_project_master = db.eng_project_master.Include(e => e.eng_quote_master).Include(e => e.eng_sys_location).Include(e => e.eng_sys_project_status);
            return View(projectService.getAllProjects().ToList());
        }

        public ActionResult ReportIndex()
        {
            // Initialize an empty filter model to pass to the view
            var filter = new FilterViewModel();

            // Fetch all projects excluding the one with ProjectID = 1
            var projects = projectService.getAllProjects().Where(a => a.ProjectID != 1).ToList();

            // Prepare project list for dropdown with a default "Select" option
            var pnames = projectService.getAllProjects().Where(a => a.ProjectID != 1).ToList();
            pnames.Insert(0, new ProjectViewModel() { ProjectID = 0, ProjectName = "Select" });
            ViewBag.ProjectID = new SelectList(pnames, "ProjectID", "ProjectName");

            // Prepare project status list with a default "Select" option
            var status = projectService.getProjectStatus().ToList();
            status.Insert(0, new ProjectStatusViewModel() { ProjectStatusID = 0, ProjectStatus = "Select" });
            ViewBag.Project_Status_ID = new SelectList(status, "ProjectStatusID", "ProjectStatus");

            // Fetch all active clients and add a default "Select" option
            var clients = clientService.getAllClients().Where(a => a.IsActive == 1).ToList();
            clients.Insert(0, new ClientViewModel() { ClientID = 0, Company_Name = "Select" });
            ViewBag.ClientID = new SelectList(clients, "ClientID", "Company_Name");

            // Assign the filtered project list to the filter model
            filter.eng_project_master = projects;

            // Return the view with the populated filter model
            return View(filter);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportIndex(FilterViewModel filter)
        {
            // Proceed only if the model passed from the view is valid
            if (ModelState.IsValid)
            {
                // Create a new FilterViewModel to populate filtered data
                var fil = new FilterViewModel();

                // Retrieve and prepare project list excluding ProjectID = 1, add default "Select"
                var pnames = projectService.getAllProjects().Where(a => a.ProjectID != 1).ToList();
                pnames.Insert(0, new ProjectViewModel() { ProjectID = 0, ProjectName = "Select" });

                // Retrieve and prepare project status list with default "Select"
                var status = projectService.getProjectStatus().ToList();
                status.Insert(0, new ProjectStatusViewModel() { ProjectStatusID = 0, ProjectStatus = "Select" });

                // Retrieve and prepare active client list with default "Select"
                var clients = clientService.getAllClients().Where(a => a.IsActive == 1).ToList();
                clients.Insert(0, new ClientViewModel() { ClientID = 0, Company_Name = "Select" });

                // Get filtered project list based on the user-specified filter criteria
                var projects = projectService.getFilterProjects(filter).ToList();

                // Assign filtered projects to the model
                fil.eng_project_master = projects;

                // Rebind dropdowns with selected values from filter
                ViewBag.Project_Status_ID = new SelectList(status, "ProjectStatusID", "ProjectStatus", filter.Project_Status_ID);
                ViewBag.ClientID = new SelectList(clients, "ClientID", "Company_Name", filter.ClientID);
                ViewBag.ProjectID = new SelectList(pnames, "ProjectID", "ProjectName", filter.ProjectID);

                // Assign filter dates and month/year to maintain state
                fil.dateFrom = filter.dateFrom;
                fil.dateTo = filter.dateTo;
                fil.Month = filter.Year;

                // Return filtered result to the view
                return View(fil);
            }

            // If model state is invalid, return default view
            return View();
        }




        //// GET: Project/Details/5
        public ActionResult Details(int? id)
        {
            // Return failure if no ID is provided
            if (id == null)
            {
                return getFailedOperation();
            }

            // Retrieve project by ID using service (default to 0 if null)
            var project = projectService.getProject(id ?? default(int));

            // Return failure if project not found
            if (project == null)
            {
                return getFailedOperation();
            }

            // Populate dropdown for Quotations with selected value
            ViewBag.QuotationID = new SelectList(quoteService.getAllQuotes(), "QuoteID", "QuoteRefNum", project.QuotationID);

            // Populate dropdown for Locations with selected value
            ViewBag.LocationId = new SelectList(projectService.getAllLocations(), "LocationId", "LocationName", project.LocationId);

            // Populate dropdown for Project Status with selected value
            ViewBag.Project_Status_ID = new SelectList(projectService.getProjectStatus(), "ProjectStatusID", "ProjectStatus", project.Project_Status_ID);

            // Pass the project to the view
            return View(project);
        }


        public ActionResult DetailsInv(int? id)
        {
            // Check if the provided project ID is null; return 400 Bad Request if so
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Fetch the project details using the project ID
            var project = projectService.getProject(id ?? default(int));

            // Retrieve the associated quote using the project's QuotationID
            var quote = quoteService.getQuote(project.QuotationID ?? default(int));

            // If no matching quote is found, return a 404 Not Found response
            if (quote == null)
            {
                return HttpNotFound();
            }

            // Map invoice-related details from the project to the quote
            quote.InvoiceNo = project.InvoiceNo;
            quote.InvoiceDate = project.InvoiceDate;
            quote.DoNo = project.DoNo;
            quote.DODate = project.DoDate;

            // Filter the quote descriptions to include only those matching the current project ID
            quote.eng_quote_description = quote.eng_quote_description.Where(a => a.ProjectID == id).ToList();

            // Render the quote in the specified invoice view
            return View("~/Views/Quote/DetailsInv.cshtml", quote);
        }

        public ActionResult DetailsDo(int? id)
        {
            // Return HTTP 400 Bad Request if no ID is provided
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Retrieve project details using the provided ID
            var project = projectService.getProject(id ?? default(int));

            // Retrieve the associated quote using the project's QuotationID
            var quote = quoteService.getQuote(project.QuotationID ?? default(int));

            // If no quote is found, return HTTP 404 Not Found
            if (quote == null)
            {
                return HttpNotFound();
            }

            // Copy Delivery Order and Invoice details from project to quote
            quote.InvoiceNo = project.InvoiceNo;
            quote.InvoiceDate = project.InvoiceDate;
            quote.DoNo = project.DoNo;
            quote.DODate = project.DoDate;

            // Filter quote descriptions by the current project ID
            quote.eng_quote_description = quote.eng_quote_description.Where(a => a.ProjectID == id).ToList();

            // Return the quote object to the DO-specific view
            return View("~/Views/Quote/DetailsDo.cshtml", quote);
        }

        // GET: Project/Create
        public ActionResult Create()
        {
            // Populate dropdown for quotations using QuoteID and QuoteRefNum
            ViewBag.QutaionID = new SelectList(db.eng_quote_master, "QuoteID", "QuoteRefNum");

            // Populate dropdown for locations using LocationId and LocationName
            ViewBag.LocationId = new SelectList(db.eng_sys_location, "LocationId", "LocationName");

            // Populate dropdown for project statuses using ProjectStatusID and ProjectStatus
            ViewBag.Project_Status_Id = new SelectList(db.eng_sys_project_status, "ProjectStatusID", "ProjectStatus");

            // Return the Create view with all dropdowns initialized
            return View();
        }


        // POST: Project/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProjectID,ProjectNo,ProjectName,LocationId,QuotationID,DoNo,Start_Date,End_Date,Key_Milestones,Service_Desc,Project_Status_ID,Payment_Status,Client_Acceptance_Status,Received_Amount,Pending_Amount")] eng_project_master eng_project_master)
        {
            // Check if all model validations are satisfied
            if (ModelState.IsValid)
            {
                // Add the new project record to the database
                db.eng_project_master.Add(eng_project_master);

                // Save changes to persist the new project
                db.SaveChanges();

                // Redirect to the index page after successful creation
                return RedirectToAction("Index");
            }

            // If model is invalid, repopulate dropdowns with selected values to re-render the form
            ViewBag.QutaionID = new SelectList(db.eng_quote_master, "QuoteID", "QuoteRefNum", eng_project_master.QuotationID);
            ViewBag.LocationId = new SelectList(db.eng_sys_location, "LocationId", "LocationName", eng_project_master.LocationId);
            ViewBag.Project_Status_Id = new SelectList(db.eng_sys_project_status, "ProjectStatusID", "ProjectStatus", eng_project_master.Project_Status_ID);

            // Return the view with the current data to show validation errors
            return View(eng_project_master);
        }

        // GET: Project/Edit/5
        public ActionResult Edit(int? id)
        {
            // Return failure response if no ID is provided
            if (id == null)
            {
                return getFailedOperation();
            }

            // Fetch the project data using the provided ID
            var project = projectService.getProject(id ?? default(int));

            // If project not found, return failure response
            if (project == null)
            {
                return getFailedOperation();
            }

            // Populate dropdown for quotations with selected value
            ViewBag.QuotationID = new SelectList(quoteService.getAllQuotes(), "QuoteID", "QuoteRefNum", project.QuotationID);

            // Populate dropdown for locations with selected value
            ViewBag.LocationId = new SelectList(projectService.getAllLocations(), "LocationId", "LocationName", project.LocationId);

            // Populate dropdown for project status with selected value
            ViewBag.Project_Status_ID = new SelectList(projectService.getProjectStatus(), "ProjectStatusID", "ProjectStatus", project.Project_Status_ID);

            // Return the view with project data preloaded for editing
            return View(project);
        }

        // POST: Project/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProjectViewModel project)
        {
            // Proceed only if the model state is valid
            if (ModelState.IsValid)
            {
                // Convert Start_Date from "dd/MM/yyyy" to "MM/dd/yyyy" if provided
                if (!string.IsNullOrEmpty(project.Start_Date))
                    project.Start_Date = DateTime.ParseExact(project.Start_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

                // Convert End_Date from "dd/MM/yyyy" to "MM/dd/yyyy" if provided
                if (!string.IsNullOrEmpty(project.End_Date))
                    project.End_Date = DateTime.ParseExact(project.End_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");

                // Update metadata for audit purposes
                project.UpdatedBy = AppSession.GetCurrentUserId();
                project.UpdatedDate = DateTime.Now;

                // Save the updated project details
                var result = projectService.SaveProject(project);

                // Return success or failure based on save result
                if (result > 0)
                    return getSuccessfulOperation();
                else
                    return getFailedOperation();
            }

            // Return failure if model validation fails
            return getFailedOperation();
        }


        // GET: Project/Delete/5
        public ActionResult Delete(int? id)
        {
            // Return HTTP 400 Bad Request if the ID is null
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Find the project by ID from the database
            eng_project_master eng_project_master = db.eng_project_master.Find(id);

            // Return HTTP 404 Not Found if the project doesn't exist
            if (eng_project_master == null)
            {
                return HttpNotFound();
            }

            // Return the view to confirm deletion
            return View(eng_project_master);
        }


        // POST: Project/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Find the project by ID in the database
            eng_project_master eng_project_master = db.eng_project_master.Find(id);

            // Remove the project from the database
            db.eng_project_master.Remove(eng_project_master);

            // Persist the deletion
            db.SaveChanges();

            // Redirect to the index view after successful deletion
            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateInvDoDate(string invDate, string doDate, int invReleased, int projectID, string typeChk)
        {
            // Call the service method to update invoice and delivery order dates for the given project
            var result = projectService.UpdateInvDoDate(invDate, doDate, invReleased, projectID, typeChk);

            // Return success if the update operation affected at least one record
            if (result > 0)
                return getSuccessfulOperation();
            else
                return getFailedOperation();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult getInvoiceDates(int id)
        {
            // Fetch the project details using the provided project ID
            var cInv = projectService.getProject(id);

            // Return invoice and delivery order dates with release status in JSON format
            return Json(new
            {
                value = "OK",

                // Format invoice date using application's configured format (correcting lowercase month issue)
                invDate = Convert.ToDateTime(cInv.InvoiceDate).ToString(AppSettings.GetDateFormat().Replace("mm", "MM")),

                // Format DO date similarly
                doDate = Convert.ToDateTime(cInv.DoDate).ToString(AppSettings.GetDateFormat().Replace("mm", "MM")),

                // Include DO and Invoice release status from related quote
                doReleased = cInv.eng_quote_master.Is_do_released,
                invReleased = cInv.eng_quote_master.Is_invoice_released
            });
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
