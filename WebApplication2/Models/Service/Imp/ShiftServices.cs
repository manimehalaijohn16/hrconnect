using Eng360Web.Models.Repository.Interface;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Service.Imp
{
    public class ShiftServices : IShiftServices
    {
        private readonly IShiftRepository shiftRepository;

        public ShiftServices(IShiftRepository _shiftRepository)
        {
            shiftRepository = _shiftRepository;
        }

        public List<ShiftViewModel> GetAllShifts()
        {
            return shiftRepository.GetAllShifts();
        }

        public ShiftViewModel GetShiftById(int shiftId)
        {
            return shiftRepository.GetShiftById(shiftId);
        }

        public int CreateShift(ShiftViewModel shift)
        {
            return shiftRepository.CreateShift(shift);
        }

        public int UpdateShift(ShiftViewModel shift)
        {
            return shiftRepository.UpdateShift(shift);
        }

        public int DeleteShift(int shiftId)
        {
            return shiftRepository.DeleteShift(shiftId);
        }

        public string GenerateNextPolicyId()
        {
            return shiftRepository.GenerateNextPolicyId();
        }
    }
}
