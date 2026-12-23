using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Repository.Imp
{
    public interface IMaterialManagementRepository
    {


        int CreateStore(StoreMasterViewModel store);
        int SaveStore(StoreMasterViewModel store);

        StoreMasterViewModel getStore(int storeID);
        List<StoreMasterViewModel> getAllStores();
        // List<StoreMasterViewModel> getFilterStores(FilterViewModel filter);

        List<MMInwardViewModel> getAllInwards();
        List<MMOutwardViewModel> getAllOutwards();

        int CreateInward(MMInwardViewModel eng_inward, List<MMInwardDescViewModel> inwardDescription);
        int CreateOutward(MMOutwardViewModel eng_outward, List<MMOutwardDescViewModel> outwardDescription);

        int SaveInward(MMInwardViewModel eng_inward, List<MMInwardDescViewModel> inwardDescription);
        int SaveOutward(MMOutwardViewModel eng_outward, List<MMOutwardDescViewModel> outwardDescription);

        int CreateStockAdjust(MMStockAdjustViewModel eng_stockadj);

        List<MMStockViewModel> getStock();
        MMInwardViewModel getInward(int inwID);
        MMOutwardViewModel getOutward(int ouwID);
        List<MMStockAdjustViewModel> getAllStockAdjusts();
        int GetCurrentStock(int pid, int storeid);
        MMStockAdjustViewModel getStockAdjust(int sajID);

        List<MMInwardViewModel> getFilterInwardReports(FilterViewModel filter);
        List<MMOutwardViewModel> getFilterOutwardReports(FilterViewModel filter);


    }
}