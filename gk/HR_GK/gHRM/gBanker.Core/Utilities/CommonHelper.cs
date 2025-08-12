using gHRM.Core.Utilities.Constants;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Core.Utilities
{
    public static class CommonHelper
    {
        public static string SSRSFolder = "gHRMPlus_Reports";

        public static string GetFormattedEmployeeCodeWithSixDigit(string employeeCode)
        {
            int realEmployeeCode;
            int.TryParse(employeeCode, out realEmployeeCode);

            if (realEmployeeCode > 0)
            {
                if (realEmployeeCode.ToString().Length == 1)
                    return $"00000{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 2)
                    return $"0000{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 3)
                    return $"000{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 4)
                    return $"00{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 5)
                    return $"0{realEmployeeCode}";
                else
                    return $"{realEmployeeCode}";
            }

            return employeeCode;
        }

        public static string GetFormattedEmployeeCodeWithFourDigit(string employeeCode)
        {
            int realEmployeeCode;
            int.TryParse(employeeCode, out realEmployeeCode);

            if (realEmployeeCode > 0)
            {
                if (realEmployeeCode.ToString().Length == 1)
                    return $"000{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 2)
                    return $"00{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 3)
                    return $"0{realEmployeeCode}";
                else
                    return $"{realEmployeeCode}";
            }

            return employeeCode;
        }

        public static string GetFormattedEmployeeCodeWithFiveDigit(string employeeCode)
        {
            int realEmployeeCode;
            int.TryParse(employeeCode, out realEmployeeCode);

            if (realEmployeeCode > 0)
            {
                if (realEmployeeCode.ToString().Length == 1)
                    return $"0000{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 2)
                    return $"000{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 3)
                    return $"00{realEmployeeCode}";
                else if (realEmployeeCode.ToString().Length == 4)
                    return $"0{realEmployeeCode}";
                else
                    return $"{realEmployeeCode}";
            }

            return employeeCode;
        }

        public static string AppProfile()
        {
            if (AuthServerAppProfileConstants.AUTHSERVER_APP_PROFILE.ToAppSettingValue() == AuthServerAppProfileConstants.Development)
                return KeycloakRealmConstants.GK_Sandbox;
            if (AuthServerAppProfileConstants.AUTHSERVER_APP_PROFILE.ToAppSettingValue() == AuthServerAppProfileConstants.QA)
                return KeycloakRealmConstants.GK_QA;
           // if (AuthServerAppProfileConstants.AUTHSERVER_APP_PROFILE.ToAppSettingValue() == AuthServerAppProfileConstants.QA)
              //  return KeycloakRealmConstants.GK_Sandbox;
            return KeycloakRealmConstants.GK_Live;
        }

        public static string AuthClientId()
        {
            var clientId = AuthServerAppProfileConstants.AUTHSERVER_CLIENTID.ToAppSettingValue();
            return clientId;
        }

        public static List<int> GetListFromCommaJoinedString(string Text)
        {
            List<int> _List = new List<int>();
            string[] DataList = Text.Split(',');
            foreach (string DataItem in DataList)
            {
                int Num = 0;
                int.TryParse(DataItem.Trim(), out Num);
                if (!_List.Contains(Num)) _List.Add(Num);
            }
            return _List;
        }

        public static string DEV_VERSION()
        {
            string Result = "1.0.0";
            try
            {
                Result = System.Configuration.ConfigurationManager.AppSettings["DEV_VERSION"].ToString();
            }
            catch { }
            return Result;
        }

        public static string GetError(Exception ex)
        {
            string InnerExText = "An error occurred while updating the entries. See the inner exception for details.";

            if (ex.Message == InnerExText && ex.InnerException != null)
            {
                return GetError(ex.InnerException);
            }
            return ex.Message;
        }

        public static string RandomString(int Length)
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            return new string(Enumerable.Repeat(chars, Length).Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
