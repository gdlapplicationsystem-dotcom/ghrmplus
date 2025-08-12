using System.Text;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.DBDetailModels;
using System.Collections.Generic;
using System.Linq;
using gHRM.Data.Utility;
using System;
using System.Threading.Tasks;
using gHRM.Core.Filters.Offices;
using System.Data.Entity;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public interface ISalesReturnRepository : IRepository<SalesReturn>
    {
        void AddSalesReturnDetails(SalesReturnDetail SRDetail);
        bool IsSalesReturnValid(SalesReturn SReturn, out string Message);
    }
    public class SalesReturnRepository : RepositoryBaseCodeFirst<SalesReturn>, ISalesReturnRepository
    {
        public SalesReturnRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public void AddSalesReturnDetails(SalesReturnDetail SRDetail)
        {
            DataContext.SalesReturnDetails.Add(SRDetail);
        }

        public bool IsSalesReturnValid(SalesReturn SReturn, out string Message)
        {
            Message = "";

            if (null == SReturn.SalesReturnNo || SReturn.SalesReturnNo.Trim() == "")
            {
                Message = "Sales Return No is required";
                return false;
            }
            if (DataContext.SalesReturns.Where(x => x.IsActive && x.SalesReturnNo.Trim() == SReturn.SalesReturnNo.Trim()).Count() > 0)
            {
                Message = "Duplicate Sales Return No exists";
                return false;
            }
            return true;
        }
    }
}

