using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Repository.Interface
{
    public interface IAttendanceRulesRepository
    {
        AttendanceRulesViewModel GetActivePolicy();
        AttendanceRulesViewModel GetPolicyById(int ruleId);
        int CreatePolicy(AttendanceRulesViewModel policy);
        int UpdatePolicy(AttendanceRulesViewModel policy);
        string GenerateNextPolicyId();
        List<ShiftViewModel> GetAvailableShifts();
    }
}
