using gHRM.Core.Utilities;
using gHRM.Data.DBDetailModels.Company;
using gHRM.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

namespace gHRM.Web.Infrastucture.Utility
{
    public class WebHelper
    {
        public static DataTable GetCompanyInfo()
        {
            var dtCompanyInfo = new DataTable();
            try
            {
                var companyLogoPhysicalPath = @"/Assets/img/company-default-logo.jpg";

                var companySessionInfo = SessionHelper.CompanyInfo;

                if (companySessionInfo != null && !string.IsNullOrWhiteSpace(companySessionInfo.ImagePath))
                    companyLogoPhysicalPath = companySessionInfo.ImagePath;

                var companyInfo = new List<CompanyLogoViewModel>()
                {
                    new CompanyLogoViewModel
                    {
                        CompanyName=companySessionInfo.CompanyName!=null?companySessionInfo.CompanyName:"",
                        CompanyAddress=companySessionInfo.CompanyAddress!=null?companySessionInfo.CompanyAddress:"",
                        CompanyEmail=companySessionInfo.CompanyEmail!=null?companySessionInfo.CompanyEmail:"",
                        CompanyPhone=companySessionInfo.CompanyPhone!=null?companySessionInfo.CompanyPhone:"",
                        CompanyLogo = companyLogoPhysicalPath.ImagePathToByte()
                    }
                };

                dtCompanyInfo = companyInfo.ToDataTable();
            }
            catch
            {
                return null;
            }

            return dtCompanyInfo;
        }
    }
}