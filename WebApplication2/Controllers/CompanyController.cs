using Eng360Web.Models.Security;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.IO;
using System.Web.Mvc;
namespace Eng360Web.Controllers
{
    [AccessDeniedAuthorize]
    public class CompanyController : SuperBaseController
    {
        private readonly ICompanyServices companyService;
        Logger logger = LogManager.GetCurrentClassLogger();
        public CompanyController(ICompanyServices _companyService)
        {

            companyService = _companyService;
        }


        // GET: Company
        public ActionResult Index()
        {
            var company = companyService.getCompany();
            return View(company);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(CompanyViewModel company)
        {
            ResponseViewModel response = new ResponseViewModel();

            try
            {
                // 1️⃣ Validate file
                if (company.profile_Path != null && company.profile_Path.ContentLength > 0)
                {
                    var fileExt = Path.GetExtension(company.profile_Path.FileName);
                    var uniqueFileName = $"{Guid.NewGuid()}{fileExt}";

                    // 2️⃣ Use dynamic folder — works in local & staging
                    var uploadRoot = Path.Combine(Server.MapPath("~/UploadedFiles/CompanyLogo"));
                    Directory.CreateDirectory(uploadRoot);

                    var filePath = Path.Combine(uploadRoot, uniqueFileName);

                    // 3️⃣ Save the file
                    company.profile_Path.SaveAs(filePath);

                    // 4️⃣ Build web-accessible path (browser-friendly)
                    company.LogoPath = Url.Content($"~/UploadedFiles/CompanyLogo/{uniqueFileName}");
                }

                // 5️⃣ Save company data
                var result = companyService.CreateAndUpdate(company);

                return result > 0 ? getSuccessfulOperation() : getFailedOperation();
            }
            catch (Exception ex)
            {
                logger.Error("Error in Company Logo Upload", ex);
                return getFailedOperation();
            }
        }

    }
}