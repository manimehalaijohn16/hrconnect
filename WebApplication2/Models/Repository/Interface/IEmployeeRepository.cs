using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Repository.Imp
{
    public interface IEmployeeRepository
    {


        List<EmployeeViewModel> getAllEmployees();
        List<EmployeeViewModel> getAllEmployees(bool includeInactive);
        int CreateEmployee(EmployeeViewModel employee);
        int CreateFiles(ProjectReportFilesViewModel files);
        List<ProjectReportFilesViewModel> getAllFiles();
        int DeleteEmployeeDoc(int doc);
        int SaveEmployee(EmployeeViewModel employee);
        int SaveEmployeeProfile(EmployeeViewModel employee);
        int SaveEmployeeContact(EmployeeViewModel employee);
        int SaveEmployeeProfileEmergency(EmployeeViewModel employee);
        int DeleteEmployee(int empID);
        int ActivateEmployee(int empID);
        int DeactivateEmployee(int empID);
        EmployeeViewModel getEmployee(int empID);

        List<GroupViewModel> getUsergroups();
        List<AddressViewModel> getAddresses();
        List<EmployeeViewModel> getFilterEmployees(FilterViewModel filter);

        List<DashBoardHREmpViewModel> getHREmpDashBoardResults();
        List<DashBoardCompanyViewModel> getCompanyDashBoardResults();
        List<DashBoardVehicleViewModel> getVehicleDashBoardResults();
        List<DashBoardPayableViewModel> getPayableDashBoardResults();
        List<DashBoardReceivableViewModel> getReceivableDashBoardResults();
        List<DashBoardOperationViewModel> getOperationDashBoardResults(int groupid, int userid);
        List<DashBoardDirectorProjectViewModel> getDirectorProjectDashBoardResults();
        List<DashBoardSVManProjectViewModel> getSVManProjectDashBoardResults(int groupid, int userid);
        List<DashBoardSVManDTTRViewModel> getSVManDTTRDashBoardResults(int groupid, int userid);
        List<DashBoardSVManQualityViewModel> getSVManQualityDashBoardResults(int groupid, int userid);


    }
}