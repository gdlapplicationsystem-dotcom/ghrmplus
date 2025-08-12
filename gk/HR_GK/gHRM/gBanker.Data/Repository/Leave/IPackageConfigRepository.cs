using System.Linq;
using System.Collections.Generic;
using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;

namespace gHRM.Data.Repository
{
    public interface IPackageConfigRepository : IRepository<PackageConfig>
    {
        bool IsValidPackageEntry(PackageConfig PConfig, out string Message);
        Dictionary<string, object> GetPackageDetail(int PackageId);
    }

    public class PackageConfigRepository : RepositoryBaseCodeFirst<gHRM.Data.CodeFirstMigration.PackageConfig>, IPackageConfigRepository
    {
        public PackageConfigRepository(IDatabaseFactoryCodeFirst databaseFactory) : base(databaseFactory)
        {

        }

        public bool IsValidPackageEntry(PackageConfig PConfig, out string Message)
        {
            Message = "";
            List<int> EAODesgIdList = new List<int>();
            List<int> AODesignationIdList = CommonHelper.GetListFromCommaJoinedString(PConfig.ApplicantOfficeDesignation);
            List<string> EAODesgList = DataContext.PackageConfigs.Where(x => x.IsActive != null && x.IsActive.Value
                && x.ApplicantOfficeTypeID == PConfig.ApplicantOfficeTypeID).Select(x => x.ApplicantOfficeDesignation).ToList();
            foreach (string EAODesg in EAODesgList)
            {
                List<int> _List = CommonHelper.GetListFromCommaJoinedString(EAODesg);
                EAODesgIdList = EAODesgIdList.Union(_List).ToList();
            }
            foreach (int AODesignationId in AODesignationIdList)
            {
                if (EAODesgIdList.Contains(AODesignationId))
                {
                    string AODName = DataContext.OfficeDesignations.Where(x => x.OfficeDesignationId == AODesignationId).Select(x => x.OffcDesignName).FirstOrDefault();
                    string OfficeType = DataContext.OfficeTypes.Where(x => x.OfficeTypeId == PConfig.ApplicantOfficeTypeID).Select(x => x.OfficeTypeName).FirstOrDefault();
                    Message = "Duplicate Applicant Office Designation found for Office Type: " + OfficeType + ", Designation: " + AODName;
                    return false;
                }
            }
            return true;
        }

        public Dictionary<string, object> GetPackageDetail(int PackageId)
        {
            Dictionary<string, object> Obj = new Dictionary<string, object>();
            var Data = (from PC in DataContext.PackageConfigs
                        join AprOT in DataContext.OfficeTypes on PC.ApprovalOfficeTypeID equals AprOT.OfficeTypeId
                        join AplOT in DataContext.OfficeTypes on PC.ApplicantOfficeTypeID equals AplOT.OfficeTypeId
                        where PC.PackageID == PackageId
                        select new {
                            PC.PackageName,
                            AprOfficeTypeName = AprOT.OfficeTypeName,
                            AplOfficeTypeName = AplOT.OfficeTypeName
                        }).FirstOrDefault();
            Obj["PackageName"] = Data.PackageName ?? "";
            Obj["AprOfficeTypeName"] = Data.AprOfficeTypeName ?? "";
            Obj["AplOfficeTypeName"] = Data.AplOfficeTypeName ?? "";
            return Obj;
        }
    }
}
