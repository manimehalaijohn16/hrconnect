using Eng360Web.Models.Domain;
using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using NLog;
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
    public class ExperienceLetterController : Controller
    {
        private Eng360DemoEntities db = new Eng360DemoEntities();

        // 🔹 FORM PAGE
        public ActionResult Index()
        {
            LoadEmployees();
            return View("~/Views/Experience/ExperienceReport.cshtml");
        }

        // 🔹 FULL PAGE PREVIEW (WITH SIDEBAR)
        public ActionResult PreviewExperience(int empId, DateTime experienceDate, string companyName)
        {
            var emp = db.eng_employee_profile
                        .FirstOrDefault(x => x.UserID == empId);

            if (emp == null)
                return Content("Employee not found");

            ViewBag.EmpId = empId;
            ViewBag.ExperienceDateRaw = experienceDate;
            ViewBag.CompanyName = companyName;
            ViewBag.EmployeeName = emp.FirstName + " " + emp.LastName;
            ViewBag.EmployeeEmail = emp.eng_address_master != null ? emp.eng_address_master.Email : "";
            ViewBag.EmployeeDesignation = emp.Designation;
            ViewBag.EmployeeJoinDate = emp.DoJ;

            // ✅ FIX: send DateTime (NOT string)
            ViewBag.ExperienceDate = experienceDate;
            ViewBag.TodayDate = DateTime.Now;

            return PartialView("~/Views/Experience/ExperiencePDF.cshtml");
        }

        // 🔹 DOWNLOAD PDF
        public ActionResult DownloadExperiencePDF(int empId, DateTime experienceDate, string companyName)
        {
            var emp = db.eng_employee_profile
                        .FirstOrDefault(x => x.UserID == empId);

            ViewBag.EmployeeName = emp.FirstName + " " + emp.LastName;
            ViewBag.EmployeeDesignation = emp.Designation;
            ViewBag.EmployeeJoinDate = emp.DoJ;

            // ✅ FIX
            ViewBag.ExperienceDate = experienceDate;
            ViewBag.TodayDate = DateTime.Now;
            // IMPORTANT for company-wise address switching
            ViewBag.CompanyName = companyName;
            return new ViewAsPdf("~/Views/Experience/ExperiencePDFContent.cshtml")
            {
                FileName = emp.FirstName + "_" + emp.LastName + "_ExperienceLetter.pdf",
            };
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
                return sw.GetStringBuilder().ToString();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendExperienceEmail(int empId, DateTime relievingDate)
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
                    }, JsonRequestBehavior.AllowGet);
                }

                string employeeName = emp.FirstName + " " + emp.LastName;

                // Pass values to PDF View
                ViewBag.EmployeeName = employeeName;
                ViewBag.RelievingDate = relievingDate.ToString("dd-MMM-yyyy");

                // Render Experience Letter view
                var htmlString = RenderRazorViewToString(
                                    "ExperienceLetterPDF",
                                    null
                                 );

                // Convert to PDF
                var pdfObj = AppSettings.ConvertHTMLToPDF(htmlString);

                // Employee email
                string to = emp.eng_address_master.Email;

                if (string.IsNullOrEmpty(to))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Employee email not found"
                    }, JsonRequestBehavior.AllowGet);
                }

                // Mail Subject
                string subject = employeeName + " - Experience Letter";

                // Mail Body
                string body = "";
                body += "Dear " + employeeName + ",<br/><br/>";
                body += "Please find attached your Experience Letter.<br/><br/>";
                body += "Thanks & Regards,<br/>";
                body += "HR Team<br/>";
                body += "Cybervault Innovations and Technologies Pvt Ltd";

                // Send mail
                var mailService = new MailService();

                mailService.SendPaySlipUsingMailKit(
                    to,
                    subject,
                    body,
                    pdfObj.ToArray(),
                    null
                );

                return Json(new
                {
                    success = true,
                    message = "Experience Letter sent successfully"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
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

        private bool TryParseExperienceDate(string experienceDate, out DateTime parsedExperienceDate)
        {
            return DateTime.TryParseExact(
                       experienceDate,
                       new[] { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "M/d/yyyy", "yyyy/M/d" },
                       CultureInfo.InvariantCulture,
                       DateTimeStyles.None,
                       out parsedExperienceDate)
                   || DateTime.TryParse(experienceDate, out parsedExperienceDate);
        }
    }
}
