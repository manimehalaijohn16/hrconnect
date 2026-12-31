using AutoMapper;
using Eng360Web.Models.Domain;
using Eng360Web.Models.Repository.Imp;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Eng360Web.Models.Repository.Interface
{
    public class ProductRepository : IProductRepository
    {
        Eng360DemoEntities Eng360DB = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();

        public int CreateProduct(ProductViewModel product)
        {
            var _db_product = Mapper.Map<eng_product_master>(product);

            Eng360DB.eng_product_master.Add(_db_product);
            return Eng360DB.SaveChanges();
        }

        public int SaveProduct(ProductViewModel product)
        {

            var _db_product = Mapper.Map<eng_product_master>(product);
            Eng360DB.Entry(_db_product).State = EntityState.Modified;

            return Eng360DB.SaveChanges();


        }

        public int DeleteProduct(int productID)
        {
            var _db_product = Eng360DB.eng_product_master.First(a => a.ProductID == productID);

            _db_product.UpdatedBy = AppSession.GetCurrentUserId();
            _db_product.UpdatedDate = DateTime.Now;
            _db_product.IsActive = 0;

            Eng360DB.Entry(_db_product).State = EntityState.Modified;
            return Eng360DB.SaveChanges();
        }

        public ProductViewModel getProduct(int productID)
        {
            eng_product_master eng_product_master = Eng360DB.eng_product_master.Find(productID);

            return Mapper.Map<ProductViewModel>(eng_product_master);
        }

        public List<ProductViewModel> getAllProducts()
        {
            var eng_product_master = Eng360DB.eng_product_master.ToList();
            var lstProductView = Mapper.Map<List<ProductViewModel>>(eng_product_master);
            return lstProductView;
        }

        public List<ProductViewModel> getFilterProducts(FilterViewModel filter)
        {
            var sql = "select * from eng_product_master ";
            var conditions = new List<string>();
            var parameters = new List<System.Data.SqlClient.SqlParameter>();

            if (!string.IsNullOrEmpty(filter.Product_Name) && filter.Product_Name != "Select")
            {
                conditions.Add("Product_Name = @productName");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@productName", filter.Product_Name));
            }

            if (!string.IsNullOrEmpty(filter.Product_Company_Name) && filter.Product_Company_Name != "Select")
            {
                conditions.Add("Product_Company_Name = @companyName");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@companyName", filter.Product_Company_Name));
            }

            if (!string.IsNullOrEmpty(filter.Product_Code) && filter.Product_Code != "Select")
            {
                conditions.Add("Product_Code = @productCode");
                parameters.Add(new System.Data.SqlClient.SqlParameter("@productCode", filter.Product_Code));
            }

            if (conditions.Count > 0)
                sql = sql + "Where " + string.Join(" and ", conditions);

            var data = Eng360DB.eng_product_master.SqlQuery(sql, parameters.ToArray()).ToList();

            var pdtView = Mapper.Map<List<ProductViewModel>>(data);
            return pdtView;
        }

    }

}