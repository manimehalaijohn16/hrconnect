using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Repository.Interface
{
    public interface IShiftRepository
    {
        List<ShiftViewModel> GetAllShifts();
        ShiftViewModel GetShiftById(int shiftId);
        int CreateShift(ShiftViewModel shift);
        int UpdateShift(ShiftViewModel shift);
        int DeleteShift(int shiftId);
        string GenerateNextPolicyId();
    }
}
