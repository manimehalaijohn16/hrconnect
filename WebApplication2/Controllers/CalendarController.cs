using System;
using System.Linq;
using System.Web.Mvc;
using Eng360Web.Models;
using Eng360Web.Models.Domain;
using Eng360Web.Models.Security;
using NLog;   // adjust namespace

namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize]
    public class CalendarController : Controller
    {
        
        private readonly Eng360DemoEntities db = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();

        
        public ActionResult GetEvents()
        {
            var employees = db.eng_employee_profile
                              .Where(rec => rec.IsActive == 1)
                              .ToList();

            var holidays = db.eng_holiday
                             .Where(rec => rec.IsActive == 1)
                             .ToList();

            // Employee birthdays
            //var birthdayEvents = employees
            //    .Where(e => e.DoB != null)
            //    .Select(e =>
            //    {
            //        DateTime dob = e.DoB.Value;

            //        // Repeat birthdays every year (take current year)
            //        var thisYear = new DateTime(DateTime.Now.Year, dob.Month, dob.Day);

            //        return new
            //        {
            //            id = "B_" + e.UserID,   // prefix to avoid duplicate IDs with holidays
            //            title = e.FirstName + " " + e.LastName + " 🎂",
            //            start = thisYear.ToString("yyyy-MM-dd"),
            //            allDay = true
            //        };
            //    })
            //    .ToList();

            var birthdayEvents = employees
                .Where(e => e.DoB != null)
                .Select(e => new {
                    id = "B_" + e.UserID,
                    title = e.FirstName + " " + e.LastName + " 🎂",
                    start = new DateTime(DateTime.Now.Year, e.DoB.Value.Month, e.DoB.Value.Day).ToString("yyyy-MM-dd"),
                    allDay = true
                });


            //foreach (var birthday in birthdayEvents)
            //{
            //    logger.Info("Birthday Events: {@birthday}", birthday);
            //}


            // Holiday events
            //var holidayEvents = holidays
            //    .Where(h => h.Date != null)
            //    .Select(h => new
            //    {
            //        id = "H_" + h.HolidayId,
            //        title = h.Description + " 🏖",
            //        start = h.Date.ToString("yyyy-MM-dd"),
            //        allDay = true
            //    })
            //    .ToList();

            var holidayEvents = holidays
                .Where(h => h.Date != null)
                .Select(h => new {
                    id = "H_" + h.HolidayId,
                    title = h.Description + " 🏖",
                    start = h.Date.ToString("yyyy-MM-dd"),
                    allDay = true
                });

            //foreach (var holiday in holidayEvents)
            //{
            //    logger.Info("Holiday Events: {@holiday}", holiday);
            //}
            
            // Merge both
            var events = birthdayEvents.Concat(holidayEvents);

            return Json(events, JsonRequestBehavior.AllowGet);
        }

    }
}