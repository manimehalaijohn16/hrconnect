using Eng360Web.Models.Domain;
using Eng360Web.Models.Security;
using Eng360Web.Models.Utility;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web.Mvc;

namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin, SecurityRoles.HR, SecurityRoles.Director)]
    public class RelievingLetterController : Controller
    {
        private Eng360DemoEntities db = new Eng360DemoEntities();

        // 🔹 FORM PAGE
        public ActionResult Index()
        {
            LoadEmployees();
            return View("~/Views/Relieving/RelievingReport.cshtml");
        }

        // 🔹 FULL PAGE PREVIEW (WITH SIDEBAR)
        public ActionResult PreviewRelieving(
    int empId,
    DateTime relievingDate,
    string companyName)
        {
            var emp = db.eng_employee_profile
                        .FirstOrDefault(x => x.UserID == empId);

            if (emp == null)
            {
                return Content("Employee not found");
            }

            ViewBag.EmployeeName = emp.FirstName + " " + emp.LastName;

            // THESE THREE ARE REQUIRED
            ViewBag.EmpId = empId;
            ViewBag.RelievingDateRaw = relievingDate;
            ViewBag.CompanyName = companyName;

            ViewBag.RelievingDate = relievingDate;
            ViewBag.TodayDate = DateTime.Now;

            

            return PartialView("~/Views/Relieving/RelievingPDF.cshtml");
        }

        // 🔹 DOWNLOAD PDF
        public ActionResult DownloadRelievingPDF(
         int empId,
         DateTime relievingDate,
         string companyName)
        {
            var emp = db.eng_employee_profile
                        .FirstOrDefault(x => x.UserID == empId);

            if (emp == null)
            {
                return Content("Employee not found");
            }

            // Pass values to PDF view
            ViewBag.EmployeeName = emp.FirstName + " " + emp.LastName;
            ViewBag.RelievingDate = relievingDate;
            ViewBag.TodayDate = DateTime.Now;

            // IMPORTANT for company-wise address switching
            ViewBag.CompanyName = companyName;

            return new ViewAsPdf("~/Views/Relieving/RelievingPDFContent.cshtml")
            {
                FileName = emp.FirstName + "_" +
                           emp.LastName +
                           "_RelievingLetter.pdf"
            };
        }
        protected string RenderRazorViewToString(string viewName, object model)
        {
            ViewData.Model = model;

            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                var viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);

                return sw.GetStringBuilder().ToString();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendRelievingEmail(int empId, DateTime relievingDate)
        {
            try
            {
                // Get employee
                var emp = db.eng_employee_profile
                            .FirstOrDefault(x => x.UserID == empId);

                if (emp == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Employee not found"
                    });
                }

                // Check email
                if (emp.eng_address_master == null ||
                    string.IsNullOrWhiteSpace(emp.eng_address_master.Email))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Employee email not found"
                    });
                }

                string name = emp.FirstName + " " + emp.LastName;

                // Pass values to PDF view
                ViewBag.EmployeeName = name;
                ViewBag.RelievingDate = relievingDate;
                ViewBag.TodayDate = DateTime.Now;

                // Generate PDF using Rotativa
                var pdf = new ViewAsPdf("~/Views/Relieving/RelievingPDFContent.cshtml")
                {
                    FileName = "RelievingLetter.pdf"
                };

                byte[] pdfBytes = pdf.BuildPdf(ControllerContext);

                // Email Subject
                string subject = name + " - Relieving Letter";

                // Email Body
                string body = "";
                body += "Dear " + name + ",<br/><br/>";
                body += "Please find attached your relieving letter.<br/><br/>";
                body += "If you have any queries, feel free to contact us.<br/><br/>";
                body += "Thanks & Regards,<br/>";
                body += "HR Team<br/>";
                body += "Cybervault Innovations and Technologies Pvt Ltd<br/>";

                // Recipient Email
                string to = emp.eng_address_master.Email;

                // Send Mail
                var mailService = new MailService();

                mailService.SendPaySlipUsingMailKit(
                    to,
                    subject,
                    body,
                    pdfBytes,
                    null
                );

                return Json(new
                {
                    success = true,
                    message = "Email sent successfully"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        private void LoadEmployees()
        {
            ViewBag.EmployeeList = db.eng_employee_profile
                .Select(e => new
                {
                    e.UserID,
                    e.FirstName,
                    e.LastName,
                    e.EmpID
                })
                .ToList()
                .Select(e => new SelectListItem
                {
                    Value = e.UserID.ToString(),
                    Text = ((e.FirstName ?? "") + " " + (e.LastName ?? "")).Trim() +
                           (string.IsNullOrWhiteSpace(e.EmpID) ? "" : " - " + e.EmpID)
                })
                .ToList();
        }

        private bool TryParseRelievingDate(string relievingDate, out DateTime parsedRelievingDate)
        {
            return DateTime.TryParseExact(
                       relievingDate,
                       new[] { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "M/d/yyyy", "yyyy/M/d" },
                       CultureInfo.InvariantCulture,
                       DateTimeStyles.None,
                       out parsedRelievingDate)
                   || DateTime.TryParse(relievingDate, out parsedRelievingDate);
        }
    }
}