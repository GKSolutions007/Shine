

namespace Service
{
    #region using
    using System;
    using System.IO;
    using System.Management;
    using System.Net; 
    #endregion
    /// <summary>
    /// Window Services Hosting and Validate Server Machine
    /// </summary>
    public class Service : IService
    {
        /// <summary>
        /// This Return Encrypted 'C' Colon Serail number and Machine Host Name
        /// </summary>
        /// <param name="strVolumeSerial">Return Serial with encrypted</param>
        /// <param name="strSystemName">Return Host name of the machine</param>
        public void GetInfo(ref string strVolumeSerial,ref string strSystemName)
        {
            try
            {
                string strDrive = Path.GetPathRoot(System.Environment.GetEnvironmentVariable("WINDIR"));
                strDrive = strDrive.Substring(0, strDrive.Length - 1);
                using (  ManagementObject HD = new ManagementObject("Win32_LogicalDisk.DeviceID=\"" + strDrive + "\""))
                {
                    HD.Get();
                    strVolumeSerial = GKSEncryptDecrypt.clsEncryptDecrypt.Encrypt(HD["VolumeSerialNumber"].ToString().ToUpper());
                    strSystemName = GKSEncryptDecrypt.clsEncryptDecrypt.Encrypt(Environment.MachineName.ToUpper()); 
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
