namespace EncryptAndDecrypt
{
    partial class Form1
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
            this.dgvClientInfoLoad = new System.Windows.Forms.DataGridView();
            this.dgvSno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCompanyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCompanyCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvComputerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvIP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvHDSno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMAC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMBSno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvRAM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvHDmemory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCPUspeen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCdate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientInfoLoad)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvClientInfoLoad
            // 
            this.dgvClientInfoLoad.AllowUserToAddRows = false;
            this.dgvClientInfoLoad.AllowUserToDeleteRows = false;
            this.dgvClientInfoLoad.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dgvClientInfoLoad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClientInfoLoad.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvSno,
            this.dgvCompanyName,
            this.dgvCompanyCode,
            this.dgvComputerName,
            this.dgvIP,
            this.dgvHDSno,
            this.dgvMAC,
            this.dgvMBSno,
            this.dgvRAM,
            this.dgvHDmemory,
            this.dgvCPUspeen,
            this.dgvOS,
            this.dgvCdate});
            this.dgvClientInfoLoad.GridColor = System.Drawing.SystemColors.Control;
            this.dgvClientInfoLoad.Location = new System.Drawing.Point(169, 45);
            this.dgvClientInfoLoad.Name = "dgvClientInfoLoad";
            this.dgvClientInfoLoad.ReadOnly = true;
            this.dgvClientInfoLoad.Size = new System.Drawing.Size(656, 422);
            this.dgvClientInfoLoad.TabIndex = 1;
            // 
            // dgvSno
            // 
            this.dgvSno.HeaderText = "#";
            this.dgvSno.Name = "dgvSno";
            this.dgvSno.ReadOnly = true;
            this.dgvSno.Width = 30;
            // 
            // dgvCompanyName
            // 
            this.dgvCompanyName.HeaderText = "Company Name";
            this.dgvCompanyName.Name = "dgvCompanyName";
            this.dgvCompanyName.ReadOnly = true;
            // 
            // dgvCompanyCode
            // 
            this.dgvCompanyCode.HeaderText = "Company Code";
            this.dgvCompanyCode.Name = "dgvCompanyCode";
            this.dgvCompanyCode.ReadOnly = true;
            // 
            // dgvComputerName
            // 
            this.dgvComputerName.HeaderText = "Computer Name";
            this.dgvComputerName.Name = "dgvComputerName";
            this.dgvComputerName.ReadOnly = true;
            // 
            // dgvIP
            // 
            this.dgvIP.HeaderText = "IP Adderss";
            this.dgvIP.Name = "dgvIP";
            this.dgvIP.ReadOnly = true;
            // 
            // dgvHDSno
            // 
            this.dgvHDSno.HeaderText = "HD Serial No";
            this.dgvHDSno.Name = "dgvHDSno";
            this.dgvHDSno.ReadOnly = true;
            // 
            // dgvMAC
            // 
            this.dgvMAC.HeaderText = "MAC Address";
            this.dgvMAC.Name = "dgvMAC";
            this.dgvMAC.ReadOnly = true;
            // 
            // dgvMBSno
            // 
            this.dgvMBSno.HeaderText = "Mother Board ID";
            this.dgvMBSno.Name = "dgvMBSno";
            this.dgvMBSno.ReadOnly = true;
            // 
            // dgvRAM
            // 
            this.dgvRAM.HeaderText = "RAM";
            this.dgvRAM.Name = "dgvRAM";
            this.dgvRAM.ReadOnly = true;
            // 
            // dgvHDmemory
            // 
            this.dgvHDmemory.HeaderText = "HD Memory";
            this.dgvHDmemory.Name = "dgvHDmemory";
            this.dgvHDmemory.ReadOnly = true;
            // 
            // dgvCPUspeen
            // 
            this.dgvCPUspeen.HeaderText = "CPU Speed";
            this.dgvCPUspeen.Name = "dgvCPUspeen";
            this.dgvCPUspeen.ReadOnly = true;
            // 
            // dgvOS
            // 
            this.dgvOS.HeaderText = "OS Info";
            this.dgvOS.Name = "dgvOS";
            this.dgvOS.ReadOnly = true;
            // 
            // dgvCdate
            // 
            this.dgvCdate.HeaderText = "Date";
            this.dgvCdate.Name = "dgvCdate";
            this.dgvCdate.ReadOnly = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(994, 513);
            this.Controls.Add(this.dgvClientInfoLoad);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientInfoLoad)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvClientInfoLoad;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvSno;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCompanyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCompanyCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvComputerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvIP;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHDSno;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMAC;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMBSno;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvRAM;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvHDmemory;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCPUspeen;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCdate;

    }
}