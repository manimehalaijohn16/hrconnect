using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Repository.Interface
{
    public interface IOfficeLocationRepository
    {
        List<OfficeLocationViewModel> GetAllLocations(string search = null, string locationType = null, string status = null, string letter = null);
        OfficeLocationViewModel GetLocationById(int locationId);
        int CreateLocation(OfficeLocationViewModel location);
        int UpdateLocation(OfficeLocationViewModel location);
        int DeleteLocation(int locationId);
        int ToggleStatus(int locationId, int status);
        bool IsDuplicate(string locationName, string officeCode, int? excludeId = null);
    }
}
