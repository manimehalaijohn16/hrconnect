using Eng360Web.Models.Repository.Imp;
using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Service.Interface
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly IEmployeeRepository userRepository;
        public EmployeeServices(IEmployeeRepository _userRepository)
        {
            userRepository = _userRepository;
        }

        public EmployeeServices()
        {
        }

        public int CreateEmployee(EmployeeViewModel employee)
        {
            return userRepository.CreateEmployee(employee);
        }
        public int CreateFiles(ProjectReportFilesViewModel files)
        {
            return userRepository.CreateFiles(files);
        }
        public List<ProjectReportFilesViewModel> getAllFiles()
        {
            return userRepository.getAllFiles();
        }
        public int DeleteEmployeeDoc(int doc)
        {
            return userRepository.DeleteEmployeeDoc(doc);
        }
        public int SaveEmployee(EmployeeViewModel employee)
        {
            return userRepository.SaveEmployee(employee);
        }
        public int SaveEmployeeContact(EmployeeViewModel employee)
        {
            return userRepository.SaveEmployeeContact(employee);
        }
        public int SaveEmployeeProfileEmergency(EmployeeViewModel employee)
        {
            return userRepository.SaveEmployeeProfileEmergency(employee);
        }
        public int SaveEmployeeProfile(EmployeeViewModel employee)
        {
            return userRepository.SaveEmployeeProfile(employee);
        }
        public int DeleteEmployee(int empID)
        {
            return userRepository.DeleteEmployee(empID);
        }
        public int ActivateEmployee(int empID)
        {
            return userRepository.ActivateEmployee(empID);
        }
        public int DeactivateEmployee(int empID)
        {
            return userRepository.DeactivateEmployee(empID);
        }
        public List<EmployeeViewModel> getAllEmployees()
        {
            return userRepository.getAllEmployees();
        }
        public List<EmployeeViewModel> getAllEmployees(bool includeInactive)
        {
            return userRepository.getAllEmployees(includeInactive);
        }
        public List<GroupViewModel> getUsergroups()
        {
            return userRepository.getUsergroups();
        }
        public List<AddressViewModel> getAddresses()
        {
            return userRepository.getAddresses();
        }
        public EmployeeViewModel getEmployee(int empID)
        {

            return userRepository.getEmployee(empID);
        }

        public List<EmployeeViewModel> getFilterEmployees(FilterViewModel filter)
        {
            return userRepository.getFilterEmployees(filter);
        }
        public List<DashBoardHREmpViewModel> getHREmpDashBoardResults()
        {
            return userRepository.getHREmpDashBoardResults();
        }
        public List<DashBoardCompanyViewModel> getCompanyDashBoardResults()
        {
            return userRepository.getCompanyDashBoardResults();
        }
        public List<DashBoardVehicleViewModel> getVehicleDashBoardResults()
        {
            return userRepository.getVehicleDashBoardResults();
        }
        public List<DashBoardPayableViewModel> getPayableDashBoardResults()
        {
            return userRepository.getPayableDashBoardResults();
        }
        public List<DashBoardReceivableViewModel> getReceivableDashBoardResults()
        {
            return userRepository.getReceivableDashBoardResults();
        }

        public List<DashBoardOperationViewModel> getOperationDashBoardResults(int groupid, int userid)
        {
            return userRepository.getOperationDashBoardResults(groupid, userid);
        }
        public List<DashBoardDirectorProjectViewModel> getDirectorProjectDashBoardResults()
        {
            return userRepository.getDirectorProjectDashBoardResults();
        }
        public List<DashBoardSVManProjectViewModel> getSVManProjectDashBoardResults(int groupid, int userid)
        {
            return userRepository.getSVManProjectDashBoardResults(groupid, userid);
        }
        public List<DashBoardSVManDTTRViewModel> getSVManDTTRDashBoardResults(int groupid, int userid)
        {
            return userRepository.getSVManDTTRDashBoardResults(groupid, userid);
        }
        public List<DashBoardSVManQualityViewModel> getSVManQualityDashBoardResults(int groupid, int userid)
        {
            return userRepository.getSVManQualityDashBoardResults(groupid, userid);
        }
    }
}