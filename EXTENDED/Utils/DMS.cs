using AJM.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace AJM.Utils
{
    public class DMS_BLL
    {
        private static string UNC_UploadFolder 
        {             
            get 
            {
                return @"\\abssrvarc\ARCHIVE\FAS_Bridge\AJM_Data\DMS";
                //return @"\\127.0.0.1\dms";

                //below are obsolete
                //return @"\\192.168.1.61\PIM\PIM_DATA\DMS\";
                // return @"\\127.0.0.1\PIM_Data\DMS\"; 
              
            } 
        }

        //public static bool SaveAttachment(string SOURCEFILENAME, string SOURCECODE, string DOCTYPENAME)
        //{  
        //     string destinFolder = Path.Combine(SOURCECODE,DOCTYPENAME);
        //    return true;
        //}

        public static bool UploadToDMS(string sourceFileName, string destinRelativePath, string destinFileName)
        {
            string absolutePath = Path.Combine(UNC_UploadFolder, destinRelativePath);
            if (!(Directory.Exists(absolutePath)))
                Directory.CreateDirectory(absolutePath);
            File.Copy(sourceFileName, Path.Combine(absolutePath, destinFileName), true);
            return true;

        }
        public static void DownloadFromDMS(ATTACHMENT atch , string destinPath)
        { 
            string destinFilePath =Path.Combine(destinPath, atch.GENERATEDFILENAME);
            string sourceFilePath =Path.Combine(UNC_UploadFolder, atch.DESTINPATHRELATIVE , atch.GENERATEDFILENAME);

            if (File.Exists(sourceFilePath))
            {
                File.Copy(sourceFilePath, destinFilePath, true);
            }
            else
                throw new FileNotFoundException("File not Found ", sourceFilePath);
        }
         
        //public static bool DownloadFromDMS(string sourceFileName, string destinRelativePath, string destinFileName)
        //{
        //    try
        //    {                
        //        using (WebClient webClient = new WebClient())
        //        {
        //            webClient.DownloadFile("http://mysite.com/myfile.txt", @"c:\myfile.txt");
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        return false;
        //    }

        //}

      
    }
}
