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
    public class ShiftController : SuperBaseController
    {
        private readonly IShiftServices shiftService;
        private readonly Logger logger = LogManager.GetCurrentClassLogger();

        public ShiftController(IShiftServices _shiftService)
        {
            shiftService = _shiftService;
        }

        // GET: Shift
        public ActionResult Index()
        {
            var shifts = shiftService.GetAllShifts();
            return View(shifts);
        }

        // GET: Shift/Create
        public ActionResult Create()
        {
            var model = new ShiftViewModel
            {
                PolicyID = shiftService.GenerateNextPolicyId(),
                PolicyName = "",
                ShiftRequired = false,
                LinkedShift = "",
                GracePeriodMinutes = null,
                MinWorkHours = "",
                HalfDayHours = "",
                OvertimeStartsAfter = "",
                GpsRequired = false,
                GeofenceRequired = false,
                PhotoRequired = false,
                AllowWorkFromHome = false,
                AutoCheckout = false,
                NormalCheckIn = "",
                NormalCheckOut = ""
            };

            return PartialView(model);
        }

        // POST: Shift/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ShiftViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return getFailedOperation("Please fill all mandatory fields correctly.");
                }

                model.CreatedBy = AppSession.GetCurrentUserId();
                var result = shiftService.CreateShift(model);

                return result > 0 ? getSuccessfulOperation() : getFailedOperation("Failed to save shift policy.");
            }
            catch (Exception ex)
            {
                logger.Error("Error creating shift", ex);
                return getFailedOperation("An error occurred while saving the shift policy.");
            }
        }

        // GET: Shift/Edit/5
        public ActionResult Edit(int id)
        {
            var shift = shiftService.GetShiftById(id);
            if (shift == null)
            {
                return HttpNotFound();
            }

            return PartialView(shift);
        }

        // POST: Shift/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ShiftViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return getFailedOperation("Please fill all mandatory fields correctly.");
                }

                model.UpdatedBy = AppSession.GetCurrentUserId();
                var result = shiftService.UpdateShift(model);

                return result > 0 ? getSuccessfulOperation() : getFailedOperation("Failed to update shift policy.");
            }
            catch (Exception ex)
            {
                logger.Error($"Error updating shift {model.ShiftID}", ex);
                return getFailedOperation("An error occurred while updating the shift policy.");
            }
        }

        // GET: Shift/Details/5
        public ActionResult Details(int id)
        {
            var shift = shiftService.GetShiftById(id);
            if (shift == null)
            {
                return HttpNotFound();
            }

            return PartialView(shift);
        }

        // POST: Shift/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                var result = shiftService.DeleteShift(id);
                return result > 0 ? getSuccessfulOperation() : getFailedOperation("Failed to delete shift policy.");
            }
            catch (Exception ex)
            {
                logger.Error($"Error deleting shift {id}", ex);
                return getFailedOperation("An error occurred while deleting the shift policy.");
            }
        }
    }
}
