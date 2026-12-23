using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Http;
using Eng360Web.Models.Domain;
using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.Utility;
using NLog;

namespace Eng360Web.Controllers
{

    public class RemainderController : SuperBaseController
    {

        private Eng360DemoEntities db = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();
        private readonly IEmployeeServices employeeService;
        private readonly ISupplierServices supplierService;
        private readonly IUserServices userServices;



        public RemainderController(IEmployeeServices _employeeService, ISupplierServices _supplierService, IUserServices _userServices)
        {
            employeeService = _employeeService;
            supplierService = _supplierService;
            userServices = _userServices;



        }
        
        [HttpGet]
        public string BirthdayRemainder()
        {
            if (!IsAuthorizedReminderCaller())
            {
                throw new HttpResponseException(HttpStatusCode.Unauthorized);
            }

            try
            {
                var date = DateTime.Now;

                var dob = employeeService.getAllEmployees().Where(a => a.IsActive == 1).ToList();
                var sub = "Birthday Reminders";

                var hrmail = employeeService.getAllEmployees()
                    .Where(a => a.GroupID == SecurityRoles.HR)
                    .Select(a => a.eng_address_master.Email)
                    .FirstOrDefault();

                var body = "";
                body += "Birthdays of Employees - " + date.ToString("MMMM yyyy") + "<br>";

                foreach (var item in dob)
                {
                    if (item.DoB != null)
                    {
                        var dobDate = Convert.ToDateTime(item.DoB);
                        var birthdayThisYear = new DateTime(date.Year, dobDate.Month, dobDate.Day);

                        // If birthday is tomorrow
                        if (birthdayThisYear.Date == date.AddDays(1).Date)
                        {
                            body += $"{item.FullName} - {dobDate:dd/MM/yyyy}<br>";
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(body) && !string.IsNullOrEmpty(hrmail))
                {
                    AppSettings.sendEmailPassword(sub, body, hrmail);
                }

                return "Email Sent Successfully";
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Birthday Email Sending Failed");
                return "Error: " + ex.Message;
            }
        }

        private static bool IsAuthorizedReminderCaller()
        {
            var ctx = AuthorizationService.GetCurrentContext();
            if (AuthorizationService.IsSessionValid(ctx) &&
                (ctx.GroupId == SecurityRoles.SuperAdmin || ctx.GroupId == SecurityRoles.Admin || ctx.GroupId == SecurityRoles.HR))
            {
                return true;
            }

            string expectedKey = Environment.GetEnvironmentVariable("STS_REMINDER_API_KEY");
            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                expectedKey = ConfigurationManager.AppSettings["ReminderApiKey"];
            }

            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                return false;
            }

            var httpCtx = System.Web.HttpContext.Current;
            string providedKey = httpCtx != null && httpCtx.Request != null
                ? httpCtx.Request.Headers["X-Reminder-Key"]
                : null;

            if (string.IsNullOrEmpty(providedKey))
            {
                return false;
            }

            byte[] a = Encoding.UTF8.GetBytes(expectedKey);
            byte[] b = Encoding.UTF8.GetBytes(providedKey);
            if (a.Length != b.Length)
            {
                return false;
            }

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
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