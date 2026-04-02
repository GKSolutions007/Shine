
//namespace GKSService
//{
//    #region

//    using System;
//    using System.Collections.Generic;
//    using System.Configuration;
//    using System.Data.SqlClient;
//    using System.Linq;
//    using System.Web;
//    using System.Data;
//    using System.Security.Cryptography;
//    using System.IO;
//    using System.Text;
//    using System.Collections;

//    #endregion



//    public class SystemDetails
//    {
//        public string VolumeSerial { get; set; }
//        public string MacAddress { get; set; }
//        public string HardDiskSerialNo { get; set; }
//        public string MotherBoardSerialNo { get; set; }
//        //public static SystemModel GetSystemDetails()
//        //{
//        //    SystemModel aSystemDetails = new SystemModel();
//        //    aSystemDetails.MacAddress = HardwareInfo.GetMACAddress();
//        //    aSystemDetails.HardDiskSerialNo = HardwareInfo.GetHDDSerialNo();
//        //    aSystemDetails.MotherBoardSerialNo = HardwareInfo.GetMotherBoardSerialNo();
//        //    return aSystemDetails;
//        //}
//    }

//    public class RegistrationDetails
//    {
//        public static string DL_Decrypt(string cipherText)
//        {
//            string EncryptionKey = "MAKV2SPBNI99212";
//            byte[] cipherBytes = Convert.FromBase64String(cipherText);
//            using (Aes encryptor = Aes.Create())
//            {
//                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
//                encryptor.Key = pdb.GetBytes(32);
//                encryptor.IV = pdb.GetBytes(16);
//                using (MemoryStream ms = new MemoryStream())
//                {
//                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
//                    {
//                        cs.Write(cipherBytes, 0, cipherBytes.Length);
//                        cs.Close();
//                    }
//                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
//                }
//            }
//            return cipherText;
//        }

//        /// <summary>
//        /// </summary>
//        /// <param name="aUserDetail">Credential Info</param>
//        /// <returns>index 0 have error Message
//        /// index 1 return Cd Key Associated Or Not. if 1 Means Not Associate o Means Associate</returns>
//        public ArrayList CheckCdKeyIsAssociated(UserDetail aUserDetail)
//        {
//            ArrayList objReturnDetails = new ArrayList();
//            bool isCdKeyAssociated = true;
//            string returnMessage = string.Empty;
//            try
//            {
//                string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
//                string query = string.Empty;
//                using (SqlConnection connection = new SqlConnection(connectionString))
//                {
//                    query = @"SELECT r.CompanyCdKey,r.IsCdKeyAssociated FROM Registration r
//                                        JOIN Users u
//                                        ON r.RegistrationExternalId=u.RegistrationExternalId
//                                        WHERE r.CompanyCode=@companyCode AND u.Password=@Password AND r.Status=0;";
//                    using (SqlCommand command = new SqlCommand(query, connection))
//                    {
//                        connection.Open();
//                        command.Parameters.Add(new SqlParameter("@companyCode", aUserDetail.UserCompanyCode));
//                        command.Parameters.Add(new SqlParameter("@Password", aUserDetail.UserPassword));
//                        SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
//                        DataSet dsDetails = new DataSet();
//                        dataAdapter.Fill(dsDetails);
//                        DataTable dtDetails = new DataTable();
//                        dtDetails = dsDetails.Tables[0];
//                        if (dtDetails.Rows.Count > 0)
//                        {
//                            if (Convert.ToInt32(dtDetails.Rows[0]["IsCdKeyAssociated"].ToString()) == 1)
//                            {
//                                returnMessage = "Cd key for this customer is not assigned";
//                                isCdKeyAssociated = false;
//                            }
//                        }
//                        else
//                        {
//                            returnMessage = "Company code or password is wrong";
//                            isCdKeyAssociated = false;
//                        }
//                    }
//                    if (isCdKeyAssociated == true)
//                    {
//                        query = @"SELECT ISNULL(Count(LicenseKey),0) AS Result FROM tblLicenseKey WHERE LicenseKey=@LicenseKey AND IsAssociated=@IsAssociated";
//                        using (SqlCommand command = new SqlCommand(query, connection))
//                        {
//                            connection.Open();
//                            command.Parameters.Add(new SqlParameter("@LicenseKey", aUserDetail.UserLicenseKey));
//                            command.Parameters.Add(new SqlParameter("@IsAssociated", 1));
//                            SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
//                            DataSet dsDetails = new DataSet();
//                            dataAdapter.Fill(dsDetails);
//                            DataTable dtDetails = new DataTable();
//                            dtDetails = dsDetails.Tables[0];
//                            if (dtDetails.Rows.Count > 0)
//                            {
//                                if (Convert.ToInt32(dtDetails.Rows[0]["Result"].ToString()) == 0)
//                                {
//                                    returnMessage = "CD Key Is Available";
//                                    isCdKeyAssociated = true;
//                                }
//                                else
//                                {
//                                    isCdKeyAssociated = false;
//                                }
//                            }
//                            else
//                            {
//                                returnMessage = "Enter Valid License Key";
//                                isCdKeyAssociated = false;
//                            }
//                        }
//                    }
//                }
               
//            }
//            catch (Exception objEx)
//            {
//                returnMessage = objEx.Message;
//                //TODO - Log the exception
//            }
//            objReturnDetails.Add(returnMessage);
//            objReturnDetails.Add(isCdKeyAssociated);
//            return objReturnDetails;
//        }

//        public List<ServiceResult> UpdateSystemDetails(UserDetail aUserDetail, SystemModel aSystemModel)
//        {

//            List<CompanyDetails> lstCompanyDetails = new List<CompanyDetails>();
//            string returnMessage = string.Empty;
//            List<ServiceResult> objReturnDetails = new List<ServiceResult>();
//            try
//            {
//                string connectionString =
//                    ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
//                using (SqlConnection connection = new SqlConnection(connectionString))
//                {
//                    using (SqlCommand cmd = new SqlCommand("uspUpdateLicenseDetail", connection))
//                    {
//                        connection.Open();
//                        cmd.CommandType = CommandType.StoredProcedure;
//                        cmd.Parameters.Add(new SqlParameter("@CompanyCode", aUserDetail.UserCompanyCode));
//                        cmd.Parameters.Add(new SqlParameter("@LicenseKey", aUserDetail.UserLicenseKey));
//                        cmd.Parameters.Add(new SqlParameter("@SystemStatus", 0));
//                        cmd.Parameters.Add(new SqlParameter("@MacAddress", aSystemModel.MacAddress));
//                        cmd.Parameters.Add(new SqlParameter("@HardDiskSerial", aSystemModel.HardDiskSerialNo));
//                        cmd.Parameters.Add(new SqlParameter("@VolumeSerial", aSystemModel.VolumeSerial));
//                        cmd.Parameters.Add(new SqlParameter("@MotherBoardSerial", aSystemModel.MotherBoardSerialNo));
//                        DataTable dtDetail = new DataTable();
//                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
//                        dataAdapter.Fill(dtDetail);
//                        lstCompanyDetails = Utility.DataTableToList<CompanyDetails>(dtDetail);
//                    }
//                }
//                ServiceResult aServiceResult = new ServiceResult();
//                aServiceResult.ReturnMessage = "Registered Successfully";
//                aServiceResult.ListCompanyDetails = lstCompanyDetails;
//                objReturnDetails.Add(aServiceResult);
//            }
//            catch (Exception objEx)
//            {
//                //TODO - Log the exception
//                returnMessage = "Unable to update system details. Error : " + objEx.Message;
//            }
//            return objReturnDetails;
//        }

//        public static SystemModel GenerateSystemModel(List<string> lstSystemDetail)
//        {
//            SystemModel aSystemModel = new SystemModel();
//            if (lstSystemDetail != null && lstSystemDetail.Count > 0)
//            {
//                aSystemModel.MacAddress = lstSystemDetail[0];
//                aSystemModel.HardDiskSerialNo = lstSystemDetail[1];
//                aSystemModel.MotherBoardSerialNo = lstSystemDetail[2];
//                aSystemModel.VolumeSerial = lstSystemDetail[3];
//            }
//            return aSystemModel;
//        }

//        public static UserDetail GenerateUserDetail(List<string> lstUserDetail)
//        {
//            UserDetail aUserDetail = new UserDetail();
//            if (lstUserDetail != null && lstUserDetail.Count > 0)
//            {
//                aUserDetail.UserCompanyCode = lstUserDetail[0];
//                aUserDetail.UserLicenseKey = lstUserDetail[1];
//                aUserDetail.UserPassword = lstUserDetail[2];
//            };
//            return aUserDetail;
//        }
//    }

//}