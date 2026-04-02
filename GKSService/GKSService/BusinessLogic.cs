using GKBS.ServiceLibrary;
using GKSBusiness;
using GKSEncryptDecrypt;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace GKSService
{
    public class BusinessLogic
    {
        public GetMsgAndCompanyDetail CheckAndRegisterLicenseDetail(UserDetail objUserDetail,
                                                                    SystemModel objSystemDetail,
                                                                    int DoUpdate,
                                                                    string RegisteredDate)
        {
            GetMsgAndCompanyDetail objResult = new GetMsgAndCompanyDetail();
            bool IsValid = false;
            string Msg = string.Empty;
            string ExpiredDate = string.Empty;
            CompanyDetails objCompanyDetails = new CompanyDetails();
            SqlTransaction transaction = null;
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
                using (SqlConnection objSql = new SqlConnection(connectionString))
                {
                    objSql.Open();
                    transaction = objSql.BeginTransaction();
                    // Check User
                    SqlCommand objCmd = new SqlCommand("uspValidateUser", objSql, transaction);
                    objCmd.CommandTimeout = 0;
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.AddWithValue("@UserName", objUserDetail.UserCompanyCode);
                    SqlDataAdapter objAdapter = new SqlDataAdapter(objCmd);
                    DataTable dtResult = new DataTable();
                    objAdapter.Fill(dtResult);
                    if (dtResult.Rows.Count > 0)
                    {
                        string UserPassword = Convert.ToString(dtResult.Rows[0]["Password"]);
                        string InternalHashSalt = Convert.ToString(dtResult.Rows[0]["InternalSalt"]);
                        string TempPassword = Secure.HashPassword(objUserDetail.UserPassword, InternalHashSalt);
                        if (TempPassword == UserPassword)
                        {
                            SqlCommand objCmdUpdate = new SqlCommand("uspCheckAndRegisterLicense", objSql, transaction);
                            objCmdUpdate.CommandTimeout = 0;
                            objCmdUpdate.CommandType = CommandType.StoredProcedure;
                            objCmdUpdate.Parameters.AddWithValue("@UserName", objUserDetail.UserCompanyCode);
                            objCmdUpdate.Parameters.AddWithValue("@Password", objUserDetail.UserPassword);
                            objCmdUpdate.Parameters.AddWithValue("@LicenseKey", objUserDetail.UserLicenseKey);
                            objCmdUpdate.Parameters.AddWithValue("@HardDiskSerial", objSystemDetail.HardDiskSerialNo);
                            objCmdUpdate.Parameters.AddWithValue("@MotherBoardSerail", objSystemDetail.MotherBoardSerialNo);
                            objCmdUpdate.Parameters.AddWithValue("@MacAddress", objSystemDetail.MacAddress);
                            objCmdUpdate.Parameters.AddWithValue("@DoUpdate", DoUpdate);
                            objCmdUpdate.Parameters.AddWithValue("@RegisteredDate", RegisteredDate);
                            SqlParameter paramMsg = new SqlParameter();
                            paramMsg.ParameterName = "@Msg";
                            paramMsg.Direction = ParameterDirection.Output;
                            paramMsg.SqlDbType = SqlDbType.NVarChar;
                            paramMsg.Size = 1000;
                            objCmdUpdate.Parameters.Add(paramMsg);

                            SqlParameter paramIsValid = new SqlParameter();
                            paramIsValid.ParameterName = "@Result";
                            paramIsValid.Direction = ParameterDirection.Output;
                            paramIsValid.SqlDbType = SqlDbType.Int;
                            objCmdUpdate.Parameters.Add(paramIsValid);

                            SqlParameter paramMExDate = new SqlParameter();
                            paramMExDate.ParameterName = "@ExpiryDate";
                            paramMExDate.Direction = ParameterDirection.Output;
                            paramMExDate.SqlDbType = SqlDbType.NVarChar;
                            paramMExDate.Size = 1000;
                            objCmdUpdate.Parameters.Add(paramMExDate);

                            objCmdUpdate.ExecuteNonQuery();
                            Msg = paramMsg.Value.ToString();
                            IsValid = Convert.ToBoolean(paramIsValid.Value);
                            ExpiredDate = Convert.ToString(paramMExDate.Value);

                            if (IsValid)
                            {
                                SqlCommand objResultSet = new SqlCommand("uspUpdateLicenseDetail", objSql, transaction);
                                objResultSet.CommandTimeout = 0;
                                objResultSet.CommandType = CommandType.StoredProcedure;
                                objResultSet.Parameters.AddWithValue("@CompanyCode", objUserDetail.UserCompanyCode);
                                DataTable dtDetail = new DataTable();
                                SqlDataAdapter dataAdapter = new SqlDataAdapter(objResultSet);
                                dataAdapter.Fill(dtDetail);
                                objCompanyDetails = Utility.DataTableToList<CompanyDetails>(dtDetail).FirstOrDefault();
                            }
                        }
                        else
                        {
                            IsValid = false;
                            Msg = "Invalid UserName/Or Password";
                        }
                    }
                    else
                    {
                        IsValid = false;
                        Msg = "User Name Not Available";
                    }
                    transaction.Commit();
                    objSql.Close();
                }
            }
            catch (FaultException faultException)
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                }
                Msg = faultException.Code.Name + " - " + faultException.Message;
                IsValid = false;
            }
            catch (Exception objEx)
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                }
                Msg = objEx.Message;
                IsValid = false;
                // TO DO
                throw;
            }
            finally
            {
                objResult.IsValid = IsValid;
                objResult.ReturnMessage = Msg;
                objResult.ExpiryDate = ExpiredDate;
                objResult.CompanyDetail = objCompanyDetails;
            }
            return objResult;
        }
        public bool UpdateCompanyDetails(string CompanyCode,
                                            string CompanyName,
                                            string PersonName,
                                            string PersonMobile,
                                            string PersonPhone,
                                            string Fax,
                                            string Email,
                                            string LicenseTIN,
                                            string FssaiNo,
                                            string Cst,
                                            string CstDate,
                                            string LicenseEAN,
                                            string DL20,
                                            string DL21,
                                            string Address,
                                            string City,
                                            string State,
                                            string Country,
                                            string PinCode,
                                            string AadharNo, string StateID, string IfRegistered, string GSTIN,
                                            bool isValid)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
            using (SqlConnection objSql = new SqlConnection(connectionString))
            {
                objSql.Open();
                SqlCommand objCmd = new SqlCommand("uspUpdateRegistrationDetail", objSql);
                objCmd.CommandTimeout = 0;
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@CompanyCode", CompanyCode);
                objCmd.Parameters.AddWithValue("@CompanyName", CompanyName);
                objCmd.Parameters.AddWithValue("@ContactPersonName", PersonName);
                objCmd.Parameters.AddWithValue("@ContactPersonMobile", PersonMobile);
                objCmd.Parameters.AddWithValue("@ContactPersonPhone", PersonPhone);
                objCmd.Parameters.AddWithValue("@ContactPersonFax", Fax);
                objCmd.Parameters.AddWithValue("@ContactPersonEmail", Email);
                objCmd.Parameters.AddWithValue("@LicenseTin", LicenseTIN);
                objCmd.Parameters.AddWithValue("@LicenseFssaiNo", FssaiNo);
                objCmd.Parameters.AddWithValue("@LicenseCst", Cst);
                objCmd.Parameters.AddWithValue("@LicenseCstDate", CstDate);
                objCmd.Parameters.AddWithValue("@LicenseEan", LicenseEAN);
                objCmd.Parameters.AddWithValue("@LicenseDl20", DL20);
                objCmd.Parameters.AddWithValue("@LicenseDl21", DL21);
                objCmd.Parameters.AddWithValue("@Address", Address);
                objCmd.Parameters.AddWithValue("@City", City);
                objCmd.Parameters.AddWithValue("@State", State);
                objCmd.Parameters.AddWithValue("@Country", Country);
                objCmd.Parameters.AddWithValue("@PinCode", PinCode);
                objCmd.Parameters.AddWithValue("@AadharNo", AadharNo);
                objCmd.Parameters.AddWithValue("@StateID", StateID);
                objCmd.Parameters.AddWithValue("@IfRegister", IfRegistered);
                objCmd.Parameters.AddWithValue("@GSTIN", GSTIN);
                int RowsAffected = objCmd.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    isValid = true;
                }
            }
            return isValid;
        }
        public GetIsValidAndMsg CheckAndSurrenterLicenseDetail(UserDetail objUserDetail, SystemModel objSystemDetail)
        {
            GetIsValidAndMsg objResult = new GetIsValidAndMsg();
            bool isValid = false;
            string Msg = string.Empty;
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
                using (SqlConnection objSql = new SqlConnection(connectionString))
                {
                    // Check User
                    SqlCommand objCmd = new SqlCommand("uspValidateUser", objSql);
                    objCmd.CommandTimeout = 0;
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.AddWithValue("@UserName", objUserDetail.UserCompanyCode);
                    SqlDataAdapter objAdapter = new SqlDataAdapter(objCmd);
                    DataTable dtResult = new DataTable();
                    objAdapter.Fill(dtResult);
                    if (dtResult.Rows.Count > 0)
                    {
                        string UserPassword = Convert.ToString(dtResult.Rows[0]["Password"]);
                        string InternalHashSalt = Convert.ToString(dtResult.Rows[0]["InternalSalt"]);
                        string TempPassword = Secure.HashPassword(objUserDetail.UserPassword, InternalHashSalt);
                        if (TempPassword == UserPassword)
                        {
                            objCmd.Parameters.Clear();
                            objCmd = new SqlCommand("uspReSurrenterLicense", objSql);
                            objCmd.CommandTimeout = 0;
                            objCmd.CommandType = CommandType.StoredProcedure;
                            objCmd.Parameters.AddWithValue("@UserName", objUserDetail.UserCompanyCode);
                            objCmd.Parameters.AddWithValue("@Password", objUserDetail.UserPassword);
                            objCmd.Parameters.AddWithValue("@HardDiskSerial", objSystemDetail.HardDiskSerialNo);
                            objCmd.Parameters.AddWithValue("@MotherBoardSerail", objSystemDetail.MotherBoardSerialNo);
                            objCmd.Parameters.AddWithValue("@MacAddress", objSystemDetail.MacAddress);
                            
                            SqlParameter paramMsg = new SqlParameter();
                            paramMsg.ParameterName = "@Msg";
                            paramMsg.Direction = ParameterDirection.Output;
                            paramMsg.SqlDbType = SqlDbType.NVarChar;
                            paramMsg.Size = 1000;
                            objCmd.Parameters.Add(paramMsg);

                            SqlParameter paramIsValid = new SqlParameter();
                            paramIsValid.ParameterName = "@Result";
                            paramIsValid.Direction = ParameterDirection.Output;
                            paramIsValid.SqlDbType = SqlDbType.Int;
                            objCmd.Parameters.Add(paramIsValid);
                            objSql.Open();
                            objCmd.ExecuteNonQuery();
                            Msg = paramMsg.Value.ToString();
                            isValid = Convert.ToBoolean(paramIsValid.Value);
                        }
                        else
                        {
                            Msg = "Incorrect User Name/Or Password";
                            isValid = false;
                        }
                    }
                    else
                    {
                        Msg = "User Name Not Availabe";
                        isValid = false;
                    }
                }
            }
            catch (Exception objEx)
            {
                Msg = objEx.Message;
                isValid = false;
                // TO DO Error Log 
            }
            finally
            {
                objResult.IsValid = isValid;
                objResult.ReturnMessage = Msg;
            }
            return objResult;
        }

        public string GetRenewalDatefromWEB(UserDetail objUserDetail, SystemModel objSystemDetail)
        {
            string strRenewalDate = string.Empty, Msg = string.Empty;
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
                using (SqlConnection objSql = new SqlConnection(connectionString))
                {
                    objSql.Open();
                    SqlCommand objCmd = new SqlCommand("uspValidateUser", objSql);
                    objCmd.CommandTimeout = 0;
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.AddWithValue("@UserName", objUserDetail.UserCompanyCode);
                    SqlDataAdapter objAdapter = new SqlDataAdapter(objCmd);
                    DataTable dtResult = new DataTable();
                    objAdapter.Fill(dtResult);
                    if (dtResult.Rows.Count > 0)
                    {
                        string UserPassword = Convert.ToString(dtResult.Rows[0]["Password"]);
                        string InternalHashSalt = Convert.ToString(dtResult.Rows[0]["InternalSalt"]);
                        string TempPassword = Secure.HashPassword(objUserDetail.UserPassword, InternalHashSalt);
                        if (TempPassword == UserPassword)
                        {
                            objCmd.Parameters.Clear();
                            objCmd = new SqlCommand("uspGetRenewalDate", objSql);
                            objCmd.CommandTimeout = 0;
                            objCmd.CommandType = CommandType.StoredProcedure;
                            objCmd.Parameters.AddWithValue("@UserName", objUserDetail.UserCompanyCode);
                            objCmd.Parameters.AddWithValue("@HardDiskSerial", objSystemDetail.HardDiskSerialNo);
                            objCmd.Parameters.AddWithValue("@MotherBoardSerail", objSystemDetail.MotherBoardSerialNo);
                            objCmd.Parameters.AddWithValue("@MacAddress", objSystemDetail.MacAddress);
                            using (SqlDataReader dr = objCmd.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    strRenewalDate = Convert.ToString(dr["Expiry_Date"]);
                                }
                            }
                        }
                        else
                        {
                            strRenewalDate = "Incorrect User Name/Or Password";
                        }
                    }
                    else
                    {
                        strRenewalDate = "User Name Not Availabe";
                    }
                }

            }
            catch (Exception objEx)
            {
                strRenewalDate = objEx.Message;
            }
            return strRenewalDate;
        }

        public DataTable ReturnColumn67Values(UserDetail objUserDetail, SystemModel objSystemDetail, string Token)
        {
            //string strRenewalDate = string.Empty, Msg = string.Empty;
            DataTable dt67Values = new DataTable("Column67");
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
                using (SqlConnection objSql = new SqlConnection(connectionString))
                {
                    objSql.Open();
                    SqlCommand objCmd = new SqlCommand("uspValidateUser", objSql);
                    objCmd.CommandTimeout = 0;
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.AddWithValue("@UserName", objUserDetail.UserCompanyCode);
                    SqlDataAdapter objAdapter = new SqlDataAdapter(objCmd);
                    DataTable dtResult = new DataTable();
                    objAdapter.Fill(dtResult);
                    if (dtResult.Rows.Count > 0)
                    {
                        string UserPassword = Convert.ToString(dtResult.Rows[0]["Password"]);
                        string InternalHashSalt = Convert.ToString(dtResult.Rows[0]["InternalSalt"]);
                        string TempPassword = Secure.HashPassword(objUserDetail.UserPassword, InternalHashSalt);
                        if (TempPassword == UserPassword)
                        {
                            objCmd.Parameters.Clear();
                            objCmd = new SqlCommand("uspGetRenewalDate", objSql);
                            objCmd.CommandTimeout = 0;
                            objCmd.CommandType = CommandType.StoredProcedure;
                            objCmd.Parameters.AddWithValue("@UserName", objUserDetail.UserCompanyCode);
                            objCmd.Parameters.AddWithValue("@HardDiskSerial", objSystemDetail.HardDiskSerialNo);
                            objCmd.Parameters.AddWithValue("@MotherBoardSerail", objSystemDetail.MotherBoardSerialNo);
                            objCmd.Parameters.AddWithValue("@MacAddress", objSystemDetail.MacAddress);
                            SqlDataAdapter sda = new SqlDataAdapter(objCmd);
                            sda.Fill(dt67Values);
                            if (dt67Values.Rows.Count > 0)
                            {
                                dt67Values.Rows[0][0] = clsEncryptDecrypt.Encrypt(Convert.ToString(dt67Values.Rows[0][0]));
                                dt67Values.Rows[0][1] = clsEncryptDecrypt.Encrypt(Convert.ToString(dt67Values.Rows[0][1]));
                                dt67Values.Rows[0][2] = Convert.ToString(dt67Values.Rows[0][2]);
                                dt67Values.Rows[0][3] = Convert.ToString(dt67Values.Rows[0][3]);
                                dt67Values.Rows[0][4] = Convert.ToString(dt67Values.Rows[0][4]);
                                dt67Values.Columns.Add("Token");
                                dt67Values.Rows[0][5] = clsEncryptDecrypt.Encrypt(Token);
                            }
                        }
                        else
                        {
                            dt67Values.Columns.Add("ErrorInfo");
                            dt67Values.Rows.Add();                            
                            dt67Values.Rows[0][0] = "Incorrect User Name/Or Password";
                        }
                    }
                    else
                    {
                        dt67Values.Columns.Add("ErrorInfo");
                        dt67Values.Rows.Add();                        
                        dt67Values.Rows[0][0] = "User Name Not Availabe";
                    }
                }
            }
            catch (Exception objEx)
            {
                dt67Values.Columns.Add("ErrorInfo");
                dt67Values.Rows.Add();
                dt67Values.Rows[0][0] = objEx.Message;
            }
            return dt67Values;
        }
        public GetSetSystemInfo GetandUpdateSystemInfo(string getSet, string companyCode, SystemModel objSystemDetail, string registeredDate, string expiredDate)
        {
            GetSetSystemInfo objSystemInfo = new GetSetSystemInfo();
            DataTable dtResult = new DataTable();
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
                using (SqlConnection objSql = new SqlConnection(connectionString))
                {
                    objSql.Open();
                    SqlCommand objCmd = new SqlCommand("uspValidateUser", objSql);
                    objCmd.CommandTimeout = 0;
                    objCmd.CommandType = CommandType.StoredProcedure;
                    objCmd.Parameters.AddWithValue("@UserName", companyCode);
                    SqlDataAdapter objAdapter = new SqlDataAdapter(objCmd);
                    objAdapter.Fill(dtResult);
                    if (dtResult.Rows.Count > 0)
                    {
                        objCmd.Parameters.Clear();
                        objCmd = new SqlCommand("uspGetSetSystemInfo", objSql);
                        objCmd.CommandTimeout = 0;
                        objCmd.CommandType = CommandType.StoredProcedure;
                        objCmd.Parameters.AddWithValue("@getSet", getSet);
                        objCmd.Parameters.AddWithValue("@companyCode", companyCode);
                        objCmd.Parameters.AddWithValue("@hardDiskSerialNo", objSystemDetail.HardDiskSerialNo);
                        objCmd.Parameters.AddWithValue("@motherBoardSerialNo", objSystemDetail.MotherBoardSerialNo);
                        objCmd.Parameters.AddWithValue("@macAddress", objSystemDetail.MacAddress);
                        objCmd.Parameters.AddWithValue("@registeredDate", registeredDate);
                        objCmd.Parameters.AddWithValue("@expiredDate", expiredDate);
                        SqlDataAdapter da = new SqlDataAdapter(objCmd);
                        dtResult = new DataTable();
                        da.Fill(dtResult);
                        if (dtResult.Rows.Count > 0)
                        {
                            objSystemInfo.errorMsg = "Pass";
                            objSystemInfo.clsSysInfo = new SystemModel();
                            objSystemInfo.clsSysInfo.HardDiskSerialNo = dtResult.Rows[0][0].ToString();
                            objSystemInfo.clsSysInfo.MotherBoardSerialNo = dtResult.Rows[0][1].ToString();
                            objSystemInfo.clsSysInfo.MacAddress = dtResult.Rows[0][2].ToString();
                            objSystemInfo.clsSysInfo.registeredDate = dtResult.Rows[0][3].ToString();
                            objSystemInfo.clsSysInfo.expiredDate = dtResult.Rows[0][4].ToString();
                        }
                        else
                        {
                            objSystemInfo.clsSysInfo.VolumeSerial = "Datas not found";
                            objSystemInfo.errorMsg = "Fail";
                        }
                    }
                    else
                    {
                        objSystemInfo.clsSysInfo.VolumeSerial = "User name not available";
                        objSystemInfo.errorMsg = "Fail";
                    }
                }

            }
            catch (Exception objEx)
            {
                objSystemInfo.clsSysInfo.VolumeSerial = objEx.Message;
                objSystemInfo.errorMsg = "Fail";
            }
            return objSystemInfo;
        }
        public static string GetXMLFromObject(object obj)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
            StringWriter stringWriter = new StringWriter();
            XmlWriter xmlWriter = new XmlTextWriter(stringWriter);
            xmlSerializer.Serialize(xmlWriter, obj);
            return stringWriter.ToString();
        }

        public static object GetObjectFromXML(string xml, Type objType)
        {
            StringReader stringReader = new StringReader(xml);
            XmlReader xmlReader = new XmlTextReader(stringReader);
            XmlSerializer xmlSerializer = new XmlSerializer(objType);
            return xmlSerializer.Deserialize(xmlReader);
        }
        public string UpdateValidation(string CompanyCode, string MAC, string HDD, string MDSD)
        {
            string Msg = ""; DataTable dtResult = new DataTable();
            string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
            using (SqlConnection objSql = new SqlConnection(connectionString))
            {
                objSql.Open();
                SqlCommand objCmd = new SqlCommand("uspUpdateValidationDetails", objSql);
                objCmd.CommandTimeout = 0;
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@CompanyCode", CompanyCode);
                objCmd.Parameters.AddWithValue("@MAC", MAC);
                objCmd.Parameters.AddWithValue("@HDD", HDD);
                objCmd.Parameters.AddWithValue("@MDSD", MDSD);
                SqlDataAdapter sda = new SqlDataAdapter(objCmd);
                sda.Fill(dtResult);
                objSql.Close();
                Msg = dtResult.Rows.Count > 0 ? "Updated Successfully" : "Not Updated";
            }

            return Msg;
        }
        public DataTable getDetailsforValidation(string CompanyCode,string Password)
        {
            DataTable dtResult = new DataTable();
            string PasswordResult = "";
             string connectionString = ConfigurationManager.ConnectionStrings["RegistrationConnectionString"].ConnectionString;
             using (SqlConnection objSql = new SqlConnection(connectionString))
             {
                 objSql.Open();
                 SqlCommand objCmd = new SqlCommand("uspValidateUser", objSql);
                 objCmd.CommandTimeout = 0;
                 objCmd.CommandType = CommandType.StoredProcedure;
                 objCmd.Parameters.AddWithValue("@UserName", CompanyCode);
                 SqlDataAdapter objAdapter = new SqlDataAdapter(objCmd);
                 DataTable dtResultemp = new DataTable();
                 objAdapter.Fill(dtResultemp);
                 objSql.Close();
                 if (dtResultemp.Rows.Count > 0)
                 {
                     string UserPassword = Convert.ToString(dtResultemp.Rows[0]["Password"]);
                     string InternalHashSalt = Convert.ToString(dtResultemp.Rows[0]["InternalSalt"]);
                     string TempPassword = Secure.HashPassword(Password, InternalHashSalt);
                     PasswordResult = TempPassword == UserPassword ? "True" : "False";                     
                 }
             }
            
            using (SqlConnection objSql = new SqlConnection(connectionString))
            {
                objSql.Open();
                SqlCommand objCmd = new SqlCommand("uspGetInfoFromRegistranion", objSql);
                objCmd.CommandTimeout = 0;
                objCmd.CommandType = CommandType.StoredProcedure;
                objCmd.Parameters.AddWithValue("@CompanyCode", CompanyCode);
                objCmd.Parameters.AddWithValue("@PasswordResult", PasswordResult);
                SqlDataAdapter objAdapter = new SqlDataAdapter(objCmd);
                objAdapter.Fill(dtResult);
            }
            return dtResult;
        }
    }
}