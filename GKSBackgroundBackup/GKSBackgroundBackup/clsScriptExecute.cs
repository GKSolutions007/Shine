using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using Ionic.Zip;

namespace GKSBackgroundBackup
{
    public class clsScriptExecute
    {
        //private static string strDirectory = @"D:\Program Files (x86)\Shine";

        private static string strDirectory = Application.StartupPath;
        private static string strQueryFiles = "", strProjectName = "", strExeName = "";
        private static List<KeyValuePair<string, string>> lstkeyValue = new List<KeyValuePair<string, string>>();
        private static DataTable dtDBs = new DataTable(), dtScriptFiles = new DataTable(), dtFinalDB = new DataTable(),
            dtFinalScript = new DataTable();
        private static string strdb, strScrpt;
        private static void Main(string[] args)
        {
            try
            {                
                dtScriptFiles.Columns.Add("ScriptName");
                dtFinalDB.Columns.Add("DBName");
                dtFinalScript.Columns.Add("ScriptName");
                getProjectNameInfo();
                GetDataBases();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Script Error - "+ ex.Message);
            }
            finally
            {
                Application.Exit();
            }
        }
        private static void getProjectNameInfo()
        {
            lstkeyValue.Add(new KeyValuePair<string, string>("SHINE", "\\Shine.exe"));
            lstkeyValue.Add(new KeyValuePair<string, string>("REPOSE", "\\REPOSE.exe"));
            lstkeyValue.Add(new KeyValuePair<string, string>("POS", "\\POS.exe"));
            lstkeyValue.Add(new KeyValuePair<string, string>("COOKERY", "\\Cookery.exe"));

            foreach (KeyValuePair<string, string> keyValue in lstkeyValue)
            {
                if (File.Exists(strDirectory + keyValue.Value))
                {
                    strExeName = keyValue.Value;
                    strProjectName = keyValue.Key;
                    break;
                }
            }
        }
        private static void GetDataBases()
        {
            try
            {
                if (!string.IsNullOrEmpty(strProjectName))
                {
                    if (File.Exists(strDirectory + strExeName))
                    {
                        Configuration con_config = ConfigurationManager.OpenExeConfiguration(strDirectory + strExeName);
                        var var_config = new SqlConnectionStringBuilder(con_config.ConnectionStrings.ConnectionStrings["con"].ConnectionString);
                        SqlConnectionStringBuilder strConnection = new SqlConnectionStringBuilder();
                        strConnection.DataSource = Decrypt(var_config.DataSource);
                        strConnection.UserID = Decrypt(var_config.UserID);
                        strConnection.Password = Decrypt(var_config.Password);
                        using (SqlConnection sql = new SqlConnection(strConnection.ToString()))
                        {
                            try
                            {
                                sql.Open();
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Database unable connect....");
                            }
                            if (sql.State == ConnectionState.Open)
                            {
                                string strZipFN = DateTime.Now.ToString("dd-MM-yyyy hh.mm tt");
                                string dtinFileName = strDirectory + "\\BACKUP FILES" + "\\" + strZipFN;

                                Console.WriteLine("Back UP Script Running....Don't Close. It will automatically close after complete the task.");
                                Console.WriteLine("");
                                SqlCommand cmd = new SqlCommand("Select name from sys.databases where database_id > 4", sql);
                                //SqlCommand cmd = new SqlCommand("Select name from sys.databases where name = 'GKS'", sql);
                                cmd.CommandType = System.Data.CommandType.Text;
                                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                                sda.Fill(dtDBs);
                                if (dtDBs.Rows.Count > 0)
                                {
                                    decimal p = Convert.ToDecimal(100) / Convert.ToDecimal(dtDBs.Rows.Count);
                                    decimal pern = Math.Round(p, 2);
                                    decimal initialpern = pern;
                                    for (int i = 0; i < dtDBs.Rows.Count; i++)//dtDBs.Rows.Count
                                    {
                                        string strConn = @"Data Source = " + strConnection.DataSource + ";Initial Catalog =" + dtDBs.Rows[i][0].ToString() + ";User ID = " + strConnection.UserID + ";Password = " + strConnection.Password + "";
                                        SqlConnection Conn = new SqlConnection(strConn.ToString());
                                        Conn.Open();
                                        if (Conn.State == ConnectionState.Open)
                                        {
                                            DataTable dt = new DataTable();
                                            //SqlCommand cmdgetdate = new SqlCommand("select REPLACE(CONVERT(NVARCHAR,GETDATE(),112)+''+CONVERT(NVARCHAR,GETDATE(),114),':','')", Conn);
                                            //cmdgetdate.CommandType = CommandType.Text;
                                            //SqlDataAdapter sdate = new SqlDataAdapter(cmdgetdate);
                                            //sdate.Fill(dt);
                                            string Path = strDirectory + "\\BACKUP FILES";//@"D:\Program Files (x86)\Shine"
                                                                                          //string Path = @"D:\Program Files (x86)\Shine" + "\\BACKUP FILES";//@"D:\Program Files (x86)\Shine" 
                                            DirectoryInfo Dif = new DirectoryInfo(Path);
                                            if (!Dif.Exists) Dif.Create();
                                            DirectoryInfo DifBAKDatetime = new DirectoryInfo(dtinFileName);
                                            if (!DifBAKDatetime.Exists) DifBAKDatetime.Create();

                                            string finlocname = dtinFileName + "\\BK_" + dtDBs.Rows[i][0].ToString() + "_" + DateTime.Now.ToString("yyyymmddhhmmss") + ".BAK";
                                            string strcmd = "DECLARE @DBName NVARCHAR(255)=(SELECT DB_NAME()) BACKUP DATABASE @DBName TO DISK ='" + finlocname + "'  SELECT DB_NAME()";
                                            SqlCommand cmds = new SqlCommand(strcmd, Conn);
                                            cmds.CommandTimeout = 0;
                                            cmds.CommandType = CommandType.Text;
                                            SqlDataAdapter sdas = new SqlDataAdapter(cmds);
                                            sdas.Fill(dt);
                                            Conn.Close();
                                            //MessageBox.Show("Back Up Database Successfully", "BackUp DB", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            if ((i + 1) != dtDBs.Rows.Count)
                                            {
                                                Console.WriteLine(dtDBs.Rows[i][0].ToString() + " Back Up Database Successfully - " + pern + " %");
                                            }
                                            else
                                            {
                                                Console.WriteLine(dtDBs.Rows[i][0].ToString() + " Back Up Database Successfully - 100 %");
                                            }
                                            pern += initialpern;
                                        }
                                    }
                                    using (Ionic.Zip.ZipFile zfp = new Ionic.Zip.ZipFile())
                                    {
                                        zfp.UseZip64WhenSaving = Zip64Option.AsNecessary; // ✅ Allow large files
                                        Console.WriteLine("All Back Up Database Successfully... Zip process going on.");
                                        zfp.AddDirectory(dtinFileName);
                                        zfp.Save(dtinFileName + ".zip");
                                        //ShowMessage("Database Back Up Successfully.", GKSShineBL.ToolStripInfoMsg);
                                    }
                                    //string sampdir = @"E:\samdel\aaa";
                                    if (Directory.Exists(dtinFileName))
                                    {
                                        Directory.Delete(dtinFileName, true);
                                    }
                                    //Console.WriteLine("n");

                                    //Console.WriteLine("You Have selected " + strdb +" Datatbase(s) ");
                                    //LoadScriptFiles();
                                    //ScriptRuninDB(dtDBs, dtScriptFiles, strdb, strScrpt);

                                }
                                else
                                {
                                    Console.WriteLine("Database not Found....");
                                }
                                //string strDBName;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Application path miss matched....");
                    }
                }
                else
                {
                    Console.WriteLine("Project dose not exists....");
                }
                //Console.ReadKey();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                BL_LogFileWrite(e.ToString());
            }
        }
        public static void BL_LogFileWrite(string message)
        {
            FileStream fileStream = null;
            StreamWriter streamWriter = null;
            try
            {
                string logFilePath = Application.ExecutablePath;
                DirectoryInfo parentDir = Directory.GetParent(logFilePath.EndsWith("\\") ? logFilePath : string.Concat(logFilePath, "\\"));
                var myParentDir = parentDir.Parent.FullName;
                string strFol = myParentDir + "\\Log File Errors\\";

                strFol = strFol + "Log System Error" + "-" + DateTime.Today.ToString("ddMMyyyy") + "." + "txt";
                if (strFol.Equals("")) return;
                #region Create the Log file directory if it does not exists
                DirectoryInfo logDirInfo = null;
                FileInfo logFileInfo = new FileInfo(strFol);
                logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
                if (!logDirInfo.Exists) logDirInfo.Create();
                #endregion Create the Log file directory if it does not exists
                if (!logFileInfo.Exists)
                {
                    fileStream = logFileInfo.Create();
                }
                else
                {
                    fileStream = new FileStream(strFol, FileMode.Append);
                }
                streamWriter = new StreamWriter(fileStream);
                streamWriter.WriteLine(message);
            }
            finally
            {
                if (streamWriter != null) streamWriter.Close();
                if (fileStream != null) fileStream.Close();
            }
        }
        public static string Encrypt(string clearText)
        {
            string strReturnValue = string.Empty;
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    strReturnValue = Convert.ToBase64String(ms.ToArray());
                }
            }
            return strReturnValue;
        }

        //Decryption
        public static string Decrypt(string cipherText)
        {
            string EncryptionKey = "MAKV2SPBNI99212";
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
    }
}
