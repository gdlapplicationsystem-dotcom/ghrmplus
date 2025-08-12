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
using gHRM.Data.CodeFirstMigration.Payroll;

namespace gHRM.Data.Repository
{
    public interface IChequePaymentRepository : IRepository<ChequePayment>
    {
        void DeleteChequePayment(long Id);
    }
    public class ChequePaymentRepository : RepositoryBaseCodeFirst<ChequePayment>, IChequePaymentRepository
    {
        public ChequePaymentRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public void DeleteChequePayment(long Id)
        {
            ChequePayment _ChequePayment = DataContext.ChequePayments.Find(Id);
            DataContext.ChequePayments.Remove(_ChequePayment);
            DataContext.SaveChanges();
        }
    }
}
