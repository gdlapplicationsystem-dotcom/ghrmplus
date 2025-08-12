using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Core.Utilities
{
    public static class AppLog
    {
        public static void CreateForAPICalls(string LogText)
        {
            Create(LogText, "\\APICalls");
        }

        public static void Create(string LogText, string FolderExtention)
        {
            string FolderPath = AppDomain.CurrentDomain.BaseDirectory + "AppLogFile" + FolderExtention;

            if (!Directory.Exists(FolderPath))
            {
                Directory.CreateDirectory(FolderPath);
            }
            string fileName = "Log_" + CommonHelper.RandomString(6) + '_' + DateTime.Now.ToString("dd_MMM_yyyy_hh_mm_ss_tt") + ".txt";
            string filePath = FolderPath + "\\" + fileName;
            File.WriteAllText(filePath, LogText);
        }
    }
}
