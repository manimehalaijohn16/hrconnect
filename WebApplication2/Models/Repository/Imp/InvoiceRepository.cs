using AutoMapper;
using Eng360Web.Models.Domain;
using Eng360Web.Models.Repository.Interface;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;

namespace Eng360Web.Models.Repository.Imp
{

    public class InvoiceRepository : IInvoiceRepository
    {
        Eng360DemoEntities Eng360DB = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();

        public List<InvoiceMasterViewModel> getAllInvoices()
        {
            var eng_invoice_master = Eng360DB.eng_invoice_master.ToList();
            var lstInvoiceView = Mapper.Map<List<InvoiceMasterViewModel>>(eng_invoice_master);
            return lstInvoiceView;

        }

        public int CreateInvoice(InvoiceMasterViewModel eng_invoice_master, List<QuoteDescriptionViewModel> quoteDescription)
        {
            try
            {
                eng_invoice_master domainInv = Mapper.Map<eng_invoice_master>(eng_invoice_master);
                domainInv.isFullyPaid = 0;
                Eng360DB.eng_invoice_master.Add(domainInv);

                foreach (var des in quoteDescription)
                {
                    //insert 
                    var domainInvDesc = new eng_invoice_details();

                    domainInvDesc.InvoiceID = domainInv.InvoiceID;
                    domainInvDesc.Quantity = des.Quantity;
                    domainInvDesc.Description = des.QuoteDescription;
                    domainInvDesc.UnitOfMeasure = des.UnitOfMeasure;
                    domainInvDesc.Price = des.QuotePrice;
                    Eng360DB.eng_invoice_details.Add(domainInvDesc);
                }
                if (eng_invoice_master.InvoiceType == "Quotation")
                {
                    eng_quote_master eng_quote_master = Eng360DB.eng_quote_master.Find(eng_invoice_master.QuoteID);

                    eng_quote_master.InvoiceFlag = eng_invoice_master.Qflag;
                    Eng360DB.Entry(eng_quote_master).State = EntityState.Modified;
                }

                return Eng360DB.SaveChanges();
            }
            catch (Exception ex)
            {
                //logger
                return -1;
            }
        }

        public int SaveInvoice(InvoiceMasterViewModel eng_invoice_master, List<QuoteDescriptionViewModel> quoteDescription)
        {
            try
            {
                eng_invoice_master domainInv = Mapper.Map<eng_invoice_master>(eng_invoice_master);

                domainInv.isFullyPaid = 0;
                Eng360DB.Entry(domainInv).State = EntityState.Modified;

                var detOne = Eng360DB.eng_invoice_details.Where(a => a.InvoiceID == domainInv.InvoiceID).ToList();
                if (detOne != null)
                    foreach (var lst in detOne)
                    {
                        var dellist = Eng360DB.eng_invoice_details.First(a => a.InvoiceDescID == lst.InvoiceDescID);
                        Eng360DB.eng_invoice_details.Remove(dellist);

                    }

                foreach (var des in quoteDescription)
                {
                    //insert 
                    var domainInvDesc = new eng_invoice_details();

                    domainInvDesc.InvoiceID = domainInv.InvoiceID;
                    domainInvDesc.Quantity = des.Quantity;
                    domainInvDesc.Description = des.QuoteDescription;
                    domainInvDesc.UnitOfMeasure = des.UnitOfMeasure;
                    domainInvDesc.Price = des.QuotePrice;
                    Eng360DB.eng_invoice_details.Add(domainInvDesc);
                }
                if (eng_invoice_master.InvoiceType == "Quotation")
                {
                    eng_quote_master eng_quote_master = Eng360DB.eng_quote_master.Find(eng_invoice_master.QuoteID);

                    eng_quote_master.InvoiceFlag = eng_invoice_master.Qflag;
                    Eng360DB.Entry(eng_quote_master).State = EntityState.Modified;
                }

                return Eng360DB.SaveChanges();
            }
            catch (Exception ex)
            {
                //logger
                return -1;
            }
        }


        public InvoiceMasterViewModel getInvoice(int invID)
        {
            eng_invoice_master eng_invoice_master = Eng360DB.eng_invoice_master.Find(invID);

            return Mapper.Map<InvoiceMasterViewModel>(eng_invoice_master);
        }

        public List<InvoiceMasterViewModel> getAllClientInvoices(int id)
        {

            var listInvs = Eng360DB.eng_invoice_master.Where(a => a.ClientID == id && a.isFullyPaid == 0).ToList();

            List<InvoiceMasterViewModel> invoice = new List<InvoiceMasterViewModel>();

            foreach (var inv in listInvs)
            {
                invoice.Add(new InvoiceMasterViewModel() { InvoiceNum = inv.InvoiceNum + "_" + "Quotation", InvoiceType = id.ToString() + "_" + inv.InvoiceID.ToString() });

            }

            return invoice;
        }

        public List<InvoiceMasterViewModel> getAllOtherInvoices()
        {

            var listInvs = Eng360DB.eng_invoice_master.Where(a => a.ClientID == 0 && a.isFullyPaid == 0).ToList();

            List<InvoiceMasterViewModel> invoice = new List<InvoiceMasterViewModel>();

            foreach (var inv in listInvs)
            {
                invoice.Add(new InvoiceMasterViewModel() { InvoiceNum = inv.InvoiceNum + "_" + "Others", InvoiceType = inv.ClientID.ToString() + "_" + inv.InvoiceID.ToString() });

            }

            return invoice;
        }

        public List<InvoiceMasterViewModel> getFilterInvoices(FilterViewModel filter)
        {
            var dCurrentDayofThisMonth = DateTime.Today.ToString("yyyy-MM-dd");
            var dFirstDayOfThisMonth = DateTime.Today.AddDays(-(DateTime.Today.Day - 1));
            var dLastDayOfLastMonth = dFirstDayOfThisMonth.AddDays(-1).ToString("yyyy-MM-dd");
            var dFirstDayOfLastMonth = dFirstDayOfThisMonth.AddMonths(-1).ToString("yyyy-MM-dd"); ;
            var dFirstDayOfCurrentMonth = DateTime.Today.AddDays(-(DateTime.Today.Day - 1)).ToString("yyyy-MM-dd");

            var sql = "select * from eng_invoice_master ";
            var conditions = new List<string>();
            var parameters = new List<System.Data.SqlClient.SqlParameter>();

            if (!string.IsNullOrEmpty(filter.InvoiceNo) && filter.InvoiceNo != "Select")
            {
                conditions.Add("InvoiceNum = @invoiceNo");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@invoiceNo", filter.InvoiceNo));
            }

            if (filter.ClientID > 0)
            {
                conditions.Add("ClientID = @clientId");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@clientId", filter.ClientID));
            }

            if (filter.Month == 0)
            {
                if (filter.dateFrom != null)
                {
                    filter.dateFrom = DateTime.ParseExact(filter.dateFrom, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                    conditions.Add("InvoiceDate >= @dateFrom");
                    parameters.Add(new System.Data.SqlClient.SqlParameter("@dateFrom", filter.dateFrom));
                }
                if (filter.dateTo != null)
                {
                    filter.dateTo = DateTime.ParseExact(filter.dateTo, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
                    conditions.Add("InvoiceDate <= @dateTo");
                    parameters.Add(new System.Data.SqlClient.SqlParameter("@dateTo", filter.dateTo));
                }
            }

            if (filter.Month == 1)
            {
                conditions.Add("InvoiceDate >= @m1From and InvoiceDate <= @m1To");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@m1From", dFirstDayOfCurrentMonth));
                parameters.Add(new System.Data.SqlClient.SqlParameter("@m1To", dCurrentDayofThisMonth));
            }

            if (filter.Month == 2)
            {
                conditions.Add("InvoiceDate >= @m2From and InvoiceDate <= @m2To");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@m2From", dFirstDayOfLastMonth));
                parameters.Add(new System.Data.SqlClient.SqlParameter("@m2To", dLastDayOfLastMonth));
            }

            if (filter.QuoteStatusID > 0)
            {
                conditions.Add("isFullyPaid = @isFullyPaid");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@isFullyPaid", filter.QuoteStatusID - 1));
            }

            if (conditions.Count > 0)
                sql = sql + "Where " + string.Join(" and ", conditions);

            var data = Eng360DB.eng_invoice_master.SqlQuery(sql, parameters.ToArray()).ToList();

            var lstInvView = Mapper.Map<List<InvoiceMasterViewModel>>(data);
            return lstInvView;
        }



    }
}