using Eng360Web.Models.Domain;
using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize]
    public class ClientController : SuperBaseController
    {
        private Eng360DemoEntities db = new Eng360DemoEntities();
        private readonly IClientServices clientService;
        private readonly IEmployeeServices employeeService;
        private readonly ISupplierServices supplierService;


        public ClientController(IClientServices _clientService, IEmployeeServices _employeeService, ISupplierServices _supplierService)
        {
            clientService = _clientService;
            employeeService = _employeeService;
            supplierService = _supplierService;
        }


        // GET: Client
        public ActionResult Index()
        {
            //var eng_client_master = db.eng_client_master.Include(e => e.eng_address_master).Include(e => e.eng_sys_function).Include(e => e.eng_sys_industry);
            //return View(eng_client_master.ToList());
            return View(clientService.getAllClients().Where(a => a.IsActive == 1).ToList());
        }





        //CLIENT CONTROLLER


        // GET: Client
        public ActionResult ReportIndex()
        {
            var filter = new FilterViewModel();
            var client = clientService.getAllClients().Where(a => a.IsActive == 1).ToList();

            var clientname = clientService.getAllClients().Where(a => a.IsActive == 1).Select(a => a.Company_Name).Distinct().ToList();
            clientname.Insert(0, "Select");

            ViewBag.Company_Name = new SelectList(clientname);

            filter.eng_client_master = client;

            return View(filter);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportIndex(FilterViewModel filter)
        {
            if (ModelState.IsValid)
            {
                var fil = new FilterViewModel();

                var clientname = clientService.getAllClients().Where(a => a.IsActive == 1).Select(a => a.Company_Name).Distinct().ToList();
                clientname.Insert(0, "Select");

                if (!string.IsNullOrWhiteSpace(filter.Company_Name) && filter.Company_Name != "Select")
                {
                    var client = clientService.getAllClients().Where(a => a.IsActive == 1 && a.Company_Name == filter.Company_Name).ToList();
                    fil.eng_client_master = client;
                    fil.Company_Name = filter.Company_Name;
                    ViewBag.Company_Name = new SelectList(clientname, filter.Company_Name);
                }
                else
                {
                    var client = clientService.getAllClients().Where(a => a.IsActive == 1).ToList();
                    fil.eng_client_master = client;
                    ViewBag.Company_Name = new SelectList(clientname);
                }

                return View(fil);

            }
            return View();

        }

        // GET: Client/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //eng_client_master eng_client_master = db.eng_client_master.Find(id);
            var client = clientService.getClient(id ?? default(int));
            if (client == null)
            {
                return HttpNotFound();
            }
            ViewBag.Country = supplierService.getAllcountry().Where(a => a.id == client.Clientcountry).Select(a => a.name).FirstOrDefault();

            return View(client);
        }

        // GET: Client/Create
        public ActionResult Create()
        {
            // ViewBag.AddressID = new SelectList(db.eng_address_master, "AddressID", "Email");

            var fns = clientService.getAllFunctions().ToList();
            fns.Insert(0, new FunctionViewModel() { Id = 0, Fn_Title = "Select" });

            var inds = clientService.getAllIndustries().ToList();
            inds.Insert(0, new IndustryViewModel() { Id = 0, Industry_Title = "Select" });

            ViewBag.FunctionalityID = new SelectList(fns, "Id", "Fn_Title");
            ViewBag.IndustryID = new SelectList(inds, "Id", "Industry_Title");
            //var clientcountry = supplierService.getAllcountry().ToList();
            //clientcountry.Insert(0, new countryViewModel { id = 0, name = "-Select-" });
            //ViewBag.Clientcountry = new SelectList(clientcountry, "id", "name");
            return View();
        }

        // GET: Client/CreateContact
        //public ActionResult CreateContact(int? id)
        //{
        //    if (id == null)
        //    {
        //        ViewBag.Check = 0;
        //        return View();
        //    }
        //    else
        //    {
        //        ViewBag.Check = 1;
        //        return View(clientService.getContact(id));
        //    }

        //}

        // POST: Client/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ClientViewModel eng_client_master)
        {

            if (ModelState.IsValid)
            {
                //db.eng_quote_master.Add(eng_quote_master);
                //db.SaveChanges();
                //return RedirectToAction("Index");\
                eng_client_master.CreatedBy = AppSession.GetCurrentUserId();
                eng_client_master.CreatedDate = DateTime.Now;
                eng_client_master.IsActive = 1;
                var conName = supplierService.getAllcountry().Where(a => a.name == eng_client_master.Country).Select(a => a.id).SingleOrDefault();
                eng_client_master.eng_address_master.Country = conName.ToString();
                if (eng_client_master.FunctionalityID == 0)
                {
                    eng_client_master.FunctionalityID = null;
                }
                if (eng_client_master.IndustryID == 0)
                {
                    eng_client_master.IndustryID = null;
                }
                var companyname = clientService.getAllClients().Where(a => a.Company_Name.ToLower() == eng_client_master.Company_Name || a.Company_Name == eng_client_master.Company_Name && a.IsActive == 1).ToList();
                if (companyname.Count != 0)
                {
                    return getFailedOperation("CompanyNameAlreadyExist");
                }
                var result = clientService.CreateClient(eng_client_master);
                if (result > 0)
                {
                    return getSuccessfulOperation();
                }
                else
                {
                    return getFailedOperation();
                }
            }
            ViewBag.AddressID = new SelectList(employeeService.getAddresses(), "AddressID", "Email", eng_client_master.AddressID);
            ViewBag.FunctionalityID = new SelectList(clientService.getAllFunctions(), "Id", "Fn_code", eng_client_master.FunctionalityID);
            ViewBag.IndustryID = new SelectList(clientService.getAllIndustries(), "Id", "Industry_Code", eng_client_master.IndustryID);
            return View(eng_client_master);

        }

        // GET: Client/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                //return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                return getFailedOperation();
            }
            // eng_client_master eng_client_master = db.eng_client_master.Find(id);

            var fns = clientService.getAllFunctions().ToList();
            fns.Insert(0, new FunctionViewModel() { Id = 0, Fn_Title = "Select" });

            var inds = clientService.getAllIndustries().ToList();
            inds.Insert(0, new IndustryViewModel() { Id = 0, Industry_Title = "Select" });


            var client = clientService.getClient(id ?? default(int));
            if (client == null)
            {
                return getFailedOperation();
            }
            ViewBag.AddressID = new SelectList(employeeService.getAddresses(), "AddressID", "Email", client.AddressID);
            ViewBag.FunctionalityID = new SelectList(fns, "Id", "Fn_Title", client.FunctionalityID);
            ViewBag.IndustryID = new SelectList(inds, "Id", "Industry_Title", client.IndustryID);
            //var ClientCountry = supplierService.getAllcountry().ToList();
            //if (client.Clientcountry == null)
            //{
            //    ClientCountry.Insert(0, new countryViewModel() { id = 0, name = "-Select-" });
            //    ViewBag.ClientCountry = new SelectList(ClientCountry, "id", "name");
            //}
            //else
            //{
            //    ClientCountry.Insert(0, new countryViewModel() { id = 0, name = "-Select-" });
            //    ViewBag.ClientCountry = new SelectList(ClientCountry, "id", "name", client.Clientcountry);
            //}

            return View(client);
        }

        // POST: Client/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ClientViewModel eng_client_master)
        {
            if (ModelState.IsValid)
            {
                eng_client_master.UpdatedBy = AppSession.GetCurrentUserId();
                eng_client_master.UpdatedDate = DateTime.Now;
                if (eng_client_master.FunctionalityID == 0)
                {
                    eng_client_master.FunctionalityID = null;
                }
                if (eng_client_master.IndustryID == 0)
                {
                    eng_client_master.IndustryID = null;
                }
                var conName = supplierService.getAllcountry().Where(a => a.name == eng_client_master.Country).Select(a => a.id).SingleOrDefault();
                eng_client_master.eng_address_master.Country = conName.ToString();

                var clientname = clientService.getAllClients().Where(a => a.IsActive == 1).Select(a => a.Company_Name).ToList();

                var clientdetails = clientService.getAllClients().Where(a => a.ClientID == eng_client_master.ClientID).Select(a => a.Company_Name).SingleOrDefault();

                if (clientdetails != eng_client_master.Company_Name)

                {

                    foreach (var item in clientname)

                    {

                        if (item.Replace(" ", "").ToUpper() == eng_client_master.Company_Name.Replace(" ", "").ToUpper())

                        {

                            return getFailedOperation("CompanyNameAlreadyExist");

                        }

                    }

                }
                var result = clientService.SaveClient(eng_client_master);

                if (result > 0)
                    return getSuccessfulOperation();
                else
                    return getFailedOperation();
            }
            return getFailedOperation();
            //ViewBag.AddressID = new SelectList(employeeService.getAddresses(), "AddressID", "Email", eng_client_master.AddressID);
            //ViewBag.FunctionalityID = new SelectList(clientService.getAllFunctions(), "Id", "Fn_code", eng_client_master.FunctionalityID);
            //ViewBag.IndustryID = new SelectList(clientService.getAllIndustries(), "Id", "Industry_Code", eng_client_master.IndustryID);
            //return View(eng_client_master);
        }

        // GET: Client/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            eng_client_master eng_client_master = db.eng_client_master.Find(id);
            if (eng_client_master == null)
            {
                return HttpNotFound();
            }
            return View(eng_client_master);
        }

        // POST: Client/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {

            var result = clientService.DeleteClient(id);

            if (result > 0)
            {
                return getSuccessfulOperation();
            }
            else
            {
                return getFailedOperation();
            }

            // return RedirectToAction("Index");
        }
        public ActionResult Info(int? id)
        {

            var emplist = new List<ClientViewModel>();

            var clientname = clientService.getAllClients().Where(a => a.ClientID == id).Select(a => a.Company_Name).SingleOrDefault();
            ViewBag.companyname = clientname;

            var prjname = supplierService.getAllProjects().Where(a => a.ClientId == id).Select(a => a.ProjectName).ToList();
            ViewBag.projects = prjname;

            //we need to take prjid and give it to the loop//

            var prjid = supplierService.getAllProjects().Where(a => a.ClientId == id).Select(a => a.ProjectId).ToList();

            ViewBag.prj = prjid;
            var i = 0;
            //var empid = new List<int>();
            foreach (int item in prjid)
            {
                var ename = new List<string>();

                var empid = supplierService.getAllPermissions().Where(a => a.ProjectID == item).Select(a => a.EmployeeID).ToList();
                //ViewBag.Eid = empid;

                foreach (int items in empid)
                {
                    var empname = employeeService.getAllEmployees().Where(a => a.UserID == items).Select(a => a.FirstName).SingleOrDefault();
                    ename.Add(empname);
                }
                emplist.Insert(i, new ClientViewModel() { prjname = supplierService.getAllProjects().Where(a => a.ProjectId == item).Select(a => a.ProjectName).SingleOrDefault(), empname = ename });
                i += 1;
                ////ViewBag.eplist = emplist;
            }


            return View(emplist);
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
