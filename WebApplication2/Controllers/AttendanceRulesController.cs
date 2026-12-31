using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Web.Mvc;

namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize(SecurityRoles.SuperAdmin, SecurityRoles.Admin)]
    public class AttendanceRulesController : SuperBaseController
    {
        private readonly IAttendanceRulesServices attendanceRulesServices;
        private readonly Logger logger = LogManager.GetCurrentClassLogger();

        public AttendanceRulesController(IAttendanceRulesServices _attendanceRulesServices)
        {
            attendanceRulesServices = _attendanceRulesServices;
        }

        // GET: AttendanceRules
        public ActionResult Index()
        {
            try
            {
                var policy = attendanceRulesServices.GetActivePolicy();
                if (Request.IsAjaxRequest())
                {
                    return PartialView("Index", policy);
                }
                return View(policy);
            }
            catch (Exception ex)
            {
                logger.Error("Error loading Attendance Rules", ex);
                return getFailedOperation("An error occurred while loading Attendance Rules.");
            }
        }

        // GET: AttendanceRules/GetPolicy
        [HttpGet]
        public ActionResult GetPolicy()
        {
            try
            {
                var policy = attendanceRulesServices.GetActivePolicy();
                return Json(new { success = true, data = policy }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                logger.Error("Error retrieving policy data", ex);
                return Json(new { success = false, message = "Could not load policy details." }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: AttendanceRules/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(AttendanceRulesViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return Json(new { success = false, message = "Invalid policy submission." });
                }

                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Please check all mandatory fields and enter valid formats." });
                }

                int userId = AppSession.GetCurrentUserId();
                var result = attendanceRulesServices.SavePolicy(model, userId);

                if (result.Success)
                {
                    return Json(new
                    {
                        success = true,
                        message = result.Message,
                        ruleId = result.RuleId,
                        policyId = model.PolicyID
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = result.Message
                    });
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error saving attendance policy", ex);
                return Json(new
                {
                    success = false,
                    message = "An unexpected error occurred while saving the policy. Please try again."
                });
            }
        }

        // POST: AttendanceRules/ValidateCheckIn
        // For testing and executing server-side check-in validation against active policy
        [HttpPost]
        public ActionResult ValidateCheckIn(AttendanceCheckInRequest request)
        {
            try
            {
                var checkInResult = attendanceRulesServices.ValidateAttendanceCheckIn(request);
                return Json(checkInResult);
            }
            catch (Exception ex)
            {
                logger.Error("Error validating attendance check-in", ex);
                return Json(new AttendanceCheckInResult
                {
                    Success = false,
                    Status = "Error",
                    Message = "Server error evaluating attendance check-in policy."
                });
            }
        }

        // GET: AttendanceRules/GetShifts
        [HttpGet]
        public ActionResult GetShifts()
        {
            try
            {
                var shifts = attendanceRulesServices.GetShiftSelectList();
                return Json(new { success = true, data = shifts }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                logger.Error("Error loading shifts", ex);
                return Json(new { success = false, message = "Failed to load shifts." }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
