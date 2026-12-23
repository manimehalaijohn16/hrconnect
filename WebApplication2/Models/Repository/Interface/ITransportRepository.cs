using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Repository.Imp
{
    public interface ITransportRepository
    {


        int CreateTransport(TransportViewModel transport);
        int SaveTransport(TransportViewModel transport);
        int DeleteTransport(int transportID);
        TransportViewModel getTransport(int transportID);
        List<TransportViewModel> getAllTransports();
        List<TransportViewModel> getFilterTransports(FilterViewModel filter);

    }
}