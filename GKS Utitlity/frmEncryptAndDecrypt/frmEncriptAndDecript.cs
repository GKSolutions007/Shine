using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Management;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Win32;
using System.Xml.Serialization;
using System.Xml;
using System.Security.Permissions;
using System.CodeDom.Compiler;
using System.CodeDom;
using System.Reflection;
using System.Web.Services.Description;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using GKBS.Shine.Controls;

namespace EncryptAndDecrypt
{
    public partial class frmEncriptAndDecript : Form
    {
        #region Member Declaration
        DataTable dtMain = new DataTable();
        DataTable dtAvaliable = new DataTable();
        Control  ctrlLastFocus;
        SqlConnection MapRoleCon = new SqlConnection();
        TriStateTreeView Ts = new TriStateTreeView();
        PwdInfo Passwords = new PwdInfo();
        int nTree;
        int nChildNum = 1;
        int nIndex = 1;
        bool blColorCheck = true,isMaprole = true,ActivePermission = false;
        int ntxttsp = 0;
        [DllImport("wininet.dll")]
        private extern static bool InternetGetConnectedState(out int conn, int val);
        //string strSelectedtxt;
        public frmEncriptAndDecript()
        {
            InitializeComponent();
            dgvViewDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvViewDetail.AllowUserToResizeRows = false;
            dgvViewDetail.AllowUserToResizeColumns = false;
            dgvViewDetail.AllowUserToOrderColumns = false;
            dgvViewDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvViewDetail.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
        }
        private void frmEncriptAndDecript_Load(object sender, EventArgs e)
        {
            InitilizedEncriptAndDecript();
            DtColumns();//for Load Client System informations
            gbEDPassword.Location = new Point((pnlEncryptDecrypt.Size.Width / 2 - gbEDPassword.Width / 2), (pnlEncryptDecrypt.Size.Height / 2 - gbEDPassword.Height / 2));
        }
        private string Encrypt(string clearText)
        {
            //string EncryptionKey = "sssss*";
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
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }
        private string Decrypt(string cipherText)
        {
            //string EncryptionKey = "sssss";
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
        void ClearForm(Control Controls)
        {
            foreach (Control ctrl in Controls.Controls)
            {
                if (ctrl is Panel || ctrl is GroupBox || ctrl is TabControl)
                {
                    ClearForm(ctrl);
                }
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                    ((TextBox)ctrl).Tag = 0;
                    ((TextBox)ctrl).BackColor = Color.White;
                }
                if (ctrl is RichTextBox)
                {
                    ((RichTextBox)ctrl).Clear();
                    ((RichTextBox)ctrl).Tag = 0;
                    ((RichTextBox)ctrl).BackColor = Color.White;
                }
                if (ctrl is ComboBox)
                {
                    ((ComboBox)ctrl).DataSource = null;
                    ((ComboBox)ctrl).Items.Clear();
                    ((ComboBox)ctrl).BackColor = Color.White;
                }
                if (ctrl is CheckBox)
                {
                    ((CheckBox)ctrl).Checked = false;
                }
                if (ctrl is DataGridView)
                {
                    ((DataGridView)ctrl).DataSource = null;
                    ((DataGridView)ctrl).Rows.Clear();
                }
            }
        }
        private void cmdEncript_Click(object sender, EventArgs e)
        {
            txtEncriptWithoutColon.Text = string.Empty;
            if (txtEncriptWithoutColon.Text == string.Empty)
            {
                txtEncriptWithoutColon.Text = Encrypt(txtConcadinateValue.Text.Trim());
            }
        }
        private void cmdEncriptWithColon_Click(object sender, EventArgs e)
        {
            txtEncriptWithcolon.Text = string.Empty;
            if (txtEncriptWithcolon.Text == string.Empty)
            {
                txtEncriptWithcolon.Text = Encrypt(txtconcadinateWithColon.Text);
            }
        }
        private void cmdEncript_MouseHover(object sender, EventArgs e)
        {
            Button cmd = sender as Button;
            cmd.BackColor = Color.Yellow;

        }
        private void cmdEncript_MouseLeave(object sender, EventArgs e)
        {
            Button cmd = sender as Button;
            cmd.BackColor = Color.Silver;
        }
        private void cmdWithOutColon_Click(object sender, EventArgs e)
        {
            try
            {
                txtDecriptWithoutColon.Text = string.Empty;
                if (txtDecriptWithoutColon.Text == string.Empty)
                {
                    txtDecriptWithoutColon.Text = Decrypt(txtEncriptWithoutColon.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Do Not Decrypt this Value ");
                InitilizedEncriptAndDecript();
            }

        }
        private void cmdDecriptWithColon_Click(object sender, EventArgs e)
        {
            try
            {
                txtDecriptWithColon.Text = string.Empty;
                if (txtDecriptWithColon.Text == string.Empty)
                {
                    txtDecriptWithColon.Text = Decrypt(txtEncriptWithcolon.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Do Not Decrypt this Value ");
                InitilizedEncriptAndDecript();
            }
        }
        private void cmdRefresh_Click(object sender, EventArgs e)
        {
            ErrorSet.Clear();
            ClearForm(this);
            InitilizedEncriptAndDecript();
        }
        private void txtsystemName_KeyDown(object sender, KeyEventArgs e)
        
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
            else if (e.KeyCode == Keys.F3)
            {
                if (txtCRPwd.Focus()&& txtCRPwd.UseSystemPasswordChar == true)
                {
                    txtCRPwd.UseSystemPasswordChar = false;
                }
                else if (txtCRPwd.Focus() && txtCRPwd.UseSystemPasswordChar == false)
                {
                    txtCRPwd.UseSystemPasswordChar = true;
                }
                
            }

            
        }
        private void txtConcadinateValue_TextChanged(object sender, EventArgs e)
        {
            txtEncriptWithoutColon.Text = string.Empty;
            txtDecriptWithoutColon.Text = string.Empty;
        }
        private void txtconcadinateWithColon_TextChanged(object sender, EventArgs e)
        {
            txtEncriptWithcolon.Text = string.Empty;
            txtDecriptWithColon.Text = string.Empty;
        }
        private bool BL_AlphaNumericWithSplValue(object sender, KeyPressEventArgs e)
        {
            return e.Handled = !(Char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == '\b' || e.KeyChar == '@' || e.KeyChar == '-' || e.KeyChar == '/' || e.KeyChar == '_'
                || e.KeyChar == '%' || e.KeyChar == ',' || e.KeyChar == '.' || e.KeyChar == (char)Keys.Space || e.KeyChar == 13 || e.KeyChar == (char)Keys.Escape);
        }
        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (BL_AlphaNumericWithSplValue(sender, e) == true)
            {
                MessageBox.Show("Invalide Char", "Encrypt And Decrypt", MessageBoxButtons.OKCancel);
            }
        }
        private void cmdLogin_Click(object sender, EventArgs e)
        {
            ErrorSet.Clear();
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                if (Encrypt(txtLPassword.Text.Trim()) == Encrypt(Passwords.QueryAnalyse))//Execute Query Panel
                {
                    ClearForm(pnlLogin);
                    pnlLogin.Visible = false;
                    pnlEncryptDecrypt.Visible = false;
                    pnlClintInfoShow.Visible = false;
                    gbClientInfoGrid.Visible = false;
                    pnlClientSysinfo.Visible = false;
                    gbClientInfo.Visible = false;
                    pnlMapRole.Visible = false;
                    pnlGeneralSettings.Visible = false;
                    cmdMapClear.Visible = false;
                    cmdMapSave.Visible = false;
                    pnlDB.Visible = true;
                    pnlDB.BringToFront();
                    txtServerName.Select();
                }
                else if (txtLPassword.Text.Trim().ToLower() == Passwords.EncryptDecrtypt) //Encryption & Decryption Panel
                {
                    ClearForm(pnlEncryptDecrypt);
                    ClearForm(pnlLogin);
                    pnlLogin.Visible = false;
                    pnlDB.Visible = false;
                    pnlEncryptDecrypt.Visible = true;
                    pnlLogin.SendToBack();
                    gbEDPassword.Visible = false;
                    gbLogin.Visible = false;
                    pnlClintInfoShow.Visible = false;
                    gbClientInfoGrid.Visible = false;
                    pnlClientSysinfo.Visible = false;
                    gbClientInfo.Visible = false;
                    pnlMapRole.Visible = false;
                    cmdMapClear.Visible = false;
                    cmdMapSave.Visible = false;
                    pnlGeneralSettings.Visible = false;
                    gbED.Visible = true;
                    this.txtConcadinateValue.Select();
                }
                else if (txtLPassword.Text.Trim().ToUpper() == Passwords.SysValidation) //System Validation Panel
                {
                    ClearForm(pnlLogin);
                    pnlLogin.Visible = false;
                    pnlDB.Visible = false;
                    pnlEncryptDecrypt.Visible = false;
                    //pnlLogin.SendToBack(); pnlEncryptDecrypt.SendToBack(); pnlDB.SendToBack();
                    gbEDPassword.Visible = false;
                    gbLogin.Visible = false;
                    gbED.Visible = false;
                    pnlClintInfoShow.Visible = false;
                    gbClientInfoGrid.Visible = false;
                    gbCreateRegisty.Visible = false;
                    pnlClientSysinfo.Visible = true;
                    pnlMapRole.Visible = false;
                    cmdMapClear.Visible = false;
                    cmdMapSave.Visible = false;
                    gbClientInfo.Visible = true;
                    pnlGeneralSettings.Visible = false;
                    LoadCompDetails();
                    txtCIIPAddress.Select();
                    lblShowMsg.Text = "";
                }
                else if (txtLPassword.Text.Trim().ToUpper() == Passwords.ViewSysValidation) // Show System valid system information panel
                {
                    ClearForm(pnlLogin);
                    pnlLogin.Visible = false;
                    pnlDB.Visible = false;
                    pnlEncryptDecrypt.Visible = false;
                    //pnlLogin.SendToBack(); pnlEncryptDecrypt.SendToBack(); pnlDB.SendToBack();
                    gbEDPassword.Visible = false;
                    gbLogin.Visible = false;
                    gbED.Visible = false;
                    pnlClientSysinfo.Visible = false;
                    gbClientInfo.Visible = false;
                    pnlClintInfoShow.Visible = true;
                    gbClientInfoGrid.Visible = true;
                    pnlMapRole.Visible = false;
                    cmdMapClear.Visible = false;
                    cmdMapSave.Visible = false;
                    pnlGeneralSettings.Visible = false;
                    gbAcDc.Visible = false;
                    txtLoadIPA.Clear();
                    txtSearch.Clear();
                    dgvClientInfoLoad.DataSource = "";
                    cmdActiveDeactive.Visible = true;
                    txtLoadIPA.Select();
                }
                else if (txtLPassword.Text.Trim().ToLower() == Passwords.UpdateRegistry) //Create & Update registry Panel
                {
                    ClearForm(pnlLogin);
                    ClearForm(pnlClientSysinfo);
                    pnlLogin.Visible = false;
                    pnlDB.Visible = false;
                    pnlEncryptDecrypt.Visible = false;
                    //pnlLogin.SendToBack(); pnlEncryptDecrypt.SendToBack(); pnlDB.SendToBack();
                    gbEDPassword.Visible = false;
                    gbLogin.Visible = false;
                    gbED.Visible = false;
                    pnlClintInfoShow.Visible = false;
                    gbClientInfoGrid.Visible = false;
                    pnlClientSysinfo.Visible = true;
                    gbClientInfo.Visible = false;
                    pnlMapRole.Visible = false;
                    cmdMapClear.Visible = false;
                    cmdMapSave.Visible = false;
                    pnlGeneralSettings.Visible = false;
                    Clear();
                    gbCreateRegisty.Visible = true;
                    gbCreateRegisty.Location = new Point(120, 175);
                    txtCRCompCode.Select();
                }
                else if (txtLPassword.Text.Trim().ToLower() == Passwords.Maprole)// MapRole Panel
                {
                    ClearForm(pnlLogin);
                    ClearForm(pnlClientSysinfo);
                    pnlLogin.Visible = false;
                    pnlDB.Visible = false;
                    pnlEncryptDecrypt.Visible = false;
                    //pnlLogin.SendToBack(); pnlEncryptDecrypt.SendToBack(); pnlDB.SendToBack();
                    gbEDPassword.Visible = false;
                    gbLogin.Visible = false;
                    gbED.Visible = false;
                    pnlClintInfoShow.Visible = false;
                    gbClientInfoGrid.Visible = false;

                    pnlClientSysinfo.Visible = false;
                    gbClientInfo.Visible = false;
                    cmdMapClear.Visible = true;
                    cmdMapSave.Visible = true;
                    pnlMapRole.Visible = true;
                    pnlGeneralSettings.Visible = false;
                    Clear();
                    txtMapServName.Select();
                }
                else if (txtLPassword.Text.Trim().ToLower() == Passwords.GeneralSettings)// App Config General Settings
                {
                    //ClearForm(pnlGeneralSettings);
                    pnlLogin.Visible = false;
                    pnlDB.Visible = false;
                    pnlEncryptDecrypt.Visible = false;
                    //pnlLogin.SendToBack(); pnlEncryptDecrypt.SendToBack(); pnlDB.SendToBack();
                    gbEDPassword.Visible = false;
                    gbLogin.Visible = false;
                    gbED.Visible = false;
                    pnlClintInfoShow.Visible = false;
                    gbClientInfoGrid.Visible = false;

                    pnlClientSysinfo.Visible = false;
                    gbClientInfo.Visible = false;
                    cmdMapClear.Visible = true;
                    cmdMapSave.Visible = true;
                    pnlMapRole.Visible = false;
                    pnlGeneralSettings.Visible = true;
                    Clear();
                    txtGenSetServerName.Select();
                }
                else if(txtPassword.Text.Trim() == Passwords.ActivateSystem)
                {
                    pnlLogin.Visible = false;
                    pnlDB.Visible = false;
                    pnlEncryptDecrypt.Visible = false;
                    //pnlLogin.SendToBack(); pnlEncryptDecrypt.SendToBack(); pnlDB.SendToBack();
                    gbEDPassword.Visible = false;
                    gbLogin.Visible = false;
                    gbED.Visible = false;
                    pnlClintInfoShow.Visible = false;
                    gbClientInfoGrid.Visible = false;

                    pnlClientSysinfo.Visible = false;
                    gbClientInfo.Visible = false;
                    cmdMapClear.Visible = true;
                    cmdMapSave.Visible = true;
                    pnlMapRole.Visible = false;
                    pnlGeneralSettings.Visible = true;
                    Clear();
                    txtGenSetServerName.Select();
                }
                else
                {
                    ErrorSet.SetError(txtLPassword, "Enter the Correct Password");
                }
            }
            else
            {
                ErrorSet.SetError(txtLPassword, "Enter Password");
            }
            
        }
        private void LoadClientInfoGrid()
        {

        }
        private void LoadCompDetails()
        {
            RegistryKey Reg = Registry.CurrentUser.OpenSubKey("Software", true);
            Reg.CreateSubKey("GKBS");
            Reg = Reg.OpenSubKey("GKBS", true);
            string getKey1 = Convert.ToString(Reg.GetValue("Key1"));
            string getKey2 = Convert.ToString(Reg.GetValue("Key2"));
            txtCICompCode.Text = Decrypt(getKey1);
            txtCICompCode.Enabled = !string.IsNullOrEmpty(txtCICompCode.Text.ToString()) ? false : true;
            txtCICompName.Text = Decrypt(getKey2);
            txtCICompName.Enabled = !string.IsNullOrEmpty(txtCICompName.Text.ToString()) ? false : true;
            cmdCIupdate.Enabled = !string.IsNullOrEmpty(txtCICompName.Text.ToString()) ? false : true;
            cmdCIValidate.Enabled = string.IsNullOrEmpty(txtCICompName.Text.ToString()) ? false : true;
        }
        private void CmdClear_Click(object sender, EventArgs e)
        {
            ErrorSet.Clear();
            txtLPassword.Clear();
            txtLPassword.Select();
        }
        private void cmdBack_Click(object sender, EventArgs e)
        {
            ClearForm(pnlDB);
            InitilizedEncriptAndDecript();
        }
        private void cmdconnect_Click(object sender, EventArgs e)
        {
            try
            {
                connect();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, this.Text);
            }
        }
        private void cmdreset_Click(object sender, EventArgs e)
        {
            ClearForm(pnlDB);
            txtServerName.Select();
        }
        private void rdTables_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkTables.Checked)
                {
                    ClearAuolist();
                    txtTSP.Clear();
                    loadtable();
                    chksp.Checked = false;
                }
                else
                {
                    // cmbDBDetail.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, this.Text);
            }

        }
        private void rdsp_Click(object sender, EventArgs e)
        {
            try
            {
                if (chksp.Checked)
                {
                    ClearAuolist();
                    txtTSP.Clear();
                    sp();
                    chkTables.Checked = false;
                }
                else
                {
                    //cmbDBDetail.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, this.Text);
            }

        }
        private void cmdview_Click(object sender, EventArgs e)
        {

            try
            {
                viewdetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, this.Text);
            }
        }
        private void cmdExecute_Click(object sender, EventArgs e)
        {
            try
            {
                Execute();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, this.Text);
            }
        }
        private void frmEncriptAndDecript_KeyDown(object sender, KeyEventArgs e)
        {
            if (pnlDB.Visible)
            {
                if (e.KeyCode == Keys.F5)
                {
                    cmdExecute.PerformClick();
                }
            }
            if (e.KeyCode == Keys.Escape)
            {
                if (lstvAuto.Visible == true)
                {
                    lstvAuto.Visible = false;
                }
            }
        }
        private void cmdEDLogin_Click(object sender, EventArgs e)
        {
            ErrorSet.Clear();
            if (!string.IsNullOrEmpty(txtEDPassword.Text.Trim()))
            {
                if (txtEDPassword.Text.Trim().ToLower() == "athenatiger") //athenatiger
                {
                    gbEDPassword.Visible = false;
                    gbED.Visible = true;
                    this.txtConcadinateValue.Select();
                    txtEDPassword.Clear();
                }

                else
                {
                    ErrorSet.SetError(txtEDPassword, "Invalid Password");
                }
            }
            else
            {
                ErrorSet.SetError(txtEDPassword, "Enter Password");
            }
        }
        #endregion
        public DataTable BL_TextChangePrinter(int nCond, string strValue, string strlastItem = null)
        {
            // DataTable dtPrinterName = BL_AvailablePrinter();
            if (dtAvaliable.Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                string strColName = dtAvaliable.Columns[0].ColumnName;
                //TextChange
                if (nCond == 1)
                {
                   
                   dt =  dtAvaliable.Select(strColName + " LIKE '%" + strValue.Trim() + "%'", strColName + " ASC").CopyToDataTable();
                   return dt;
                }
                //PageDown
                if (nCond == 2)
                {
                    dt =  dtAvaliable.Select(strColName + " LIKE '%" + strValue.Trim() + "%' AND " + strColName + ">'" + strlastItem + "'", strColName + " ASC").CopyToDataTable();
                    return dt;
                }
                //PageUp
                if (nCond == 3)
                {
                    dt =  dtAvaliable.Select(strColName + " LIKE '%" + strValue.Trim() + "%' AND " + strColName + "<'" + strlastItem + "'", strColName + " ASC").CopyToDataTable();
                    return dt;
                }
            }
            return null;
        }
        private void txtTSP_TextChanged(object sender, EventArgs e)//TSPTC
        {
            try
            {
                ntxttsp = 0;
                if (!string.IsNullOrEmpty(txtTSP.Text.Trim()))
                {
                    if (dtAvaliable.Rows.Count > 0)
                    {
                        DataTable dt = BL_TextChangePrinter(1, txtTSP.Text.Trim());
                        LoadTextBox(dt, txtTSP,1);
                    }
                    else
                    {
                        lstvAuto.Visible = false;
                        MessageBox.Show("No Record");
                    }
                }
                else
                {
                    lstvAuto.Visible = false;
                }
            }
            catch (Exception)
            {
                ClearAuolist();
            }
        }

        private void txtTSP_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            try 
            {
                if (lstvAuto.Visible & lstvAuto.Items.Count > 0)
                {
                    DataTable dt = new DataTable();
                    int ntype = 0;
                    if (e.KeyCode == Keys.PageDown)
                    {
                        if (lstvAuto.Items[lstvAuto.Items.Count - 1].SubItems.Count > 1)
                        {
                            if (txtTSP.Focused == true)
                            {
                                dt = BL_TextChangePrinter(2, txtTSP.Text.Trim(), lstvAuto.Items[lstvAuto.Items.Count - 1].SubItems[1].Text);
                            }
                        }
                        ntype = 1;
                    }
                    if (e.KeyCode == Keys.PageUp)
                    {
                        if (lstvAuto.Items[0].SubItems.Count > 1)
                        {
                            if (txtTSP.Focused == true)
                            {
                                dt = BL_TextChangePrinter(3, txtTSP.Text.Trim(), lstvAuto.Items[0].SubItems[1].Text);
                            }
                        }
                        ntype = 2;
                    }
                    if (dt.Rows.Count > 0)
                    {
                        LoadTextBox(dt, txtTSP, ntype);
                    }
                    dt.Dispose();
                }
            }
            catch (Exception)
            {
                
            }
        }
        public void BL_lstvkeyUp(ListView lstvData)
        {
            try
            {
                int index = 0;
                if (lstvData.Focused)
                {
                    index = lstvData.FocusedItem.Index;
                }
                else
                {
                    if (lstvData.SelectedItems.Count > 0)
                    {
                        index = lstvData.SelectedIndices[0];
                    }
                    else
                    {
                        //for (int ncount = 0; ncount < lstvData.Items.Count; ncount++)
                        //{
                        //    if (lstvData.Items[ncount].BackColor == AutoListSelectionColor)
                        //    {
                        //        lstvData.Items[ncount].BackColor = AutoListBoxBgColor;
                        //        index = ncount;
                        //    }
                        //}
                    }
                }
                if (index != 0)
                {
                    index--;
                }
                this.BL_lstvIndicesChange(lstvData, index);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void BL_lstvkeyDown(ListView lstvData)
        {
            try
            {
                int index = 0;
                if (lstvData.Focused)
                {
                    index = lstvData.FocusedItem.Index;
                }
                else
                {
                    if (lstvData.SelectedItems.Count > 0)
                    {
                        index = lstvData.SelectedIndices[0];
                    }
                    else
                    {
                        //for (int ncount = 0; ncount < lstvData.Items.Count; ncount++)
                        //{
                        //    if (lstvData.Items[ncount].BackColor == AutoListSelectionColor)
                        //    {
                        //        lstvData.Items[ncount].BackColor = AutoListBoxBgColor;
                        //        index = ncount;
                        //    }
                        //}
                    }
                }
                if (index != lstvData.Items.Count - 1)
                {
                    index++;
                }
                this.BL_lstvIndicesChange(lstvData, index);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void BL_lstvIndicesChange(ListView lstvData, int index)
        {
            try
            {
                if (lstvData.Items[index].SubItems.Count > 1)
                {
                    if (lstvData.Focused)
                    {
                        lstvData.FocusedItem.Selected = false;
                        lstvData.FocusedItem.BackColor = Color.White;
                    }
                    else
                    {
                        foreach (ListViewItem item in lstvData.SelectedItems)
                        {
                            item.Selected = false;
                            item.BackColor = Color.White;
                        }
                    }
                    lstvData.Items[index].BackColor = Color.LightSkyBlue;
                    lstvData.Items[index].Selected = true;
                    lstvData.Items[index].Focused = true;
                    lstvData.Items[index].EnsureVisible();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void txtTSP_KeyDown(object sender, KeyEventArgs e) //TSPKD
       {
            if (lstvAuto.Visible == true)
            {
                if (e.KeyCode == Keys.Up)
                {
                    BL_lstvkeyUp(lstvAuto);
                    e.Handled = true;
                }
                if (e.KeyCode == Keys.Down)
                {
                    BL_lstvkeyDown(lstvAuto);
                    e.Handled = true;
                }
            }
            if (e.KeyCode == Keys.Enter)
            {
                bool bl = true;
                txtTSP.TextChanged -= new EventHandler(txtTSP_TextChanged);
                if (lstvAuto.Visible)
                {
                    txtTSP.Tag = lstvAuto.SelectedItems[0].Tag;
                    ntxttsp = Convert.ToInt32(lstvAuto.SelectedItems[0].Text);
                    txtTSP.Text = lstvAuto.SelectedItems[0].SubItems[1]. Text.Trim();
                    ClearAuolist();
                }
                else
                {
                    if (ntxttsp == 0)
                    {
                        if (!string.IsNullOrEmpty(txtTSP.Text.Trim()))
                        {
                            txtTSP.Clear();
                            MessageBox.Show("Select From List");
                            bl = false;
                        }
                    }
                }
                if (bl)
                {
                    SendKeys.Send("{TAB}");
                }
                txtTSP.TextChanged += new EventHandler(txtTSP_TextChanged);
            }
        }

        private void chkTables_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lstvAuto_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (lstvAuto.GetItemAt(e.X, e.Y).SubItems.Count > 0)
                {
                    if (ctrlLastFocus.Name == txtTSP.Name)
                    {
                        txtTSP.TextChanged -= new EventHandler(txtTSP_TextChanged);
                        ntxttsp = Convert.ToInt32(lstvAuto.SelectedItems[0].Text);
                        txtTSP.Text = lstvAuto.SelectedItems[0].SubItems[1].Text.Trim();
                        txtTSP.TextChanged += new EventHandler(txtTSP_TextChanged);
                    }
                }
                ctrlLastFocus.Focus();
                ClearAuolist();
            }
            catch (Exception ex)
            {
                //GKS_BL.BL_ExceptionMsg(this.Text, "lstvAutoList_MouseClick", ex);
            }
        }

        private void txtTSP_Enter(object sender, EventArgs e)
        {
            try
            {
                ctrlLastFocus = this.ActiveControl;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void txtTSP_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (BL_AlphaNumericWithSplValue(sender, e) == true)
                {
                    MessageBox.Show("Invalid character");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void cmbDB_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                dtAvaliable.Rows.Clear();
                chksp.Checked = false;
                chkTables.Checked = false;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
      
        private void txtQueryEditor_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                //if (e.Button == MouseButtons.Left)
                //{
                   
                //}
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void pnlcmd_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlClientSysinfo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmdCIclear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }
        private void ClearFields(bool IsChar)
        {
            ErrorSet.Clear(); txtCIIPAddress.Clear(); txtCICompCode.Clear(); txtCICompName.Clear();
            txtCICompCode.Enabled = true; txtCICompName.Enabled = true; cmdCIupdate.Enabled = true;
            LoadCompDetails();
            if (IsChar) lblShowMsg.Text = "";
            txtCIIPAddress.Focus();
        }
        private bool Validation()
        {
            bool IsValid = true;
            if (string.IsNullOrEmpty(txtCIIPAddress.Text))
            {
                ErrorSet.SetError(txtCIIPAddress, "IP Address Should not empty");
                lblShowMsg.Text = "IP Address Should not empty";
                lblShowMsg.ForeColor = Color.Red;
                IsValid = false;
            }
            if (string.IsNullOrEmpty(txtCICompCode.Text))
            {
                ErrorSet.SetError(txtCICompCode, "Company Code Should not empty");
                lblShowMsg.Text = "Company Code Should not empty";
                lblShowMsg.ForeColor = Color.Red;
                IsValid = false;
            }
            if (!string.IsNullOrEmpty(txtCICompCode.Text) && txtCICompCode.Text.Length < 6)
            {
                ErrorSet.SetError(txtCICompCode, "Company Code Must in 6 - 8 alpha numerics");
                lblShowMsg.Text = "Company Code Must in 6 - 8 alpha numerics";
                lblShowMsg.ForeColor = Color.Red;
                IsValid = false;
            }
            else if (string.IsNullOrEmpty(txtCICompName.Text))
            {
                ErrorSet.SetError(txtCICompName, "Company Name Should not empty");
                lblShowMsg.Text = "Company Name Should not empty";
                lblShowMsg.ForeColor = Color.Red;
                IsValid = false;
            }
            return IsValid;
        }
        private void cmdCIupdate_Click(object sender, EventArgs e)
        {
            try
            {
                int Out;
                if (InternetGetConnectedState(out Out, 0) == true)
                {

                    if (Validation())
                    {
                        string url = string.Format("http://{0}/Customer_AMC/Service1.asmx", txtCIIPAddress.Text.Trim());
                        Ping myPing = new Ping();
                        String host = "www.google.co.in";
                        byte[] buffer = new byte[32];
                        int timeout = 1000;
                        PingOptions pingOptions = new PingOptions();
                        PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                        if (reply.Status == IPStatus.Success)
                        {
                            string CN = GetComputerName(); string IP = GetHDDSerialNo();// GetLocalIPAddress();
                            string HDSN = Encrypt(GetHardDiskSerialNo()); string MAC = Encrypt(GetMACAddress());
                            string MBID = Encrypt(GetMotherBoardID()); string RAM = GetPhysicalMemory(); string CPUS = GetCpuSpeedInGHz().ToString();
                            string HDSIZE = GetHarddisk(); string OSInfo = GetOSInformation();
                            object rtnKeyValue = new object();
                            DataTable dt = new DataTable();
                            string CompCode = Encrypt(txtCICompCode.Text.ToString());
                            string CompName = Encrypt(txtCICompName.Text.ToString());

                            object[] arr = new object[12] { 1, CN, IP, HDSN, MAC, MBID, RAM, CPUS, HDSIZE, OSInfo, CompCode, CompName };
                            rtnKeyValue = CallWebService(url, "Service1", "SystemInformations", arr);
                            if (rtnKeyValue != null)
                            {
                                lblShowMsg.Text = rtnKeyValue.ToString();
                                lblShowMsg.ForeColor = lblShowMsg.Text == "Saved Successfully" ? Color.Green : Color.Red;
                                lblShowMsg.BackColor = lblShowMsg.Text == "Saved Successfully" ? Color.Bisque : Color.Bisque;
                                if (lblShowMsg.Text == "Saved Successfully")
                                {
                                    try
                                    {
                                        //create folder,string key in registry and also insert the value 
                                        //RegistryKey RegExists = RegistryKey.OpenRemoteBaseKey(RegistryHive.CurrentUser, @"Software\GKBS");
                                        RegistryKey Reg = Registry.CurrentUser.OpenSubKey("Software", true);
                                        Reg.CreateSubKey("GKBS");
                                        Reg = Reg.OpenSubKey("GKBS", true);
                                        Reg.SetValue("Key1", CompCode);
                                        Reg.SetValue("Key2", CompName);
                                        ClearFields(false);
                                        //string getKey1 = Convert.ToString(Reg.GetValue("Key1"));
                                        //string getKey2 = Convert.ToString(Reg.GetValue("Key2"));
                                    }
                                    catch
                                    {
                                       // throw;
                                    }
                                }
                                else
                                {
                                    txtCIIPAddress.Focus();
                                }
                            }
                            else
                            {
                                lblShowMsg.Text = "Connection Problem... Try After some time";
                                lblShowMsg.ForeColor = Color.Red;
                            }

                        }
                    }
                    else
                    {
                        //lblShowMsg.Text = "* Mandatory fields Should not empty";
                        //lblShowMsg.ForeColor = Color.Red;
                    }
                }
                else
                {
                    lblShowMsg.Text = "Connection doesn't exists";
                    lblShowMsg.ForeColor = Color.Red;
                }


            }
            catch (PingException)
            {
                lblShowMsg.Text = "Connection doesn't exists";
                lblShowMsg.ForeColor = Color.Red;
            }
        }
        [SecurityPermissionAttribute(SecurityAction.Demand, Unrestricted = true)]
        public static object CallWebService(string webServiceAsmxUrl, string serviceName, string methodName, object[] args)
        {

            System.Net.WebClient client = new System.Net.WebClient();

            // Connect To the web service
            System.IO.Stream stream = client.OpenRead(webServiceAsmxUrl + "?wsdl");

            // Now read the WSDL file describing a service.
            ServiceDescription description = ServiceDescription.Read(stream);

            ///// LOAD THE DOM /////////

            // Initialize a service description importer.

            ServiceDescriptionImporter importer = new ServiceDescriptionImporter();
            importer.ProtocolName = "Soap12"; // Use SOAP 1.2.
            importer.AddServiceDescription(description, null, null);

            // Generate a proxy client.
            importer.Style = ServiceDescriptionImportStyle.Client;

            // Generate properties to represent primitive values.
            importer.CodeGenerationOptions = System.Xml.Serialization.CodeGenerationOptions.GenerateProperties;

            // Initialize a Code-DOM tree into which we will import the service.
            CodeNamespace nmspace = new CodeNamespace();
            CodeCompileUnit unit1 = new CodeCompileUnit();
            unit1.Namespaces.Add(nmspace);

            // Import the service into the Code-DOM tree. This creates proxy code that uses the service.
            ServiceDescriptionImportWarnings warning = importer.Import(nmspace, unit1);

            if (warning == 0) // If zero then we are good to go
            {

                // Generate the proxy code
                CodeDomProvider provider1 = CodeDomProvider.CreateProvider("CSharp");

                // Compile the assembly proxy with the appropriate references
                string[] assemblyReferences = new string[5] { "System.dll", "System.Web.Services.dll", "System.Web.dll", "System.Xml.dll", "System.Data.dll" };

                CompilerParameters parms = new CompilerParameters(assemblyReferences);

                CompilerResults results = provider1.CompileAssemblyFromDom(parms, unit1);

                // Check For Errors
                if (results.Errors.Count > 0)
                {
                    foreach (CompilerError oops in results.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine("========Compiler error============");
                        System.Diagnostics.Debug.WriteLine(oops.ErrorText);
                    }
                    throw new System.Exception("Compile Error Occured calling webservice. Check Debug ouput window.");
                }

                // Finally, Invoke the web service method

                object wsvcClass = results.CompiledAssembly.CreateInstance(serviceName);

                MethodInfo mi = wsvcClass.GetType().GetMethod(methodName);

                return mi.Invoke(wsvcClass, args);
            }

            else
            {
                return null;
            }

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
        public String GetMotherBoardID()
        {
            String serial = "";
            try
            {
                ManagementObjectSearcher mos = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard");
                ManagementObjectCollection moc = mos.Get();
                foreach (ManagementObject mo in moc)
                {
                    serial = mo["SerialNumber"].ToString();
                }
                return serial;
            }
            catch (Exception)
            {
                return serial;
            }
        }
        public string GetHardDiskSerialNo()
        {
            ManagementClass mangnmt = new ManagementClass("Win32_LogicalDisk");
            ManagementObjectCollection mcol = mangnmt.GetInstances();
            string result = "";
            foreach (ManagementObject strt in mcol)
            {
                result += Convert.ToString(strt["VolumeSerialNumber"]);
            }
            return result;
        }
        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }
        public static String GetHarddisk()
        {
            String Id = String.Empty;
            string HDSize = string.Empty;
            DriveInfo[] drives = DriveInfo.GetDrives();
            ////int HDSize  = Convert.ToInt32(drives[i].TotalSize) + Convert.ToInt32(drives[i].TotalSize) + Convert.ToInt32(drives[i].TotalSize)
            //for (int i = 0; i < DriveInfo.GetDrives().Count() ; i++)
            //{
            //    int sc = DriveInfo.GetDrives().Count();
            //    string count = Convert.ToString(drives[i].TotalSize);
            //    HDSize += Convert.ToString(count);
            //}
            string Mem = (drives[0].TotalSize / 1024 / 1024 / 1024).ToString();
            Id = Mem + " GB";
            return Id;

        }
        public static String GetProcessorId()
        {

            ManagementClass mc = new ManagementClass("win32_processor");
            ManagementObjectCollection moc = mc.GetInstances();
            String Id = String.Empty;
            foreach (ManagementObject mo in moc)
            {

                Id = mo.Properties["processorID"].Value.ToString();
                break;
            }
            return Id;

        }
        /// <summary>
        /// Retrieving HDD Serial No.
        /// </summary>
        /// <returns></returns>
        public static String GetHDDSerialNo()
        {
            ManagementClass mangnmt = new ManagementClass("Win32_LogicalDisk");
            ManagementObjectCollection mcol = mangnmt.GetInstances();
            string result = "";
            foreach (ManagementObject strt in mcol)
            {
                result += Convert.ToString(strt["VolumeSerialNumber"]);
            }
            return result;
        }
        /// <summary>
        /// Retrieving System MAC Address.
        /// </summary>
        /// <returns></returns>
        public static string GetMACAddress()
        {
            ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
            ManagementObjectCollection moc = mc.GetInstances();
            string MACAddress = String.Empty;
            foreach (ManagementObject mo in moc)
            {
                if (MACAddress == String.Empty)
                {
                    if ((bool)mo["IPEnabled"] == true) MACAddress = mo["MacAddress"].ToString();
                }
                mo.Dispose();
            }

            MACAddress = MACAddress.Replace(":", "");
            return MACAddress;
        }
        /// <summary>
        /// Retrieving Motherboard Manufacturer.
        /// </summary>
        /// <returns></returns>
        public static string GetBoardMaker()
        {

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BaseBoard");

            foreach (ManagementObject wmi in searcher.Get())
            {
                try
                {
                    return wmi.GetPropertyValue("Manufacturer").ToString();
                }

                catch { }

            }

            return "Board Maker: Unknown";

        }

        public static string GetCdRomDrive()
        {

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_CDROMDrive");

            foreach (ManagementObject wmi in searcher.Get())
            {
                try
                {
                    return wmi.GetPropertyValue("Drive").ToString();

                }

                catch { }

            }

            return "CD ROM Drive Letter: Unknown";

        }
        /// <summary>
        /// Retrieving BIOS Maker.
        /// </summary>
        /// <returns></returns>
        public static string GetBIOSmaker()
        {

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");

            foreach (ManagementObject wmi in searcher.Get())
            {
                try
                {
                    return wmi.GetPropertyValue("Manufacturer").ToString();

                }

                catch { }

            }

            return "BIOS Maker: Unknown";

        }
        /// <summary>
        /// Retrieving BIOS Serial No.
        /// </summary>
        /// <returns></returns>
        public static string GetBIOSserNo()
        {

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");

            foreach (ManagementObject wmi in searcher.Get())
            {
                try
                {
                    return wmi.GetPropertyValue("SerialNumber").ToString();

                }

                catch { }

            }

            return "BIOS Serial Number: Unknown";

        }
        /// <summary>
        /// Retrieving BIOS Caption.
        /// </summary>
        /// <returns></returns>
        public static string GetBIOScaption()
        {

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");

            foreach (ManagementObject wmi in searcher.Get())
            {
                try
                {
                    return wmi.GetPropertyValue("Caption").ToString();

                }
                catch { }
            }
            return "BIOS Caption: Unknown";
        }
        /// <summary>
        /// Retrieving System Account Name.
        /// </summary>
        /// <returns></returns>
        public static string GetAccountName()
        {

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_UserAccount");

            foreach (ManagementObject wmi in searcher.Get())
            {
                try
                {

                    return wmi.GetPropertyValue("Name").ToString();
                }
                catch { }
            }
            return "User Account Name: Unknown";

        }
        /// <summary>
        /// Retrieving Physical Ram Memory.
        /// </summary>
        /// <returns></returns>
        public static string GetPhysicalMemory()
        {
            ManagementScope oMs = new ManagementScope();
            ObjectQuery oQuery = new ObjectQuery("SELECT Capacity FROM Win32_PhysicalMemory");
            ManagementObjectSearcher oSearcher = new ManagementObjectSearcher(oMs, oQuery);
            ManagementObjectCollection oCollection = oSearcher.Get();

            long MemSize = 0;
            long mCap = 0;

            // In case more than one Memory sticks are installed
            foreach (ManagementObject obj in oCollection)
            {
                mCap = Convert.ToInt64(obj["Capacity"]);
                MemSize += mCap;
            }
            MemSize = (MemSize / 1024 / 1024 / 1024);
            return MemSize.ToString() + " GB";
        }
        /// <summary>
        /// Retrieving No of Ram Slot on Motherboard.
        /// </summary>
        /// <returns></returns>
        public static string GetNoRamSlots()
        {

            int MemSlots = 0;
            ManagementScope oMs = new ManagementScope();
            ObjectQuery oQuery2 = new ObjectQuery("SELECT MemoryDevices FROM Win32_PhysicalMemoryArray");
            ManagementObjectSearcher oSearcher2 = new ManagementObjectSearcher(oMs, oQuery2);
            ManagementObjectCollection oCollection2 = oSearcher2.Get();
            foreach (ManagementObject obj in oCollection2)
            {
                MemSlots = Convert.ToInt32(obj["MemoryDevices"]);

            }
            return MemSlots.ToString();
        }
        //Get CPU Temprature.
        /// <summary>
        /// method for retrieving the CPU Manufacturer
        /// using the WMI class
        /// </summary>
        /// <returns>CPU Manufacturer</returns>
        public static string GetCPUManufacturer()
        {
            string cpuMan = String.Empty;
            //create an instance of the Managemnet class with the
            //Win32_Processor class
            ManagementClass mgmt = new ManagementClass("Win32_Processor");
            //create a ManagementObjectCollection to loop through
            ManagementObjectCollection objCol = mgmt.GetInstances();
            //start our loop for all processors found
            foreach (ManagementObject obj in objCol)
            {
                if (cpuMan == String.Empty)
                {
                    // only return manufacturer from first CPU
                    cpuMan = obj.Properties["Manufacturer"].Value.ToString();
                }
            }
            return cpuMan;
        }
        /// <summary>
        /// method to retrieve the CPU's current
        /// clock speed using the WMI class
        /// </summary>
        /// <returns>Clock speed</returns>
        public static int GetCPUCurrentClockSpeed()
        {
            int cpuClockSpeed = 0;
            //create an instance of the Managemnet class with the
            //Win32_Processor class
            ManagementClass mgmt = new ManagementClass("Win32_Processor");
            //create a ManagementObjectCollection to loop through
            ManagementObjectCollection objCol = mgmt.GetInstances();
            //start our loop for all processors found
            foreach (ManagementObject obj in objCol)
            {
                if (cpuClockSpeed == 0)
                {
                    // only return cpuStatus from first CPU
                    cpuClockSpeed = Convert.ToInt32(obj.Properties["CurrentClockSpeed"].Value.ToString());
                }
            }
            //return the status
            return cpuClockSpeed;
        }
        /// <summary>
        /// method to retrieve the network adapters
        /// default IP gateway using WMI
        /// </summary>
        /// <returns>adapters default IP gateway</returns>
        public static string GetDefaultIPGateway()
        {
            //create out management class object using the
            //Win32_NetworkAdapterConfiguration class to get the attributes
            //of the network adapter
            ManagementClass mgmt = new ManagementClass("Win32_NetworkAdapterConfiguration");
            //create our ManagementObjectCollection to get the attributes with
            ManagementObjectCollection objCol = mgmt.GetInstances();
            string gateway = String.Empty;
            //loop through all the objects we find
            foreach (ManagementObject obj in objCol)
            {
                if (gateway == String.Empty)  // only return MAC Address from first card
                {
                    //grab the value from the first network adapter we find
                    //you can change the string to an array and get all
                    //network adapters found as well
                    //check to see if the adapter's IPEnabled
                    //equals true
                    if ((bool)obj["IPEnabled"] == true)
                    {
                        gateway = obj["DefaultIPGateway"].ToString();
                    }
                }
                //dispose of our object
                obj.Dispose();
            }
            //replace the ":" with an empty space, this could also
            //be removed if you wish
            gateway = gateway.Replace(":", "");
            //return the mac address
            return gateway;
        }
        /// <summary>
        /// Retrieve CPU Speed.
        /// </summary>
        /// <returns></returns>
        public static double? GetCpuSpeedInGHz()
        {
            double? GHz = null;
            using (ManagementClass mc = new ManagementClass("Win32_Processor"))
            {
                foreach (ManagementObject mo in mc.GetInstances())
                {
                    GHz = 0.001 * (UInt32)mo.Properties["CurrentClockSpeed"].Value;
                    break;
                }
            }
            return GHz;
        }
        /// <summary>
        /// Retrieving Current Language
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentLanguage()
        {

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BIOS");

            foreach (ManagementObject wmi in searcher.Get())
            {
                try
                {
                    return wmi.GetPropertyValue("CurrentLanguage").ToString();

                }

                catch { }

            }

            return "BIOS Maker: Unknown";

        }

        public static string GetOSInformation()
        {
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
            foreach (ManagementObject wmi in searcher.Get())
            {
                try
                {
                    return ((string)wmi["Caption"]).Trim() + ", " + (string)wmi["Version"] + ", " + (string)wmi["OSArchitecture"];
                }
                catch { }
            }
            return "BIOS Maker: Unknown";
        }
        /// <summary>
        /// Retrieving Processor Information.
        /// </summary>
        /// <returns></returns>
        public static String GetProcessorInformation()
        {
            ManagementClass mc = new ManagementClass("win32_processor");
            ManagementObjectCollection moc = mc.GetInstances();
            String info = String.Empty;
            foreach (ManagementObject mo in moc)
            {
                string name = (string)mo["Name"];
                name = name.Replace("(TM)", "™").Replace("(tm)", "™").Replace("(R)", "®").Replace("(r)", "®").Replace("(C)", "©").Replace("(c)", "©").Replace("    ", " ").Replace("  ", " ");

                info = name + ", " + (string)mo["Caption"] + ", " + (string)mo["SocketDesignation"];
                //mo.Properties["Name"].Value.ToString();
                //break;
            }
            return info;
        }
        /// <summary>
        /// Retrieving Computer Name
        /// </summary>
        /// <returns></returns>
        public static String GetComputerName()
        {
            ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
            ManagementObjectCollection moc = mc.GetInstances();
            String info = String.Empty;
            foreach (ManagementObject mo in moc)
            {
                info = (string)mo["Name"];
                //mo.Properties["Name"].Value.ToString();
                //break;
            }
            return info;
        }

        private void txtIPAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }
        public DataTable ConvXMLtoDataTable(string xmlData)
        {
            StringReader theReader = new StringReader(xmlData);
            DataSet theDataSet = new DataSet();
            //theDataSet.Tables.Add();
            theDataSet.ReadXml(theReader);

            return theDataSet.Tables[0];
        }

        private void cmdCIValidate_Click(object sender, EventArgs e)
        {
            try
            {
                int Out;
                if (InternetGetConnectedState(out Out, 0) == true)
                {
                    if (!string.IsNullOrEmpty(txtCIIPAddress.Text))
                    {
                        string url = string.Format("http://{0}/Customer_AMC/Service1.asmx", txtCIIPAddress.Text.Trim());
                        Ping myPing = new Ping();
                        String host = "www.google.co.in";
                        byte[] buffer = new byte[32];
                        int timeout = 1000;
                        PingOptions pingOptions = new PingOptions();
                        PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                        if (reply.Status == IPStatus.Success)
                        {
                            string CN = GetComputerName(); string IP = GetLocalIPAddress();
                            string HDSN = Encrypt(GetHardDiskSerialNo()); string MAC = Encrypt(GetMACAddress());
                            string MBID = Encrypt(GetMotherBoardID()); string RAM = GetPhysicalMemory(); string CPUS = GetCpuSpeedInGHz().ToString();
                            string HDSIZE = GetHarddisk(); string OSInfo = GetOSInformation();
                            //serv.UpdateInfo();
                            object rtnKeyValue = new object();
                            DataTable dt = new DataTable();
                            //object[] arr = new object[7] { "Get", "ASM001", null, null, null, null, null };
                            string IPa = txtCIIPAddress.Text.Trim();
                            object[] arr = new object[5] { 2, CN, MBID, Encrypt(txtCICompCode.Text.ToString()), Encrypt(txtCICompName.Text.ToString()) };
                            rtnKeyValue = CallWebService(url, "Service1", "ForValidate", arr);
                            DataTable dtTable = new DataTable();

                            if (rtnKeyValue != null)
                            {
                                string xml = GetXMLFromObject(rtnKeyValue);
                                dtTable = ConvXMLtoDataTable(xml);
                                if (dtTable.Rows.Count > 0)
                                {
                                    RegistryKey Reg = Registry.CurrentUser.OpenSubKey("Software", true);
                                    Reg.CreateSubKey("GKBS");
                                    Reg = Reg.OpenSubKey("GKBS", true);
                                    string getKey1 = Convert.ToString(Reg.GetValue("Key1"));
                                    string getKey2 = Convert.ToString(Reg.GetValue("Key2"));

                                    if (dtTable.Rows[0][2].ToString() == HDSN && dtTable.Rows[0][3].ToString() == MAC && dtTable.Rows[0][4].ToString() == MBID
                                        && getKey1 == dtTable.Rows[0][9].ToString() && getKey2 == dtTable.Rows[0][10].ToString())
                                    {
                                        txtCIIPAddress.Clear();
                                        lblShowMsg.Text = dtTable.Rows[0][0].ToString() + " is Valid System";
                                        lblShowMsg.ForeColor = Color.Green;
                                        lblShowMsg.BackColor = Color.Bisque;
                                    }
                                    else
                                    {
                                        lblShowMsg.Text = "Validation failed.. Data Mismatched";
                                        lblShowMsg.ForeColor = Color.Red;
                                        lblShowMsg.BackColor = Color.Bisque;
                                    }
                                }
                            }
                            else
                            {
                                lblShowMsg.Text = "Connection Problem... Try After some time";
                                lblShowMsg.ForeColor = Color.Red;
                            }
                        }
                    }
                    else
                    {
                        lblShowMsg.Text = "IP Address Should not empty";
                        lblShowMsg.ForeColor = Color.Red;
                    }
                }
                else
                {
                    lblShowMsg.Text = " Connection doesn't exists";
                    lblShowMsg.ForeColor = Color.Red;
                }
            }
            catch (PingException)
            {
                lblShowMsg.Text = "Connection doesn't exists";
                lblShowMsg.ForeColor = Color.Red;
            }
        }

        private void cmdLoad_Click(object sender, EventArgs e)
        {
            LoadSystemInfo();
        }

        private void LoadSystemInfo()
        {
            try
            {
                int Out;
                if (InternetGetConnectedState(out Out, 0) == true)
                {
                    if (!string.IsNullOrEmpty(txtLoadIPA.Text))
                    {
                        string url = string.Format("http://{0}/Customer_AMC/Service1.asmx", txtLoadIPA.Text.Trim());
                        Ping myPing = new Ping();
                        String host = "www.google.co.in";
                        byte[] buffer = new byte[32];
                        int timeout = 1000;
                        PingOptions pingOptions = new PingOptions();
                        PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                        if (reply.Status == IPStatus.Success)
                        {
                            object rtnKeyValue = new object();
                            DataTable dt = new DataTable();
                            object[] arr = new object[1] { txtLoadIPA.Text.Trim() };
                            rtnKeyValue = CallWebService(url, "Service1", "ViewClientInformations", arr);
                            if (rtnKeyValue != null)
                            {
                                DataTable dtTable = new DataTable();
                                string xml = GetXMLFromObject(rtnKeyValue);
                                dtTable = ConvXMLtoDataTable(xml);
                                if (dtTable.Rows.Count > 0)
                                {
                                    dtMain.Rows.Clear();

                                    for (int i = 0; i < dtTable.Rows.Count; i++)
                                    {
                                        dtMain.Rows.Add();
                                        dtMain.Rows[i]["CompanyCode"] = Decrypt(dtTable.Rows[i][0].ToString());
                                        dtMain.Rows[i]["CompanyName"] = Decrypt(dtTable.Rows[i][1].ToString());
                                        dtMain.Rows[i]["ComputerName"] = dtTable.Rows[i][2].ToString();
                                        dtMain.Rows[i]["IPAdress"] = dtTable.Rows[i][3].ToString();
                                        dtMain.Rows[i]["PhysicalMem"] = dtTable.Rows[i][7].ToString();
                                        dtMain.Rows[i]["CPUSpeed"] = dtTable.Rows[i][8].ToString();
                                        dtMain.Rows[i]["HarddiskMemory"] = dtTable.Rows[i][9].ToString();
                                        dtMain.Rows[i]["OSINFO"] = dtTable.Rows[i][10].ToString();
                                        dtMain.Rows[i]["CDate"] = dtTable.Rows[i][11].ToString();
                                        dtMain.Rows[i]["Active"] = dtTable.Rows[i][12].ToString();
                                        dtMain.Rows[i]["Ident"] = dtTable.Rows[i][13].ToString();
                                    }
                                    if (dtMain.Rows.Count > 0)
                                    {
                                        dgvClientInfoLoad.Columns.Clear();
                                        dgvClientInfoLoad.DataSource = null;
                                        dgvClientInfoLoad.DataSource = dtMain;
                                        dgvClientInfoLoad.Columns["Ident"].Visible = false;
                                        dgvClientInfoLoad.Columns["HardDiskSno"].Visible = false;
                                        dgvClientInfoLoad.Columns["MACAdress"].Visible = false;
                                        dgvClientInfoLoad.Columns["MotherBoardID"].Visible = false;
                                        if (ActivePermission)
                                        {
                                            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                                            dgvClientInfoLoad.Columns.Add(btn);
                                            dgvClientInfoLoad.Columns[dgvClientInfoLoad.Columns.Count - 1].HeaderText = "Activate";
                                            dgvClientInfoLoad.Columns[dgvClientInfoLoad.Columns.Count - 1].ReadOnly = false;
                                            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                                            dgvClientInfoLoad.Columns.Add(btn1);
                                            dgvClientInfoLoad.Columns[dgvClientInfoLoad.Columns.Count - 1].HeaderText = "De-Activate";
                                            dgvClientInfoLoad.Columns[dgvClientInfoLoad.Columns.Count - 1].ReadOnly = false;
                                        }
                                        //dgvClientInfoLoad.Columns.Add(btn);
                                        for (int i = 0; i < dgvClientInfoLoad.Rows.Count; i++)
                                        {
                                            if (ActivePermission)
                                            {
                                                dgvClientInfoLoad.Rows[i].Cells[dgvClientInfoLoad.Columns.Count - 2].Value = "Activate";
                                                dgvClientInfoLoad.Rows[i].Cells[dgvClientInfoLoad.Columns.Count - 1].Value = "De-Activate";
                                            }
                                            if (Convert.ToString(dgvClientInfoLoad.Rows[i].Cells["Active"].Value) == "Yes")
                                            {
                                                dgvClientInfoLoad.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                                            }
                                            else
                                            {
                                                dgvClientInfoLoad.Rows[i].DefaultCellStyle.BackColor = Color.Pink;
                                            }
                                        }

                                    }
                                    ErrorSet.Clear();
                                }

                            }
                        }
                    }
                    else
                    {
                        ErrorSet.SetError(txtLoadIPA, "Enter IP Address ");
                    }
                }
            }
            catch (PingException)
            {

            }
        }
        public void DtColumns()
        {
            //dtMain.Columns.Add("ID", typeof(string));
            dtMain.Columns.Add("CompanyCode", typeof(string));
            dtMain.Columns.Add("CompanyName", typeof(string));
            dtMain.Columns.Add("ComputerName", typeof(string));
            dtMain.Columns.Add("IPAdress", typeof(string));
            dtMain.Columns.Add("HardDiskSno", typeof(string));
            dtMain.Columns.Add("MACAdress", typeof(string));
            dtMain.Columns.Add("MotherBoardID", typeof(string));
            dtMain.Columns.Add("PhysicalMem", typeof(string));
            dtMain.Columns.Add("CPUSpeed", typeof(string));
            dtMain.Columns.Add("HarddiskMemory", typeof(string));
            dtMain.Columns.Add("OSINFO", typeof(string));
            dtMain.Columns.Add("CDate", typeof(string));
            dtMain.Columns.Add("Active", typeof(string));
            dtMain.Columns.Add("Ident", typeof(string));
            //dtMain.Columns.Add("De-Active", typeof(string));
            dtMain.TableName = "dtMain";
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //dgvClientInfoLoad.Columns.Clear();
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                (dgvClientInfoLoad.DataSource as DataTable).DefaultView.RowFilter = string.Empty;
            }
            else
            {
                (dgvClientInfoLoad.DataSource as DataTable).DefaultView.RowFilter = string.Format("CompanyCode LIKE '%{0}%' or CompanyName LIKE '%{0}%' or ComputerName LIKE '%{0}%' or IPAdress  LIKE '%{0}%' or [CDate]  LIKE '%{0}%'", txtSearch.Text);
            }
            txtSearch.BackColor = dgvClientInfoLoad.Rows.Count > 0 && txtSearch.Text != "" ? Color.LightGreen : dgvClientInfoLoad.Rows.Count == 0 && txtSearch.Text != "" ? Color.Pink : Color.White;
            for (int i = 0; i < dgvClientInfoLoad.Rows.Count; i++)
            {
                dgvClientInfoLoad.Rows[i].Cells[dgvClientInfoLoad.Columns.Count - 2].Value = "Activate";
                dgvClientInfoLoad.Rows[i].Cells[dgvClientInfoLoad.Columns.Count - 1].Value = "De-Activate";
                if (Convert.ToString(dgvClientInfoLoad.Rows[i].Cells["Active"].Value) == "Yes")
                {
                    dgvClientInfoLoad.Rows[i].DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else
                {
                    dgvClientInfoLoad.Rows[i].DefaultCellStyle.BackColor = Color.Pink;
                }
            }
        }

        private void btnCRClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            txtCRCompCode.Clear(); txtCRPwd.Clear(); txtCRCompCode.Select(); ErrorSet.Clear(); dtpCRDate.Value = DateTime.Today;
        }

        private void btnCRCrate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCRCompCode.Text) && !string.IsNullOrEmpty(txtCRPwd.Text))
            {
                string Path = @"HKEY_CURRENT_USER\Software\GKS\" + txtCRCompCode.Text;
                string key1 = Convert.ToString(Registry.GetValue(Path, "Key1", null));
                string key2 = Convert.ToString(Registry.GetValue(Path, "Key2", null));
                string key3 = Convert.ToString(Registry.GetValue(Path, "Key3", null));
                if (key1 == "" && key2 == "" && key3 == "")
                {
                    RegistryKey Reg = Registry.CurrentUser.OpenSubKey("Software", true);
                    string key5 = Convert.ToString(Registry.GetValue(@"HKEY_CURRENT_USER\Software\", "GKS", null));
                    if (key5 == "")
                    {
                        Reg.CreateSubKey("GKS");
                    }
                    RegistryKey RegGKS = Registry.CurrentUser.OpenSubKey(@"Software\GKS", true);
                    RegGKS.CreateSubKey(txtCRCompCode.Text);
                    RegGKS = RegGKS.OpenSubKey(txtCRCompCode.Text, true);
                    RegGKS.SetValue("Key1", Encrypt(txtCRCompCode.Text));//
                    RegGKS.SetValue("Key2", Encrypt(txtCRPwd.Text));
                    RegGKS.SetValue("Key3", Encrypt(Convert.ToString(dtpCRDate.Value.ToShortDateString())));
                    Clear();
                    MessageBox.Show("Registry Created Successfully");
                }
                else
                {
                    MessageBox.Show("Already Exists \n" + "Value 1 : " + key1 + "\n" + "Value 2 : " + key2 + "\n" + "Value 3 : " + key3 + "\n"
                        , "Registry Verify", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                ErrorSet.Clear();
                ErrorSet.SetError(string.IsNullOrEmpty(txtCRCompCode.Text) ? txtCRCompCode : txtCRPwd, "Mandatory Fields Should not Empty");
            }
        }

        private void txtCRPwd_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if(e.KeyChar == 114)
            //{
            //    if(txtCRPwd.Focus() && txtCRPwd.UseSystemPasswordChar == true)
            //    {
            //        txtCRPwd.UseSystemPasswordChar = false;
            //    }
            //    else if(txtCRPwd.Focus() && txtCRPwd.UseSystemPasswordChar == false)
            //    {
            //        txtCRPwd.UseSystemPasswordChar = true;
            //    }
            //}
        }

        private void btnCRUpdate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCRCompCode.Text) && !string.IsNullOrEmpty(dtpCRDate.Text))
            {
                RegistryKey RegGKS = Registry.CurrentUser.OpenSubKey(@"Software\GKS", true);
                RegGKS = RegGKS.OpenSubKey(txtCRCompCode.Text, true);
                RegGKS.SetValue("Key3", Encrypt(Convert.ToString(dtpCRDate.Value.ToShortDateString())));
                Clear();
                MessageBox.Show("Registry Updated Successfully");
            }
            else
            {
                ErrorSet.Clear();
                ErrorSet.SetError(txtCRCompCode , "Mandatory Fields Should not Empty");
            }

        }

        private void cmdMapConnect_Click(object sender, EventArgs e)
        {
            MapDBconnect();
        }
        public void MapDBconnect()
        {
            try
            {
                SqlConnectionStringBuilder con = new SqlConnectionStringBuilder();
                con.DataSource = txtMapServName.Text.Trim();
                con.UserID = txtMapUsername.Text.Trim();
                con.Password = txtMapPassword.Text.Trim();
                SqlConnection Conn = new SqlConnection(con.ToString());
                Conn.Open();
                if (Conn.State == ConnectionState.Open)
                {
                    cmbDB.Items.Clear();
                    SqlCommand Cmd = new SqlCommand("Select name From sys.databases order by name", Conn);
                    SqlDataAdapter DtAd = new SqlDataAdapter(Cmd);
                    DataTable Dt = new DataTable();
                    DtAd.Fill(Dt);
                    Conn.Close();

                    if (Dt.Rows.Count > 0)
                    {
                        cmbMapDBName.DataSource = Dt;
                        cmbMapDBName.DisplayMember = Dt.Columns[0].ColumnName;
                        cmbMapDBName.SelectedIndex = -1;
                    }
                    else
                    {
                        cmbMapDBName.DataSource = null;
                    }
                    MessageBox.Show("connected successfully", this.Text);
                    //cmbMapDBName.Focus();
                }
            }
            catch
            {
                //throw;
            }
        }

        private void cmdMapReset_Click(object sender, EventArgs e)
        {
            ClearForm(pnlMapRole);
            txtMapServName.Select();
        }
        public void loadRoleNames()
        {
            try
            {
                //cmb3.Items.Clear();
                SqlConnectionStringBuilder con = new SqlConnectionStringBuilder();
                con.DataSource = txtMapServName.Text.Trim();
                con.UserID = txtMapUsername.Text.Trim();
                con.Password = txtMapPassword.Text.Trim();
                con.InitialCatalog = cmbMapDBName.Text.ToString();
                SqlConnection Conn = new SqlConnection(con.ToString());
                SqlCommand cmd = new SqlCommand("SELECT RoleName FROM " + cmbMapDBName.Text + ".dbo.tblManageRole WHERE Active = 1 ORDER BY RoleName", Conn);
                Conn.Open();
                SqlDataAdapter ad = new SqlDataAdapter(cmd);
                dtAvaliable.Rows.Clear();
                ad.Fill(dtAvaliable);
                Conn.Close();
                //txtMapRoleName.Focus();
                //Loadcmb(dt);

            }
            catch
            {
                //throw;
            }
        }
        private void txtLPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbMapDBName_SelectedIndexChanged(object sender, EventArgs e)
        {
            dtAvaliable.Rows.Clear();
            txtMapRoleName.Clear();
            //ClearNode();
            loadRoleNames();
        }

        private void txtMapRoleName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ntxttsp = 0;
                if (!string.IsNullOrEmpty(txtMapRoleName.Text.Trim()))
                {
                    if (dtAvaliable.Rows.Count > 0)
                    {
                        DataTable dt = BL_TextChangePrinter(1, txtMapRoleName.Text.Trim());
                        LoadRoleTextBox(dt, txtMapRoleName, 1);
                    }
                    else
                    {
                        lstvMapAuto.Visible = false;
                        MessageBox.Show("No Record");
                    }
                }
                else
                {
                    lstvMapAuto.Visible = false;
                }
            }
            catch (Exception)
            {
                ClearAuolist();
            }
        }
        private void LoadRoleTextBox(DataTable dt, TextBox txt, int ntype)
        {
            try
            {
                if (dt.Rows.Count > 0)
                {
                    int nX = txt.Location.X + this.groupBox2.Location.X;
                    int nY = txt.Location.Y + this.groupBox2.Location.Y;
                    List<string> strName = new List<string>()
                        {
                             "#","Role Names"
                        };
                    List<int> nWidth = new List<int>()
                        {
                             25,txt.Width -25
                        };
                    BL_ListViewConfigRole(dt, lstvMapAuto, nX + 1, nY, 2, strName, nWidth, ntype);
                }
                else
                {
                    ClearAuolist();
                }
            }
            catch
            {
                throw;
            }
        }
        public ListView BL_ListViewConfigRole(DataTable dtproduct, ListView lstvAutoLoad, int nX, int nY, int nColumn, List<string> strName, List<int> nWidth, int ntype)
        {
            try
            {
                lstvAutoLoad.Items.Clear();
                lstvAutoLoad.Columns.Clear();
                for (int i = 0; i < nColumn; i++)
                {
                    lstvAutoLoad.Columns.Add(strName[i].ToString());
                    lstvAutoLoad.Columns[i].Width = int.Parse(nWidth[i].ToString());
                }
                lstvAutoLoad.View = View.Details;
                lstvAutoLoad.Width = txtMapRoleName.Width;
                lstvAutoLoad.Height = 225;
                lstvAutoLoad.Location = new Point(nX, nY + 23);
                lstvAutoLoad.HeaderStyle = ColumnHeaderStyle.Nonclickable;
                lstvAutoLoad.FullRowSelect = true;
                lstvAutoLoad.GridLines = true;
                lstvAutoLoad.BackColor = Color.White;
                lstvAutoLoad.Scrollable = false;
                IEnumerable<DataRow> lastRows = dtproduct.AsEnumerable().Take(10).ToList();
                if (ntype == 1)
                {
                    lastRows = dtproduct.AsEnumerable().Take(10).ToList();
                }
                if (ntype == 2)
                {
                    lastRows = dtproduct.AsEnumerable().Skip(dtproduct.Rows.Count - 10).ToList();
                }

                DataTable dt1 = lastRows.CopyToDataTable();
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    DataRow dr = dt1.Rows[i];
                    ListViewItem item = new ListViewItem();
                    item.Text = (i + 1).ToString();
                    for (int j = 1; j < lstvAutoLoad.Columns.Count; j++)
                    {
                        item.SubItems.Add(dr[0].ToString());
                    }

                    lstvAutoLoad.Items.Add(item);
                }
                lstvAutoLoad.Items[0].Selected = true;
                lstvAutoLoad.Items[0].BackColor = Color.LightSkyBlue;
                lstvAutoLoad.Visible = true;
                lstvAutoLoad.BringToFront();
            }
            catch (Exception)
            {
                throw;
            }
            return lstvAutoLoad;
        }

        private void txtMapRoleName_KeyDown(object sender, KeyEventArgs e)
        {
            if (lstvMapAuto.Visible == true)
            {
                if (e.KeyCode == Keys.Up)
                {
                    BL_lstvkeyUpROLE(lstvMapAuto);
                    e.Handled = true;
                }
                if (e.KeyCode == Keys.Down)
                {
                    BL_lstvkeyDownROLE(lstvMapAuto);
                    e.Handled = true;
                }
            }
            if (e.KeyCode == Keys.Enter)
            {
                bool bl = true;
                txtMapRoleName.TextChanged -= new EventHandler(txtMapRoleName_TextChanged);
                if (lstvMapAuto.Visible)
                {
                    txtMapRoleName.Tag = lstvMapAuto.SelectedItems[0].Tag;
                    ntxttsp = Convert.ToInt32(lstvMapAuto.SelectedItems[0].Text);
                    txtMapRoleName.Text = lstvMapAuto.SelectedItems[0].SubItems[1].Text.Trim();
                    ClearAuolist();
                }
                else
                {
                    if (ntxttsp == 0)
                    {
                        if (!string.IsNullOrEmpty(txtMapRoleName.Text.Trim()))
                        {
                            txtMapRoleName.Clear();
                            MessageBox.Show("Select From List");
                            bl = false;
                        }
                    }
                }
                if (bl)
                {
                    SendKeys.Send("{TAB}");
                }
                txtMapRoleName.TextChanged += new EventHandler(txtMapRoleName_TextChanged);
            }
        }
        public void BL_lstvkeyUpROLE(ListView lstvData)
        {
            try
            {
                int index = 0;
                if (lstvData.Focused)
                {
                    index = lstvData.FocusedItem.Index;
                }
                else
                {
                    if (lstvData.SelectedItems.Count > 0)
                    {
                        index = lstvData.SelectedIndices[0];
                    }
                }
                if (index != 0)
                {
                    index--;
                }
                this.BL_lstvIndicesChangeROLE(lstvData, index);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void BL_lstvkeyDownROLE(ListView lstvData)
        {
            try
            {
                int index = 0;
                if (lstvData.Focused)
                {
                    index = lstvData.FocusedItem.Index;
                }
                else
                {
                    if (lstvData.SelectedItems.Count > 0)
                    {
                        index = lstvData.SelectedIndices[0];
                    }
                    else
                    {
                        //for (int ncount = 0; ncount < lstvData.Items.Count; ncount++)
                        //{
                        //    if (lstvData.Items[ncount].BackColor == AutoListSelectionColor)
                        //    {
                        //        lstvData.Items[ncount].BackColor = AutoListBoxBgColor;
                        //        index = ncount;
                        //    }
                        //}
                    }
                }
                if (index != lstvData.Items.Count - 1)
                {
                    index++;
                }
                this.BL_lstvIndicesChangeROLE(lstvData, index);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void BL_lstvIndicesChangeROLE(ListView lstvData, int index)
        {
            try
            {
                if (lstvData.Items[index].SubItems.Count > 1)
                {
                    if (lstvData.Focused)
                    {
                        lstvData.FocusedItem.Selected = false;
                        lstvData.FocusedItem.BackColor = Color.White;
                    }
                    else
                    {
                        foreach (ListViewItem item in lstvData.SelectedItems)
                        {
                            item.Selected = false;
                            item.BackColor = Color.White;
                        }
                    }
                    lstvData.Items[index].BackColor = Color.LightSkyBlue;
                    lstvData.Items[index].Selected = true;
                    lstvData.Items[index].Focused = true;
                    lstvData.Items[index].EnsureVisible();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void txtMapRoleName_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            try
            {
                if (lstvMapAuto.Visible & lstvMapAuto.Items.Count > 0)
                {
                    DataTable dt = new DataTable();
                    int ntype = 0;
                    if (e.KeyCode == Keys.PageDown)
                    {
                        if (lstvMapAuto.Items[lstvMapAuto.Items.Count - 1].SubItems.Count > 1)
                        {
                            if (txtMapRoleName.Focused == true)
                            {
                                dt = BL_TextChangePrinter(2, txtMapRoleName.Text.Trim(), lstvMapAuto.Items[lstvMapAuto.Items.Count - 1].SubItems[1].Text);
                            }
                        }
                        ntype = 1;
                    }
                    if (e.KeyCode == Keys.PageUp)
                    {
                        if (lstvMapAuto.Items[0].SubItems.Count > 1)
                        {
                            if (txtMapRoleName.Focused == true)
                            {
                                dt = BL_TextChangePrinter(3, txtMapRoleName.Text.Trim(), lstvMapAuto.Items[0].SubItems[1].Text);
                            }
                        }
                        ntype = 2;
                    }
                    if (dt.Rows.Count > 0)
                    {
                        LoadRoleTextBox(dt, txtMapRoleName, ntype);
                    }
                    dt.Dispose();
                }
            }
            catch (Exception)
            {

            }
        }

        private void lstvMapAuto_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (lstvMapAuto.GetItemAt(e.X, e.Y).SubItems.Count > 0)
                {
                    if (ctrlLastFocus.Name == txtMapRoleName.Name)
                    {
                        txtMapRoleName.TextChanged -= new EventHandler(txtMapRoleName_TextChanged);
                        ntxttsp = Convert.ToInt32(lstvMapAuto.SelectedItems[0].Text);
                        txtMapRoleName.Text = lstvMapAuto.SelectedItems[0].SubItems[1].Text.Trim();
                        txtMapRoleName.TextChanged += new EventHandler(txtMapRoleName_TextChanged);
                    }
                }
                ctrlLastFocus.Focus();
                ClearAuolist();
            }
            catch (Exception ex)
            {
                //GKS_BL.BL_ExceptionMsg(this.Text, "lstvAutoList_MouseClick", ex);
            }
        }
        private void ClearNode()
        {
            treeMaster.Nodes.Clear();
            treePurchase.Nodes.Clear();
            treeSales.Nodes.Clear();
            treeInventory.Nodes.Clear();
            treeAccounts.Nodes.Clear();
            treeToolsAndConfig.Nodes.Clear();
            treeViewsAndRep.Nodes.Clear();
            treeReports.Nodes.Clear();
            treeFinReports.Nodes.Clear();
        }
        private TreeNode AddRecords(TreeNode tnParent, DataRow dr, int nTree, int nParentID)
        {
            if (nTree == 1)
            {
                tnParent = treeMaster.Nodes.Add(dr[1].ToString());
                treeMaster.Nodes[0].Tag = nParentID;
            }
            else if (nTree == 2)
            {
                tnParent = treePurchase.Nodes.Add(dr[1].ToString());
            }
            else if (nTree == 3)
            {
                tnParent = treeSales.Nodes.Add(dr[1].ToString());
            }
            else if (nTree == 4)
            {
                tnParent = treeInventory.Nodes.Add(dr[1].ToString());
            }
            else if (nTree == 5)
            {
                tnParent = treeAccounts.Nodes.Add(dr[1].ToString());
            }
            else if (nTree == 6)
            {
                tnParent = treeToolsAndConfig.Nodes.Add(dr[1].ToString());
            }
            else if (nTree == 7)
            {
                tnParent = treeViewsAndRep.Nodes.Add(dr[1].ToString());
            }
            else if (nTree == 11)
            {
                tnParent = treeReports.Nodes.Add(dr[1].ToString());
            }
            else if (nTree == 12)
            {
                tnParent = treeFinReports.Nodes.Add(dr[1].ToString());
            }
            return tnParent;
        }
        private void populateTreeView(TreeNode parent, int nParentID)
        {
            try
            {
                TreeNode child = null;
                int nChildID;
                DataTable lvl2 = new DataTable();
               // MapRoleCon.Open();
                MapRoleCon = new SqlConnection("Data Source='" + txtMapServName.Text.Trim() + "';Initial Catalog='" + cmbMapDBName.Text.Trim() + "';user id='" + txtMapUsername.Text + "';password='" + txtMapPassword.Text + "'");
                SqlCommand cmd = new SqlCommand("UspMapRoleChildUtility", MapRoleCon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MenuTree", nTree);
                cmd.Parameters.AddWithValue("@PARENTID", nParentID);
                cmd.Parameters.AddWithValue("@RoleName", "Super Admin");
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(lvl2);
                //MapRoleCon.Close();
                    //GKSShineBL.BL_GetMapRoleChildDetails(nTree.ToString(), nParentID.ToString(), UID.ToString());
                int d = lvl2.Rows.Count;
                foreach (DataRow dr in lvl2.Rows)
                {
                    child = parent.Nodes.Add(dr[1].ToString());
                    nChildID = Convert.ToInt16(dr[0].ToString());
                    parent.Nodes[0].Tag = nChildID;
                    nIndex++;
                    //child.StateImageIndex = (int)GKBS.Shine.Controls.TriStateTreeView.CheckedState.UnChecked;
                    populateTreeView(child, nChildID);
                }
            }
            catch (Exception ex)
            {
               
            }
        }
        private void cmdMapLoad_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMapRoleName.Text) && !string.IsNullOrEmpty(txtMapServName.Text) && !string.IsNullOrEmpty(cmbMapDBName.Text)
                && !string.IsNullOrEmpty(txtMapUsername.Text) && !string.IsNullOrEmpty(txtMapPassword.Text))
            {
                isMaprole = true;
                LoadMapRole();
                LoadRoleName();
            }
            else
            {
                MessageBox.Show("Header Fields Should Not empty", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMapRole()
        {
            if (isMaprole)
            {
                
                ClearNode();
            }
            DataTable dtParentID = new DataTable(), dtMenuID = new DataTable();
            using (MapRoleCon = new SqlConnection("Data Source='" + txtMapServName.Text.Trim() + "';Initial Catalog='" + cmbMapDBName.Text.Trim() + "';user id='" + txtMapUsername.Text + "';password='" + txtMapPassword.Text + "'"))
            {
                //MapRoleCon.Open();
                SqlCommand cmd = new SqlCommand("UspMapRoleDetails", MapRoleCon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UID", 1);
                cmd.Parameters.AddWithValue("@nMode", 1);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dtParentID);
                SqlCommand cmd1 = new SqlCommand("UspMapRoleDetails", MapRoleCon);
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@UID", 1);
                cmd1.Parameters.AddWithValue("@nMode", 2);
                SqlDataAdapter sda1 = new SqlDataAdapter(cmd1);
                sda1.Fill(dtMenuID);
                //MapRoleCon.Close();
            }
            if (isMaprole)
            {
                for (int MTCount = 0; MTCount < dtMenuID.Rows.Count; MTCount++)
                {
                    nTree = Convert.ToInt32(dtMenuID.Rows[MTCount][0]);
                    TreeNode tnParent = new TreeNode();
                    int nParentID;
                    DataRow[] drMasterMenu = dtParentID.Select("MenuTree=" + nTree);
                    foreach (DataRow dr in drMasterMenu)
                    {
                        nParentID = Convert.ToInt16(dr[0].ToString());
                        if (Convert.ToInt16(dr[2].ToString()) == 0)
                        {
                            tnParent = AddRecords(tnParent, dr, nTree, nParentID);
                            tnParent.StateImageIndex = (int)GKBS.Shine.Controls.TriStateTreeView.CheckedState.UnChecked;
                            populateTreeView(tnParent, nParentID);
                        }
                    }
                }
                ExpendAndCollapseAll();
            }
        }

        private void tapReports_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadRoleName()
        {
            try
            {
                if (!string.IsNullOrEmpty(txtMapRoleName.Text))
                {
                    DataTable dt = new DataTable();
                    using (MapRoleCon = new SqlConnection("Data Source='" + txtMapServName.Text.Trim() + "';Initial Catalog='" + cmbMapDBName.Text.Trim() + "';user id='" + txtMapUsername.Text + "';password='" + txtMapPassword.Text + "'"))
                    {
                        //MapRoleCon.Open();
                        SqlCommand cmd = new SqlCommand("uspGetFnNameUtility", MapRoleCon);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@RoleName", txtMapRoleName.Text.Trim());
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        sda.Fill(dt);
                        //MapRoleCon.Close();
                    }
                     
                    // Check All Nodes For Every Treeview
                    CheckUncheckTreeNode(treeMaster.Nodes, true);
                    CheckUncheckTreeNode(treePurchase.Nodes, true);
                    CheckUncheckTreeNode(treeSales.Nodes, true);
                    CheckUncheckTreeNode(treeInventory.Nodes, true);
                    CheckUncheckTreeNode(treeAccounts.Nodes, true);
                    CheckUncheckTreeNode(treeToolsAndConfig.Nodes, true);
                    CheckUncheckTreeNode(treeViewsAndRep.Nodes, true);
                    CheckUncheckTreeNode(treeReports.Nodes, true);
                    CheckUncheckTreeNode(treeFinReports.Nodes, true);

                    if (dt.Rows.Count != 0)
                    {
                        //txtname.Focus();
                        // This Block Used To All TreeView 
                        // I Write Command Only For Master Treeview
                        // Get Un Mapped Master Menus By Role
                        DataRow[] drMasterMenu = dt.Select("MenuTree=" + 1);
                        if (drMasterMenu.Length > 0)
                        {
                            // Loop Master Menu
                            for (int i = 0; i < drMasterMenu.Length; i++)
                            {
                                // Loop Master TreeView
                                // Toop Level Node (i.e,. Master ManageMent)
                                foreach (TreeNode item in treeMaster.Nodes)
                                {
                                    // Check Top Level Node With DataRow
                                    if (item.Text == drMasterMenu[i][0].ToString())
                                    {
                                        // Uncheck Master Managment If Not Mapped With Particular Role
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        // Send Top level Node To Recursive Method (i.e,. Master Management)
                                        // Because Top Level Node Has Child Nodes
                                        CalculateNodes(item.Nodes, drMasterMenu[i][0].ToString());
                                    }
                                }
                            }

                        }
                        DataRow[] drPurchaseMenu = dt.Select("MenuTree=" + 2);
                        if (drPurchaseMenu.Length > 0)
                        {
                            for (int i = 0; i < drPurchaseMenu.Length; i++)
                            {
                                foreach (TreeNode item in treePurchase.Nodes)
                                {
                                    if (item.Text == drPurchaseMenu[i][0].ToString())
                                    {
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        CalculateNodes(item.Nodes, drPurchaseMenu[i][0].ToString());
                                    }
                                }
                            }
                        }
                        DataRow[] drSalesMenu = dt.Select("MenuTree=" + 3);
                        if (drSalesMenu.Length > 0)
                        {
                            for (int i = 0; i < drSalesMenu.Length; i++)
                            {
                                foreach (TreeNode item in treeSales.Nodes)
                                {
                                    if (item.Text == drSalesMenu[i][0].ToString())
                                    {
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        CalculateNodes(item.Nodes, drSalesMenu[i][0].ToString());
                                    }
                                }
                            }
                        }

                        DataRow[] drInventoryMenu = dt.Select("MenuTree=" + 4);
                        if (drInventoryMenu.Length > 0)
                        {
                            for (int i = 0; i < drInventoryMenu.Length; i++)
                            {
                                foreach (TreeNode item in treeInventory.Nodes)
                                {
                                    if (item.Text == drInventoryMenu[i][0].ToString())
                                    {
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        CalculateNodes(item.Nodes, drInventoryMenu[i][0].ToString());
                                    }
                                }
                            }
                        }

                        DataRow[] drAccountMenu = dt.Select("MenuTree=" + 5);
                        if (drAccountMenu.Length > 0)
                        {
                            for (int i = 0; i < drAccountMenu.Length; i++)
                            {
                                foreach (TreeNode item in treeAccounts.Nodes)
                                {
                                    if (item.Text == drAccountMenu[i][0].ToString())
                                    {
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        CalculateNodes(item.Nodes, drAccountMenu[i][0].ToString());
                                    }
                                }
                            }
                        }
                        DataRow[] drToolsMenu = dt.Select("MenuTree=" + 6);
                        if (drToolsMenu.Length > 0)
                        {
                            for (int i = 0; i < drToolsMenu.Length; i++)
                            {
                                foreach (TreeNode item in treeToolsAndConfig.Nodes)
                                {
                                    if (item.Text == drToolsMenu[i][0].ToString())
                                    {
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        CalculateNodes(item.Nodes, drToolsMenu[i][0].ToString());
                                    }
                                }
                            }
                        }
                        DataRow[] drViewMenu = dt.Select("MenuTree=" + 7);
                        if (drViewMenu.Length > 0)
                        {
                            for (int i = 0; i < drViewMenu.Length; i++)
                            {
                                foreach (TreeNode item in treeViewsAndRep.Nodes)
                                {
                                    if (item.Text == drViewMenu[i][0].ToString())
                                    {
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        CalculateNodes(item.Nodes, drViewMenu[i][0].ToString());
                                    }
                                }
                            }
                        }
                        DataRow[] drReport = dt.Select("MenuTree=" + 11);
                        if (drReport.Length > 0)
                        {
                            for (int i = 0; i < drReport.Length; i++)
                            {
                                foreach (TreeNode item in treeReports.Nodes)
                                {
                                    if (item.Text == drReport[i][0].ToString())
                                    {
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        CalculateNodes(item.Nodes, drReport[i][0].ToString());
                                    }
                                }
                            }
                        }
                        DataRow[] drFinancialReport = dt.Select("MenuTree=" + 12);
                        if (drFinancialReport.Length > 0)
                        {
                            for (int i = 0; i < drFinancialReport.Length; i++)
                            {
                                foreach (TreeNode item in treeFinReports.Nodes)
                                {
                                    if (item.Text == drFinancialReport[i][0].ToString())
                                    {
                                        item.Checked = false;
                                        break;
                                    }
                                    else
                                    {
                                        CalculateNodes(item.Nodes, drFinancialReport[i][0].ToString());
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }
        private void CalculateNodes(TreeNodeCollection nodes, string strRoleName)
        {
            try
            {
                // Loop Child Node For That Parent Node (i.e,. nodes Param)
                // If Param Node Does Not Have Child Means It will No Check In To Loop
                foreach (TreeNode node in nodes)
                {
                    // This Is 
                    if (node.Text == strRoleName)
                    {
                        node.Checked = false;
                        break;
                    }
                    else
                    {
                        CalculateNodes(node.Nodes, strRoleName);
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }
        private void CheckUncheckTreeNode(TreeNodeCollection trNodeCollection, bool isCheck)
        {
            try
            {
                foreach (TreeNode trNode in trNodeCollection)
                {
                    trNode.Checked = isCheck;
                    // If Node Have Child Node Means Call Recursive
                    if (trNode.Nodes.Count > 0)
                        CheckUncheckTreeNode(trNode.Nodes, isCheck);
                }
            }
            catch (Exception ex)
            {
                
            }
        }
        private void chkExpandAll_Click(object sender, EventArgs e)
        {
            ExpendAndCollapseAll();
        }
        private void ExpendAndCollapseAll()
        {
            try
            {
                if (chkExpandAll.Checked == true)
                {
                    treeMaster.ExpandAll();
                    if (treeMaster.Nodes.Count > 0)
                    {
                        this.treeMaster.SelectedNode = this.treeMaster.Nodes[0];
                    }
                    treePurchase.ExpandAll();
                    if (treePurchase.Nodes.Count > 0)
                    {
                        this.treePurchase.SelectedNode = this.treePurchase.Nodes[0];
                    }
                    treeSales.ExpandAll();
                    if (treeSales.Nodes.Count > 0)
                    {
                        this.treeSales.SelectedNode = this.treeSales.Nodes[0];
                    }
                    treeInventory.ExpandAll();
                    if (treeInventory.Nodes.Count > 0)
                    {
                        this.treeInventory.SelectedNode = this.treeInventory.Nodes[0];
                    }
                    treeAccounts.ExpandAll();
                    if (treeAccounts.Nodes.Count > 0)
                    {
                        this.treeAccounts.SelectedNode = this.treeAccounts.Nodes[0];
                    }
                    treeToolsAndConfig.ExpandAll();
                    if (treeToolsAndConfig.Nodes.Count > 0)
                    {
                        this.treeToolsAndConfig.SelectedNode = this.treeToolsAndConfig.Nodes[0];
                    }
                    treeViewsAndRep.ExpandAll();
                    if (treeViewsAndRep.Nodes.Count > 0)
                    {
                        this.treeViewsAndRep.SelectedNode = this.treeViewsAndRep.Nodes[0];
                    }
                    treeReports.ExpandAll();
                    if (treeReports.Nodes.Count > 0)
                    {
                        this.treeReports.SelectedNode = this.treeReports.Nodes[0];
                    }
                    treeFinReports.ExpandAll();
                    if (treeFinReports.Nodes.Count > 0)
                    {
                        this.treeFinReports.SelectedNode = this.treeFinReports.Nodes[0];
                    }

                }
                else
                {
                    treeMaster.CollapseAll();
                    treePurchase.CollapseAll();
                    treeSales.CollapseAll();
                    treeInventory.CollapseAll();
                    treeAccounts.CollapseAll();
                    treeToolsAndConfig.CollapseAll();
                    treeViewsAndRep.CollapseAll();
                    treeReports.CollapseAll();
                    treeFinReports.CollapseAll();
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            isMaprole = true;
            ClearNode();
            txtMapRoleName.Clear();
            txtMapRoleName.Focus();
            ClearForm(pnlGeneralSettings);
            
        }
        private int Notes(TreeNodeCollection nodes)
        {
            try
            {
                foreach (TreeNode node in nodes)
                {
                    if (node.StateImageIndex == 1 || node.StateImageIndex == 2)
                    {
                        nMasterCount += 1;
                        Notes(node.Nodes);
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
            return nMasterCount;
        }
        int nMasterCount = 0;
        private void cmdMapSave_Click(object sender, EventArgs e)
        {
            nMasterCount = 0;
            ErrorSet.Clear();
            try
            {
                if (pnlMapRole.Visible)
                {
                    MapRoleSave();
                }
                else if (pnlGeneralSettings.Visible)
                {
                    if (!string.IsNullOrEmpty(txtGenSetServerName.Text) && !string.IsNullOrEmpty(txtGenSetUserName.Text) &&
                            !string.IsNullOrEmpty(txtGenSetPwd.Text) && !string.IsNullOrEmpty(cmbGenSetDBNames.Text)
                        && DialogResult.Yes == MessageBox.Show("Do You Want to Save ?","General Settings",MessageBoxButtons.YesNo,MessageBoxIcon.Question))
                    {
                        DataTable dtGenSetSave = new DataTable();
                        int nRoundOff = rdoNearest.Checked ? 1 : rdoLowest.Checked ? 2 : rdoHighest.Checked ? 3 : 0;
                        int BarcodeYesNoGRN = rdoBarcodeGRNYes.Checked ? 1 : rdoBarcodeGRNNo.Checked ? 0 : 0;
                        int StockOnlyProdYesNo = rbStockOnlyYes.Checked ? 1 : rbStockOnlyNo.Checked ? 0 : 0;

                        MapRoleCon = new SqlConnection("Data Source='" + txtGenSetServerName.Text.Trim() + "';Initial Catalog='" + cmbGenSetDBNames.Text.Trim() + "';user id='" + txtGenSetUserName.Text + "';password='" + txtGenSetPwd.Text + "'");
                        SqlCommand nkcmd = new SqlCommand("uspSaveUtilityGenSetting", MapRoleCon);
                        nkcmd.CommandType = CommandType.StoredProcedure;
                        nkcmd.Parameters.AddWithValue("@nRoundOff", nRoundOff);
                        nkcmd.Parameters.AddWithValue("@BarcodeYesNoGRN", BarcodeYesNoGRN);
                        nkcmd.Parameters.AddWithValue("@StockOnlyProdYesNo", StockOnlyProdYesNo);
                        nkcmd.Parameters.AddWithValue("@BillOpen", chkBill.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@AllowNegativeBal",  chkAllowNegativeBal.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@InExPrice",  chkInExPrice.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@CustOSPopup",  chkCustOSPopup.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@BillRoundOffCalculate",  chkBillROffCalculate.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@BillRoundOffEnable",  chkBillROffEnable.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@SalesRoundCalcEnable",  chkSalesRoundOffCalc.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@SalesRoundOffEnable",  chkSalesRoundEnable.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@QuotationScheme",  chkSchminQutation.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@FilterAllSalesMan",  chkAllSalesMan.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@RefNoGRNandBill",  chkRefNoBillGRN.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@RefNoINVOICE",  chkRefNoInvoice.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@RepackValidate",  chkRepackValidate.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@InvoiceProdDiscGreater",  chkInvoiceProdDisc.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@ReturnProdDiscGreater",  chkReturnProdDisc.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@InvoiceAddnlDiscGreater",  chkInvoiceAddnlDisc.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@ReturnAddnlDiscGreater",  chkReturnAddnlDisc.Checked ? 1 : 0);
                        nkcmd.Parameters.AddWithValue("@CCCommissionPern", txtcccom.Text);
                        nkcmd.Parameters.AddWithValue("@CustPerPointAmount", txtPerPointAmount.Text);
                        nkcmd.Parameters.AddWithValue("@WriteOff", txtWrightOff.Text);
                        nkcmd.Parameters.AddWithValue("@CustTrackAmount", txtTrackAmount.Text);
                        nkcmd.Parameters.AddWithValue("@SMTPHostName", txtSMTPHostName.Text);
                        nkcmd.Parameters.AddWithValue("@AdminPassword", Encrypt(txtGenEmailPwd.Text));
                        nkcmd.Parameters.AddWithValue("@UserId", txtUserid.Text);
                        nkcmd.Parameters.AddWithValue("@CustTrackPoint", txtTrackPoint.Text);
                        nkcmd.Parameters.AddWithValue("@RoundOffAmount", txtRoundOffAmount.Text);
                        nkcmd.Parameters.AddWithValue("@ShotExpiry", txtShotExpiry.Text);
                        nkcmd.Parameters.AddWithValue("@AllowChequeDaysColl", nudAllowDaysColl.Value);
                        nkcmd.Parameters.AddWithValue("@AutoClearingCheque", NudAutoclear.Value);
                        nkcmd.Parameters.AddWithValue("@BackUpRemainder", NudBackUpremainder.Value );
                        nkcmd.Parameters.AddWithValue("@AutoBKDelete", nudAutoBKDelete.Value );
                        nkcmd.Parameters.AddWithValue("@DashBoardAutoUpdate", cmbDashBoardAutoUpdate.Text);
                        nkcmd.Parameters.AddWithValue("@RemainPostCheque", cmbRemainPostCheque.Text);
                        nkcmd.Parameters.AddWithValue("@cmbExpiryDays", cmbExpiryDays.Text );
                        nkcmd.Parameters.AddWithValue("@DecimalDigits", cmbDecimaldigit.Text);
                        nkcmd.Parameters.AddWithValue("@QtyDigits", cmbQtyDigits.Text);
                        nkcmd.Parameters.AddWithValue("@ChangeCase", cmbChangeCase.SelectedIndex);
                        nkcmd.Parameters.AddWithValue("@Trigger", chkTrigger.Checked ? 1 : 0);
                        SqlDataAdapter nksda = new SqlDataAdapter(nkcmd);
                        nksda.Fill(dtGenSetSave);
                        MessageBox.Show("Saved SuccessFully");
                    }
                }
                
            }
            catch (Exception ex)
            {
                
            }
        }

        private void MapRoleSave()
        {
            bool blrole = true;
            // Atleast One Node Has Been Checked
            if (Notes(treeMaster.Nodes) > 0 | Notes(treePurchase.Nodes) > 0 | Notes(treeSales.Nodes) > 0 | Notes(treeInventory.Nodes) > 0
                | Notes(treeAccounts.Nodes) > 0 | Notes(treeToolsAndConfig.Nodes) > 0 | Notes(treeViewsAndRep.Nodes) > 0 | Notes(treeReports.Nodes) > 0
                | Notes(treeFinReports.Nodes) > 0)
            {
                if (blrole == true)
                {
                    blrole = true;
                }
            }
            else
            {
                MessageBox.Show("You should check atleast one item");
                blrole = false;
            }
            if (!string.IsNullOrEmpty(txtMapRoleName.Text))
            {
                blrole = true;
            }
            else
            {
                blrole = false;
                MessageBox.Show("Select From List");
                txtMapRoleName.Clear();
                txtMapRoleName.Select();
                // txtname.BackColor = GKSShineBL.BL_SetErrorColor();
                ErrorSet.SetError(txtMapRoleName, "Select From List");
            }
            if (blrole == true)
            {
                if (nMasterCount != 0)
                {
                    nChildNum = 1;
                    SaveMapRole();
                    //DELETE All Rows In tblMapRole Where tblMastMenu Table Permission = 0
                    //Because Permission =0 Means That Not Available To Any Role    
                    DataTable dtParentID = new DataTable(), dtMenuID = new DataTable();
                    using (MapRoleCon = new SqlConnection("Data Source='" + txtMapServName.Text.Trim() + "';Initial Catalog='" + cmbMapDBName.Text.Trim() + "';user id='" + txtMapUsername.Text + "';password='" + txtMapPassword.Text + "'"))
                    {
                        //MapRoleCon.Open();
                        SqlCommand cmd = new SqlCommand("uspDelRoleFn", MapRoleCon);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        sda.Fill(dtParentID);
                        //MapRoleCon.Close();
                    }
                    MessageBox.Show("Saved Successfully");
                }
            }
        }
        private void SaveMapRole()
        {
            try
            {
                if (txtMapRoleName.Text != string.Empty)
                {
                    if (DialogResult.Yes == MessageBox.Show("Do You Want to Save?",this.Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question))
                    {
                        CheckedNodes(treeMaster.Nodes);
                        CheckedNodes(treePurchase.Nodes);
                        CheckedNodes(treeSales.Nodes);
                        CheckedNodes(treeInventory.Nodes);
                        CheckedNodes(treeAccounts.Nodes);
                        CheckedNodes(treeToolsAndConfig.Nodes);
                        CheckedNodes(treeViewsAndRep.Nodes);
                        CheckedNodes(treeReports.Nodes);
                        CheckedNodes(treeFinReports.Nodes);
                        blColorCheck = false;
                        isMaprole = false;
                        LoadMapRole();
                        blColorCheck = true;
                        //txtMapRoleName.Clear();
                        //txtMapRoleName.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Select From List");
                    txtMapRoleName.Clear();
                    txtMapRoleName.Select();
                    ErrorSet.SetError(txtMapRoleName, "Select From List");
                }
            }
            catch (Exception ex)
            {
                
            }
        }
        private void CheckedNodes(TreeNodeCollection nodes)
        {
            try
            {
                foreach (TreeNode node in nodes)
                {
                    if (node.StateImageIndex == 1 || node.StateImageIndex == 2)
                    {

                        //GKSShineBL.BL_ManageMapRoleFunction(txtname.Tag, node.Text, UID, nChildNum);
                        DataTable dtParentID = new DataTable(), dtMenuID = new DataTable();
                        using (MapRoleCon = new SqlConnection("Data Source='" + txtMapServName.Text.Trim() + "';Initial Catalog='" + cmbMapDBName.Text.Trim() + "';user id='" + txtMapUsername.Text + "';password='" + txtMapPassword.Text + "'"))
                        {
                            //MapRoleCon.Open();
                            SqlCommand cmd = new SqlCommand("UspUtilityMapRoleSave", MapRoleCon);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@RoleName", txtMapRoleName.Text.Trim());
                            cmd.Parameters.AddWithValue("@PermissionName", node.Text);
                            cmd.Parameters.AddWithValue("@UID", 1);
                            cmd.Parameters.AddWithValue("@Index", nChildNum);
                            SqlDataAdapter sda = new SqlDataAdapter(cmd);
                            sda.Fill(dtParentID);
                            //MapRoleCon.Close();
                        }
                        nChildNum++;
                        CheckedNodes(node.Nodes);
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        private void txtMapRoleName_Enter(object sender, EventArgs e)
        {
            ctrlLastFocus = this.ActiveControl;
        }

        private void chkMapSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMapSelectAll.Checked == true)
            {
                SelectAllNode(true);
            }
            else
            {
                SelectAllNode(false);
            }
        }
        private void SelectAllNode(bool bCheck)
        {
            try
            {
                if (treeAccounts.GetNodeCount(true) != 0)
                {
                    treeAccounts.Nodes[0].Checked = bCheck;
                }
                if (treeMaster.GetNodeCount(true) != 0)
                {
                    treeMaster.Nodes[0].Checked = bCheck;
                }
                if (treePurchase.GetNodeCount(true) != 0)
                {
                    treePurchase.Nodes[0].Checked = bCheck;
                }
                if (treeSales.GetNodeCount(true) != 0)
                {
                    treeSales.Nodes[0].Checked = bCheck;
                }
                if (treeInventory.GetNodeCount(true) != 0)
                {
                    treeInventory.Nodes[0].Checked = bCheck;
                }
                if (treeToolsAndConfig.GetNodeCount(true) != 0)
                {
                    treeToolsAndConfig.Nodes[0].Checked = bCheck;
                }
                if (treeViewsAndRep.GetNodeCount(true) != 0)
                {
                    treeViewsAndRep.Nodes[0].Checked = bCheck;
                }
                if (treeReports.GetNodeCount(true) != 0)
                {
                    treeReports.Nodes[0].Checked = bCheck;
                }
                if (treeFinReports.GetNodeCount(true) != 0)
                {
                    treeFinReports.Nodes[0].Checked = bCheck;
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        private void txtGenSetServerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void cmdGenSetConnect_Click(object sender, EventArgs e)
        {
            GenSetDBconnect();
        }
        public void GenSetDBconnect()
        {
            try
            {
                if (!string.IsNullOrEmpty(txtGenSetServerName.Text) && !string.IsNullOrEmpty(txtGenSetUserName.Text) &&
                    !string.IsNullOrEmpty(txtGenSetPwd.Text))
                {


                    SqlConnectionStringBuilder con = new SqlConnectionStringBuilder();
                    con.DataSource = txtGenSetServerName.Text.Trim();
                    con.UserID = txtGenSetUserName.Text.Trim();
                    con.Password = txtGenSetPwd.Text.Trim();
                    SqlConnection Conn = new SqlConnection(con.ToString());
                    Conn.Open();
                    if (Conn.State == ConnectionState.Open)
                    {
                        //cmbGenSetDBNames.Items.Clear();
                        SqlCommand Cmd = new SqlCommand("Select name From sys.databases order by name", Conn);
                        SqlDataAdapter DtAd = new SqlDataAdapter(Cmd);
                        DataTable Dt = new DataTable();
                        DtAd.Fill(Dt);
                        Conn.Close();

                        if (Dt.Rows.Count > 0)
                        {
                            cmbGenSetDBNames.DataSource = Dt;
                            cmbGenSetDBNames.DisplayMember = Dt.Columns[0].ColumnName;
                            cmbGenSetDBNames.SelectedIndex = -1;
                            MessageBox.Show("connected successfully", this.Text);
                            cmbGenSetDBNames.Focus();
                        }
                        else
                        {
                            cmbGenSetDBNames.DataSource = null;
                        }
                        //cmbMapDBName.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Login Details fields should not empty");
                }
            }
            catch
            {
                //throw;
            }
        }

        private void cmdGenSetReset_Click(object sender, EventArgs e)
        {
            ClearForm(pnlGeneralSettings);
            txtGenSetServerName.Select();
        }

        private void cmdGenSetLoad_Click(object sender, EventArgs e)
        {
            try
            {
                ErrorSet.Clear();
                if (!string.IsNullOrEmpty(cmbGenSetDBNames.Text))
                {
                    DataTable dtGenSet = new DataTable();
                    MapRoleCon = new SqlConnection("Data Source='" + txtGenSetServerName.Text.Trim() + "';Initial Catalog='" + cmbGenSetDBNames.Text.Trim() + "';user id='" + txtGenSetUserName.Text + "';password='" + txtGenSetPwd.Text + "'");
                    SqlCommand Gencmd = new SqlCommand("uspApplicationConfigValue", MapRoleCon);
                    Gencmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter sda = new SqlDataAdapter(Gencmd);
                    sda.Fill(dtGenSet);
                    if (dtGenSet.Rows.Count == 1)
                    {
                        //Round Off Type
                        int nRoundOff = Convert.ToInt32(dtGenSet.Rows[0]["RoundOffType"]);
                        if (nRoundOff == 1)
                        {
                            rdoNearest.Focus();
                            rdoNearest.Select();
                            rdoNearest.Checked = true;
                        }
                        if (nRoundOff == 2)
                        {
                            rdoLowest.Focus();
                            rdoLowest.Select();
                            rdoLowest.Checked = true;
                        }
                        if (nRoundOff == 3)
                        {
                            rdoHighest.Focus();
                            rdoHighest.Select();
                            rdoHighest.Checked = true;
                        }
                        int BarcodeYesNoGRN = Convert.ToInt32(dtGenSet.Rows[0]["BarcodeYesNoGRN"]);
                        if (BarcodeYesNoGRN == 1)
                        {
                            rdoBarcodeGRNYes.Checked = true;
                        }
                        else
                        {
                            rdoBarcodeGRNNo.Checked = true;
                        }
                        int StockOnlyProdYesNo = Convert.ToInt32(dtGenSet.Rows[0]["StockOnlyProdYesNo"]);
                        if (StockOnlyProdYesNo == 1)
                        {
                            rbStockOnlyYes.Checked = true;
                        }
                        else
                        {
                            rbStockOnlyNo.Checked = true;
                        }

                        chkBill.Checked = Convert.ToInt32(dtGenSet.Rows[0]["BillOpen"]) == 1 ? true : false;
                        chkAllowNegativeBal.Checked = Convert.ToInt32(dtGenSet.Rows[0]["AllowNegativeBal"]) == 1 ? true : false;
                        chkInExPrice.Checked = Convert.ToInt32(dtGenSet.Rows[0]["InExPrice"]) == 1 ? true : false;
                        chkCustOSPopup.Checked = Convert.ToInt32(dtGenSet.Rows[0]["CustOSPopup"]) == 1 ? true : false;
                        chkBillROffCalculate.Checked = Convert.ToInt32(dtGenSet.Rows[0]["BillRoundOffCalculate"]) == 1 ? true : false;
                        chkBillROffEnable.Checked = Convert.ToInt32(dtGenSet.Rows[0]["BillRoundOffEnable"]) == 1 ? true : false;
                        chkSalesRoundOffCalc.Checked = Convert.ToInt32(dtGenSet.Rows[0]["SalesRoundCalcEnable"]) == 1 ? true : false;
                        chkSalesRoundEnable.Checked = Convert.ToInt32(dtGenSet.Rows[0]["SalesRoundOffEnable"]) == 1 ? true : false;
                        chkSchminQutation.Checked = Convert.ToInt32(dtGenSet.Rows[0]["QuotationScheme"]) == 1 ? true : false;
                        chkAllSalesMan.Checked = Convert.ToInt32(dtGenSet.Rows[0]["FilterAllSalesMan"]) == 1 ? true : false;
                        chkRefNoBillGRN.Checked = Convert.ToInt32(dtGenSet.Rows[0]["RefNoGRNandBill"]) == 1 ? true : false;
                        chkRefNoInvoice.Checked = Convert.ToInt32(dtGenSet.Rows[0]["RefNoINVOICE"]) == 1 ? true : false;
                        chkRepackValidate.Checked = Convert.ToInt32(dtGenSet.Rows[0]["RepackValidate"]) == 1 ? true : false;
                        chkInvoiceProdDisc.Checked = Convert.ToInt32(dtGenSet.Rows[0]["InvoiceProdDiscGreater"]) == 1 ? true : false;
                        chkReturnProdDisc.Checked = Convert.ToInt32(dtGenSet.Rows[0]["ReturnProdDiscGreater"]) == 1 ? true : false;
                        chkInvoiceAddnlDisc.Checked = Convert.ToInt32(dtGenSet.Rows[0]["InvoiceAddnlDiscGreater"]) == 1 ? true : false;
                        chkReturnAddnlDisc.Checked = Convert.ToInt32(dtGenSet.Rows[0]["ReturnAddnlDiscGreater"]) == 1 ? true : false;
                        chkTrigger.Checked = Convert.ToInt32(dtGenSet.Rows[0]["Trigger"]) == 1 ? true : false;

                        txtcccom.Text = dtGenSet.Rows[0]["CCCommissionPern"].ToString();
                        txtPerPointAmount.Text = dtGenSet.Rows[0]["CustPerPointAmount"].ToString();
                        txtWrightOff.Text = dtGenSet.Rows[0]["WriteOff"].ToString();
                        txtTrackAmount.Text = dtGenSet.Rows[0]["CustTrackAmount"].ToString();
                        txtSMTPHostName.Text = dtGenSet.Rows[0]["SMTPHostName"].ToString();
                        txtGenEmailPwd.Text = Decrypt(dtGenSet.Rows[0]["AdminPassword"].ToString());
                        txtUserid.Text = dtGenSet.Rows[0]["UserId"].ToString();
                        txtTrackPoint.Text = dtGenSet.Rows[0]["CustTrackPoint"].ToString();
                        txtRoundOffAmount.Text = dtGenSet.Rows[0]["RoundOffAmount"].ToString();
                        txtShotExpiry.Text = dtGenSet.Rows[0]["ShotExpiry"].ToString();

                        nudAllowDaysColl.Value = Convert.ToInt32(dtGenSet.Rows[0]["AllowChequeDaysColl"]);
                        NudAutoclear.Value = Convert.ToInt32(dtGenSet.Rows[0]["AutoClearingCheque"]);
                        NudBackUpremainder.Value = Convert.ToInt32(dtGenSet.Rows[0]["BackUpRemainder"]);
                        nudAutoBKDelete.Value = Convert.ToInt32(dtGenSet.Rows[0]["AutoBKDelete"]);

                        cmbDashBoardAutoUpdate.Text = dtGenSet.Rows[0]["DashBoardAutoUpdate"].ToString();
                        cmbRemainPostCheque.Text = dtGenSet.Rows[0]["RemainPostCheque"].ToString();
                        cmbExpiryDays.Text = dtGenSet.Rows[0]["cmbExpiryDays"].ToString();
                        cmbDecimaldigit.Text = dtGenSet.Rows[0]["DecimalDigits"].ToString();
                        cmbQtyDigits.Text = dtGenSet.Rows[0]["QtyDigits"].ToString();
                        cmbChangeCase.SelectedIndex = Convert.ToInt32(dtGenSet.Rows[0]["ChangeCase"]);
                    }
                }
                else
                {
                    ErrorSet.SetError(cmbGenSetDBNames, "Select Any One DataBase");
                    cmbGenSetDBNames.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }
        }

        private void cmdShrinkDB_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGenSetServerName.Text) && !string.IsNullOrEmpty(txtGenSetUserName.Text) &&
                            !string.IsNullOrEmpty(txtGenSetPwd.Text) && !string.IsNullOrEmpty(cmbGenSetDBNames.Text))
            {
                DataTable dts = new DataTable();
                MapRoleCon = new SqlConnection("Data Source='" + txtGenSetServerName.Text.Trim() + "';Initial Catalog='" + cmbGenSetDBNames.Text.Trim() + "';user id='" + txtGenSetUserName.Text + "';password='" + txtGenSetPwd.Text + "'");
                SqlCommand nkcmd = new SqlCommand("uspShrinkDataBase", MapRoleCon);
                nkcmd.CommandType = CommandType.StoredProcedure;
                nkcmd.Parameters.AddWithValue("@DBName", cmbGenSetDBNames.Text);
                SqlDataAdapter sa = new SqlDataAdapter(nkcmd);
                sa.Fill(dts);
                MessageBox.Show("DataBase Shirnked Successfully");
            }
        }

        private void chkTrigger_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void chkTrigger_Click(object sender, EventArgs e)
        {
            if (chkTrigger.Checked)
            {
                txtUserid.Enabled = true;
                txtGenEmailPwd.Enabled = true;
                txtSMTPHostName.Enabled = true;
            }
            else
            {
                txtUserid.Text = null;
                txtGenEmailPwd.Text = null;
                txtSMTPHostName.Text = null;
                txtUserid.Enabled = false;
                txtGenEmailPwd.Enabled = false;
                txtSMTPHostName.Enabled = false;
            }
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdActiveDeactive_Click(object sender, EventArgs e)
        {
            txtAcDcPassword.Clear();
            gbAcDc.Visible = true;
            ActivePermission = true;
            txtAcDcPassword.Focus();
        }

        private void cmdAcDcLoad_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtLoadIPA.Text))
            {
                if (txtAcDcPassword.Text == Passwords.ActivateSystem)
                {
                    LoadSystemInfo();
                    gbAcDc.Visible = false;
                    ActivePermission = false;
                    
                }
                else
                {
                    MessageBox.Show("Invalid Password");
                    txtAcDcPassword.Focus();
                }
            }
            else
            {
                MessageBox.Show("Enter IP Address");
            }
        }

        private void cmdBackUp_Click(object sender, EventArgs e)
        {
            ErrorSet.Clear();
            if (!string.IsNullOrEmpty(txtServerName.Text.Trim()) && !string.IsNullOrEmpty(txtusername.Text.Trim()) && !string.IsNullOrEmpty(txtPassword.Text.Trim()) &&
                !string.IsNullOrEmpty(txtServerName.Text.Trim()) && !string.IsNullOrEmpty(cmbDB.Text.Trim()))
            {
                DialogResult DR = MessageBox.Show("Do You Want BackUp?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (DR == DialogResult.Yes)
                {
                    SqlConnectionStringBuilder cons = new SqlConnectionStringBuilder();
                    cons.DataSource = txtServerName.Text.Trim();
                    cons.UserID = txtusername.Text.Trim();
                    cons.Password = txtPassword.Text.Trim();
                    cons.InitialCatalog = cmbDB.Text.Trim();
                    string WebConn = @"Data Source = " + txtServerName.Text.Trim() + ";Initial Catalog =" + cmbDB.Text.Trim() + ";User ID = " + txtusername.Text.Trim() + ";Password = " + txtPassword.Text.Trim() + "";

                    SqlConnection Conn = new SqlConnection(cons.ToString());
                    Conn.Open();
                    if (Conn.State == ConnectionState.Open)
                    {
                        DataTable dt = new DataTable();
                        SqlCommand cmdgetdate = new SqlCommand("select REPLACE(CONVERT(NVARCHAR,GETDATE(),112)+''+CONVERT(NVARCHAR,GETDATE(),114),':','')", Conn);
                        cmdgetdate.CommandType = CommandType.Text;
                        SqlDataAdapter sdate = new SqlDataAdapter(cmdgetdate);
                        sdate.Fill(dt);
                        string Path = Application.StartupPath + "\\BACKUP FILES";//@"D:\Program Files (x86)\Shine"
                        //string Path = @"D:\Program Files (x86)\Shine" + "\\BACKUP FILES";//@"D:\Program Files (x86)\Shine" 

                        DirectoryInfo Dif = new DirectoryInfo(Path);
                        if (!Dif.Exists) Dif.Create();
                        Path += "\\BK_" + cmbDB.Text.Trim() + "_" + dt.Rows[0][0].ToString() + ".BAK";
                        string strcmd = "DECLARE @DBName NVARCHAR(255)=(SELECT DB_NAME()) BACKUP DATABASE @DBName TO DISK ='" + Path + "'  SELECT DB_NAME()";
                        SqlCommand cmd = new SqlCommand(strcmd, Conn);
                        cmd.CommandType = CommandType.Text;
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        sda.Fill(dt);
                        Conn.Close();
                        MessageBox.Show("Back Up Database Successfully", "BackUp DB", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(txtServerName.Text.Trim()))
                {
                    ErrorSet.SetError(txtServerName, "Enter Server Name");
                }
                else if (string.IsNullOrEmpty(txtusername.Text.Trim()))
                {
                    ErrorSet.SetError(txtusername, "Enter User Name");
                }
                else if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
                {
                    ErrorSet.SetError(txtPassword, "Enter Password");
                }
                else if (string.IsNullOrEmpty(cmbDB.Text.Trim()))
                {
                    ErrorSet.SetError(cmbDB, "Select DB");
                }
            }
        }

        private void cmdRestore_Click(object sender, EventArgs e)
        {
            try
            {
                ErrorSet.Clear();
                if (!string.IsNullOrEmpty(txtServerName.Text.Trim()) && !string.IsNullOrEmpty(txtusername.Text.Trim()) && !string.IsNullOrEmpty(txtPassword.Text.Trim()) &&
                    !string.IsNullOrEmpty(txtServerName.Text.Trim()) && !string.IsNullOrEmpty(cmbDB.Text.Trim()) && !string.IsNullOrEmpty(lblBKFileName.Text.Trim()))
                {
                    DialogResult DR = MessageBox.Show("Do You Want Restore?", this.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (DR == DialogResult.Yes)
                    {
                        string strDBName = cmbDB.Text.Trim();
                        SqlConnectionStringBuilder cons = new SqlConnectionStringBuilder();
                        cons.DataSource = txtServerName.Text.Trim();
                        cons.UserID = txtusername.Text.Trim();
                        cons.Password = txtPassword.Text.Trim();
                        SqlConnection Conn = new SqlConnection(cons.ToString());
                        Conn.Open();
                        SqlCommand cmd1 = new SqlCommand("ALTER DATABASE  [" + strDBName + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE", Conn);
                        //this Command Used for Database Change Multiple User 
                        SqlCommand cmd2 = new SqlCommand("ALTER DATABASE  [" + strDBName + "] SET MULTI_USER", Conn);
                        //this Command Used fo Restore Database 
                        SqlCommand cmdBackUp = new SqlCommand("RESTORE DATABASE [" + strDBName + "] FROM DISK ='" + lblBKFileName.Text.Trim() + "' WITH REPLACE", Conn);
                        cmdBackUp.CommandTimeout = 0;
                        cmd1.ExecuteNonQuery();
                        cmdBackUp.ExecuteNonQuery();
                        cmd2.ExecuteNonQuery();
                        Conn.Close();
                        //Show Acknowledgement
                        MessageBox.Show("Restore  Database " + strDBName + " successfully ", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblBKFileName.Text = "";
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(txtServerName.Text.Trim()))
                    {
                        ErrorSet.SetError(txtServerName, "Enter Server Name");
                    }
                    else if (string.IsNullOrEmpty(txtusername.Text.Trim()))
                    {
                        ErrorSet.SetError(txtusername, "Enter User Name");
                    }
                    else if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
                    {
                        ErrorSet.SetError(txtPassword, "Enter Password");
                    }
                    else if (string.IsNullOrEmpty(cmbDB.Text.Trim()))
                    {
                        ErrorSet.SetError(cmbDB, "Select DB");
                    }
                    else if (string.IsNullOrEmpty(lblBKFileName.Text.Trim()))
                    {
                        ErrorSet.SetError(cmdBrowseRestore, "Browse DB to Restore");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cmdBrowseRestore_Click(object sender, EventArgs e)
        {
            //Get Back Up file Path
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "BackUp Files (.bak)|*.bak";
            openFileDialog1.FilterIndex = 1;
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                lblBKFileName.Text = openFileDialog1.FileName;
            }
        }

        private void cmdAcDcClose_Click(object sender, EventArgs e)
        {
            gbAcDc.Visible = false;
            ActivePermission = false;
        }

        private void dgvClientInfoLoad_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if ((dgvClientInfoLoad.CurrentCell.ReadOnly) && (dgvClientInfoLoad.CurrentCell.ColumnIndex == dgvClientInfoLoad.Columns.Count - 1)) //De-Activate
            {
                try
                {
                    int Out;
                    if (InternetGetConnectedState(out Out, 0) == true)
                    {

                        if (!string.IsNullOrEmpty(txtLoadIPA.Text))
                        {
                            string url = string.Format("http://{0}/Customer_AMC/Service1.asmx", txtLoadIPA.Text.Trim());
                            Ping myPing = new Ping();
                            String host = "www.google.co.in";
                            byte[] buffer = new byte[32];
                            int timeout = 1000;
                            PingOptions pingOptions = new PingOptions();
                            PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                            if (reply.Status == IPStatus.Success)
                            {
                                string Ident = Convert.ToString(dgvClientInfoLoad.CurrentRow.Cells["Ident"].Value);
                                object rtnKeyValue = new object();
                                DataTable dt = new DataTable();

                                object[] arr = new object[2] { 6, Ident };
                                rtnKeyValue = CallWebService(url, "Service1", "ActivateDeActivate", arr);
                                if (rtnKeyValue != null)
                                {
                                    ActivePermission = true;
                                    LoadSystemInfo();
                                    ActivePermission = false;
                                    MessageBox.Show(Convert.ToString(rtnKeyValue) + " De-Activate Successfully", "Activation System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Connection doesn't exists");
                    }
                }
                catch (PingException)
                {
                    MessageBox.Show("Connection doesn't exists");
                }
            }
            if ((dgvClientInfoLoad.CurrentCell.ReadOnly) && (dgvClientInfoLoad.CurrentCell.ColumnIndex == dgvClientInfoLoad.Columns.Count - 2)) // Activate
            {
                try
                {
                    int Out;
                    if (InternetGetConnectedState(out Out, 0) == true)
                    {

                        if (!string.IsNullOrEmpty(txtLoadIPA.Text))
                        {
                            string url = string.Format("http://{0}/Customer_AMC/Service1.asmx", txtLoadIPA.Text.Trim());
                            Ping myPing = new Ping();
                            String host = "www.google.co.in";
                            byte[] buffer = new byte[32];
                            int timeout = 1000;
                            PingOptions pingOptions = new PingOptions();
                            PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                            if (reply.Status == IPStatus.Success)
                            {
                                string ident = Convert.ToString(dgvClientInfoLoad.CurrentRow.Cells["Ident"].Value);
                                object rtnKeyValue = new object();
                                DataTable dt = new DataTable();

                                object[] arr = new object[2] { 5, ident };
                                rtnKeyValue = CallWebService(url, "Service1", "ActivateDeActivate", arr);
                                if (rtnKeyValue != null)
                                {
                                    ActivePermission = true;
                                    LoadSystemInfo();
                                    ActivePermission = false;
                                    MessageBox.Show(Convert.ToString(rtnKeyValue) + " Activated Successfully", "Activation System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Connection doesn't exists");
                    }
                }
                catch (PingException)
                {
                    MessageBox.Show("Connection doesn't exists");
                }
            }
        }
    }
}
