using Eng360Web.Models.ViewModel;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Eng360Web.Models.Service.Interface
{
    public interface IAttendanceRulesServices
    {
        AttendanceRulesViewModel GetActivePolicy();
        AttendanceRulesViewModel GetPolicyById(int ruleId);
        SavePolicyResult SavePolicy(AttendanceRulesViewModel model, int userId);
        List<SelectListItem> GetShiftSelectList(string selectedShift = null);
        string GenerateNextPolicyId();
        void UpdateHangfireAutoCheckoutSchedule(AttendanceRulesViewModel policy);
        void ExecuteAutoCheckout();
        AttendanceCheckInResult ValidateAttendanceCheckIn(AttendanceCheckInRequest request);
    }
}
