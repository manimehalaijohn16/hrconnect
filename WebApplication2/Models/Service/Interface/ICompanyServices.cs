using Eng360Web.Models.ViewModel;

namespace Eng360Web.Models.Service.Interface
{
    public interface ICompanyServices
    {
        int CreateAndUpdate(CompanyViewModel company);
        CompanyViewModel getCompany();
    }
}