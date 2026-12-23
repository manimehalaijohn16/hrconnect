using Eng360Web.Models.ViewModel;

namespace Eng360Web.Models.Repository.Interface
{
    public interface ICompanyRepository
    {

        int CreateAndUpdate(CompanyViewModel company);
        CompanyViewModel getCompany();
    }
}