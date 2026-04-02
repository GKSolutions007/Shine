using GKBS.ServiceLibrary;
using GKSEncryptDecrypt;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Services;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GKSService
{
    /// <summary>
    /// Summary description for GkService
    /// </summary>
    [WebService(Namespace = "http://gksolution.co.in/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class GkService : System.Web.Services.WebService
    {
        DataTable dtResult = new DataTable();
        DataTable dtValue = new DataTable();
        BusinessLogic BL = new BusinessLogic();
        [WebMethod]
        public GetIsValid UpdateRegistrationDetails(string CompanyCode,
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
                                            string AadharNo, string StateID, string IfRegistered, string GSTIN)
        {
            GetIsValid objResult = new GetIsValid();
            bool isValid = false;
            try
            {
                isValid = BL.UpdateCompanyDetails(CompanyCode, CompanyName, PersonName, PersonMobile,
                                                    PersonPhone, Fax, Email, LicenseTIN, FssaiNo, Cst,
                                                    CstDate, LicenseEAN, DL20, DL21, Address,
                                                    City, State, Country, PinCode, AadharNo, StateID, IfRegistered, GSTIN,
                                                    isValid);

            }
            catch (Exception objEx)
            {
                isValid = false;
                // TO DO Error Log 
            }
            finally
            {
                objResult.IsValid = isValid;
            }
            return objResult;
        }




        [WebMethod]
        public GetMsgAndCompanyDetail RegisterLicenceKey(string ComapnyCode,
                                                        string Password  ,
                                                        string LicenseKey,
                                                        string VolumeSerial,
                                                        string MacAddress,
                                                        string MotherBoardSerial,
                                                        string HardDiskSerial,
                                                        int DoUpdate,
                                                        string RegistereDate)
        {
            UserDetail aUserDetail = new UserDetail();
            aUserDetail.UserCompanyCode = Convert.ToString(ComapnyCode);
            //aUserDetail.UserPassword = Convert.ToString(Password);
            //aUserDetail.UserLicenseKey = Convert.ToString(LicenseKey);

            aUserDetail.UserPassword = Convert.ToString(clsEncryptDecrypt.Decrypt(Password));
            aUserDetail.UserLicenseKey = Convert.ToString(clsEncryptDecrypt.Decrypt(LicenseKey));
            SystemModel aSystemModel = new SystemModel();
            aSystemModel.VolumeSerial = Convert.ToString(VolumeSerial);
            aSystemModel.MacAddress = Convert.ToString(MacAddress);
            aSystemModel.MotherBoardSerialNo = Convert.ToString(MotherBoardSerial);
            aSystemModel.HardDiskSerialNo = Convert.ToString(HardDiskSerial);
            return BL.CheckAndRegisterLicenseDetail(aUserDetail, aSystemModel, DoUpdate, RegistereDate);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="UserInputs">
        /// 0 => Company Code
        /// 1 => Password
        /// 2 => License Key
        /// 3 => Volume Serial
        /// 4 => Mac Address
        /// 5 => MotherBoard Serial
        /// 6 => Hard Disk Serial
        /// </param>
        /// <returns>
        /// Return Is Valid And Info Message
        /// </returns>
        [WebMethod]
        public GetIsValidAndMsg SurrenterLicense(string CompanyCode,string Password,
                                                string LicenseKey,string HardDiskSerial,
            string MacAddress,string MotherBoardSerial)
        {
            UserDetail aUserDetail = new UserDetail();
            aUserDetail.UserCompanyCode = Convert.ToString(CompanyCode);
            //aUserDetail.UserPassword = Convert.ToString(Password);
            //aUserDetail.UserLicenseKey = Convert.ToString(LicenseKey);

            aUserDetail.UserPassword = Convert.ToString(clsEncryptDecrypt.Decrypt(Password));
            aUserDetail.UserLicenseKey = Convert.ToString(clsEncryptDecrypt.Decrypt(LicenseKey));

            SystemModel aSystemModel = new SystemModel();
            aSystemModel.HardDiskSerialNo = Convert.ToString(HardDiskSerial);
            aSystemModel.MacAddress = Convert.ToString(MacAddress);
            aSystemModel.MotherBoardSerialNo = Convert.ToString(MotherBoardSerial);

            return BL.CheckAndSurrenterLicenseDetail(aUserDetail, aSystemModel);
        }

        [WebMethod]
        public string GetRenewalDatefromWEB(string CompanyCode, string Password, string LicenseKey, string HardDiskSerial, string MacAddress, string MotherBoardSerial)
        {
            UserDetail aUserDetail = new UserDetail();
            aUserDetail.UserCompanyCode = Convert.ToString(CompanyCode);

            aUserDetail.UserPassword = Convert.ToString(clsEncryptDecrypt.Decrypt(Password));
            aUserDetail.UserLicenseKey = Convert.ToString(clsEncryptDecrypt.Decrypt(LicenseKey));

            SystemModel aSystemModel = new SystemModel();
            aSystemModel.HardDiskSerialNo = Convert.ToString(HardDiskSerial);
            aSystemModel.MacAddress = Convert.ToString(MacAddress);
            aSystemModel.MotherBoardSerialNo = Convert.ToString(MotherBoardSerial);

            return BL.GetRenewalDatefromWEB(aUserDetail, aSystemModel);
        }

        [WebMethod]
        public GetSetSystemInfo GetandUpdateSystemInfo(string getSet, string companyCode, string hardDiskSerial, string motherBoardSerial, string macAddress, string registeredDate, string expiredDate)
        {
            SystemModel aSystemModel = new SystemModel();
            aSystemModel.HardDiskSerialNo = Convert.ToString(hardDiskSerial);
            aSystemModel.MacAddress = Convert.ToString(macAddress);
            aSystemModel.MotherBoardSerialNo = Convert.ToString(motherBoardSerial);

            return BL.GetandUpdateSystemInfo(getSet, companyCode, aSystemModel, registeredDate, expiredDate);
        }
        [WebMethod]
        public DataTable GetColumn67Details(string CompanyCode, string Password, string LicenseKey, string HardDiskSerial, string MacAddress, string MotherBoardSerial, string Token)
        {            
            dtValue.Columns.Add("Columnsix", typeof(string)); dtValue.Columns.Add("Columnsev", typeof(string));
            dtValue.Columns.Add("WinSysCount", typeof(string)); dtValue.Columns.Add("WebSysCount", typeof(string));
            dtValue.Columns.Add("NewExeDate", typeof(string));
            dtValue.Columns.Add("Token", typeof(string)); dtValue.TableName = "ColumnSST";
            UserDetail aUserDetail = new UserDetail();
            aUserDetail.UserCompanyCode = Convert.ToString(CompanyCode);
            aUserDetail.UserPassword = Convert.ToString(clsEncryptDecrypt.Decrypt(Password));
            aUserDetail.UserLicenseKey = Convert.ToString(clsEncryptDecrypt.Decrypt(LicenseKey));
            SystemModel aSystemModel = new SystemModel();
            aSystemModel.HardDiskSerialNo = Convert.ToString(HardDiskSerial);
            aSystemModel.MacAddress = Convert.ToString(MacAddress);
            aSystemModel.MotherBoardSerialNo = Convert.ToString(MotherBoardSerial);
            DataTable dt = BL.ReturnColumn67Values(aUserDetail, aSystemModel, Token);
            //string Col76T = string.Empty;
            if (dt.Rows.Count > 0)
            {
                if (dt.Columns.Count > 1)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //Col76T += dt.Rows[i][0].ToString() + "," + dt.Rows[i][1].ToString() + "," + dt.Rows[i][2].ToString();
                        DataRow dr = dtValue.NewRow();
                        dr[0] = dt.Rows[i][0].ToString();
                        dr[1] = dt.Rows[i][1].ToString();
                        dr[2] = dt.Rows[i][2].ToString();
                        dr[3] = dt.Rows[i][3].ToString();
                        dr[4] = dt.Rows[i][4].ToString();
                        dr[5] = dt.Rows[i][5].ToString();
                        dtValue.Rows.Add(dr);
                    }
                    return dtValue;
                }
                else
                {
                    return dt;
                }
            }
            return dtValue;
        }
        [WebMethod]
        public DataTable getDetailsforValidation(string CompanyCode, string Password)
        {
            DtColumns();
            DataTable dt = new DataTable();
            dt = BL.getDetailsforValidation(CompanyCode, Password);
            if(dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
			    {
			        DataRow dr = dtResult.NewRow();
                    dr[0] = dt.Rows[i][0].ToString();
                    dr[1] = dt.Rows[i][1].ToString();
                    dr[2] = dt.Rows[i][2].ToString();
                    dr[3] = dt.Rows[i][3].ToString();
                    dr[4] = dt.Rows[i][4].ToString();
                    dr[5] = dt.Rows[i][5].ToString();
                    dtResult.Rows.Add(dr);
                }                
            }
            return dtResult;
        }
        [WebMethod]
        public string UpdateDetailsfromValidation(string CompanyCode,string MAC,string HDD,string MDSD)
        {
            return  BL.UpdateValidation(CompanyCode, MAC, HDD, MDSD);
        }
        public void DtColumns()
        {
            //dtMain.Columns.Add("ID", typeof(string));
            dtResult.Columns.Add("MacAddress", typeof(string));
            dtResult.Columns.Add("HardDiscSerialNo", typeof(string));
            dtResult.Columns.Add("MotherBoardNo", typeof(string));
            dtResult.Columns.Add("LicenceKey", typeof(string));
            dtResult.Columns.Add("CompanyCode", typeof(string));
            dtResult.Columns.Add("PasswordResult", typeof(string));
            dtResult.TableName = "GetDetails";
        }
    }
}