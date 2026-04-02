using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
namespace EncryptAndDecrypt
{
    partial class frmEncriptAndDecript
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEncriptAndDecript));
            this.ErrorSet = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlDB = new System.Windows.Forms.Panel();
            this.lstvAuto = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cmdBrowseRestore = new System.Windows.Forms.Button();
            this.lblBKFileName = new System.Windows.Forms.Label();
            this.cmdBackUp = new System.Windows.Forms.Button();
            this.cmdRestore = new System.Windows.Forms.Button();
            this.cmdExecute = new System.Windows.Forms.Button();
            this.txtQueryEditor = new System.Windows.Forms.RichTextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtServerName = new System.Windows.Forms.TextBox();
            this.cmdreset = new System.Windows.Forms.Button();
            this.cmdconnect = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblpassword = new System.Windows.Forms.Label();
            this.txtusername = new System.Windows.Forms.TextBox();
            this.lblusername = new System.Windows.Forms.Label();
            this.lblselectserver = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tcView = new System.Windows.Forms.TabPage();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.tcQuery = new System.Windows.Forms.TabPage();
            this.dgvViewDetail = new System.Windows.Forms.DataGridView();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtTSP = new System.Windows.Forms.TextBox();
            this.chksp = new System.Windows.Forms.CheckBox();
            this.chkTables = new System.Windows.Forms.CheckBox();
            this.cmdview = new System.Windows.Forms.Button();
            this.cmbDB = new System.Windows.Forms.ComboBox();
            this.lbldatabase = new System.Windows.Forms.Label();
            this.pnlcmd = new System.Windows.Forms.Panel();
            this.cmdActiveDeactive = new System.Windows.Forms.Button();
            this.cmdClose = new System.Windows.Forms.Button();
            this.cmdMapClear = new System.Windows.Forms.Button();
            this.cmdMapSave = new System.Windows.Forms.Button();
            this.cmdBack = new System.Windows.Forms.Button();
            this.gbED = new System.Windows.Forms.GroupBox();
            this.txtDecriptWithoutColon = new System.Windows.Forms.TextBox();
            this.cmdDecriptWithColon = new System.Windows.Forms.Button();
            this.txtConcadinateValue = new System.Windows.Forms.TextBox();
            this.cmdEncriptWithColon = new System.Windows.Forms.Button();
            this.txtEncriptWithoutColon = new System.Windows.Forms.TextBox();
            this.cmdWithOutColon = new System.Windows.Forms.Button();
            this.txtconcadinateWithColon = new System.Windows.Forms.TextBox();
            this.txtEncriptWithcolon = new System.Windows.Forms.TextBox();
            this.cmdEncript = new System.Windows.Forms.Button();
            this.txtDecriptWithColon = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gbEDPassword = new System.Windows.Forms.GroupBox();
            this.cmdEDLogin = new System.Windows.Forms.Button();
            this.txtEDPassword = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.pnlEncryptDecrypt = new System.Windows.Forms.Panel();
            this.gbLogin = new System.Windows.Forms.GroupBox();
            this.cmdClear = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.cmdLogin = new System.Windows.Forms.Button();
            this.txtLPassword = new System.Windows.Forms.TextBox();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.pnlClientSysinfo = new System.Windows.Forms.Panel();
            this.gbCreateRegisty = new System.Windows.Forms.GroupBox();
            this.btnCRUpdate = new System.Windows.Forms.Button();
            this.dtpCRDate = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.btnCRClear = new System.Windows.Forms.Button();
            this.btnCRCrate = new System.Windows.Forms.Button();
            this.txtCRCompCode = new System.Windows.Forms.TextBox();
            this.lblCRCompCode = new System.Windows.Forms.Label();
            this.lblCRPwd = new System.Windows.Forms.Label();
            this.txtCRPwd = new System.Windows.Forms.TextBox();
            this.gbClientInfo = new System.Windows.Forms.GroupBox();
            this.txtCICompName = new System.Windows.Forms.TextBox();
            this.cmdCIValidate = new System.Windows.Forms.Button();
            this.txtCIIPAddress = new System.Windows.Forms.TextBox();
            this.cmdCIclear = new System.Windows.Forms.Button();
            this.lblIPAddress = new System.Windows.Forms.Label();
            this.lblShowMsg = new System.Windows.Forms.Label();
            this.lblCompCode = new System.Windows.Forms.Label();
            this.lblCompName = new System.Windows.Forms.Label();
            this.txtCICompCode = new System.Windows.Forms.TextBox();
            this.cmdCIupdate = new System.Windows.Forms.Button();
            this.pnlClintInfoShow = new System.Windows.Forms.Panel();
            this.gbClientInfoGrid = new System.Windows.Forms.GroupBox();
            this.gbAcDc = new System.Windows.Forms.GroupBox();
            this.cmdAcDcClose = new System.Windows.Forms.Button();
            this.cmdAcDcLoad = new System.Windows.Forms.Button();
            this.txtAcDcPassword = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmdLoad = new System.Windows.Forms.Button();
            this.txtLoadIPA = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvClientInfoLoad = new System.Windows.Forms.DataGridView();
            this.pnlMapRole = new System.Windows.Forms.Panel();
            this.lstvMapAuto = new System.Windows.Forms.ListView();
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtMapServName = new System.Windows.Forms.TextBox();
            this.cmdMapReset = new System.Windows.Forms.Button();
            this.cmdMapConnect = new System.Windows.Forms.Button();
            this.txtMapPassword = new System.Windows.Forms.TextBox();
            this.txtMapUsername = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkMapSelectAll = new System.Windows.Forms.CheckBox();
            this.chkExpandAll = new System.Windows.Forms.CheckBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtMapRoleName = new System.Windows.Forms.TextBox();
            this.cmdMapLoad = new System.Windows.Forms.Button();
            this.cmbMapDBName = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.tapReports = new System.Windows.Forms.TabControl();
            this.Masters = new System.Windows.Forms.TabPage();
            this.Purchase = new System.Windows.Forms.TabPage();
            this.Sales = new System.Windows.Forms.TabPage();
            this.Inventory = new System.Windows.Forms.TabPage();
            this.Account = new System.Windows.Forms.TabPage();
            this.ToolsAndConfiguration = new System.Windows.Forms.TabPage();
            this.ViewsAndReports = new System.Windows.Forms.TabPage();
            this.Reports = new System.Windows.Forms.TabPage();
            this.FinancialReports = new System.Windows.Forms.TabPage();
            this.pnlGeneralSettings = new System.Windows.Forms.Panel();
            this.cmdShrinkDB = new System.Windows.Forms.Button();
            this.gbBillRoundOff = new System.Windows.Forms.GroupBox();
            this.chkBillROffCalculate = new System.Windows.Forms.CheckBox();
            this.chkSalesRoundOffCalc = new System.Windows.Forms.CheckBox();
            this.chkSalesRoundEnable = new System.Windows.Forms.CheckBox();
            this.chkBillROffEnable = new System.Windows.Forms.CheckBox();
            this.groupBox14 = new System.Windows.Forms.GroupBox();
            this.txtSMTPHostName = new System.Windows.Forms.TextBox();
            this.chkShowPwd = new System.Windows.Forms.CheckBox();
            this.pnlL18 = new System.Windows.Forms.Panel();
            this.label43 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.chkTrigger = new System.Windows.Forms.CheckBox();
            this.txtGenEmailPwd = new System.Windows.Forms.TextBox();
            this.txtUserid = new System.Windows.Forms.TextBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.nudAllowDaysColl = new System.Windows.Forms.NumericUpDown();
            this.label45 = new System.Windows.Forms.Label();
            this.groupBox16 = new System.Windows.Forms.GroupBox();
            this.chkAllSalesMan = new System.Windows.Forms.CheckBox();
            this.gbRefNoMand = new System.Windows.Forms.GroupBox();
            this.chkRefNoBillGRN = new System.Windows.Forms.CheckBox();
            this.chkRefNoInvoice = new System.Windows.Forms.CheckBox();
            this.groupBox12 = new System.Windows.Forms.GroupBox();
            this.chkSchminQutation = new System.Windows.Forms.CheckBox();
            this.gbAllow = new System.Windows.Forms.GroupBox();
            this.pnlL350 = new System.Windows.Forms.Panel();
            this.chkReturnAddnlDisc = new System.Windows.Forms.CheckBox();
            this.chkInvoiceProdDisc = new System.Windows.Forms.CheckBox();
            this.chkReturnProdDisc = new System.Windows.Forms.CheckBox();
            this.chkInvoiceAddnlDisc = new System.Windows.Forms.CheckBox();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.txtWrightOff = new System.Windows.Forms.TextBox();
            this.label40 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.txtcccom = new System.Windows.Forms.TextBox();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.chkRepackValidate = new System.Windows.Forms.CheckBox();
            this.chkBill = new System.Windows.Forms.CheckBox();
            this.chkInExPrice = new System.Windows.Forms.CheckBox();
            this.chkAllowNegativeBal = new System.Windows.Forms.CheckBox();
            this.gbTrackPoint = new System.Windows.Forms.GroupBox();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.txtPerPointAmount = new System.Windows.Forms.TextBox();
            this.label33 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtTrackPoint = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtTrackAmount = new System.Windows.Forms.TextBox();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.chkCustOSPopup = new System.Windows.Forms.CheckBox();
            this.gbStockOnly = new System.Windows.Forms.GroupBox();
            this.rbStockOnlyYes = new System.Windows.Forms.RadioButton();
            this.rbStockOnlyNo = new System.Windows.Forms.RadioButton();
            this.GbBarcoddGRN = new System.Windows.Forms.GroupBox();
            this.rdoBarcodeGRNYes = new System.Windows.Forms.RadioButton();
            this.rdoBarcodeGRNNo = new System.Windows.Forms.RadioButton();
            this.gbautochque = new System.Windows.Forms.GroupBox();
            this.cmbDashBoardAutoUpdate = new System.Windows.Forms.ComboBox();
            this.pnlL999 = new System.Windows.Forms.Panel();
            this.label54 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.lblBackupremainder = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.nudAutoBKDelete = new System.Windows.Forms.NumericUpDown();
            this.NudBackUpremainder = new System.Windows.Forms.NumericUpDown();
            this.cmbRemainPostCheque = new System.Windows.Forms.ComboBox();
            this.NudAutoclear = new System.Windows.Forms.NumericUpDown();
            this.gbshotexpiry = new System.Windows.Forms.GroupBox();
            this.cmbExpiryDays = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtShotExpiry = new System.Windows.Forms.TextBox();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.label36 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.cmbQtyDigits = new System.Windows.Forms.ComboBox();
            this.cmbDecimaldigit = new System.Windows.Forms.ComboBox();
            this.gbChangeCase = new System.Windows.Forms.GroupBox();
            this.cmbChangeCase = new System.Windows.Forms.ComboBox();
            this.gbRoundOffType = new System.Windows.Forms.GroupBox();
            this.pnlL11 = new System.Windows.Forms.Panel();
            this.rdoLowest = new System.Windows.Forms.RadioButton();
            this.rdoNearest = new System.Windows.Forms.RadioButton();
            this.rdoHighest = new System.Windows.Forms.RadioButton();
            this.lblRoundOffAmount = new System.Windows.Forms.Label();
            this.txtRoundOffAmount = new System.Windows.Forms.TextBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.txtGenSetServerName = new System.Windows.Forms.TextBox();
            this.cmdGenSetReset = new System.Windows.Forms.Button();
            this.cmdGenSetConnect = new System.Windows.Forms.Button();
            this.txtGenSetPwd = new System.Windows.Forms.TextBox();
            this.txtGenSetUserName = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.cmdGenSetLoad = new System.Windows.Forms.Button();
            this.cmbGenSetDBNames = new System.Windows.Forms.ComboBox();
            this.label19 = new System.Windows.Forms.Label();
            this.treeMaster = new GKBS.Shine.Controls.TriStateTreeView();
            this.treePurchase = new GKBS.Shine.Controls.TriStateTreeView();
            this.treeSales = new GKBS.Shine.Controls.TriStateTreeView();
            this.treeInventory = new GKBS.Shine.Controls.TriStateTreeView();
            this.treeAccounts = new GKBS.Shine.Controls.TriStateTreeView();
            this.treeToolsAndConfig = new GKBS.Shine.Controls.TriStateTreeView();
            this.treeViewsAndRep = new GKBS.Shine.Controls.TriStateTreeView();
            this.treeReports = new GKBS.Shine.Controls.TriStateTreeView();
            this.treeFinReports = new GKBS.Shine.Controls.TriStateTreeView();
            ((System.ComponentModel.ISupportInitialize)(this.ErrorSet)).BeginInit();
            this.pnlDB.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tcView.SuspendLayout();
            this.tcQuery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewDetail)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.pnlcmd.SuspendLayout();
            this.gbED.SuspendLayout();
            this.gbEDPassword.SuspendLayout();
            this.pnlEncryptDecrypt.SuspendLayout();
            this.gbLogin.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlClientSysinfo.SuspendLayout();
            this.gbCreateRegisty.SuspendLayout();
            this.gbClientInfo.SuspendLayout();
            this.pnlClintInfoShow.SuspendLayout();
            this.gbClientInfoGrid.SuspendLayout();
            this.gbAcDc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientInfoLoad)).BeginInit();
            this.pnlMapRole.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tapReports.SuspendLayout();
            this.Masters.SuspendLayout();
            this.Purchase.SuspendLayout();
            this.Sales.SuspendLayout();
            this.Inventory.SuspendLayout();
            this.Account.SuspendLayout();
            this.ToolsAndConfiguration.SuspendLayout();
            this.ViewsAndReports.SuspendLayout();
            this.Reports.SuspendLayout();
            this.FinancialReports.SuspendLayout();
            this.pnlGeneralSettings.SuspendLayout();
            this.gbBillRoundOff.SuspendLayout();
            this.groupBox14.SuspendLayout();
            this.pnlL18.SuspendLayout();
            this.groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAllowDaysColl)).BeginInit();
            this.groupBox16.SuspendLayout();
            this.gbRefNoMand.SuspendLayout();
            this.groupBox12.SuspendLayout();
            this.gbAllow.SuspendLayout();
            this.pnlL350.SuspendLayout();
            this.groupBox13.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.gbTrackPoint.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.gbStockOnly.SuspendLayout();
            this.GbBarcoddGRN.SuspendLayout();
            this.gbautochque.SuspendLayout();
            this.pnlL999.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAutoBKDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudBackUpremainder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudAutoclear)).BeginInit();
            this.gbshotexpiry.SuspendLayout();
            this.groupBox11.SuspendLayout();
            this.gbChangeCase.SuspendLayout();
            this.gbRoundOffType.SuspendLayout();
            this.pnlL11.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.SuspendLayout();
            // 
            // ErrorSet
            // 
            this.ErrorSet.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.ErrorSet.ContainerControl = this;
            // 
            // pnlDB
            // 
            this.pnlDB.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlDB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDB.Controls.Add(this.lstvAuto);
            this.pnlDB.Controls.Add(this.groupBox3);
            this.pnlDB.Controls.Add(this.groupBox5);
            this.pnlDB.Controls.Add(this.tabControl1);
            this.pnlDB.Controls.Add(this.groupBox4);
            this.pnlDB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDB.Location = new System.Drawing.Point(0, 0);
            this.pnlDB.Name = "pnlDB";
            this.pnlDB.Size = new System.Drawing.Size(784, 586);
            this.pnlDB.TabIndex = 3;
            // 
            // lstvAuto
            // 
            this.lstvAuto.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.lstvAuto.Location = new System.Drawing.Point(3, -1);
            this.lstvAuto.Name = "lstvAuto";
            this.lstvAuto.Size = new System.Drawing.Size(13, 15);
            this.lstvAuto.TabIndex = 6;
            this.lstvAuto.UseCompatibleStateImageBehavior = false;
            this.lstvAuto.View = System.Windows.Forms.View.Details;
            this.lstvAuto.Visible = false;
            this.lstvAuto.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstvAuto_MouseClick);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cmdBrowseRestore);
            this.groupBox3.Controls.Add(this.lblBKFileName);
            this.groupBox3.Controls.Add(this.cmdBackUp);
            this.groupBox3.Controls.Add(this.cmdRestore);
            this.groupBox3.Controls.Add(this.cmdExecute);
            this.groupBox3.Controls.Add(this.txtQueryEditor);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(8, 131);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(769, 213);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Query Editor";
            // 
            // cmdBrowseRestore
            // 
            this.cmdBrowseRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdBrowseRestore.Location = new System.Drawing.Point(154, 183);
            this.cmdBrowseRestore.Name = "cmdBrowseRestore";
            this.cmdBrowseRestore.Size = new System.Drawing.Size(27, 26);
            this.cmdBrowseRestore.TabIndex = 15;
            this.cmdBrowseRestore.Text = "...";
            this.cmdBrowseRestore.UseVisualStyleBackColor = true;
            this.cmdBrowseRestore.Click += new System.EventHandler(this.cmdBrowseRestore_Click);
            // 
            // lblBKFileName
            // 
            this.lblBKFileName.AutoSize = true;
            this.lblBKFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBKFileName.Location = new System.Drawing.Point(196, 190);
            this.lblBKFileName.Name = "lblBKFileName";
            this.lblBKFileName.Size = new System.Drawing.Size(88, 13);
            this.lblBKFileName.TabIndex = 14;
            this.lblBKFileName.Text = "BackupFileName";
            // 
            // cmdBackUp
            // 
            this.cmdBackUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdBackUp.Location = new System.Drawing.Point(9, 183);
            this.cmdBackUp.Name = "cmdBackUp";
            this.cmdBackUp.Size = new System.Drawing.Size(70, 26);
            this.cmdBackUp.TabIndex = 13;
            this.cmdBackUp.Text = "BackUp";
            this.cmdBackUp.UseVisualStyleBackColor = true;
            this.cmdBackUp.Click += new System.EventHandler(this.cmdBackUp_Click);
            // 
            // cmdRestore
            // 
            this.cmdRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdRestore.Location = new System.Drawing.Point(82, 183);
            this.cmdRestore.Name = "cmdRestore";
            this.cmdRestore.Size = new System.Drawing.Size(70, 26);
            this.cmdRestore.TabIndex = 12;
            this.cmdRestore.Text = "Restore";
            this.cmdRestore.UseVisualStyleBackColor = true;
            this.cmdRestore.Click += new System.EventHandler(this.cmdRestore_Click);
            // 
            // cmdExecute
            // 
            this.cmdExecute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdExecute.Location = new System.Drawing.Point(666, 183);
            this.cmdExecute.Name = "cmdExecute";
            this.cmdExecute.Size = new System.Drawing.Size(95, 26);
            this.cmdExecute.TabIndex = 11;
            this.cmdExecute.Text = "Execute (F5)";
            this.cmdExecute.UseVisualStyleBackColor = true;
            this.cmdExecute.Click += new System.EventHandler(this.cmdExecute_Click);
            // 
            // txtQueryEditor
            // 
            this.txtQueryEditor.Location = new System.Drawing.Point(9, 21);
            this.txtQueryEditor.Name = "txtQueryEditor";
            this.txtQueryEditor.Size = new System.Drawing.Size(755, 159);
            this.txtQueryEditor.TabIndex = 1;
            this.txtQueryEditor.Text = "";
            this.txtQueryEditor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            this.txtQueryEditor.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtQueryEditor_MouseUp);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtServerName);
            this.groupBox5.Controls.Add(this.cmdreset);
            this.groupBox5.Controls.Add(this.cmdconnect);
            this.groupBox5.Controls.Add(this.txtPassword);
            this.groupBox5.Controls.Add(this.lblpassword);
            this.groupBox5.Controls.Add(this.txtusername);
            this.groupBox5.Controls.Add(this.lblusername);
            this.groupBox5.Controls.Add(this.lblselectserver);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(29, 7);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(335, 123);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Login";
            // 
            // txtServerName
            // 
            this.txtServerName.BackColor = System.Drawing.Color.White;
            this.txtServerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtServerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtServerName.ForeColor = System.Drawing.Color.Black;
            this.txtServerName.Location = new System.Drawing.Point(99, 17);
            this.txtServerName.Name = "txtServerName";
            this.txtServerName.Size = new System.Drawing.Size(200, 22);
            this.txtServerName.TabIndex = 1;
            this.txtServerName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdreset
            // 
            this.cmdreset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdreset.Location = new System.Drawing.Point(180, 89);
            this.cmdreset.Name = "cmdreset";
            this.cmdreset.Size = new System.Drawing.Size(70, 26);
            this.cmdreset.TabIndex = 5;
            this.cmdreset.Text = "&Reset";
            this.cmdreset.UseVisualStyleBackColor = true;
            this.cmdreset.Click += new System.EventHandler(this.cmdreset_Click);
            // 
            // cmdconnect
            // 
            this.cmdconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdconnect.Location = new System.Drawing.Point(99, 89);
            this.cmdconnect.Name = "cmdconnect";
            this.cmdconnect.Size = new System.Drawing.Size(70, 26);
            this.cmdconnect.TabIndex = 4;
            this.cmdconnect.Text = "&Connect";
            this.cmdconnect.UseVisualStyleBackColor = true;
            this.cmdconnect.Click += new System.EventHandler(this.cmdconnect_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.Location = new System.Drawing.Point(99, 61);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(200, 22);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // lblpassword
            // 
            this.lblpassword.AutoSize = true;
            this.lblpassword.Location = new System.Drawing.Point(25, 66);
            this.lblpassword.Name = "lblpassword";
            this.lblpassword.Size = new System.Drawing.Size(74, 16);
            this.lblpassword.TabIndex = 4;
            this.lblpassword.Text = "Password :";
            // 
            // txtusername
            // 
            this.txtusername.BackColor = System.Drawing.Color.White;
            this.txtusername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtusername.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtusername.ForeColor = System.Drawing.Color.Black;
            this.txtusername.Location = new System.Drawing.Point(99, 39);
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(200, 22);
            this.txtusername.TabIndex = 2;
            this.txtusername.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // lblusername
            // 
            this.lblusername.AutoSize = true;
            this.lblusername.Location = new System.Drawing.Point(16, 42);
            this.lblusername.Name = "lblusername";
            this.lblusername.Size = new System.Drawing.Size(83, 16);
            this.lblusername.TabIndex = 1;
            this.lblusername.Text = "User Name :";
            // 
            // lblselectserver
            // 
            this.lblselectserver.AutoSize = true;
            this.lblselectserver.Location = new System.Drawing.Point(5, 18);
            this.lblselectserver.Name = "lblselectserver";
            this.lblselectserver.Size = new System.Drawing.Size(94, 16);
            this.lblselectserver.TabIndex = 0;
            this.lblselectserver.Text = "Server Name :";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tcView);
            this.tabControl1.Controls.Add(this.tcQuery);
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(8, 343);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(773, 205);
            this.tabControl1.TabIndex = 4;
            this.tabControl1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // tcView
            // 
            this.tcView.Controls.Add(this.richTextBox1);
            this.tcView.Location = new System.Drawing.Point(4, 25);
            this.tcView.Name = "tcView";
            this.tcView.Padding = new System.Windows.Forms.Padding(3);
            this.tcView.Size = new System.Drawing.Size(765, 176);
            this.tcView.TabIndex = 0;
            this.tcView.Text = "View";
            this.tcView.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox1.Location = new System.Drawing.Point(3, 3);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(759, 170);
            this.richTextBox1.TabIndex = 12;
            this.richTextBox1.Text = "";
            // 
            // tcQuery
            // 
            this.tcQuery.Controls.Add(this.dgvViewDetail);
            this.tcQuery.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcQuery.Location = new System.Drawing.Point(4, 25);
            this.tcQuery.Name = "tcQuery";
            this.tcQuery.Padding = new System.Windows.Forms.Padding(3);
            this.tcQuery.Size = new System.Drawing.Size(765, 176);
            this.tcQuery.TabIndex = 1;
            this.tcQuery.Text = "Query View";
            this.tcQuery.UseVisualStyleBackColor = true;
            // 
            // dgvViewDetail
            // 
            this.dgvViewDetail.AllowUserToAddRows = false;
            this.dgvViewDetail.AllowUserToDeleteRows = false;
            this.dgvViewDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViewDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvViewDetail.Location = new System.Drawing.Point(3, 3);
            this.dgvViewDetail.Name = "dgvViewDetail";
            this.dgvViewDetail.ReadOnly = true;
            this.dgvViewDetail.RowHeadersVisible = false;
            this.dgvViewDetail.Size = new System.Drawing.Size(759, 170);
            this.dgvViewDetail.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtTSP);
            this.groupBox4.Controls.Add(this.chksp);
            this.groupBox4.Controls.Add(this.chkTables);
            this.groupBox4.Controls.Add(this.cmdview);
            this.groupBox4.Controls.Add(this.cmbDB);
            this.groupBox4.Controls.Add(this.lbldatabase);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(387, 7);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(384, 123);
            this.groupBox4.TabIndex = 2;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "DB Detail";
            // 
            // txtTSP
            // 
            this.txtTSP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTSP.Location = new System.Drawing.Point(31, 64);
            this.txtTSP.Name = "txtTSP";
            this.txtTSP.Size = new System.Drawing.Size(310, 22);
            this.txtTSP.TabIndex = 4;
            this.txtTSP.TextChanged += new System.EventHandler(this.txtTSP_TextChanged);
            this.txtTSP.Enter += new System.EventHandler(this.txtTSP_Enter);
            this.txtTSP.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTSP_KeyDown);
            this.txtTSP.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTSP_KeyPress);
            this.txtTSP.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtTSP_PreviewKeyDown);
            // 
            // chksp
            // 
            this.chksp.AutoSize = true;
            this.chksp.Location = new System.Drawing.Point(210, 43);
            this.chksp.Name = "chksp";
            this.chksp.Size = new System.Drawing.Size(133, 20);
            this.chksp.TabIndex = 3;
            this.chksp.Text = "Stored Procedure";
            this.chksp.UseVisualStyleBackColor = true;
            this.chksp.Click += new System.EventHandler(this.rdsp_Click);
            this.chksp.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // chkTables
            // 
            this.chkTables.AutoSize = true;
            this.chkTables.Location = new System.Drawing.Point(33, 43);
            this.chkTables.Name = "chkTables";
            this.chkTables.Size = new System.Drawing.Size(70, 20);
            this.chkTables.TabIndex = 2;
            this.chkTables.Text = "Tables";
            this.chkTables.UseVisualStyleBackColor = true;
            this.chkTables.CheckedChanged += new System.EventHandler(this.chkTables_CheckedChanged);
            this.chkTables.Click += new System.EventHandler(this.rdTables_Click);
            this.chkTables.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdview
            // 
            this.cmdview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdview.Location = new System.Drawing.Point(268, 92);
            this.cmdview.Name = "cmdview";
            this.cmdview.Size = new System.Drawing.Size(75, 25);
            this.cmdview.TabIndex = 5;
            this.cmdview.Text = "&View";
            this.cmdview.UseVisualStyleBackColor = true;
            this.cmdview.Click += new System.EventHandler(this.cmdview_Click);
            // 
            // cmbDB
            // 
            this.cmbDB.DropDownHeight = 150;
            this.cmbDB.DropDownWidth = 150;
            this.cmbDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDB.ForeColor = System.Drawing.Color.Black;
            this.cmbDB.FormattingEnabled = true;
            this.cmbDB.IntegralHeight = false;
            this.cmbDB.Location = new System.Drawing.Point(150, 18);
            this.cmbDB.Name = "cmbDB";
            this.cmbDB.Size = new System.Drawing.Size(200, 24);
            this.cmbDB.TabIndex = 1;
            this.cmbDB.SelectedIndexChanged += new System.EventHandler(this.cmbDB_SelectedIndexChanged);
            this.cmbDB.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // lbldatabase
            // 
            this.lbldatabase.AutoSize = true;
            this.lbldatabase.Location = new System.Drawing.Point(30, 19);
            this.lbldatabase.Name = "lbldatabase";
            this.lbldatabase.Size = new System.Drawing.Size(115, 16);
            this.lbldatabase.TabIndex = 0;
            this.lbldatabase.Text = "DataBase Name :";
            // 
            // pnlcmd
            // 
            this.pnlcmd.BackColor = System.Drawing.Color.Silver;
            this.pnlcmd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlcmd.Controls.Add(this.cmdActiveDeactive);
            this.pnlcmd.Controls.Add(this.cmdClose);
            this.pnlcmd.Controls.Add(this.cmdMapClear);
            this.pnlcmd.Controls.Add(this.cmdMapSave);
            this.pnlcmd.Controls.Add(this.cmdBack);
            this.pnlcmd.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlcmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlcmd.Location = new System.Drawing.Point(0, 551);
            this.pnlcmd.Name = "pnlcmd";
            this.pnlcmd.Size = new System.Drawing.Size(784, 35);
            this.pnlcmd.TabIndex = 5;
            this.pnlcmd.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlcmd_Paint);
            // 
            // cmdActiveDeactive
            // 
            this.cmdActiveDeactive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdActiveDeactive.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdActiveDeactive.Location = new System.Drawing.Point(6, 4);
            this.cmdActiveDeactive.Name = "cmdActiveDeactive";
            this.cmdActiveDeactive.Size = new System.Drawing.Size(116, 26);
            this.cmdActiveDeactive.TabIndex = 14;
            this.cmdActiveDeactive.Text = "Active/DeActive";
            this.cmdActiveDeactive.UseVisualStyleBackColor = true;
            this.cmdActiveDeactive.Visible = false;
            this.cmdActiveDeactive.Click += new System.EventHandler(this.cmdActiveDeactive_Click);
            // 
            // cmdClose
            // 
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClose.Location = new System.Drawing.Point(709, 4);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(70, 26);
            this.cmdClose.TabIndex = 13;
            this.cmdClose.Text = "C&lose";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // cmdMapClear
            // 
            this.cmdMapClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdMapClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdMapClear.Location = new System.Drawing.Point(473, 4);
            this.cmdMapClear.Name = "cmdMapClear";
            this.cmdMapClear.Size = new System.Drawing.Size(70, 26);
            this.cmdMapClear.TabIndex = 12;
            this.cmdMapClear.Text = "&Clear";
            this.cmdMapClear.UseVisualStyleBackColor = true;
            this.cmdMapClear.Click += new System.EventHandler(this.button2_Click);
            // 
            // cmdMapSave
            // 
            this.cmdMapSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdMapSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdMapSave.Location = new System.Drawing.Point(546, 4);
            this.cmdMapSave.Name = "cmdMapSave";
            this.cmdMapSave.Size = new System.Drawing.Size(70, 26);
            this.cmdMapSave.TabIndex = 11;
            this.cmdMapSave.Text = "&Save";
            this.cmdMapSave.UseVisualStyleBackColor = true;
            this.cmdMapSave.Click += new System.EventHandler(this.cmdMapSave_Click);
            // 
            // cmdBack
            // 
            this.cmdBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdBack.Location = new System.Drawing.Point(619, 4);
            this.cmdBack.Name = "cmdBack";
            this.cmdBack.Size = new System.Drawing.Size(89, 26);
            this.cmdBack.TabIndex = 10;
            this.cmdBack.Text = "&Goto Login";
            this.cmdBack.UseVisualStyleBackColor = true;
            this.cmdBack.Click += new System.EventHandler(this.cmdBack_Click);
            // 
            // gbED
            // 
            this.gbED.Controls.Add(this.txtDecriptWithoutColon);
            this.gbED.Controls.Add(this.cmdDecriptWithColon);
            this.gbED.Controls.Add(this.txtConcadinateValue);
            this.gbED.Controls.Add(this.cmdEncriptWithColon);
            this.gbED.Controls.Add(this.txtEncriptWithoutColon);
            this.gbED.Controls.Add(this.cmdWithOutColon);
            this.gbED.Controls.Add(this.txtconcadinateWithColon);
            this.gbED.Controls.Add(this.txtEncriptWithcolon);
            this.gbED.Controls.Add(this.cmdEncript);
            this.gbED.Controls.Add(this.txtDecriptWithColon);
            this.gbED.Controls.Add(this.label7);
            this.gbED.Controls.Add(this.label2);
            this.gbED.Controls.Add(this.label5);
            this.gbED.Controls.Add(this.label3);
            this.gbED.Controls.Add(this.label6);
            this.gbED.Controls.Add(this.label4);
            this.gbED.Location = new System.Drawing.Point(50, 198);
            this.gbED.Name = "gbED";
            this.gbED.Size = new System.Drawing.Size(582, 188);
            this.gbED.TabIndex = 14;
            this.gbED.TabStop = false;
            this.gbED.Text = "Encrypt and Decrypt ";
            this.gbED.Visible = false;
            // 
            // txtDecriptWithoutColon
            // 
            this.txtDecriptWithoutColon.BackColor = System.Drawing.Color.White;
            this.txtDecriptWithoutColon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDecriptWithoutColon.ForeColor = System.Drawing.Color.Black;
            this.txtDecriptWithoutColon.Location = new System.Drawing.Point(148, 70);
            this.txtDecriptWithoutColon.Name = "txtDecriptWithoutColon";
            this.txtDecriptWithoutColon.Size = new System.Drawing.Size(336, 22);
            this.txtDecriptWithoutColon.TabIndex = 7;
            this.txtDecriptWithoutColon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdDecriptWithColon
            // 
            this.cmdDecriptWithColon.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdDecriptWithColon.BackColor = System.Drawing.Color.DarkGray;
            this.cmdDecriptWithColon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdDecriptWithColon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDecriptWithColon.ForeColor = System.Drawing.Color.White;
            this.cmdDecriptWithColon.Location = new System.Drawing.Point(490, 116);
            this.cmdDecriptWithColon.Name = "cmdDecriptWithColon";
            this.cmdDecriptWithColon.Size = new System.Drawing.Size(65, 26);
            this.cmdDecriptWithColon.TabIndex = 11;
            this.cmdDecriptWithColon.Text = "Decrypt";
            this.cmdDecriptWithColon.UseVisualStyleBackColor = false;
            this.cmdDecriptWithColon.Click += new System.EventHandler(this.cmdDecriptWithColon_Click);
            this.cmdDecriptWithColon.MouseLeave += new System.EventHandler(this.cmdEncript_MouseLeave);
            this.cmdDecriptWithColon.MouseHover += new System.EventHandler(this.cmdEncript_MouseHover);
            // 
            // txtConcadinateValue
            // 
            this.txtConcadinateValue.BackColor = System.Drawing.Color.White;
            this.txtConcadinateValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConcadinateValue.ForeColor = System.Drawing.Color.Black;
            this.txtConcadinateValue.Location = new System.Drawing.Point(148, 26);
            this.txtConcadinateValue.Name = "txtConcadinateValue";
            this.txtConcadinateValue.Size = new System.Drawing.Size(336, 22);
            this.txtConcadinateValue.TabIndex = 3;
            this.txtConcadinateValue.TextChanged += new System.EventHandler(this.txtConcadinateValue_TextChanged);
            this.txtConcadinateValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdEncriptWithColon
            // 
            this.cmdEncriptWithColon.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdEncriptWithColon.BackColor = System.Drawing.Color.DarkGray;
            this.cmdEncriptWithColon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdEncriptWithColon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdEncriptWithColon.ForeColor = System.Drawing.Color.White;
            this.cmdEncriptWithColon.Location = new System.Drawing.Point(490, 92);
            this.cmdEncriptWithColon.Name = "cmdEncriptWithColon";
            this.cmdEncriptWithColon.Size = new System.Drawing.Size(65, 26);
            this.cmdEncriptWithColon.TabIndex = 9;
            this.cmdEncriptWithColon.Text = "Encrypt";
            this.cmdEncriptWithColon.UseVisualStyleBackColor = false;
            this.cmdEncriptWithColon.Click += new System.EventHandler(this.cmdEncriptWithColon_Click);
            this.cmdEncriptWithColon.MouseLeave += new System.EventHandler(this.cmdEncript_MouseLeave);
            this.cmdEncriptWithColon.MouseHover += new System.EventHandler(this.cmdEncript_MouseHover);
            // 
            // txtEncriptWithoutColon
            // 
            this.txtEncriptWithoutColon.BackColor = System.Drawing.Color.White;
            this.txtEncriptWithoutColon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEncriptWithoutColon.ForeColor = System.Drawing.Color.Black;
            this.txtEncriptWithoutColon.Location = new System.Drawing.Point(148, 48);
            this.txtEncriptWithoutColon.Name = "txtEncriptWithoutColon";
            this.txtEncriptWithoutColon.Size = new System.Drawing.Size(336, 22);
            this.txtEncriptWithoutColon.TabIndex = 5;
            this.txtEncriptWithoutColon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdWithOutColon
            // 
            this.cmdWithOutColon.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdWithOutColon.BackColor = System.Drawing.Color.DarkGray;
            this.cmdWithOutColon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdWithOutColon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdWithOutColon.ForeColor = System.Drawing.Color.White;
            this.cmdWithOutColon.Location = new System.Drawing.Point(490, 48);
            this.cmdWithOutColon.Name = "cmdWithOutColon";
            this.cmdWithOutColon.Size = new System.Drawing.Size(65, 26);
            this.cmdWithOutColon.TabIndex = 6;
            this.cmdWithOutColon.Text = "Decrypt";
            this.cmdWithOutColon.UseVisualStyleBackColor = false;
            this.cmdWithOutColon.Click += new System.EventHandler(this.cmdWithOutColon_Click);
            this.cmdWithOutColon.MouseLeave += new System.EventHandler(this.cmdEncript_MouseLeave);
            this.cmdWithOutColon.MouseHover += new System.EventHandler(this.cmdEncript_MouseHover);
            // 
            // txtconcadinateWithColon
            // 
            this.txtconcadinateWithColon.BackColor = System.Drawing.Color.White;
            this.txtconcadinateWithColon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtconcadinateWithColon.ForeColor = System.Drawing.Color.Black;
            this.txtconcadinateWithColon.Location = new System.Drawing.Point(148, 92);
            this.txtconcadinateWithColon.Name = "txtconcadinateWithColon";
            this.txtconcadinateWithColon.Size = new System.Drawing.Size(336, 22);
            this.txtconcadinateWithColon.TabIndex = 8;
            this.txtconcadinateWithColon.TextChanged += new System.EventHandler(this.txtconcadinateWithColon_TextChanged);
            this.txtconcadinateWithColon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // txtEncriptWithcolon
            // 
            this.txtEncriptWithcolon.BackColor = System.Drawing.Color.White;
            this.txtEncriptWithcolon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEncriptWithcolon.ForeColor = System.Drawing.Color.Black;
            this.txtEncriptWithcolon.Location = new System.Drawing.Point(148, 114);
            this.txtEncriptWithcolon.Name = "txtEncriptWithcolon";
            this.txtEncriptWithcolon.Size = new System.Drawing.Size(336, 22);
            this.txtEncriptWithcolon.TabIndex = 10;
            this.txtEncriptWithcolon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdEncript
            // 
            this.cmdEncript.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdEncript.BackColor = System.Drawing.Color.DarkGray;
            this.cmdEncript.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdEncript.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdEncript.ForeColor = System.Drawing.Color.White;
            this.cmdEncript.Location = new System.Drawing.Point(490, 25);
            this.cmdEncript.Name = "cmdEncript";
            this.cmdEncript.Size = new System.Drawing.Size(65, 26);
            this.cmdEncript.TabIndex = 4;
            this.cmdEncript.Text = "Encrypt";
            this.cmdEncript.UseVisualStyleBackColor = false;
            this.cmdEncript.Click += new System.EventHandler(this.cmdEncript_Click);
            this.cmdEncript.MouseLeave += new System.EventHandler(this.cmdEncript_MouseLeave);
            this.cmdEncript.MouseHover += new System.EventHandler(this.cmdEncript_MouseHover);
            // 
            // txtDecriptWithColon
            // 
            this.txtDecriptWithColon.BackColor = System.Drawing.Color.White;
            this.txtDecriptWithColon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDecriptWithColon.ForeColor = System.Drawing.Color.Black;
            this.txtDecriptWithColon.Location = new System.Drawing.Point(148, 136);
            this.txtDecriptWithColon.Name = "txtDecriptWithColon";
            this.txtDecriptWithColon.Size = new System.Drawing.Size(336, 22);
            this.txtDecriptWithColon.TabIndex = 12;
            this.txtDecriptWithColon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(48, 139);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 16);
            this.label7.TabIndex = 1;
            this.label7.Text = "Decrypt Value :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Concadinate Name :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(69, 118);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "With Colon :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "WithOut Colon :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(48, 72);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 16);
            this.label6.TabIndex = 1;
            this.label6.Text = "Decrypt Value :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Concadinate Name :";
            // 
            // gbEDPassword
            // 
            this.gbEDPassword.Controls.Add(this.cmdEDLogin);
            this.gbEDPassword.Controls.Add(this.txtEDPassword);
            this.gbEDPassword.Controls.Add(this.label9);
            this.gbEDPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbEDPassword.Location = new System.Drawing.Point(50, 92);
            this.gbEDPassword.Name = "gbEDPassword";
            this.gbEDPassword.Size = new System.Drawing.Size(436, 57);
            this.gbEDPassword.TabIndex = 15;
            this.gbEDPassword.TabStop = false;
            this.gbEDPassword.Text = "Login Encrypt and Decrypt";
            // 
            // cmdEDLogin
            // 
            this.cmdEDLogin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdEDLogin.BackColor = System.Drawing.Color.DarkGray;
            this.cmdEDLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdEDLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdEDLogin.ForeColor = System.Drawing.Color.White;
            this.cmdEDLogin.Location = new System.Drawing.Point(361, 21);
            this.cmdEDLogin.Name = "cmdEDLogin";
            this.cmdEDLogin.Size = new System.Drawing.Size(65, 26);
            this.cmdEDLogin.TabIndex = 6;
            this.cmdEDLogin.Text = "Login";
            this.cmdEDLogin.UseVisualStyleBackColor = false;
            this.cmdEDLogin.Click += new System.EventHandler(this.cmdEDLogin_Click);
            // 
            // txtEDPassword
            // 
            this.txtEDPassword.BackColor = System.Drawing.Color.White;
            this.txtEDPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEDPassword.ForeColor = System.Drawing.Color.Black;
            this.txtEDPassword.Location = new System.Drawing.Point(86, 23);
            this.txtEDPassword.Name = "txtEDPassword";
            this.txtEDPassword.PasswordChar = '*';
            this.txtEDPassword.Size = new System.Drawing.Size(250, 22);
            this.txtEDPassword.TabIndex = 5;
            this.txtEDPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 26);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(74, 16);
            this.label9.TabIndex = 4;
            this.label9.Text = "Password :";
            // 
            // pnlEncryptDecrypt
            // 
            this.pnlEncryptDecrypt.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlEncryptDecrypt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEncryptDecrypt.Controls.Add(this.gbEDPassword);
            this.pnlEncryptDecrypt.Controls.Add(this.gbED);
            this.pnlEncryptDecrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEncryptDecrypt.Location = new System.Drawing.Point(0, 0);
            this.pnlEncryptDecrypt.Name = "pnlEncryptDecrypt";
            this.pnlEncryptDecrypt.Size = new System.Drawing.Size(784, 586);
            this.pnlEncryptDecrypt.TabIndex = 2;
            // 
            // gbLogin
            // 
            this.gbLogin.Controls.Add(this.cmdClear);
            this.gbLogin.Controls.Add(this.label8);
            this.gbLogin.Controls.Add(this.cmdLogin);
            this.gbLogin.Controls.Add(this.txtLPassword);
            this.gbLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbLogin.Location = new System.Drawing.Point(252, 221);
            this.gbLogin.Name = "gbLogin";
            this.gbLogin.Size = new System.Drawing.Size(299, 142);
            this.gbLogin.TabIndex = 5;
            this.gbLogin.TabStop = false;
            this.gbLogin.Text = "Login";
            // 
            // cmdClear
            // 
            this.cmdClear.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdClear.BackColor = System.Drawing.Color.DarkGray;
            this.cmdClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClear.ForeColor = System.Drawing.Color.White;
            this.cmdClear.Location = new System.Drawing.Point(153, 81);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(65, 26);
            this.cmdClear.TabIndex = 4;
            this.cmdClear.Text = "&Clear";
            this.cmdClear.UseVisualStyleBackColor = false;
            this.cmdClear.Click += new System.EventHandler(this.CmdClear_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(25, 43);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 16);
            this.label8.TabIndex = 0;
            this.label8.Text = "Password :";
            // 
            // cmdLogin
            // 
            this.cmdLogin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdLogin.BackColor = System.Drawing.Color.DarkGray;
            this.cmdLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLogin.ForeColor = System.Drawing.Color.White;
            this.cmdLogin.Location = new System.Drawing.Point(82, 81);
            this.cmdLogin.Name = "cmdLogin";
            this.cmdLogin.Size = new System.Drawing.Size(65, 26);
            this.cmdLogin.TabIndex = 3;
            this.cmdLogin.Text = "&Login";
            this.cmdLogin.UseVisualStyleBackColor = false;
            this.cmdLogin.Click += new System.EventHandler(this.cmdLogin_Click);
            // 
            // txtLPassword
            // 
            this.txtLPassword.BackColor = System.Drawing.Color.White;
            this.txtLPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLPassword.ForeColor = System.Drawing.Color.Black;
            this.txtLPassword.Location = new System.Drawing.Point(107, 41);
            this.txtLPassword.Name = "txtLPassword";
            this.txtLPassword.PasswordChar = '*';
            this.txtLPassword.Size = new System.Drawing.Size(168, 22);
            this.txtLPassword.TabIndex = 2;
            this.txtLPassword.TextChanged += new System.EventHandler(this.txtLPassword_TextChanged);
            this.txtLPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            this.txtLPassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpassword_KeyPress);
            // 
            // pnlLogin
            // 
            this.pnlLogin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLogin.Controls.Add(this.gbLogin);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Location = new System.Drawing.Point(0, 0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(784, 586);
            this.pnlLogin.TabIndex = 1;
            // 
            // pnlClientSysinfo
            // 
            this.pnlClientSysinfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlClientSysinfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlClientSysinfo.Controls.Add(this.gbCreateRegisty);
            this.pnlClientSysinfo.Controls.Add(this.gbClientInfo);
            this.pnlClientSysinfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlClientSysinfo.Location = new System.Drawing.Point(0, 0);
            this.pnlClientSysinfo.Name = "pnlClientSysinfo";
            this.pnlClientSysinfo.Size = new System.Drawing.Size(784, 586);
            this.pnlClientSysinfo.TabIndex = 6;
            this.pnlClientSysinfo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlClientSysinfo_Paint);
            // 
            // gbCreateRegisty
            // 
            this.gbCreateRegisty.Controls.Add(this.btnCRUpdate);
            this.gbCreateRegisty.Controls.Add(this.dtpCRDate);
            this.gbCreateRegisty.Controls.Add(this.label11);
            this.gbCreateRegisty.Controls.Add(this.btnCRClear);
            this.gbCreateRegisty.Controls.Add(this.btnCRCrate);
            this.gbCreateRegisty.Controls.Add(this.txtCRCompCode);
            this.gbCreateRegisty.Controls.Add(this.lblCRCompCode);
            this.gbCreateRegisty.Controls.Add(this.lblCRPwd);
            this.gbCreateRegisty.Controls.Add(this.txtCRPwd);
            this.gbCreateRegisty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCreateRegisty.Location = new System.Drawing.Point(128, 10);
            this.gbCreateRegisty.Name = "gbCreateRegisty";
            this.gbCreateRegisty.Size = new System.Drawing.Size(384, 158);
            this.gbCreateRegisty.TabIndex = 8;
            this.gbCreateRegisty.TabStop = false;
            this.gbCreateRegisty.Text = "Create Registy";
            // 
            // btnCRUpdate
            // 
            this.btnCRUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCRUpdate.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCRUpdate.Location = new System.Drawing.Point(242, 117);
            this.btnCRUpdate.Name = "btnCRUpdate";
            this.btnCRUpdate.Size = new System.Drawing.Size(81, 30);
            this.btnCRUpdate.TabIndex = 18;
            this.btnCRUpdate.Text = "Update";
            this.btnCRUpdate.UseVisualStyleBackColor = true;
            this.btnCRUpdate.Click += new System.EventHandler(this.btnCRUpdate_Click);
            // 
            // dtpCRDate
            // 
            this.dtpCRDate.Location = new System.Drawing.Point(152, 85);
            this.dtpCRDate.Name = "dtpCRDate";
            this.dtpCRDate.Size = new System.Drawing.Size(199, 22);
            this.dtpCRDate.TabIndex = 16;
            this.dtpCRDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(50, 86);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(96, 16);
            this.label11.TabIndex = 20;
            this.label11.Text = "Check Date :";
            // 
            // btnCRClear
            // 
            this.btnCRClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCRClear.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCRClear.Location = new System.Drawing.Point(66, 117);
            this.btnCRClear.Name = "btnCRClear";
            this.btnCRClear.Size = new System.Drawing.Size(83, 30);
            this.btnCRClear.TabIndex = 19;
            this.btnCRClear.Text = "&Clear";
            this.btnCRClear.UseVisualStyleBackColor = true;
            this.btnCRClear.Click += new System.EventHandler(this.btnCRClear_Click);
            // 
            // btnCRCrate
            // 
            this.btnCRCrate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCRCrate.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnCRCrate.Location = new System.Drawing.Point(155, 117);
            this.btnCRCrate.Name = "btnCRCrate";
            this.btnCRCrate.Size = new System.Drawing.Size(81, 30);
            this.btnCRCrate.TabIndex = 17;
            this.btnCRCrate.Text = "Create";
            this.btnCRCrate.UseVisualStyleBackColor = true;
            this.btnCRCrate.Click += new System.EventHandler(this.btnCRCrate_Click);
            // 
            // txtCRCompCode
            // 
            this.txtCRCompCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCRCompCode.Location = new System.Drawing.Point(152, 28);
            this.txtCRCompCode.Name = "txtCRCompCode";
            this.txtCRCompCode.Size = new System.Drawing.Size(199, 22);
            this.txtCRCompCode.TabIndex = 14;
            this.txtCRCompCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // lblCRCompCode
            // 
            this.lblCRCompCode.AutoSize = true;
            this.lblCRCompCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCRCompCode.ForeColor = System.Drawing.Color.Black;
            this.lblCRCompCode.Location = new System.Drawing.Point(12, 31);
            this.lblCRCompCode.Name = "lblCRCompCode";
            this.lblCRCompCode.Size = new System.Drawing.Size(132, 16);
            this.lblCRCompCode.TabIndex = 16;
            this.lblCRCompCode.Text = "* Company Code :";
            // 
            // lblCRPwd
            // 
            this.lblCRPwd.AutoSize = true;
            this.lblCRPwd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCRPwd.ForeColor = System.Drawing.Color.Black;
            this.lblCRPwd.Location = new System.Drawing.Point(50, 56);
            this.lblCRPwd.Name = "lblCRPwd";
            this.lblCRPwd.Size = new System.Drawing.Size(94, 16);
            this.lblCRPwd.TabIndex = 17;
            this.lblCRPwd.Text = "* Password :";
            // 
            // txtCRPwd
            // 
            this.txtCRPwd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCRPwd.Location = new System.Drawing.Point(152, 56);
            this.txtCRPwd.Name = "txtCRPwd";
            this.txtCRPwd.Size = new System.Drawing.Size(199, 22);
            this.txtCRPwd.TabIndex = 15;
            this.txtCRPwd.UseSystemPasswordChar = true;
            this.txtCRPwd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            this.txtCRPwd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCRPwd_KeyPress);
            // 
            // gbClientInfo
            // 
            this.gbClientInfo.Controls.Add(this.txtCICompName);
            this.gbClientInfo.Controls.Add(this.cmdCIValidate);
            this.gbClientInfo.Controls.Add(this.txtCIIPAddress);
            this.gbClientInfo.Controls.Add(this.cmdCIclear);
            this.gbClientInfo.Controls.Add(this.lblIPAddress);
            this.gbClientInfo.Controls.Add(this.lblShowMsg);
            this.gbClientInfo.Controls.Add(this.lblCompCode);
            this.gbClientInfo.Controls.Add(this.lblCompName);
            this.gbClientInfo.Controls.Add(this.txtCICompCode);
            this.gbClientInfo.Controls.Add(this.cmdCIupdate);
            this.gbClientInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbClientInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbClientInfo.Location = new System.Drawing.Point(107, 174);
            this.gbClientInfo.Name = "gbClientInfo";
            this.gbClientInfo.Size = new System.Drawing.Size(430, 195);
            this.gbClientInfo.TabIndex = 7;
            this.gbClientInfo.TabStop = false;
            this.gbClientInfo.Text = "LoginUpdate and Validate System Informations";
            // 
            // txtCICompName
            // 
            this.txtCICompName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCICompName.Location = new System.Drawing.Point(161, 81);
            this.txtCICompName.Name = "txtCICompName";
            this.txtCICompName.Size = new System.Drawing.Size(237, 22);
            this.txtCICompName.TabIndex = 3;
            this.txtCICompName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdCIValidate
            // 
            this.cmdCIValidate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdCIValidate.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cmdCIValidate.Location = new System.Drawing.Point(328, 151);
            this.cmdCIValidate.Name = "cmdCIValidate";
            this.cmdCIValidate.Size = new System.Drawing.Size(81, 30);
            this.cmdCIValidate.TabIndex = 5;
            this.cmdCIValidate.Text = "&Validate";
            this.cmdCIValidate.UseVisualStyleBackColor = true;
            this.cmdCIValidate.Click += new System.EventHandler(this.cmdCIValidate_Click);
            this.cmdCIValidate.MouseLeave += new System.EventHandler(this.cmdEncript_MouseLeave);
            this.cmdCIValidate.MouseHover += new System.EventHandler(this.cmdEncript_MouseHover);
            // 
            // txtCIIPAddress
            // 
            this.txtCIIPAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCIIPAddress.Location = new System.Drawing.Point(161, 25);
            this.txtCIIPAddress.Name = "txtCIIPAddress";
            this.txtCIIPAddress.Size = new System.Drawing.Size(237, 22);
            this.txtCIIPAddress.TabIndex = 1;
            this.txtCIIPAddress.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdCIclear
            // 
            this.cmdCIclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdCIclear.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cmdCIclear.Location = new System.Drawing.Point(155, 151);
            this.cmdCIclear.Name = "cmdCIclear";
            this.cmdCIclear.Size = new System.Drawing.Size(83, 30);
            this.cmdCIclear.TabIndex = 6;
            this.cmdCIclear.Text = "&Clear";
            this.cmdCIclear.UseVisualStyleBackColor = true;
            this.cmdCIclear.Click += new System.EventHandler(this.cmdCIclear_Click);
            this.cmdCIclear.MouseLeave += new System.EventHandler(this.cmdEncript_MouseLeave);
            this.cmdCIclear.MouseHover += new System.EventHandler(this.cmdEncript_MouseHover);
            // 
            // lblIPAddress
            // 
            this.lblIPAddress.AutoSize = true;
            this.lblIPAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIPAddress.ForeColor = System.Drawing.Color.Black;
            this.lblIPAddress.Location = new System.Drawing.Point(58, 28);
            this.lblIPAddress.Name = "lblIPAddress";
            this.lblIPAddress.Size = new System.Drawing.Size(102, 16);
            this.lblIPAddress.TabIndex = 12;
            this.lblIPAddress.Text = "* IP Address :";
            // 
            // lblShowMsg
            // 
            this.lblShowMsg.AutoSize = true;
            this.lblShowMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblShowMsg.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowMsg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblShowMsg.Location = new System.Drawing.Point(124, 118);
            this.lblShowMsg.Name = "lblShowMsg";
            this.lblShowMsg.Size = new System.Drawing.Size(155, 19);
            this.lblShowMsg.TabIndex = 15;
            this.lblShowMsg.Text = "Success or Error Msg";
            // 
            // lblCompCode
            // 
            this.lblCompCode.AutoSize = true;
            this.lblCompCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompCode.ForeColor = System.Drawing.Color.Black;
            this.lblCompCode.Location = new System.Drawing.Point(24, 53);
            this.lblCompCode.Name = "lblCompCode";
            this.lblCompCode.Size = new System.Drawing.Size(136, 16);
            this.lblCompCode.TabIndex = 13;
            this.lblCompCode.Text = "* Company Code  :";
            // 
            // lblCompName
            // 
            this.lblCompName.AutoSize = true;
            this.lblCompName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompName.ForeColor = System.Drawing.Color.Black;
            this.lblCompName.Location = new System.Drawing.Point(24, 81);
            this.lblCompName.Name = "lblCompName";
            this.lblCompName.Size = new System.Drawing.Size(136, 16);
            this.lblCompName.TabIndex = 14;
            this.lblCompName.Text = "* Company Name :";
            // 
            // txtCICompCode
            // 
            this.txtCICompCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCICompCode.Location = new System.Drawing.Point(161, 53);
            this.txtCICompCode.MaxLength = 8;
            this.txtCICompCode.Name = "txtCICompCode";
            this.txtCICompCode.Size = new System.Drawing.Size(237, 22);
            this.txtCICompCode.TabIndex = 2;
            this.txtCICompCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdCIupdate
            // 
            this.cmdCIupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdCIupdate.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cmdCIupdate.Location = new System.Drawing.Point(242, 151);
            this.cmdCIupdate.Name = "cmdCIupdate";
            this.cmdCIupdate.Size = new System.Drawing.Size(81, 30);
            this.cmdCIupdate.TabIndex = 4;
            this.cmdCIupdate.Text = "&Update";
            this.cmdCIupdate.UseVisualStyleBackColor = true;
            this.cmdCIupdate.Click += new System.EventHandler(this.cmdCIupdate_Click);
            this.cmdCIupdate.MouseLeave += new System.EventHandler(this.cmdEncript_MouseLeave);
            this.cmdCIupdate.MouseHover += new System.EventHandler(this.cmdEncript_MouseHover);
            // 
            // pnlClintInfoShow
            // 
            this.pnlClintInfoShow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlClintInfoShow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlClintInfoShow.Controls.Add(this.gbClientInfoGrid);
            this.pnlClintInfoShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlClintInfoShow.Location = new System.Drawing.Point(0, 0);
            this.pnlClintInfoShow.Name = "pnlClintInfoShow";
            this.pnlClintInfoShow.Size = new System.Drawing.Size(784, 586);
            this.pnlClintInfoShow.TabIndex = 7;
            // 
            // gbClientInfoGrid
            // 
            this.gbClientInfoGrid.Controls.Add(this.gbAcDc);
            this.gbClientInfoGrid.Controls.Add(this.txtSearch);
            this.gbClientInfoGrid.Controls.Add(this.label10);
            this.gbClientInfoGrid.Controls.Add(this.cmdLoad);
            this.gbClientInfoGrid.Controls.Add(this.txtLoadIPA);
            this.gbClientInfoGrid.Controls.Add(this.label1);
            this.gbClientInfoGrid.Controls.Add(this.dgvClientInfoLoad);
            this.gbClientInfoGrid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbClientInfoGrid.Location = new System.Drawing.Point(1, 0);
            this.gbClientInfoGrid.Name = "gbClientInfoGrid";
            this.gbClientInfoGrid.Size = new System.Drawing.Size(777, 534);
            this.gbClientInfoGrid.TabIndex = 0;
            this.gbClientInfoGrid.TabStop = false;
            this.gbClientInfoGrid.Text = "Client System Informations";
            // 
            // gbAcDc
            // 
            this.gbAcDc.BackColor = System.Drawing.Color.Orange;
            this.gbAcDc.Controls.Add(this.cmdAcDcClose);
            this.gbAcDc.Controls.Add(this.cmdAcDcLoad);
            this.gbAcDc.Controls.Add(this.txtAcDcPassword);
            this.gbAcDc.Location = new System.Drawing.Point(241, 176);
            this.gbAcDc.Name = "gbAcDc";
            this.gbAcDc.Size = new System.Drawing.Size(228, 99);
            this.gbAcDc.TabIndex = 7;
            this.gbAcDc.TabStop = false;
            this.gbAcDc.Text = "Active / DeActive System";
            this.gbAcDc.Visible = false;
            // 
            // cmdAcDcClose
            // 
            this.cmdAcDcClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdAcDcClose.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cmdAcDcClose.Location = new System.Drawing.Point(118, 57);
            this.cmdAcDcClose.Name = "cmdAcDcClose";
            this.cmdAcDcClose.Size = new System.Drawing.Size(81, 30);
            this.cmdAcDcClose.TabIndex = 8;
            this.cmdAcDcClose.Text = "Close";
            this.cmdAcDcClose.UseVisualStyleBackColor = true;
            this.cmdAcDcClose.Click += new System.EventHandler(this.cmdAcDcClose_Click);
            // 
            // cmdAcDcLoad
            // 
            this.cmdAcDcLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdAcDcLoad.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cmdAcDcLoad.Location = new System.Drawing.Point(32, 57);
            this.cmdAcDcLoad.Name = "cmdAcDcLoad";
            this.cmdAcDcLoad.Size = new System.Drawing.Size(81, 30);
            this.cmdAcDcLoad.TabIndex = 7;
            this.cmdAcDcLoad.Text = "Load";
            this.cmdAcDcLoad.UseVisualStyleBackColor = true;
            this.cmdAcDcLoad.Click += new System.EventHandler(this.cmdAcDcLoad_Click);
            // 
            // txtAcDcPassword
            // 
            this.txtAcDcPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAcDcPassword.Location = new System.Drawing.Point(18, 26);
            this.txtAcDcPassword.Name = "txtAcDcPassword";
            this.txtAcDcPassword.PasswordChar = '*';
            this.txtAcDcPassword.Size = new System.Drawing.Size(190, 22);
            this.txtAcDcPassword.TabIndex = 6;
            this.txtAcDcPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(528, 28);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(237, 22);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(470, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 16);
            this.label10.TabIndex = 6;
            this.label10.Text = "Filter  :";
            // 
            // cmdLoad
            // 
            this.cmdLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdLoad.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.cmdLoad.Location = new System.Drawing.Point(360, 24);
            this.cmdLoad.Name = "cmdLoad";
            this.cmdLoad.Size = new System.Drawing.Size(81, 30);
            this.cmdLoad.TabIndex = 4;
            this.cmdLoad.Text = "Load";
            this.cmdLoad.UseVisualStyleBackColor = true;
            this.cmdLoad.Click += new System.EventHandler(this.cmdLoad_Click);
            // 
            // txtLoadIPA
            // 
            this.txtLoadIPA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoadIPA.Location = new System.Drawing.Point(117, 28);
            this.txtLoadIPA.Name = "txtLoadIPA";
            this.txtLoadIPA.Size = new System.Drawing.Size(237, 22);
            this.txtLoadIPA.TabIndex = 2;
            this.txtLoadIPA.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(14, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "* IP Address :";
            // 
            // dgvClientInfoLoad
            // 
            this.dgvClientInfoLoad.AllowUserToAddRows = false;
            this.dgvClientInfoLoad.AllowUserToDeleteRows = false;
            this.dgvClientInfoLoad.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dgvClientInfoLoad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClientInfoLoad.GridColor = System.Drawing.SystemColors.Control;
            this.dgvClientInfoLoad.Location = new System.Drawing.Point(6, 65);
            this.dgvClientInfoLoad.Name = "dgvClientInfoLoad";
            this.dgvClientInfoLoad.ReadOnly = true;
            this.dgvClientInfoLoad.Size = new System.Drawing.Size(766, 464);
            this.dgvClientInfoLoad.TabIndex = 0;
            this.dgvClientInfoLoad.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClientInfoLoad_CellContentClick);
            // 
            // pnlMapRole
            // 
            this.pnlMapRole.Controls.Add(this.lstvMapAuto);
            this.pnlMapRole.Controls.Add(this.groupBox1);
            this.pnlMapRole.Controls.Add(this.groupBox2);
            this.pnlMapRole.Controls.Add(this.tapReports);
            this.pnlMapRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMapRole.Location = new System.Drawing.Point(0, 0);
            this.pnlMapRole.Name = "pnlMapRole";
            this.pnlMapRole.Size = new System.Drawing.Size(784, 586);
            this.pnlMapRole.TabIndex = 8;
            // 
            // lstvMapAuto
            // 
            this.lstvMapAuto.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader3,
            this.columnHeader4});
            this.lstvMapAuto.Location = new System.Drawing.Point(6, -2);
            this.lstvMapAuto.Name = "lstvMapAuto";
            this.lstvMapAuto.Size = new System.Drawing.Size(13, 15);
            this.lstvMapAuto.TabIndex = 9;
            this.lstvMapAuto.UseCompatibleStateImageBehavior = false;
            this.lstvMapAuto.View = System.Windows.Forms.View.Details;
            this.lstvMapAuto.Visible = false;
            this.lstvMapAuto.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstvMapAuto_MouseClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtMapServName);
            this.groupBox1.Controls.Add(this.cmdMapReset);
            this.groupBox1.Controls.Add(this.cmdMapConnect);
            this.groupBox1.Controls.Add(this.txtMapPassword);
            this.groupBox1.Controls.Add(this.txtMapUsername);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(323, 96);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Login";
            // 
            // txtMapServName
            // 
            this.txtMapServName.BackColor = System.Drawing.Color.White;
            this.txtMapServName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMapServName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMapServName.ForeColor = System.Drawing.Color.Black;
            this.txtMapServName.Location = new System.Drawing.Point(111, 15);
            this.txtMapServName.Name = "txtMapServName";
            this.txtMapServName.Size = new System.Drawing.Size(200, 22);
            this.txtMapServName.TabIndex = 1;
            this.txtMapServName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // cmdMapReset
            // 
            this.cmdMapReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdMapReset.Location = new System.Drawing.Point(172, 63);
            this.cmdMapReset.Name = "cmdMapReset";
            this.cmdMapReset.Size = new System.Drawing.Size(70, 26);
            this.cmdMapReset.TabIndex = 5;
            this.cmdMapReset.Text = "&Reset";
            this.cmdMapReset.UseVisualStyleBackColor = true;
            this.cmdMapReset.Click += new System.EventHandler(this.cmdMapReset_Click);
            // 
            // cmdMapConnect
            // 
            this.cmdMapConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdMapConnect.Location = new System.Drawing.Point(99, 63);
            this.cmdMapConnect.Name = "cmdMapConnect";
            this.cmdMapConnect.Size = new System.Drawing.Size(70, 26);
            this.cmdMapConnect.TabIndex = 4;
            this.cmdMapConnect.Text = "&Connect";
            this.cmdMapConnect.UseVisualStyleBackColor = true;
            this.cmdMapConnect.Click += new System.EventHandler(this.cmdMapConnect_Click);
            // 
            // txtMapPassword
            // 
            this.txtMapPassword.BackColor = System.Drawing.Color.White;
            this.txtMapPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMapPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMapPassword.ForeColor = System.Drawing.Color.Black;
            this.txtMapPassword.Location = new System.Drawing.Point(211, 37);
            this.txtMapPassword.Name = "txtMapPassword";
            this.txtMapPassword.PasswordChar = '*';
            this.txtMapPassword.Size = new System.Drawing.Size(100, 22);
            this.txtMapPassword.TabIndex = 3;
            this.txtMapPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // txtMapUsername
            // 
            this.txtMapUsername.BackColor = System.Drawing.Color.White;
            this.txtMapUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMapUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMapUsername.ForeColor = System.Drawing.Color.Black;
            this.txtMapUsername.Location = new System.Drawing.Point(111, 37);
            this.txtMapUsername.Name = "txtMapUsername";
            this.txtMapUsername.Size = new System.Drawing.Size(100, 22);
            this.txtMapUsername.TabIndex = 2;
            this.txtMapUsername.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(9, 40);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(100, 16);
            this.label13.TabIndex = 1;
            this.label13.Text = "U.Name / Pwd :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(15, 16);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 16);
            this.label14.TabIndex = 0;
            this.label14.Text = "Server Name :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkMapSelectAll);
            this.groupBox2.Controls.Add(this.chkExpandAll);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.txtMapRoleName);
            this.groupBox2.Controls.Add(this.cmdMapLoad);
            this.groupBox2.Controls.Add(this.cmbMapDBName);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(330, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(443, 96);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "DB Detail";
            // 
            // chkMapSelectAll
            // 
            this.chkMapSelectAll.AutoSize = true;
            this.chkMapSelectAll.Location = new System.Drawing.Point(144, 73);
            this.chkMapSelectAll.Name = "chkMapSelectAll";
            this.chkMapSelectAll.Size = new System.Drawing.Size(83, 20);
            this.chkMapSelectAll.TabIndex = 8;
            this.chkMapSelectAll.Text = "S&elect All";
            this.chkMapSelectAll.UseVisualStyleBackColor = true;
            this.chkMapSelectAll.CheckedChanged += new System.EventHandler(this.chkMapSelectAll_CheckedChanged);
            // 
            // chkExpandAll
            // 
            this.chkExpandAll.AutoSize = true;
            this.chkExpandAll.Checked = true;
            this.chkExpandAll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkExpandAll.Location = new System.Drawing.Point(268, 72);
            this.chkExpandAll.Name = "chkExpandAll";
            this.chkExpandAll.Size = new System.Drawing.Size(91, 20);
            this.chkExpandAll.TabIndex = 7;
            this.chkExpandAll.Text = "E&xpand All";
            this.chkExpandAll.UseVisualStyleBackColor = true;
            this.chkExpandAll.Click += new System.EventHandler(this.chkExpandAll_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(78, 46);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(43, 16);
            this.label16.TabIndex = 6;
            this.label16.Text = "Role :";
            // 
            // txtMapRoleName
            // 
            this.txtMapRoleName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMapRoleName.Location = new System.Drawing.Point(124, 45);
            this.txtMapRoleName.Name = "txtMapRoleName";
            this.txtMapRoleName.Size = new System.Drawing.Size(163, 22);
            this.txtMapRoleName.TabIndex = 4;
            this.txtMapRoleName.TextChanged += new System.EventHandler(this.txtMapRoleName_TextChanged);
            this.txtMapRoleName.Enter += new System.EventHandler(this.txtMapRoleName_Enter);
            this.txtMapRoleName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMapRoleName_KeyDown);
            this.txtMapRoleName.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtMapRoleName_PreviewKeyDown);
            // 
            // cmdMapLoad
            // 
            this.cmdMapLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdMapLoad.Location = new System.Drawing.Point(288, 44);
            this.cmdMapLoad.Name = "cmdMapLoad";
            this.cmdMapLoad.Size = new System.Drawing.Size(113, 25);
            this.cmdMapLoad.TabIndex = 5;
            this.cmdMapLoad.Text = "&Load";
            this.cmdMapLoad.UseVisualStyleBackColor = true;
            this.cmdMapLoad.Click += new System.EventHandler(this.cmdMapLoad_Click);
            // 
            // cmbMapDBName
            // 
            this.cmbMapDBName.DropDownHeight = 150;
            this.cmbMapDBName.DropDownWidth = 150;
            this.cmbMapDBName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMapDBName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMapDBName.ForeColor = System.Drawing.Color.Black;
            this.cmbMapDBName.FormattingEnabled = true;
            this.cmbMapDBName.IntegralHeight = false;
            this.cmbMapDBName.Location = new System.Drawing.Point(124, 18);
            this.cmbMapDBName.Name = "cmbMapDBName";
            this.cmbMapDBName.Size = new System.Drawing.Size(276, 24);
            this.cmbMapDBName.TabIndex = 1;
            this.cmbMapDBName.SelectedIndexChanged += new System.EventHandler(this.cmbMapDBName_SelectedIndexChanged);
            this.cmbMapDBName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsystemName_KeyDown);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(6, 19);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(115, 16);
            this.label15.TabIndex = 0;
            this.label15.Text = "DataBase Name :";
            // 
            // tapReports
            // 
            this.tapReports.Controls.Add(this.Masters);
            this.tapReports.Controls.Add(this.Purchase);
            this.tapReports.Controls.Add(this.Sales);
            this.tapReports.Controls.Add(this.Inventory);
            this.tapReports.Controls.Add(this.Account);
            this.tapReports.Controls.Add(this.ToolsAndConfiguration);
            this.tapReports.Controls.Add(this.ViewsAndReports);
            this.tapReports.Controls.Add(this.Reports);
            this.tapReports.Controls.Add(this.FinancialReports);
            this.tapReports.Location = new System.Drawing.Point(2, 96);
            this.tapReports.Name = "tapReports";
            this.tapReports.SelectedIndex = 0;
            this.tapReports.Size = new System.Drawing.Size(780, 455);
            this.tapReports.TabIndex = 10;
            this.tapReports.SelectedIndexChanged += new System.EventHandler(this.tapReports_SelectedIndexChanged);
            // 
            // Masters
            // 
            this.Masters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.Masters.Controls.Add(this.treeMaster);
            this.Masters.Location = new System.Drawing.Point(4, 25);
            this.Masters.Name = "Masters";
            this.Masters.Padding = new System.Windows.Forms.Padding(3);
            this.Masters.Size = new System.Drawing.Size(772, 426);
            this.Masters.TabIndex = 0;
            this.Masters.Text = "Masters";
            // 
            // Purchase
            // 
            this.Purchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.Purchase.Controls.Add(this.treePurchase);
            this.Purchase.Location = new System.Drawing.Point(4, 22);
            this.Purchase.Name = "Purchase";
            this.Purchase.Padding = new System.Windows.Forms.Padding(3);
            this.Purchase.Size = new System.Drawing.Size(772, 429);
            this.Purchase.TabIndex = 1;
            this.Purchase.Text = "Purchase";
            // 
            // Sales
            // 
            this.Sales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.Sales.Controls.Add(this.treeSales);
            this.Sales.Location = new System.Drawing.Point(4, 22);
            this.Sales.Name = "Sales";
            this.Sales.Padding = new System.Windows.Forms.Padding(3);
            this.Sales.Size = new System.Drawing.Size(772, 429);
            this.Sales.TabIndex = 2;
            this.Sales.Text = "Sales";
            // 
            // Inventory
            // 
            this.Inventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.Inventory.Controls.Add(this.treeInventory);
            this.Inventory.Location = new System.Drawing.Point(4, 22);
            this.Inventory.Name = "Inventory";
            this.Inventory.Padding = new System.Windows.Forms.Padding(3);
            this.Inventory.Size = new System.Drawing.Size(772, 429);
            this.Inventory.TabIndex = 3;
            this.Inventory.Text = "Inventory";
            // 
            // Account
            // 
            this.Account.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.Account.Controls.Add(this.treeAccounts);
            this.Account.Location = new System.Drawing.Point(4, 22);
            this.Account.Name = "Account";
            this.Account.Size = new System.Drawing.Size(772, 429);
            this.Account.TabIndex = 4;
            this.Account.Text = "Account";
            // 
            // ToolsAndConfiguration
            // 
            this.ToolsAndConfiguration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.ToolsAndConfiguration.Controls.Add(this.treeToolsAndConfig);
            this.ToolsAndConfiguration.Location = new System.Drawing.Point(4, 22);
            this.ToolsAndConfiguration.Name = "ToolsAndConfiguration";
            this.ToolsAndConfiguration.Size = new System.Drawing.Size(772, 429);
            this.ToolsAndConfiguration.TabIndex = 5;
            this.ToolsAndConfiguration.Text = "Tools And Configuration";
            // 
            // ViewsAndReports
            // 
            this.ViewsAndReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.ViewsAndReports.Controls.Add(this.treeViewsAndRep);
            this.ViewsAndReports.Location = new System.Drawing.Point(4, 22);
            this.ViewsAndReports.Name = "ViewsAndReports";
            this.ViewsAndReports.Size = new System.Drawing.Size(772, 429);
            this.ViewsAndReports.TabIndex = 6;
            this.ViewsAndReports.Text = "Views And Reports";
            // 
            // Reports
            // 
            this.Reports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.Reports.Controls.Add(this.treeReports);
            this.Reports.Location = new System.Drawing.Point(4, 22);
            this.Reports.Name = "Reports";
            this.Reports.Padding = new System.Windows.Forms.Padding(3);
            this.Reports.Size = new System.Drawing.Size(772, 429);
            this.Reports.TabIndex = 7;
            this.Reports.Text = "Reports";
            // 
            // FinancialReports
            // 
            this.FinancialReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(184)))), ((int)(((byte)(210)))));
            this.FinancialReports.Controls.Add(this.treeFinReports);
            this.FinancialReports.Location = new System.Drawing.Point(4, 22);
            this.FinancialReports.Name = "FinancialReports";
            this.FinancialReports.Padding = new System.Windows.Forms.Padding(3);
            this.FinancialReports.Size = new System.Drawing.Size(772, 429);
            this.FinancialReports.TabIndex = 8;
            this.FinancialReports.Text = "Financial Reports";
            // 
            // pnlGeneralSettings
            // 
            this.pnlGeneralSettings.BackColor = System.Drawing.Color.Gray;
            this.pnlGeneralSettings.Controls.Add(this.cmdShrinkDB);
            this.pnlGeneralSettings.Controls.Add(this.gbBillRoundOff);
            this.pnlGeneralSettings.Controls.Add(this.groupBox14);
            this.pnlGeneralSettings.Controls.Add(this.groupBox8);
            this.pnlGeneralSettings.Controls.Add(this.groupBox16);
            this.pnlGeneralSettings.Controls.Add(this.gbRefNoMand);
            this.pnlGeneralSettings.Controls.Add(this.groupBox12);
            this.pnlGeneralSettings.Controls.Add(this.gbAllow);
            this.pnlGeneralSettings.Controls.Add(this.groupBox13);
            this.pnlGeneralSettings.Controls.Add(this.groupBox10);
            this.pnlGeneralSettings.Controls.Add(this.gbTrackPoint);
            this.pnlGeneralSettings.Controls.Add(this.groupBox9);
            this.pnlGeneralSettings.Controls.Add(this.gbStockOnly);
            this.pnlGeneralSettings.Controls.Add(this.GbBarcoddGRN);
            this.pnlGeneralSettings.Controls.Add(this.gbautochque);
            this.pnlGeneralSettings.Controls.Add(this.gbshotexpiry);
            this.pnlGeneralSettings.Controls.Add(this.groupBox11);
            this.pnlGeneralSettings.Controls.Add(this.gbChangeCase);
            this.pnlGeneralSettings.Controls.Add(this.gbRoundOffType);
            this.pnlGeneralSettings.Controls.Add(this.groupBox6);
            this.pnlGeneralSettings.Controls.Add(this.groupBox7);
            this.pnlGeneralSettings.Location = new System.Drawing.Point(1, 1);
            this.pnlGeneralSettings.Name = "pnlGeneralSettings";
            this.pnlGeneralSettings.Size = new System.Drawing.Size(782, 548);
            this.pnlGeneralSettings.TabIndex = 9;
            // 
            // cmdShrinkDB
            // 
            this.cmdShrinkDB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(217)))), ((int)(((byte)(225)))));
            this.cmdShrinkDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdShrinkDB.ForeColor = System.Drawing.Color.Black;
            this.cmdShrinkDB.Location = new System.Drawing.Point(643, 417);
            this.cmdShrinkDB.Name = "cmdShrinkDB";
            this.cmdShrinkDB.Size = new System.Drawing.Size(128, 36);
            this.cmdShrinkDB.TabIndex = 30;
            this.cmdShrinkDB.Text = "S&hrink DB";
            this.cmdShrinkDB.UseVisualStyleBackColor = false;
            this.cmdShrinkDB.Click += new System.EventHandler(this.cmdShrinkDB_Click);
            // 
            // gbBillRoundOff
            // 
            this.gbBillRoundOff.Controls.Add(this.chkBillROffCalculate);
            this.gbBillRoundOff.Controls.Add(this.chkSalesRoundOffCalc);
            this.gbBillRoundOff.Controls.Add(this.chkSalesRoundEnable);
            this.gbBillRoundOff.Controls.Add(this.chkBillROffEnable);
            this.gbBillRoundOff.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbBillRoundOff.Location = new System.Drawing.Point(488, 276);
            this.gbBillRoundOff.Name = "gbBillRoundOff";
            this.gbBillRoundOff.Size = new System.Drawing.Size(284, 74);
            this.gbBillRoundOff.TabIndex = 84;
            this.gbBillRoundOff.TabStop = false;
            this.gbBillRoundOff.Text = "Round Off Enable";
            // 
            // chkBillROffCalculate
            // 
            this.chkBillROffCalculate.AutoSize = true;
            this.chkBillROffCalculate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkBillROffCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBillROffCalculate.Location = new System.Drawing.Point(27, 18);
            this.chkBillROffCalculate.Name = "chkBillROffCalculate";
            this.chkBillROffCalculate.Size = new System.Drawing.Size(111, 19);
            this.chkBillROffCalculate.TabIndex = 6;
            this.chkBillROffCalculate.Text = "Purchase Calc :";
            this.chkBillROffCalculate.UseVisualStyleBackColor = true;
            // 
            // chkSalesRoundOffCalc
            // 
            this.chkSalesRoundOffCalc.AutoSize = true;
            this.chkSalesRoundOffCalc.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkSalesRoundOffCalc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSalesRoundOffCalc.Location = new System.Drawing.Point(169, 18);
            this.chkSalesRoundOffCalc.Name = "chkSalesRoundOffCalc";
            this.chkSalesRoundOffCalc.Size = new System.Drawing.Size(90, 19);
            this.chkSalesRoundOffCalc.TabIndex = 10;
            this.chkSalesRoundOffCalc.Text = "Sales Calc :";
            this.chkSalesRoundOffCalc.UseVisualStyleBackColor = true;
            // 
            // chkSalesRoundEnable
            // 
            this.chkSalesRoundEnable.AutoSize = true;
            this.chkSalesRoundEnable.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkSalesRoundEnable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSalesRoundEnable.Location = new System.Drawing.Point(154, 39);
            this.chkSalesRoundEnable.Name = "chkSalesRoundEnable";
            this.chkSalesRoundEnable.Size = new System.Drawing.Size(105, 19);
            this.chkSalesRoundEnable.TabIndex = 9;
            this.chkSalesRoundEnable.Text = "Sales Enable :";
            this.chkSalesRoundEnable.UseVisualStyleBackColor = true;
            // 
            // chkBillROffEnable
            // 
            this.chkBillROffEnable.AutoSize = true;
            this.chkBillROffEnable.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkBillROffEnable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBillROffEnable.Location = new System.Drawing.Point(12, 39);
            this.chkBillROffEnable.Name = "chkBillROffEnable";
            this.chkBillROffEnable.Size = new System.Drawing.Size(126, 19);
            this.chkBillROffEnable.TabIndex = 8;
            this.chkBillROffEnable.Text = "Purchase Enable :";
            this.chkBillROffEnable.UseVisualStyleBackColor = true;
            // 
            // groupBox14
            // 
            this.groupBox14.Controls.Add(this.txtSMTPHostName);
            this.groupBox14.Controls.Add(this.chkShowPwd);
            this.groupBox14.Controls.Add(this.pnlL18);
            this.groupBox14.Controls.Add(this.chkTrigger);
            this.groupBox14.Controls.Add(this.txtGenEmailPwd);
            this.groupBox14.Controls.Add(this.txtUserid);
            this.groupBox14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox14.Location = new System.Drawing.Point(482, 100);
            this.groupBox14.Name = "groupBox14";
            this.groupBox14.Size = new System.Drawing.Size(295, 121);
            this.groupBox14.TabIndex = 83;
            this.groupBox14.TabStop = false;
            this.groupBox14.Text = "Email Login Detail";
            // 
            // txtSMTPHostName
            // 
            this.txtSMTPHostName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSMTPHostName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSMTPHostName.Location = new System.Drawing.Point(103, 50);
            this.txtSMTPHostName.Name = "txtSMTPHostName";
            this.txtSMTPHostName.ShortcutsEnabled = false;
            this.txtSMTPHostName.Size = new System.Drawing.Size(168, 21);
            this.txtSMTPHostName.TabIndex = 56;
            // 
            // chkShowPwd
            // 
            this.chkShowPwd.AutoSize = true;
            this.chkShowPwd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowPwd.Location = new System.Drawing.Point(162, 16);
            this.chkShowPwd.Name = "chkShowPwd";
            this.chkShowPwd.Size = new System.Drawing.Size(114, 19);
            this.chkShowPwd.TabIndex = 55;
            this.chkShowPwd.Text = "Show Password";
            this.chkShowPwd.UseVisualStyleBackColor = true;
            this.chkShowPwd.Visible = false;
            // 
            // pnlL18
            // 
            this.pnlL18.Controls.Add(this.label43);
            this.pnlL18.Controls.Add(this.label24);
            this.pnlL18.Controls.Add(this.label25);
            this.pnlL18.Location = new System.Drawing.Point(13, 42);
            this.pnlL18.Name = "pnlL18";
            this.pnlL18.Size = new System.Drawing.Size(87, 75);
            this.pnlL18.TabIndex = 54;
            // 
            // label43
            // 
            this.label43.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.Location = new System.Drawing.Point(8, 10);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(75, 15);
            this.label43.TabIndex = 2;
            this.label43.Text = "SMTP Host :";
            // 
            // label24
            // 
            this.label24.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(16, 54);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(67, 15);
            this.label24.TabIndex = 1;
            this.label24.Text = "Password :";
            // 
            // label25
            // 
            this.label25.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(31, 32);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(52, 15);
            this.label25.TabIndex = 0;
            this.label25.Text = "User Id :";
            // 
            // chkTrigger
            // 
            this.chkTrigger.AutoSize = true;
            this.chkTrigger.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTrigger.Location = new System.Drawing.Point(91, 16);
            this.chkTrigger.Name = "chkTrigger";
            this.chkTrigger.Size = new System.Drawing.Size(65, 19);
            this.chkTrigger.TabIndex = 0;
            this.chkTrigger.Text = "Trigger";
            this.chkTrigger.UseVisualStyleBackColor = true;
            this.chkTrigger.CheckedChanged += new System.EventHandler(this.chkTrigger_CheckedChanged);
            this.chkTrigger.Click += new System.EventHandler(this.chkTrigger_Click);
            // 
            // txtGenEmailPwd
            // 
            this.txtGenEmailPwd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenEmailPwd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGenEmailPwd.Location = new System.Drawing.Point(103, 94);
            this.txtGenEmailPwd.Name = "txtGenEmailPwd";
            this.txtGenEmailPwd.PasswordChar = '*';
            this.txtGenEmailPwd.ShortcutsEnabled = false;
            this.txtGenEmailPwd.Size = new System.Drawing.Size(168, 21);
            this.txtGenEmailPwd.TabIndex = 2;
            // 
            // txtUserid
            // 
            this.txtUserid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserid.Location = new System.Drawing.Point(103, 72);
            this.txtUserid.Name = "txtUserid";
            this.txtUserid.ShortcutsEnabled = false;
            this.txtUserid.Size = new System.Drawing.Size(168, 21);
            this.txtUserid.TabIndex = 1;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.nudAllowDaysColl);
            this.groupBox8.Controls.Add(this.label45);
            this.groupBox8.Location = new System.Drawing.Point(406, 348);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(225, 59);
            this.groupBox8.TabIndex = 81;
            this.groupBox8.TabStop = false;
            // 
            // nudAllowDaysColl
            // 
            this.nudAllowDaysColl.BackColor = System.Drawing.Color.White;
            this.nudAllowDaysColl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudAllowDaysColl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudAllowDaysColl.ForeColor = System.Drawing.Color.Black;
            this.nudAllowDaysColl.Location = new System.Drawing.Point(178, 26);
            this.nudAllowDaysColl.Name = "nudAllowDaysColl";
            this.nudAllowDaysColl.Size = new System.Drawing.Size(39, 22);
            this.nudAllowDaysColl.TabIndex = 55;
            this.nudAllowDaysColl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudAllowDaysColl.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label45.ForeColor = System.Drawing.Color.Black;
            this.label45.Location = new System.Drawing.Point(8, 28);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(170, 15);
            this.label45.TabIndex = 56;
            this.label45.Text = "Allow PDC Days in Collection :";
            // 
            // groupBox16
            // 
            this.groupBox16.Controls.Add(this.chkAllSalesMan);
            this.groupBox16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox16.Location = new System.Drawing.Point(340, 184);
            this.groupBox16.Name = "groupBox16";
            this.groupBox16.Size = new System.Drawing.Size(136, 43);
            this.groupBox16.TabIndex = 80;
            this.groupBox16.TabStop = false;
            this.groupBox16.Text = "Filter";
            // 
            // chkAllSalesMan
            // 
            this.chkAllSalesMan.AutoSize = true;
            this.chkAllSalesMan.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkAllSalesMan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllSalesMan.Location = new System.Drawing.Point(13, 20);
            this.chkAllSalesMan.Name = "chkAllSalesMan";
            this.chkAllSalesMan.Size = new System.Drawing.Size(107, 19);
            this.chkAllSalesMan.TabIndex = 9;
            this.chkAllSalesMan.Text = "All Sales Man :";
            this.chkAllSalesMan.UseVisualStyleBackColor = true;
            // 
            // gbRefNoMand
            // 
            this.gbRefNoMand.Controls.Add(this.chkRefNoBillGRN);
            this.gbRefNoMand.Controls.Add(this.chkRefNoInvoice);
            this.gbRefNoMand.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRefNoMand.Location = new System.Drawing.Point(198, 200);
            this.gbRefNoMand.Name = "gbRefNoMand";
            this.gbRefNoMand.Size = new System.Drawing.Size(136, 75);
            this.gbRefNoMand.TabIndex = 79;
            this.gbRefNoMand.TabStop = false;
            this.gbRefNoMand.Text = "Ref No Mandatory";
            // 
            // chkRefNoBillGRN
            // 
            this.chkRefNoBillGRN.AutoSize = true;
            this.chkRefNoBillGRN.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkRefNoBillGRN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRefNoBillGRN.Location = new System.Drawing.Point(26, 22);
            this.chkRefNoBillGRN.Name = "chkRefNoBillGRN";
            this.chkRefNoBillGRN.Size = new System.Drawing.Size(90, 19);
            this.chkRefNoBillGRN.TabIndex = 6;
            this.chkRefNoBillGRN.Text = "Bill && GRN :";
            this.chkRefNoBillGRN.UseVisualStyleBackColor = true;
            // 
            // chkRefNoInvoice
            // 
            this.chkRefNoInvoice.AutoSize = true;
            this.chkRefNoInvoice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkRefNoInvoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRefNoInvoice.Location = new System.Drawing.Point(46, 44);
            this.chkRefNoInvoice.Name = "chkRefNoInvoice";
            this.chkRefNoInvoice.Size = new System.Drawing.Size(70, 19);
            this.chkRefNoInvoice.TabIndex = 8;
            this.chkRefNoInvoice.Text = "Invoice :";
            this.chkRefNoInvoice.UseVisualStyleBackColor = true;
            // 
            // groupBox12
            // 
            this.groupBox12.Controls.Add(this.chkSchminQutation);
            this.groupBox12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox12.Location = new System.Drawing.Point(634, 348);
            this.groupBox12.Name = "groupBox12";
            this.groupBox12.Size = new System.Drawing.Size(145, 57);
            this.groupBox12.TabIndex = 78;
            this.groupBox12.TabStop = false;
            this.groupBox12.Text = "Apply Scheme Info";
            // 
            // chkSchminQutation
            // 
            this.chkSchminQutation.AutoSize = true;
            this.chkSchminQutation.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkSchminQutation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSchminQutation.Location = new System.Drawing.Point(21, 26);
            this.chkSchminQutation.Name = "chkSchminQutation";
            this.chkSchminQutation.Size = new System.Drawing.Size(98, 19);
            this.chkSchminQutation.TabIndex = 6;
            this.chkSchminQutation.Text = "in Quotation :";
            this.chkSchminQutation.UseVisualStyleBackColor = true;
            // 
            // gbAllow
            // 
            this.gbAllow.Controls.Add(this.pnlL350);
            this.gbAllow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAllow.Location = new System.Drawing.Point(227, 409);
            this.gbAllow.Name = "gbAllow";
            this.gbAllow.Size = new System.Drawing.Size(410, 76);
            this.gbAllow.TabIndex = 77;
            this.gbAllow.TabStop = false;
            this.gbAllow.Text = "Allow Prod && Addnl Disc";
            // 
            // pnlL350
            // 
            this.pnlL350.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlL350.Controls.Add(this.chkReturnAddnlDisc);
            this.pnlL350.Controls.Add(this.chkInvoiceProdDisc);
            this.pnlL350.Controls.Add(this.chkReturnProdDisc);
            this.pnlL350.Controls.Add(this.chkInvoiceAddnlDisc);
            this.pnlL350.Location = new System.Drawing.Point(5, 19);
            this.pnlL350.Name = "pnlL350";
            this.pnlL350.Size = new System.Drawing.Size(399, 52);
            this.pnlL350.TabIndex = 0;
            // 
            // chkReturnAddnlDisc
            // 
            this.chkReturnAddnlDisc.AutoSize = true;
            this.chkReturnAddnlDisc.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkReturnAddnlDisc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkReturnAddnlDisc.Location = new System.Drawing.Point(195, 28);
            this.chkReturnAddnlDisc.Name = "chkReturnAddnlDisc";
            this.chkReturnAddnlDisc.Size = new System.Drawing.Size(197, 19);
            this.chkReturnAddnlDisc.TabIndex = 9;
            this.chkReturnAddnlDisc.Text = "S/D Return Addnl Disc Greater :";
            this.chkReturnAddnlDisc.UseVisualStyleBackColor = true;
            // 
            // chkInvoiceProdDisc
            // 
            this.chkInvoiceProdDisc.AutoSize = true;
            this.chkInvoiceProdDisc.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkInvoiceProdDisc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInvoiceProdDisc.Location = new System.Drawing.Point(13, 6);
            this.chkInvoiceProdDisc.Name = "chkInvoiceProdDisc";
            this.chkInvoiceProdDisc.Size = new System.Drawing.Size(170, 19);
            this.chkInvoiceProdDisc.TabIndex = 6;
            this.chkInvoiceProdDisc.Text = "Invoice Prod Disc Greater :";
            this.chkInvoiceProdDisc.UseVisualStyleBackColor = true;
            // 
            // chkReturnProdDisc
            // 
            this.chkReturnProdDisc.AutoSize = true;
            this.chkReturnProdDisc.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkReturnProdDisc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkReturnProdDisc.Location = new System.Drawing.Point(200, 6);
            this.chkReturnProdDisc.Name = "chkReturnProdDisc";
            this.chkReturnProdDisc.Size = new System.Drawing.Size(192, 19);
            this.chkReturnProdDisc.TabIndex = 7;
            this.chkReturnProdDisc.Text = "S/D Return Prod Disc Greater :";
            this.chkReturnProdDisc.UseVisualStyleBackColor = true;
            // 
            // chkInvoiceAddnlDisc
            // 
            this.chkInvoiceAddnlDisc.AutoSize = true;
            this.chkInvoiceAddnlDisc.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkInvoiceAddnlDisc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInvoiceAddnlDisc.Location = new System.Drawing.Point(8, 28);
            this.chkInvoiceAddnlDisc.Name = "chkInvoiceAddnlDisc";
            this.chkInvoiceAddnlDisc.Size = new System.Drawing.Size(175, 19);
            this.chkInvoiceAddnlDisc.TabIndex = 8;
            this.chkInvoiceAddnlDisc.Text = "Invoice Addnl Disc Greater :";
            this.chkInvoiceAddnlDisc.UseVisualStyleBackColor = true;
            // 
            // groupBox13
            // 
            this.groupBox13.Controls.Add(this.txtWrightOff);
            this.groupBox13.Controls.Add(this.label40);
            this.groupBox13.Controls.Add(this.label39);
            this.groupBox13.Controls.Add(this.txtcccom);
            this.groupBox13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox13.ForeColor = System.Drawing.Color.Black;
            this.groupBox13.Location = new System.Drawing.Point(311, 101);
            this.groupBox13.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox13.Size = new System.Drawing.Size(165, 82);
            this.groupBox13.TabIndex = 74;
            this.groupBox13.TabStop = false;
            // 
            // txtWrightOff
            // 
            this.txtWrightOff.BackColor = System.Drawing.Color.White;
            this.txtWrightOff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWrightOff.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWrightOff.ForeColor = System.Drawing.Color.Black;
            this.txtWrightOff.Location = new System.Drawing.Point(70, 49);
            this.txtWrightOff.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtWrightOff.Name = "txtWrightOff";
            this.txtWrightOff.ShortcutsEnabled = false;
            this.txtWrightOff.Size = new System.Drawing.Size(80, 21);
            this.txtWrightOff.TabIndex = 2;
            this.txtWrightOff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label40.Location = new System.Drawing.Point(7, 20);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(83, 15);
            this.label40.TabIndex = 0;
            this.label40.Text = "CC Comm % :";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.Location = new System.Drawing.Point(7, 51);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(59, 15);
            this.label39.TabIndex = 0;
            this.label39.Text = "Write Off :";
            // 
            // txtcccom
            // 
            this.txtcccom.BackColor = System.Drawing.Color.White;
            this.txtcccom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcccom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcccom.ForeColor = System.Drawing.Color.Black;
            this.txtcccom.Location = new System.Drawing.Point(93, 18);
            this.txtcccom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtcccom.Name = "txtcccom";
            this.txtcccom.ShortcutsEnabled = false;
            this.txtcccom.Size = new System.Drawing.Size(57, 21);
            this.txtcccom.TabIndex = 1;
            this.txtcccom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.chkRepackValidate);
            this.groupBox10.Controls.Add(this.chkBill);
            this.groupBox10.Controls.Add(this.chkInExPrice);
            this.groupBox10.Controls.Add(this.chkAllowNegativeBal);
            this.groupBox10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox10.Location = new System.Drawing.Point(150, 101);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(155, 97);
            this.groupBox10.TabIndex = 73;
            this.groupBox10.TabStop = false;
            // 
            // chkRepackValidate
            // 
            this.chkRepackValidate.AutoSize = true;
            this.chkRepackValidate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkRepackValidate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRepackValidate.Location = new System.Drawing.Point(14, 76);
            this.chkRepackValidate.Name = "chkRepackValidate";
            this.chkRepackValidate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkRepackValidate.Size = new System.Drawing.Size(132, 19);
            this.chkRepackValidate.TabIndex = 53;
            this.chkRepackValidate.Text = "Repacking Validate";
            this.chkRepackValidate.UseVisualStyleBackColor = true;
            // 
            // chkBill
            // 
            this.chkBill.AutoSize = true;
            this.chkBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBill.Location = new System.Drawing.Point(14, 15);
            this.chkBill.Name = "chkBill";
            this.chkBill.Size = new System.Drawing.Size(119, 19);
            this.chkBill.TabIndex = 1;
            this.chkBill.Text = "GRN to Bill Open";
            this.chkBill.UseVisualStyleBackColor = true;
            // 
            // chkInExPrice
            // 
            this.chkInExPrice.AutoSize = true;
            this.chkInExPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInExPrice.Location = new System.Drawing.Point(14, 56);
            this.chkInExPrice.Name = "chkInExPrice";
            this.chkInExPrice.Size = new System.Drawing.Size(111, 19);
            this.chkInExPrice.TabIndex = 3;
            this.chkInExPrice.Text = "Inclusive (GRN)";
            this.chkInExPrice.UseVisualStyleBackColor = true;
            // 
            // chkAllowNegativeBal
            // 
            this.chkAllowNegativeBal.AutoSize = true;
            this.chkAllowNegativeBal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllowNegativeBal.Location = new System.Drawing.Point(14, 36);
            this.chkAllowNegativeBal.Name = "chkAllowNegativeBal";
            this.chkAllowNegativeBal.Size = new System.Drawing.Size(127, 19);
            this.chkAllowNegativeBal.TabIndex = 2;
            this.chkAllowNegativeBal.Text = "Allow Negative Bal";
            this.chkAllowNegativeBal.UseVisualStyleBackColor = true;
            // 
            // gbTrackPoint
            // 
            this.gbTrackPoint.Controls.Add(this.label31);
            this.gbTrackPoint.Controls.Add(this.label32);
            this.gbTrackPoint.Controls.Add(this.txtPerPointAmount);
            this.gbTrackPoint.Controls.Add(this.label33);
            this.gbTrackPoint.Controls.Add(this.label20);
            this.gbTrackPoint.Controls.Add(this.label18);
            this.gbTrackPoint.Controls.Add(this.txtTrackPoint);
            this.gbTrackPoint.Controls.Add(this.label21);
            this.gbTrackPoint.Controls.Add(this.txtTrackAmount);
            this.gbTrackPoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTrackPoint.Location = new System.Drawing.Point(202, 275);
            this.gbTrackPoint.Name = "gbTrackPoint";
            this.gbTrackPoint.Size = new System.Drawing.Size(280, 75);
            this.gbTrackPoint.TabIndex = 76;
            this.gbTrackPoint.TabStop = false;
            this.gbTrackPoint.Text = "Customer Track Point";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.Location = new System.Drawing.Point(130, 24);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(14, 15);
            this.label31.TabIndex = 25;
            this.label31.Text = "=";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(210, 24);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(49, 15);
            this.label32.TabIndex = 24;
            this.label32.Text = "Amount";
            // 
            // txtPerPointAmount
            // 
            this.txtPerPointAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPerPointAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPerPointAmount.Location = new System.Drawing.Point(148, 22);
            this.txtPerPointAmount.MaxLength = 180;
            this.txtPerPointAmount.Name = "txtPerPointAmount";
            this.txtPerPointAmount.ShortcutsEnabled = false;
            this.txtPerPointAmount.Size = new System.Drawing.Size(57, 21);
            this.txtPerPointAmount.TabIndex = 1;
            this.txtPerPointAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(73, 24);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(57, 15);
            this.label33.TabIndex = 22;
            this.label33.Text = "Per.Point";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(130, 48);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(14, 15);
            this.label20.TabIndex = 20;
            this.label20.Text = "=";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(210, 48);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(35, 15);
            this.label18.TabIndex = 19;
            this.label18.Text = "Point";
            // 
            // txtTrackPoint
            // 
            this.txtTrackPoint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrackPoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrackPoint.Location = new System.Drawing.Point(148, 46);
            this.txtTrackPoint.MaxLength = 180;
            this.txtTrackPoint.Name = "txtTrackPoint";
            this.txtTrackPoint.ShortcutsEnabled = false;
            this.txtTrackPoint.Size = new System.Drawing.Size(57, 21);
            this.txtTrackPoint.TabIndex = 3;
            this.txtTrackPoint.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(81, 48);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(49, 15);
            this.label21.TabIndex = 17;
            this.label21.Text = "Amount";
            // 
            // txtTrackAmount
            // 
            this.txtTrackAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrackAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrackAmount.Location = new System.Drawing.Point(21, 46);
            this.txtTrackAmount.MaxLength = 180;
            this.txtTrackAmount.Name = "txtTrackAmount";
            this.txtTrackAmount.ShortcutsEnabled = false;
            this.txtTrackAmount.Size = new System.Drawing.Size(57, 21);
            this.txtTrackAmount.TabIndex = 2;
            this.txtTrackAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.chkCustOSPopup);
            this.groupBox9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox9.ForeColor = System.Drawing.Color.Black;
            this.groupBox9.Location = new System.Drawing.Point(340, 229);
            this.groupBox9.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox9.Size = new System.Drawing.Size(155, 46);
            this.groupBox9.TabIndex = 68;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Customer O/S Popup";
            // 
            // chkCustOSPopup
            // 
            this.chkCustOSPopup.AutoSize = true;
            this.chkCustOSPopup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCustOSPopup.Location = new System.Drawing.Point(31, 19);
            this.chkCustOSPopup.Name = "chkCustOSPopup";
            this.chkCustOSPopup.Size = new System.Drawing.Size(79, 19);
            this.chkCustOSPopup.TabIndex = 1;
            this.chkCustOSPopup.Text = "Yes / No";
            this.chkCustOSPopup.UseVisualStyleBackColor = true;
            // 
            // gbStockOnly
            // 
            this.gbStockOnly.Controls.Add(this.rbStockOnlyYes);
            this.gbStockOnly.Controls.Add(this.rbStockOnlyNo);
            this.gbStockOnly.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbStockOnly.ForeColor = System.Drawing.Color.Black;
            this.gbStockOnly.Location = new System.Drawing.Point(2, 270);
            this.gbStockOnly.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbStockOnly.Name = "gbStockOnly";
            this.gbStockOnly.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbStockOnly.Size = new System.Drawing.Size(193, 41);
            this.gbStockOnly.TabIndex = 70;
            this.gbStockOnly.TabStop = false;
            this.gbStockOnly.Text = "Stock Only Product";
            // 
            // rbStockOnlyYes
            // 
            this.rbStockOnlyYes.AutoSize = true;
            this.rbStockOnlyYes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbStockOnlyYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbStockOnlyYes.Location = new System.Drawing.Point(46, 16);
            this.rbStockOnlyYes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbStockOnlyYes.Name = "rbStockOnlyYes";
            this.rbStockOnlyYes.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rbStockOnlyYes.Size = new System.Drawing.Size(44, 19);
            this.rbStockOnlyYes.TabIndex = 1;
            this.rbStockOnlyYes.TabStop = true;
            this.rbStockOnlyYes.Text = "Yes";
            this.rbStockOnlyYes.UseVisualStyleBackColor = true;
            // 
            // rbStockOnlyNo
            // 
            this.rbStockOnlyNo.AutoSize = true;
            this.rbStockOnlyNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbStockOnlyNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbStockOnlyNo.Location = new System.Drawing.Point(108, 16);
            this.rbStockOnlyNo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rbStockOnlyNo.Name = "rbStockOnlyNo";
            this.rbStockOnlyNo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rbStockOnlyNo.Size = new System.Drawing.Size(40, 19);
            this.rbStockOnlyNo.TabIndex = 2;
            this.rbStockOnlyNo.TabStop = true;
            this.rbStockOnlyNo.Text = "No";
            this.rbStockOnlyNo.UseVisualStyleBackColor = true;
            // 
            // GbBarcoddGRN
            // 
            this.GbBarcoddGRN.Controls.Add(this.rdoBarcodeGRNYes);
            this.GbBarcoddGRN.Controls.Add(this.rdoBarcodeGRNNo);
            this.GbBarcoddGRN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GbBarcoddGRN.ForeColor = System.Drawing.Color.Black;
            this.GbBarcoddGRN.Location = new System.Drawing.Point(227, 348);
            this.GbBarcoddGRN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.GbBarcoddGRN.Name = "GbBarcoddGRN";
            this.GbBarcoddGRN.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.GbBarcoddGRN.Size = new System.Drawing.Size(177, 59);
            this.GbBarcoddGRN.TabIndex = 71;
            this.GbBarcoddGRN.TabStop = false;
            this.GbBarcoddGRN.Text = "Barcode Print GRN";
            // 
            // rdoBarcodeGRNYes
            // 
            this.rdoBarcodeGRNYes.AutoSize = true;
            this.rdoBarcodeGRNYes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoBarcodeGRNYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoBarcodeGRNYes.Location = new System.Drawing.Point(25, 26);
            this.rdoBarcodeGRNYes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdoBarcodeGRNYes.Name = "rdoBarcodeGRNYes";
            this.rdoBarcodeGRNYes.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rdoBarcodeGRNYes.Size = new System.Drawing.Size(53, 19);
            this.rdoBarcodeGRNYes.TabIndex = 1;
            this.rdoBarcodeGRNYes.TabStop = true;
            this.rdoBarcodeGRNYes.Text = "Allow";
            this.rdoBarcodeGRNYes.UseVisualStyleBackColor = true;
            // 
            // rdoBarcodeGRNNo
            // 
            this.rdoBarcodeGRNNo.AutoSize = true;
            this.rdoBarcodeGRNNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoBarcodeGRNNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoBarcodeGRNNo.Location = new System.Drawing.Point(89, 26);
            this.rdoBarcodeGRNNo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdoBarcodeGRNNo.Name = "rdoBarcodeGRNNo";
            this.rdoBarcodeGRNNo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rdoBarcodeGRNNo.Size = new System.Drawing.Size(56, 19);
            this.rdoBarcodeGRNNo.TabIndex = 2;
            this.rdoBarcodeGRNNo.TabStop = true;
            this.rdoBarcodeGRNNo.Text = "Never";
            this.rdoBarcodeGRNNo.UseVisualStyleBackColor = true;
            // 
            // gbautochque
            // 
            this.gbautochque.Controls.Add(this.cmbDashBoardAutoUpdate);
            this.gbautochque.Controls.Add(this.pnlL999);
            this.gbautochque.Controls.Add(this.nudAutoBKDelete);
            this.gbautochque.Controls.Add(this.NudBackUpremainder);
            this.gbautochque.Controls.Add(this.cmbRemainPostCheque);
            this.gbautochque.Controls.Add(this.NudAutoclear);
            this.gbautochque.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbautochque.Location = new System.Drawing.Point(3, 365);
            this.gbautochque.Name = "gbautochque";
            this.gbautochque.Size = new System.Drawing.Size(219, 179);
            this.gbautochque.TabIndex = 75;
            this.gbautochque.TabStop = false;
            this.gbautochque.Text = "Reminder";
            // 
            // cmbDashBoardAutoUpdate
            // 
            this.cmbDashBoardAutoUpdate.BackColor = System.Drawing.Color.White;
            this.cmbDashBoardAutoUpdate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDashBoardAutoUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDashBoardAutoUpdate.ForeColor = System.Drawing.Color.Black;
            this.cmbDashBoardAutoUpdate.FormattingEnabled = true;
            this.cmbDashBoardAutoUpdate.Items.AddRange(new object[] {
            "1",
            "3",
            "5",
            "10",
            "15",
            "30",
            "45",
            "60",
            "75",
            "90",
            "105",
            "120"});
            this.cmbDashBoardAutoUpdate.Location = new System.Drawing.Point(167, 141);
            this.cmbDashBoardAutoUpdate.Name = "cmbDashBoardAutoUpdate";
            this.cmbDashBoardAutoUpdate.Size = new System.Drawing.Size(46, 23);
            this.cmbDashBoardAutoUpdate.TabIndex = 55;
            // 
            // pnlL999
            // 
            this.pnlL999.Controls.Add(this.label54);
            this.pnlL999.Controls.Add(this.label22);
            this.pnlL999.Controls.Add(this.label44);
            this.pnlL999.Controls.Add(this.lblBackupremainder);
            this.pnlL999.Controls.Add(this.label37);
            this.pnlL999.Location = new System.Drawing.Point(4, 19);
            this.pnlL999.Name = "pnlL999";
            this.pnlL999.Size = new System.Drawing.Size(159, 154);
            this.pnlL999.TabIndex = 34;
            // 
            // label54
            // 
            this.label54.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label54.AutoSize = true;
            this.label54.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label54.ForeColor = System.Drawing.Color.Black;
            this.label54.Location = new System.Drawing.Point(8, 117);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(145, 30);
            this.label54.TabIndex = 56;
            this.label54.Text = "Dash Board Auto Update \r\nIntraval in Minutes :";
            this.label54.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label22
            // 
            this.label22.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(74, 33);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(83, 15);
            this.label22.TabIndex = 16;
            this.label22.Text = "Post Cheque :";
            // 
            // label44
            // 
            this.label44.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.ForeColor = System.Drawing.Color.Black;
            this.label44.Location = new System.Drawing.Point(35, 92);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(122, 15);
            this.label44.TabIndex = 55;
            this.label44.Text = "Auto BackUp Delete :";
            // 
            // lblBackupremainder
            // 
            this.lblBackupremainder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBackupremainder.AutoSize = true;
            this.lblBackupremainder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBackupremainder.ForeColor = System.Drawing.Color.Black;
            this.lblBackupremainder.Location = new System.Drawing.Point(61, 62);
            this.lblBackupremainder.Name = "lblBackupremainder";
            this.lblBackupremainder.Size = new System.Drawing.Size(96, 15);
            this.lblBackupremainder.TabIndex = 52;
            this.lblBackupremainder.Text = "Auto BackUp in :";
            // 
            // label37
            // 
            this.label37.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.Location = new System.Drawing.Point(25, 6);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(132, 15);
            this.label37.TabIndex = 16;
            this.label37.Text = "Auto Clearing Cheque :";
            // 
            // nudAutoBKDelete
            // 
            this.nudAutoBKDelete.BackColor = System.Drawing.Color.White;
            this.nudAutoBKDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudAutoBKDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudAutoBKDelete.ForeColor = System.Drawing.Color.Black;
            this.nudAutoBKDelete.Location = new System.Drawing.Point(168, 109);
            this.nudAutoBKDelete.Name = "nudAutoBKDelete";
            this.nudAutoBKDelete.Size = new System.Drawing.Size(44, 22);
            this.nudAutoBKDelete.TabIndex = 54;
            this.nudAutoBKDelete.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudAutoBKDelete.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // NudBackUpremainder
            // 
            this.NudBackUpremainder.BackColor = System.Drawing.Color.White;
            this.NudBackUpremainder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NudBackUpremainder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NudBackUpremainder.ForeColor = System.Drawing.Color.Black;
            this.NudBackUpremainder.Location = new System.Drawing.Point(168, 79);
            this.NudBackUpremainder.Name = "NudBackUpremainder";
            this.NudBackUpremainder.Size = new System.Drawing.Size(44, 22);
            this.NudBackUpremainder.TabIndex = 51;
            this.NudBackUpremainder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.NudBackUpremainder.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // cmbRemainPostCheque
            // 
            this.cmbRemainPostCheque.BackColor = System.Drawing.Color.White;
            this.cmbRemainPostCheque.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRemainPostCheque.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRemainPostCheque.ForeColor = System.Drawing.Color.Black;
            this.cmbRemainPostCheque.FormattingEnabled = true;
            this.cmbRemainPostCheque.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9"});
            this.cmbRemainPostCheque.Location = new System.Drawing.Point(168, 49);
            this.cmbRemainPostCheque.Name = "cmbRemainPostCheque";
            this.cmbRemainPostCheque.Size = new System.Drawing.Size(44, 23);
            this.cmbRemainPostCheque.TabIndex = 2;
            // 
            // NudAutoclear
            // 
            this.NudAutoclear.BackColor = System.Drawing.Color.White;
            this.NudAutoclear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NudAutoclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NudAutoclear.ForeColor = System.Drawing.Color.Black;
            this.NudAutoclear.Location = new System.Drawing.Point(168, 23);
            this.NudAutoclear.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.NudAutoclear.Name = "NudAutoclear";
            this.NudAutoclear.Size = new System.Drawing.Size(44, 21);
            this.NudAutoclear.TabIndex = 1;
            this.NudAutoclear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.NudAutoclear.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // gbshotexpiry
            // 
            this.gbshotexpiry.Controls.Add(this.cmbExpiryDays);
            this.gbshotexpiry.Controls.Add(this.label23);
            this.gbshotexpiry.Controls.Add(this.txtShotExpiry);
            this.gbshotexpiry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbshotexpiry.Location = new System.Drawing.Point(5, 312);
            this.gbshotexpiry.Name = "gbshotexpiry";
            this.gbshotexpiry.Size = new System.Drawing.Size(190, 52);
            this.gbshotexpiry.TabIndex = 72;
            this.gbshotexpiry.TabStop = false;
            this.gbshotexpiry.Text = "Short Expiry ";
            // 
            // cmbExpiryDays
            // 
            this.cmbExpiryDays.BackColor = System.Drawing.Color.White;
            this.cmbExpiryDays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExpiryDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbExpiryDays.ForeColor = System.Drawing.Color.Black;
            this.cmbExpiryDays.FormattingEnabled = true;
            this.cmbExpiryDays.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9"});
            this.cmbExpiryDays.Location = new System.Drawing.Point(129, 20);
            this.cmbExpiryDays.Name = "cmbExpiryDays";
            this.cmbExpiryDays.Size = new System.Drawing.Size(42, 23);
            this.cmbExpiryDays.TabIndex = 2;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(21, 23);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(40, 15);
            this.label23.TabIndex = 17;
            this.label23.Text = "Days :";
            // 
            // txtShotExpiry
            // 
            this.txtShotExpiry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtShotExpiry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtShotExpiry.Location = new System.Drawing.Point(64, 21);
            this.txtShotExpiry.MaxLength = 180;
            this.txtShotExpiry.Name = "txtShotExpiry";
            this.txtShotExpiry.ShortcutsEnabled = false;
            this.txtShotExpiry.Size = new System.Drawing.Size(44, 21);
            this.txtShotExpiry.TabIndex = 1;
            this.txtShotExpiry.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.label36);
            this.groupBox11.Controls.Add(this.label35);
            this.groupBox11.Controls.Add(this.cmbQtyDigits);
            this.groupBox11.Controls.Add(this.cmbDecimaldigit);
            this.groupBox11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox11.ForeColor = System.Drawing.Color.Black;
            this.groupBox11.Location = new System.Drawing.Point(498, 228);
            this.groupBox11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox11.Size = new System.Drawing.Size(273, 46);
            this.groupBox11.TabIndex = 69;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "Decimal Digits";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.Location = new System.Drawing.Point(136, 21);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(30, 15);
            this.label36.TabIndex = 4;
            this.label36.Text = "Qty :";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(37, 21);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(30, 15);
            this.label35.TabIndex = 3;
            this.label35.Text = "Val :";
            // 
            // cmbQtyDigits
            // 
            this.cmbQtyDigits.BackColor = System.Drawing.Color.White;
            this.cmbQtyDigits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQtyDigits.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbQtyDigits.ForeColor = System.Drawing.Color.Black;
            this.cmbQtyDigits.FormattingEnabled = true;
            this.cmbQtyDigits.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.cmbQtyDigits.Location = new System.Drawing.Point(170, 18);
            this.cmbQtyDigits.Name = "cmbQtyDigits";
            this.cmbQtyDigits.Size = new System.Drawing.Size(42, 23);
            this.cmbQtyDigits.TabIndex = 2;
            // 
            // cmbDecimaldigit
            // 
            this.cmbDecimaldigit.BackColor = System.Drawing.Color.White;
            this.cmbDecimaldigit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDecimaldigit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDecimaldigit.ForeColor = System.Drawing.Color.Black;
            this.cmbDecimaldigit.FormattingEnabled = true;
            this.cmbDecimaldigit.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.cmbDecimaldigit.Location = new System.Drawing.Point(72, 18);
            this.cmbDecimaldigit.Name = "cmbDecimaldigit";
            this.cmbDecimaldigit.Size = new System.Drawing.Size(42, 23);
            this.cmbDecimaldigit.TabIndex = 1;
            // 
            // gbChangeCase
            // 
            this.gbChangeCase.Controls.Add(this.cmbChangeCase);
            this.gbChangeCase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbChangeCase.ForeColor = System.Drawing.Color.Black;
            this.gbChangeCase.Location = new System.Drawing.Point(4, 223);
            this.gbChangeCase.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbChangeCase.Name = "gbChangeCase";
            this.gbChangeCase.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbChangeCase.Size = new System.Drawing.Size(191, 46);
            this.gbChangeCase.TabIndex = 67;
            this.gbChangeCase.TabStop = false;
            this.gbChangeCase.Text = "Change Case";
            // 
            // cmbChangeCase
            // 
            this.cmbChangeCase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChangeCase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbChangeCase.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChangeCase.ForeColor = System.Drawing.Color.Black;
            this.cmbChangeCase.FormattingEnabled = true;
            this.cmbChangeCase.Items.AddRange(new object[] {
            "Upper Case",
            "Lower Case",
            "Title Case",
            "No Case"});
            this.cmbChangeCase.Location = new System.Drawing.Point(12, 16);
            this.cmbChangeCase.Name = "cmbChangeCase";
            this.cmbChangeCase.Size = new System.Drawing.Size(172, 23);
            this.cmbChangeCase.TabIndex = 1;
            // 
            // gbRoundOffType
            // 
            this.gbRoundOffType.Controls.Add(this.pnlL11);
            this.gbRoundOffType.Controls.Add(this.lblRoundOffAmount);
            this.gbRoundOffType.Controls.Add(this.txtRoundOffAmount);
            this.gbRoundOffType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRoundOffType.ForeColor = System.Drawing.Color.Black;
            this.gbRoundOffType.Location = new System.Drawing.Point(3, 99);
            this.gbRoundOffType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbRoundOffType.Name = "gbRoundOffType";
            this.gbRoundOffType.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbRoundOffType.Size = new System.Drawing.Size(141, 122);
            this.gbRoundOffType.TabIndex = 65;
            this.gbRoundOffType.TabStop = false;
            this.gbRoundOffType.Text = "Round Off Type";
            // 
            // pnlL11
            // 
            this.pnlL11.Controls.Add(this.rdoLowest);
            this.pnlL11.Controls.Add(this.rdoNearest);
            this.pnlL11.Controls.Add(this.rdoHighest);
            this.pnlL11.Location = new System.Drawing.Point(8, 17);
            this.pnlL11.Name = "pnlL11";
            this.pnlL11.Size = new System.Drawing.Size(124, 74);
            this.pnlL11.TabIndex = 0;
            // 
            // rdoLowest
            // 
            this.rdoLowest.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoLowest.AutoSize = true;
            this.rdoLowest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoLowest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoLowest.Location = new System.Drawing.Point(28, 29);
            this.rdoLowest.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdoLowest.Name = "rdoLowest";
            this.rdoLowest.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rdoLowest.Size = new System.Drawing.Size(63, 19);
            this.rdoLowest.TabIndex = 0;
            this.rdoLowest.TabStop = true;
            this.rdoLowest.Text = "Lowest";
            this.rdoLowest.UseVisualStyleBackColor = true;
            // 
            // rdoNearest
            // 
            this.rdoNearest.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoNearest.AutoSize = true;
            this.rdoNearest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoNearest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoNearest.Location = new System.Drawing.Point(28, 5);
            this.rdoNearest.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdoNearest.Name = "rdoNearest";
            this.rdoNearest.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rdoNearest.Size = new System.Drawing.Size(67, 19);
            this.rdoNearest.TabIndex = 0;
            this.rdoNearest.TabStop = true;
            this.rdoNearest.Text = "Nearest";
            this.rdoNearest.UseVisualStyleBackColor = true;
            // 
            // rdoHighest
            // 
            this.rdoHighest.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.rdoHighest.AutoSize = true;
            this.rdoHighest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdoHighest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoHighest.Location = new System.Drawing.Point(28, 51);
            this.rdoHighest.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rdoHighest.Name = "rdoHighest";
            this.rdoHighest.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rdoHighest.Size = new System.Drawing.Size(66, 19);
            this.rdoHighest.TabIndex = 0;
            this.rdoHighest.TabStop = true;
            this.rdoHighest.Text = "Highest";
            this.rdoHighest.UseVisualStyleBackColor = true;
            // 
            // lblRoundOffAmount
            // 
            this.lblRoundOffAmount.AutoSize = true;
            this.lblRoundOffAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoundOffAmount.Location = new System.Drawing.Point(5, 98);
            this.lblRoundOffAmount.Name = "lblRoundOffAmount";
            this.lblRoundOffAmount.Size = new System.Drawing.Size(55, 15);
            this.lblRoundOffAmount.TabIndex = 0;
            this.lblRoundOffAmount.Text = "Amount :";
            // 
            // txtRoundOffAmount
            // 
            this.txtRoundOffAmount.BackColor = System.Drawing.Color.White;
            this.txtRoundOffAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRoundOffAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoundOffAmount.ForeColor = System.Drawing.Color.Black;
            this.txtRoundOffAmount.Location = new System.Drawing.Point(61, 96);
            this.txtRoundOffAmount.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRoundOffAmount.Name = "txtRoundOffAmount";
            this.txtRoundOffAmount.ShortcutsEnabled = false;
            this.txtRoundOffAmount.Size = new System.Drawing.Size(70, 21);
            this.txtRoundOffAmount.TabIndex = 1;
            this.txtRoundOffAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.txtGenSetServerName);
            this.groupBox6.Controls.Add(this.cmdGenSetReset);
            this.groupBox6.Controls.Add(this.cmdGenSetConnect);
            this.groupBox6.Controls.Add(this.txtGenSetPwd);
            this.groupBox6.Controls.Add(this.txtGenSetUserName);
            this.groupBox6.Controls.Add(this.label12);
            this.groupBox6.Controls.Add(this.label17);
            this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox6.Location = new System.Drawing.Point(3, 3);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(323, 96);
            this.groupBox6.TabIndex = 9;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Login";
            // 
            // txtGenSetServerName
            // 
            this.txtGenSetServerName.BackColor = System.Drawing.Color.White;
            this.txtGenSetServerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenSetServerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGenSetServerName.ForeColor = System.Drawing.Color.Black;
            this.txtGenSetServerName.Location = new System.Drawing.Point(111, 15);
            this.txtGenSetServerName.Name = "txtGenSetServerName";
            this.txtGenSetServerName.Size = new System.Drawing.Size(200, 22);
            this.txtGenSetServerName.TabIndex = 1;
            this.txtGenSetServerName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGenSetServerName_KeyDown);
            // 
            // cmdGenSetReset
            // 
            this.cmdGenSetReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdGenSetReset.Location = new System.Drawing.Point(172, 63);
            this.cmdGenSetReset.Name = "cmdGenSetReset";
            this.cmdGenSetReset.Size = new System.Drawing.Size(70, 26);
            this.cmdGenSetReset.TabIndex = 5;
            this.cmdGenSetReset.Text = "&Reset";
            this.cmdGenSetReset.UseVisualStyleBackColor = true;
            this.cmdGenSetReset.Click += new System.EventHandler(this.cmdGenSetReset_Click);
            // 
            // cmdGenSetConnect
            // 
            this.cmdGenSetConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdGenSetConnect.Location = new System.Drawing.Point(99, 63);
            this.cmdGenSetConnect.Name = "cmdGenSetConnect";
            this.cmdGenSetConnect.Size = new System.Drawing.Size(70, 26);
            this.cmdGenSetConnect.TabIndex = 4;
            this.cmdGenSetConnect.Text = "&Connect";
            this.cmdGenSetConnect.UseVisualStyleBackColor = true;
            this.cmdGenSetConnect.Click += new System.EventHandler(this.cmdGenSetConnect_Click);
            // 
            // txtGenSetPwd
            // 
            this.txtGenSetPwd.BackColor = System.Drawing.Color.White;
            this.txtGenSetPwd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenSetPwd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGenSetPwd.ForeColor = System.Drawing.Color.Black;
            this.txtGenSetPwd.Location = new System.Drawing.Point(211, 37);
            this.txtGenSetPwd.Name = "txtGenSetPwd";
            this.txtGenSetPwd.PasswordChar = '*';
            this.txtGenSetPwd.Size = new System.Drawing.Size(100, 22);
            this.txtGenSetPwd.TabIndex = 3;
            this.txtGenSetPwd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGenSetServerName_KeyDown);
            // 
            // txtGenSetUserName
            // 
            this.txtGenSetUserName.BackColor = System.Drawing.Color.White;
            this.txtGenSetUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenSetUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGenSetUserName.ForeColor = System.Drawing.Color.Black;
            this.txtGenSetUserName.Location = new System.Drawing.Point(111, 37);
            this.txtGenSetUserName.Name = "txtGenSetUserName";
            this.txtGenSetUserName.Size = new System.Drawing.Size(100, 22);
            this.txtGenSetUserName.TabIndex = 2;
            this.txtGenSetUserName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGenSetServerName_KeyDown);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 40);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(100, 16);
            this.label12.TabIndex = 1;
            this.label12.Text = "U.Name / Pwd :";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(15, 16);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(94, 16);
            this.label17.TabIndex = 0;
            this.label17.Text = "Server Name :";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.cmdGenSetLoad);
            this.groupBox7.Controls.Add(this.cmbGenSetDBNames);
            this.groupBox7.Controls.Add(this.label19);
            this.groupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox7.Location = new System.Drawing.Point(329, 3);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(443, 96);
            this.groupBox7.TabIndex = 10;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "DB Detail";
            // 
            // cmdGenSetLoad
            // 
            this.cmdGenSetLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdGenSetLoad.Location = new System.Drawing.Point(144, 52);
            this.cmdGenSetLoad.Name = "cmdGenSetLoad";
            this.cmdGenSetLoad.Size = new System.Drawing.Size(113, 25);
            this.cmdGenSetLoad.TabIndex = 2;
            this.cmdGenSetLoad.Text = "&Load";
            this.cmdGenSetLoad.UseVisualStyleBackColor = true;
            this.cmdGenSetLoad.Click += new System.EventHandler(this.cmdGenSetLoad_Click);
            // 
            // cmbGenSetDBNames
            // 
            this.cmbGenSetDBNames.DropDownHeight = 150;
            this.cmbGenSetDBNames.DropDownWidth = 150;
            this.cmbGenSetDBNames.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbGenSetDBNames.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGenSetDBNames.ForeColor = System.Drawing.Color.Black;
            this.cmbGenSetDBNames.FormattingEnabled = true;
            this.cmbGenSetDBNames.IntegralHeight = false;
            this.cmbGenSetDBNames.Location = new System.Drawing.Point(124, 18);
            this.cmbGenSetDBNames.Name = "cmbGenSetDBNames";
            this.cmbGenSetDBNames.Size = new System.Drawing.Size(276, 24);
            this.cmbGenSetDBNames.TabIndex = 1;
            this.cmbGenSetDBNames.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGenSetServerName_KeyDown);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(6, 19);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(115, 16);
            this.label19.TabIndex = 0;
            this.label19.Text = "DataBase Name :";
            // 
            // treeMaster
            // 
            this.treeMaster.ForeColor = System.Drawing.SystemColors.Desktop;
            this.treeMaster.Location = new System.Drawing.Point(1, 1);
            this.treeMaster.Name = "treeMaster";
            this.treeMaster.Size = new System.Drawing.Size(771, 425);
            this.treeMaster.TabIndex = 2;
            this.treeMaster.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // treePurchase
            // 
            this.treePurchase.ForeColor = System.Drawing.SystemColors.Desktop;
            this.treePurchase.Location = new System.Drawing.Point(1, 1);
            this.treePurchase.Name = "treePurchase";
            this.treePurchase.Size = new System.Drawing.Size(771, 423);
            this.treePurchase.TabIndex = 3;
            this.treePurchase.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // treeSales
            // 
            this.treeSales.Location = new System.Drawing.Point(1, 1);
            this.treeSales.Name = "treeSales";
            this.treeSales.Size = new System.Drawing.Size(771, 424);
            this.treeSales.TabIndex = 3;
            this.treeSales.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // treeInventory
            // 
            this.treeInventory.Location = new System.Drawing.Point(1, 1);
            this.treeInventory.Name = "treeInventory";
            this.treeInventory.Size = new System.Drawing.Size(771, 424);
            this.treeInventory.TabIndex = 3;
            this.treeInventory.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // treeAccounts
            // 
            this.treeAccounts.Location = new System.Drawing.Point(1, 1);
            this.treeAccounts.Name = "treeAccounts";
            this.treeAccounts.Size = new System.Drawing.Size(771, 424);
            this.treeAccounts.TabIndex = 3;
            this.treeAccounts.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // treeToolsAndConfig
            // 
            this.treeToolsAndConfig.Location = new System.Drawing.Point(1, 1);
            this.treeToolsAndConfig.Name = "treeToolsAndConfig";
            this.treeToolsAndConfig.Size = new System.Drawing.Size(771, 425);
            this.treeToolsAndConfig.TabIndex = 3;
            this.treeToolsAndConfig.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // treeViewsAndRep
            // 
            this.treeViewsAndRep.Location = new System.Drawing.Point(1, 1);
            this.treeViewsAndRep.Name = "treeViewsAndRep";
            this.treeViewsAndRep.Size = new System.Drawing.Size(771, 425);
            this.treeViewsAndRep.TabIndex = 3;
            this.treeViewsAndRep.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // treeReports
            // 
            this.treeReports.Location = new System.Drawing.Point(1, 1);
            this.treeReports.Name = "treeReports";
            this.treeReports.Size = new System.Drawing.Size(771, 426);
            this.treeReports.TabIndex = 3;
            this.treeReports.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // treeFinReports
            // 
            this.treeFinReports.Location = new System.Drawing.Point(1, 1);
            this.treeFinReports.Name = "treeFinReports";
            this.treeFinReports.Size = new System.Drawing.Size(771, 425);
            this.treeFinReports.TabIndex = 3;
            this.treeFinReports.TriStateStyleProperty = GKBS.Shine.Controls.TriStateTreeView.TriStateStyles.Standard;
            // 
            // frmEncriptAndDecript
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(784, 586);
            this.Controls.Add(this.pnlcmd);
            this.Controls.Add(this.pnlLogin);
            this.Controls.Add(this.pnlEncryptDecrypt);
            this.Controls.Add(this.pnlMapRole);
            this.Controls.Add(this.pnlGeneralSettings);
            this.Controls.Add(this.pnlClintInfoShow);
            this.Controls.Add(this.pnlDB);
            this.Controls.Add(this.pnlClientSysinfo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(800, 625);
            this.MinimumSize = new System.Drawing.Size(800, 625);
            this.Name = "frmEncriptAndDecript";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GKS Utility";
            this.Load += new System.EventHandler(this.frmEncriptAndDecript_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmEncriptAndDecript_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.ErrorSet)).EndInit();
            this.pnlDB.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tcView.ResumeLayout(false);
            this.tcQuery.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewDetail)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.pnlcmd.ResumeLayout(false);
            this.gbED.ResumeLayout(false);
            this.gbED.PerformLayout();
            this.gbEDPassword.ResumeLayout(false);
            this.gbEDPassword.PerformLayout();
            this.pnlEncryptDecrypt.ResumeLayout(false);
            this.gbLogin.ResumeLayout(false);
            this.gbLogin.PerformLayout();
            this.pnlLogin.ResumeLayout(false);
            this.pnlClientSysinfo.ResumeLayout(false);
            this.gbCreateRegisty.ResumeLayout(false);
            this.gbCreateRegisty.PerformLayout();
            this.gbClientInfo.ResumeLayout(false);
            this.gbClientInfo.PerformLayout();
            this.pnlClintInfoShow.ResumeLayout(false);
            this.gbClientInfoGrid.ResumeLayout(false);
            this.gbClientInfoGrid.PerformLayout();
            this.gbAcDc.ResumeLayout(false);
            this.gbAcDc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientInfoLoad)).EndInit();
            this.pnlMapRole.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tapReports.ResumeLayout(false);
            this.Masters.ResumeLayout(false);
            this.Purchase.ResumeLayout(false);
            this.Sales.ResumeLayout(false);
            this.Inventory.ResumeLayout(false);
            this.Account.ResumeLayout(false);
            this.ToolsAndConfiguration.ResumeLayout(false);
            this.ViewsAndReports.ResumeLayout(false);
            this.Reports.ResumeLayout(false);
            this.FinancialReports.ResumeLayout(false);
            this.pnlGeneralSettings.ResumeLayout(false);
            this.gbBillRoundOff.ResumeLayout(false);
            this.gbBillRoundOff.PerformLayout();
            this.groupBox14.ResumeLayout(false);
            this.groupBox14.PerformLayout();
            this.pnlL18.ResumeLayout(false);
            this.pnlL18.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAllowDaysColl)).EndInit();
            this.groupBox16.ResumeLayout(false);
            this.groupBox16.PerformLayout();
            this.gbRefNoMand.ResumeLayout(false);
            this.gbRefNoMand.PerformLayout();
            this.groupBox12.ResumeLayout(false);
            this.groupBox12.PerformLayout();
            this.gbAllow.ResumeLayout(false);
            this.pnlL350.ResumeLayout(false);
            this.pnlL350.PerformLayout();
            this.groupBox13.ResumeLayout(false);
            this.groupBox13.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.gbTrackPoint.ResumeLayout(false);
            this.gbTrackPoint.PerformLayout();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.gbStockOnly.ResumeLayout(false);
            this.gbStockOnly.PerformLayout();
            this.GbBarcoddGRN.ResumeLayout(false);
            this.GbBarcoddGRN.PerformLayout();
            this.gbautochque.ResumeLayout(false);
            this.pnlL999.ResumeLayout(false);
            this.pnlL999.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAutoBKDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudBackUpremainder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudAutoclear)).EndInit();
            this.gbshotexpiry.ResumeLayout(false);
            this.gbshotexpiry.PerformLayout();
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            this.gbChangeCase.ResumeLayout(false);
            this.gbRoundOffType.ResumeLayout(false);
            this.gbRoundOffType.PerformLayout();
            this.pnlL11.ResumeLayout(false);
            this.pnlL11.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        #region Developer Declaration
        public DataTable GetServerList()
        {
            DataTable dt_serverlist = new DataTable();
            try
            {
                SqlDataSourceEnumerator serverlist = SqlDataSourceEnumerator.Instance;
                dt_serverlist = serverlist.GetDataSources();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt_serverlist;
        }
        //
        //load network connected all servername list
        public void loaddetails()
        {
            txtServerName.Clear();
            txtServerName.Select();
            gbED.Enabled = false;
        }
        //connect and create a connection
        public void connect()
        {
            try
            {
                SqlConnectionStringBuilder con = new SqlConnectionStringBuilder();
                con.DataSource = txtServerName.Text.Trim();
                con.UserID = txtusername.Text.Trim();
                con.Password = txtPassword.Text.Trim();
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
                        cmbDB.DataSource = Dt;
                        cmbDB.DisplayMember = Dt.Columns[0].ColumnName;
                        cmbDB.SelectedIndex = -1;
                    }
                    else
                    {
                        cmbDB.DataSource = null;
                    }
                    MessageBox.Show("connected successfully", this.Text);
                    gbED.Enabled = true;
                    cmbDB.Focus();
                }
            }
            catch
            {
                throw;
            }
        }
        // load specific database in all table
        public void loadtable()
        {
            try
            {
                //cmb3.Items.Clear();
                SqlConnectionStringBuilder con = new SqlConnectionStringBuilder();
                con.DataSource = txtServerName.Text.Trim();
                con.UserID = txtusername.Text.Trim();
                con.Password = txtPassword.Text.Trim();
                con.InitialCatalog = cmbDB.Text.ToString();
                SqlConnection Conn = new SqlConnection(con.ToString());
                SqlCommand cmd = new SqlCommand("select name from sys.objects WHERE TYPE='U' order by name", Conn);
                Conn.Open();
                SqlDataAdapter ad = new SqlDataAdapter(cmd);
                dtAvaliable.Rows.Clear();
                ad.Fill(dtAvaliable);
                Conn.Close();
                txtTSP.Focus();
                //Loadcmb(dt);
                
            }
            catch
            {
                throw;
            }
        }
        //private void Loadcmb(DataTable dt)
        //{
        //    try
        //    {
        //        if (dt.Rows.Count > 0)
        //        {
        //            cmbDBDetail.DataSource = dt;
        //            cmbDBDetail.DisplayMember = dt.Columns[0].ColumnName;
        //            cmbDBDetail.SelectedIndex = -1;
        //        }
        //        else
        //        {
        //            cmbDBDetail.DataSource = null;
        //        }
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}
        //view table or storeprocedure details
        public void viewdetails()
        {
            try
            {
                richTextBox1.Clear();
                using (SqlConnection con = new SqlConnection("Data Source='" + txtServerName.Text.Trim() + "';Initial Catalog='" + cmbDB.Text.Trim() + "';user id='" + txtusername.Text + "';password='" + txtPassword.Text + "'"))
                {
                    if (chksp.Checked == true)
                    {
                        SqlCommand cmd = new SqlCommand("sp_helptext '" + txtTSP.Text.Trim() + "' ", con);
                        con.Open();
                        SqlDataAdapter ad = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        ad.Fill(dt);
                        con.Close();
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            richTextBox1.AppendText(dt.Rows[i][0].ToString());
                        }
                        tabControl1.SelectedIndex = 0;
                    }
                    if (chkTables.Checked == true)
                    {
                        SqlCommand cmd = new SqlCommand("select * from  " + txtTSP.Text.Trim() + " ", con);
                        con.Open();
                        SqlDataAdapter adt = new SqlDataAdapter(cmd);
                        DataTable dtt = new DataTable();
                        adt.Fill(dtt);
                        con.Close();
                        dgvViewDetail.DataSource = dtt;
                        lockHeader(dgvViewDetail);
                        tabControl1.SelectedIndex = 1;
                    }
                }
            }
            catch
            {
                throw;
            }
        }
        public void sp()
        {
            try
            {
                SqlConnectionStringBuilder con = new SqlConnectionStringBuilder();
                con.DataSource = txtServerName.Text.Trim();
                con.UserID = txtusername.Text.Trim();
                con.Password = txtPassword.Text.Trim();
                con.InitialCatalog = cmbDB.Text.ToString();
                SqlConnection Conn = new SqlConnection(con.ToString());
                SqlCommand cmd = new SqlCommand("select name from sys.objects ['" + cmbDB.Text.Trim() + "'] WHERE TYPE='P' order by name", Conn);
                Conn.Open();
                SqlDataAdapter ad = new SqlDataAdapter(cmd);
                dtAvaliable.Rows.Clear();
                ad.Fill(dtAvaliable);
                Conn.Close();
                txtTSP.Focus();
                //Loadcmb(dt);
            }
            catch 
            {
                throw;
            }
        }
        private void LoadTextBox(DataTable dt, TextBox txt,int ntype)
        {
            try
            {
                if (dt.Rows.Count > 0)
                {
                    int nX = txt.Location.X + groupBox4.Location.X;
                    int nY = txt.Location.Y + groupBox4.Location.Y;
                    List<string> strName = new List<string>()
                        {
                             "#","Listed Items"
                        };
                    List<int> nWidth = new List<int>()
                        {
                             25,txt.Width -25
                        };
                    BL_ListViewConfig(dt, lstvAuto, nX + 1, nY, 2, strName, nWidth,ntype);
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
        public ListView BL_ListViewConfig(DataTable dtproduct, ListView lstvAutoLoad, int nX, int nY, int nColumn, List<string> strName, List<int> nWidth,int ntype)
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
                lstvAutoLoad.Width = txtTSP.Width;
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
        void ClearAuolist()
        {
            try
            {
                lstvAuto.Visible = false;
                lstvMapAuto.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        void lockHeader(DataGridView dgv)
        {
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
        private void Execute()
        {
            try
            {
                string str = string.Empty;

                if (txtQueryEditor.SelectedText.Length > 0)
                {
                    str = txtQueryEditor.SelectedText.Trim();
                }
                else
                {
                    str = txtQueryEditor.Text.Trim();
                }
                if (!string.IsNullOrEmpty(str) && !string.IsNullOrEmpty(txtServerName.Text.Trim()) && !string.IsNullOrEmpty(txtusername.Text.Trim()) && !string.IsNullOrEmpty(txtPassword.Text.Trim()))
                {
                    using (SqlConnection con = new SqlConnection("Data Source='" + txtServerName.Text.Trim() + "';Initial Catalog='" + cmbDB.Text.Trim() + "';user id='" + txtusername.Text + "';password='" + txtPassword.Text + "'"))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand(str, con);
                        cmd.CommandTimeout = 0;
                        SqlDataAdapter adt = new SqlDataAdapter(cmd);
                        DataTable dtt = new DataTable();
                        adt.Fill(dtt);
                        con.Close();
                        dgvViewDetail.DataSource = dtt;
                        lockHeader(dgvViewDetail);
                        tabControl1.SelectedIndex = 1;
                       
                    }
                }
            }
            catch
            {
                throw;
            }
        }
       
        private void InitilizedEncriptAndDecript()
        {
            pnlEncryptDecrypt.Visible = false;
            gbED.Visible = false;
            pnlClientSysinfo.Visible = false;
            pnlDB.Visible = false;
            pnlClientSysinfo.Visible = false;
            gbClientInfo.Visible = false;
            pnlClintInfoShow.Visible = false;
            pnlMapRole.Visible = false;
            cmdMapSave.Visible = false;
            cmdMapClear.Visible = false;
            pnlLogin.Visible = true;
            gbLogin.Visible = true;
            cmdActiveDeactive.Visible = false;
            dgvClientInfoLoad.Columns.Clear();
            ErrorSet.Clear();
            txtLPassword.Clear();
            txtLPassword.Select();
            lblBKFileName.Text = "";
        }
        #endregion

        private System.Windows.Forms.ErrorProvider ErrorSet;
        private System.Windows.Forms.Panel pnlcmd;
        private System.Windows.Forms.Button cmdBack;
        private System.Windows.Forms.Panel pnlDB;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tcView;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.TabPage tcQuery;
        private System.Windows.Forms.DataGridView dgvViewDetail;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button cmdExecute;
        private System.Windows.Forms.RichTextBox txtQueryEditor;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button cmdview;
        private System.Windows.Forms.ComboBox cmbDB;
        private System.Windows.Forms.Label lbldatabase;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtServerName;
        private System.Windows.Forms.Button cmdreset;
        private System.Windows.Forms.Button cmdconnect;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblpassword;
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.Label lblusername;
        private System.Windows.Forms.Label lblselectserver;
        private CheckBox chksp;
        private CheckBox chkTables;
        private TextBox txtTSP;
        private ListView lstvAuto;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private Panel pnlEncryptDecrypt;
        private GroupBox gbEDPassword;
        private Button cmdEDLogin;
        private TextBox txtEDPassword;
        private Label label9;
        private GroupBox gbED;
        private TextBox txtDecriptWithoutColon;
        private Button cmdDecriptWithColon;
        private TextBox txtConcadinateValue;
        private Button cmdEncriptWithColon;
        private TextBox txtEncriptWithoutColon;
        private Button cmdWithOutColon;
        private TextBox txtconcadinateWithColon;
        private TextBox txtEncriptWithcolon;
        private Button cmdEncript;
        private TextBox txtDecriptWithColon;
        private Label label7;
        private Label label2;
        private Label label5;
        private Label label3;
        private Label label6;
        private Label label4;
        private Panel pnlLogin;
        private GroupBox gbLogin;
        private Button cmdClear;
        private Label label8;
        private Button cmdLogin;
        private TextBox txtLPassword;
        private Panel pnlClientSysinfo;
        private TextBox txtCICompName;
        private Label lblCompName;
        private TextBox txtCICompCode;
        private Label lblCompCode;
        private Label lblShowMsg;
        private TextBox txtCIIPAddress;
        private Label lblIPAddress;
        private Button cmdCIValidate;
        private Button cmdCIclear;
        private Button cmdCIupdate;
        private GroupBox gbClientInfo;
        private Panel pnlClintInfoShow;
        private GroupBox gbClientInfoGrid;
        private DataGridView dgvClientInfoLoad;
        private TextBox txtLoadIPA;
        private Label label1;
        private TextBox txtSearch;
        private Label label10;
        private Button cmdLoad;
        private GroupBox gbCreateRegisty;
        private Button btnCRClear;
        private Button btnCRCrate;
        private TextBox txtCRCompCode;
        private Label lblCRCompCode;
        private Label lblCRPwd;
        private TextBox txtCRPwd;
        private DateTimePicker dtpCRDate;
        private Label label11;
        private Button btnCRUpdate;
        private Panel pnlMapRole;
        private ListView lstvMapAuto;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private GroupBox groupBox1;
        private TextBox txtMapServName;
        private Button cmdMapReset;
        private Button cmdMapConnect;
        private TextBox txtMapPassword;
        private TextBox txtMapUsername;
        private Label label13;
        private Label label14;
        private GroupBox groupBox2;
        private TextBox txtMapRoleName;
        private Button cmdMapLoad;
        private ComboBox cmbMapDBName;
        private Label label15;
        private Label label16;
        private TabControl tapReports;
        private TabPage Masters;
        private TabPage Purchase;
        private TabPage Sales;
        private TabPage Inventory;
        private TabPage Account;
        private TabPage ToolsAndConfiguration;
        private TabPage ViewsAndReports;
        private TabPage Reports;
        private TabPage FinancialReports;
        private CheckBox chkExpandAll;
        private GKBS.Shine.Controls.TriStateTreeView treeMaster;
        private GKBS.Shine.Controls.TriStateTreeView treePurchase;
        private GKBS.Shine.Controls.TriStateTreeView treeSales;
        private GKBS.Shine.Controls.TriStateTreeView treeInventory;
        private GKBS.Shine.Controls.TriStateTreeView treeAccounts;
        private GKBS.Shine.Controls.TriStateTreeView treeToolsAndConfig;
        private GKBS.Shine.Controls.TriStateTreeView treeViewsAndRep;
        private GKBS.Shine.Controls.TriStateTreeView treeReports;
        private GKBS.Shine.Controls.TriStateTreeView treeFinReports;
        private Button cmdMapClear;
        private Button cmdMapSave;
        private CheckBox chkMapSelectAll;
        private Panel pnlGeneralSettings;
        private GroupBox groupBox6;
        private TextBox txtGenSetServerName;
        private Button cmdGenSetReset;
        private Button cmdGenSetConnect;
        private TextBox txtGenSetPwd;
        private TextBox txtGenSetUserName;
        private Label label12;
        private Label label17;
        private GroupBox groupBox7;
        private Button cmdGenSetLoad;
        private ComboBox cmbGenSetDBNames;
        private Label label19;
        private GroupBox groupBox14;
        private TextBox txtSMTPHostName;
        private CheckBox chkShowPwd;
        private Panel pnlL18;
        private Label label43;
        private Label label24;
        private Label label25;
        private CheckBox chkTrigger;
        private TextBox txtGenEmailPwd;
        private TextBox txtUserid;
        private GroupBox groupBox8;
        private NumericUpDown nudAllowDaysColl;
        private Label label45;
        private GroupBox groupBox16;
        private CheckBox chkAllSalesMan;
        private GroupBox gbRefNoMand;
        private CheckBox chkRefNoBillGRN;
        private CheckBox chkRefNoInvoice;
        private GroupBox groupBox12;
        private CheckBox chkSchminQutation;
        private GroupBox gbAllow;
        private Panel pnlL350;
        private CheckBox chkReturnAddnlDisc;
        private CheckBox chkInvoiceProdDisc;
        private CheckBox chkReturnProdDisc;
        private CheckBox chkInvoiceAddnlDisc;
        private GroupBox groupBox13;
        private TextBox txtWrightOff;
        private Label label40;
        private Label label39;
        private TextBox txtcccom;
        private GroupBox groupBox10;
        private CheckBox chkRepackValidate;
        private CheckBox chkBill;
        private CheckBox chkInExPrice;
        private CheckBox chkAllowNegativeBal;
        private GroupBox gbTrackPoint;
        private Label label31;
        private Label label32;
        private TextBox txtPerPointAmount;
        private Label label33;
        private Label label20;
        private Label label18;
        private TextBox txtTrackPoint;
        private Label label21;
        private TextBox txtTrackAmount;
        private GroupBox groupBox9;
        private CheckBox chkCustOSPopup;
        private GroupBox gbStockOnly;
        private RadioButton rbStockOnlyYes;
        private RadioButton rbStockOnlyNo;
        private GroupBox GbBarcoddGRN;
        private RadioButton rdoBarcodeGRNYes;
        private RadioButton rdoBarcodeGRNNo;
        private GroupBox gbautochque;
        private ComboBox cmbDashBoardAutoUpdate;
        private Panel pnlL999;
        private Label label54;
        private Label label22;
        private Label label44;
        private Label lblBackupremainder;
        private Label label37;
        private NumericUpDown nudAutoBKDelete;
        private NumericUpDown NudBackUpremainder;
        private ComboBox cmbRemainPostCheque;
        private NumericUpDown NudAutoclear;
        private GroupBox gbshotexpiry;
        private ComboBox cmbExpiryDays;
        private Label label23;
        private TextBox txtShotExpiry;
        private GroupBox groupBox11;
        private Label label36;
        private Label label35;
        private ComboBox cmbQtyDigits;
        private ComboBox cmbDecimaldigit;
        private GroupBox gbChangeCase;
        private ComboBox cmbChangeCase;
        private GroupBox gbRoundOffType;
        private Panel pnlL11;
        private RadioButton rdoLowest;
        private RadioButton rdoNearest;
        private RadioButton rdoHighest;
        private Label lblRoundOffAmount;
        private TextBox txtRoundOffAmount;
        private GroupBox gbBillRoundOff;
        private CheckBox chkBillROffCalculate;
        private CheckBox chkSalesRoundOffCalc;
        private CheckBox chkSalesRoundEnable;
        private CheckBox chkBillROffEnable;
        private Button cmdShrinkDB;
        private Button cmdClose;
        private Button cmdActiveDeactive;
        private GroupBox gbAcDc;
        private Button cmdAcDcLoad;
        private TextBox txtAcDcPassword;
        private Button cmdAcDcClose;
        private Button cmdBackUp;
        private Button cmdRestore;
        private Label lblBKFileName;
        private Button cmdBrowseRestore;
        //private Panel panel1;
    }
}