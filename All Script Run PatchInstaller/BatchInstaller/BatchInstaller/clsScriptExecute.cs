
namespace BatchInstaller
{
    #region using
    using System;
    using System.Configuration;
    using System.Data.SqlClient;
    using System.IO;
    using System.Windows.Forms;  
    using System.Data;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    #endregion
    /// <summary>
    /// This Project Internally Run Script Only
    /// </summary>

    public static class clsScriptExecute 
    {

        #region Common variables
        //private static string strDirectory = @"D:\Program Files\Cookery";
        //private static string strDirectory = @"D:\Program Files (x86)\POS";
        //private static string strDirectory = @"D:\POSRepository\POS\POS\bin\x86\Debug";
        //private static string strDirectory = @"D:\Program Files (x86)\Shine";
        
        private static string strDirectory = Application.StartupPath;
        private static string strQueryFiles = "", strProjectName = "", strExeName = "";
        private static List<KeyValuePair<string, string>> lstkeyValue = new List<KeyValuePair<string, string>>();
        private static DataTable dtDBs = new DataTable(),dtScriptFiles = new DataTable(), dtFinalDB = new DataTable(),
            dtFinalScript = new DataTable();
        private static string strdb, strScrpt;
        #endregion

        private static void Main(string[] args)
        {
            try
            {                
                dtScriptFiles.Columns.Add("ScriptName");
                dtFinalDB.Columns.Add("DBName");
                dtFinalScript.Columns.Add("ScriptName");

                getProjectNameInfo();
                Console.WriteLine("1.) All");
                Console.WriteLine("2.) Shine");
                Console.WriteLine("3.) WShine");
                Console.Write("Select Database Type : ");
                string SelNo = Console.ReadLine();
                //Console.ReadKey();

                GetDataBases(SelNo);

            }
            catch (Exception)
            {
                MessageBox.Show("Script Error");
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
        private static void LoadScriptFiles()
        {
            Console.WriteLine("");
            if (!string.IsNullOrEmpty(strProjectName))
            {
                if (File.Exists(strDirectory + strExeName))
                {
                    string[] fileNames = Directory.GetFiles(strDirectory);
                    int Srno = 1;
                    for (int i = 0; i < fileNames.Length; i++)
                    {
                        strQueryFiles = fileNames[i].ToString();
                        FileInfo fi = new FileInfo(strQueryFiles);
                        string FileExt = fi.Extension;
                        string FileNameofDirectires = fi.Name;
                        if(FileExt == ".sql")
                        {
                            DataRow drsp = dtScriptFiles.NewRow();
                            drsp["ScriptName"] =  strQueryFiles;
                            dtScriptFiles.Rows.Add(drsp);

                            //GKSShineBL.BL_ExecuteScript(strDirectory + strQueryFiles);
                            Console.WriteLine(Srno + ".) " + FileNameofDirectires);
                            Srno++;
                        }
                    }                    
                    if (dtScriptFiles.Rows.Count > 0)
                    {
                        Console.WriteLine((dtScriptFiles.Rows.Count + 1) + ".) All");
                        Console.Write("Select Scripts(s) : ");
                        strScrpt = Console.ReadLine();
                        //Console.WriteLine("You Have selected " + strScrpt + " Script(s) ");

                        ScriptRuninDB(dtDBs, dtScriptFiles, strdb, strScrpt);
                    }
                    else
                    {
                        Console.WriteLine("Script(s) Not Found....");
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
        private static void GetDataBases(string DBType) {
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
                            Console.WriteLine("Script Running....");
                            Console.WriteLine("");
                            SqlCommand cmd = new SqlCommand("Select name from sys.databases where name like " +
                                (DBType == "2" ? "'shine_%'" : DBType == "3" ? "'wshine_%'" : "'%'"), sql);
                            cmd.CommandType = System.Data.CommandType.Text;
                            SqlDataAdapter sda = new SqlDataAdapter(cmd);
                            sda.Fill(dtDBs);
                            if (dtDBs.Rows.Count > 0)
                            {
                                for (int i = 0; i < dtDBs.Rows.Count; i++)
                                {
                                    Console.WriteLine((i + 1) +".) " + dtDBs.Rows[i][0].ToString());
                                }
                                Console.WriteLine((dtDBs.Rows.Count + 1) + ".) All");
                                //Console.WriteLine("n");
                                Console.Write("Select Datatbase(s) : " );
                                strdb = Console.ReadLine();
                                //Console.WriteLine("You Have selected " + strdb +" Datatbase(s) ");

                                LoadScriptFiles();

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
            Console.ReadKey();
        }
        private static void ScriptRuninDB(DataTable dtDataBases, DataTable dtScriptFiles,string strSelBD,string strselScp)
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
                    string[] drdbno = strSelBD.Split(',');
                    string[] drScpno = strselScp.Split(',');
                    RemoveDetails(drdbno, drScpno);
                    Console.WriteLine("");
                    Console.WriteLine("Script(s) Starts Running...");

                    for (int db = 0; db < dtFinalDB.Rows.Count; db++)
                    {
                        SqlConnection con = new SqlConnection("Data Source = " + strConnection.DataSource + ";Initial Catalog = " + dtFinalDB.Rows[db][0].ToString() + ";User ID = " + strConnection.UserID + ";Password = " + strConnection.Password);
                        //GetBackUp(con);
                        for (int scp = 0; scp < dtFinalScript.Rows.Count; scp++)
                        {
                            ExecuteScriptFiles(con, dtFinalScript.Rows[scp][0].ToString());
                            Console.WriteLine("Script Running Completed...");
                        }
                        Console.WriteLine(dtFinalDB.Rows[db][0].ToString() + " Running Completed...");
                    }
                    Console.WriteLine("");
                    Console.WriteLine("Do You Want Exit Press Enter Key....");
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
        }
        private static void RemoveDetails(string[] arrdbs,string[] arrscps)
        {
            //DataTable dtFinalDB = new DataTable();
            for (int i = 0; i < arrdbs.Length; i++)
            {
                int count = Convert.ToInt32(arrdbs[i]);
                if (count == dtDBs.Rows.Count + 1)
                {
                    dtFinalDB = dtDBs;
                    break;
                }
                else {
                    for (int ik = 0; ik < dtDBs.Rows.Count; ik++)
                    {
                        DataRow dsk = dtDBs.NewRow();
                        dsk["name"] = dtDBs.Rows[ik][0].ToString();
                        if (count == ik + 1)
                        {
                            dtFinalDB.Rows.Add(dsk[0]);
                        }
                    }
                }
            }
            for (int i = 0; i < arrscps.Length; i++)
            {
                int count = Convert.ToInt32(arrscps[i]);
                if (count == dtScriptFiles.Rows.Count + 1)
                {
                    dtFinalScript = dtScriptFiles;
                    break;
                }
                else {
                    for (int ik = 0; ik < dtScriptFiles.Rows.Count; ik++)
                    {
                        DataRow dsk = dtScriptFiles.NewRow();
                        dsk["ScriptName"] = dtScriptFiles.Rows[ik][0].ToString();
                        if (count == ik + 1)
                        {
                            dtFinalScript.Rows.Add(dsk[0]);
                        }
                    }
                }
            }
        }
        private static void RunScript()
        {
            Console.WriteLine(strProjectName + " Database Updating....");
            Console.WriteLine("");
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
                            Console.WriteLine("Script Running....");
                            Console.WriteLine("");
                            SqlCommand cmd = new SqlCommand("Select name from sys.databases where name like '" + strProjectName + "[_]%'", sql);
                            cmd.CommandType = System.Data.CommandType.Text;
                            string strDBName;
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    bool isSQLFileExists = false;
                                    strDBName = dr[0].ToString();
                                    try
                                    {                                        
                                        // Direct Back Up Database procedure call
                                        SqlConnection con = new SqlConnection("Data Source = " + strConnection.DataSource + ";Initial Catalog = " + strDBName + ";User ID = " + strConnection.UserID + ";Password = " + strConnection.Password);
                                        //GetBackUp(con);
                                        //GKSShineBL.BL_DBBackUp(1);
                                        // Upto 10 scripts file it will run
                                        for (int i = 1; i <= 10; i++)
                                        {
                                            strQueryFiles = "\\" + strProjectName + "_Script_" + i.ToString() + ".sql";
                                            if (File.Exists(strDirectory + strQueryFiles))
                                            {
                                                isSQLFileExists = true;
                                                ExecuteScriptFiles(con, strDirectory + strQueryFiles);
                                                //GKSShineBL.BL_ExecuteScript(strDirectory + strQueryFiles);
                                                Console.WriteLine(strQueryFiles + " Running Completed...");
                                            }
                                        }
                                        if (isSQLFileExists)
                                        {
                                            Console.WriteLine("{0} - Completed Successfully...", strDBName);
                                        }
                                        else
                                        {
                                            Console.WriteLine("Script files does not exists");
                                        }
                                        Console.WriteLine("");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(strDBName + " - " + ex.Message);
                                        Console.WriteLine("");
                                    }
                                }
                            }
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
            Console.WriteLine("Do You Want Exit Press Enter Key....");
            Console.ReadKey();
        }

        public static void GetBackUp(SqlConnection con)
        {
            try
            {           
                if(con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd = new SqlCommand("select * from sys.procedures where name = 'uspAutoBackUp'", con);
                cmd.CommandType = CommandType.Text;                
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                
                if (dt.Rows.Count > 0)
                {
                    cmd = new SqlCommand("uspAutoBackUp", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    cmd.Parameters.AddWithValue("@Cond", 1);
                    sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                }
                else
                {
                    Console.WriteLine("The BackUp Is not Taken..BackUp Procedure is Missing.");
                }
                con.Close();
            }
            catch (Exception)
            {
                Console.WriteLine("There is Problem in taking Backup");
            }
        }
        public static void ExecuteScriptFiles(SqlConnection con_s,string strpath)
        {
            try
            {
                //if (con_s.State == ConnectionState.Open)
                //{
                //    con_s.Close();
                //}
                con_s.Open();
                //SqlConnection con_S = new SqlConnection("Data Source = " + DataSource + ";Initial Catalog = " + DBName + ";User ID = " + UserName + ";Password = " + Password);
                string Script = File.ReadAllText(strpath.ToString());
                IEnumerable<string> cmd_String = Regex.Split(Script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
                foreach (string commandString in cmd_String)
                {
                    if (commandString.Trim() != "")
                    {
                        using (var command = new SqlCommand(commandString, con_s))
                        {
                            command.CommandTimeout = 0;
                            command.ExecuteNonQuery();
                        }
                    }
                }
                con_s.Close();
            }
            catch (Exception ex)
            {
                throw ex;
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
