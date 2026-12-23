using Eng360Web.Models.ViewModel;
using System.Collections.Generic;

namespace Eng360Web.Models.Repository.Interface
{
    public interface IPaymentRepository
    {
        int CreateReceivable(PaymentReceivableViewModel receivable);
        int CreatePayable(PaymentPayableViewModel payable);
        int SaveReceivable(PaymentReceivableViewModel receivable);
        int SavePayable(PaymentPayableViewModel payable);
        PaymentReceivableViewModel getReceivable(int pymtID);
        PaymentPayableViewModel getPayable(int pymtID);
        List<PaymentReceivableViewModel> getAllReceivables();
        List<PaymentPayableViewModel> getAllPayables();
        List<PaymentStatusViewModel> getAllPaymentStatus();
        int DeleteReceivable(int pymtID);
        int DeletePayable(int pymtID);
        decimal GetInvoiceAmount(string invno, string invfrom);


    }
}