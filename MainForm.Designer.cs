using System.Security.Principal;

namespace NetworkScannerApp
{
    partial class MainForm
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblSubnet = new System.Windows.Forms.Label();
            this.txtSubnet = new System.Windows.Forms.TextBox();
            this.btnScan = new System.Windows.Forms.Button();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.dgvMachines = new System.Windows.Forms.DataGridView();
            this.Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Hostname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IPAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CShareAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PsExecReady = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblScript = new System.Windows.Forms.Label();
            this.txtScriptPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnExecuteScript = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnDetectNetwork = new System.Windows.Forms.Button();
            this.grpAuthentication = new System.Windows.Forms.GroupBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.rbSystem = new System.Windows.Forms.RadioButton();
            this.rbUserAccount = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).BeginInit();
            this.grpAuthentication.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSubnet
            // 
            this.lblSubnet.AutoSize = true;
            this.lblSubnet.Location = new System.Drawing.Point(10, 15);
            this.lblSubnet.Name = "lblSubnet";
            this.lblSubnet.Size = new System.Drawing.Size(180, 13);
            this.lblSubnet.TabIndex = 0;
            this.lblSubnet.Text = "Sous-réseau (ex: 192.168.1):";
            // 
            // txtSubnet
            // 
            this.txtSubnet.Location = new System.Drawing.Point(200, 12);
            this.txtSubnet.Name = "txtSubnet";
            this.txtSubnet.Size = new System.Drawing.Size(150, 20);
            this.txtSubnet.TabIndex = 1;
            this.txtSubnet.Text = "192.168.1";
            // 
            // btnScan
            // 
            this.btnScan.Location = new System.Drawing.Point(480, 10);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(150, 25);
            this.btnScan.TabIndex = 2;
            this.btnScan.Text = "Scanner le réseau";
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.BtnScan_Click);
            // 
            // btnDetectNetwork
            // 
            this.btnDetectNetwork.Location = new System.Drawing.Point(360, 10);
            this.btnDetectNetwork.Name = "btnDetectNetwork";
            this.btnDetectNetwork.Size = new System.Drawing.Size(110, 25);
            this.btnDetectNetwork.TabIndex = 13;
            this.btnDetectNetwork.Text = "Détecter";
            this.btnDetectNetwork.UseVisualStyleBackColor = true;
            this.btnDetectNetwork.Click += new System.EventHandler(this.BtnDetectNetwork_Click);
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.AutoSize = true;
            this.chkSelectAll.Location = new System.Drawing.Point(640, 14);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(115, 17);
            this.chkSelectAll.TabIndex = 3;
            this.chkSelectAll.Text = "Tout sélectionner";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            this.chkSelectAll.CheckedChanged += new System.EventHandler(this.ChkSelectAll_CheckedChanged);
            // 
            // dgvMachines
            // 
            this.dgvMachines.AllowUserToAddRows = false;
            this.dgvMachines.AllowUserToDeleteRows = false;
            this.dgvMachines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMachines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMachines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Select,
            this.Hostname,
            this.IPAddress,
            this.Status,
            this.CShareAvailable,
            this.PsExecReady});
            this.dgvMachines.Location = new System.Drawing.Point(10, 50);
            this.dgvMachines.Name = "dgvMachines";
            this.dgvMachines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMachines.Size = new System.Drawing.Size(970, 350);
            this.dgvMachines.TabIndex = 4;
            // 
            // Select
            // 
            this.Select.FillWeight = 60F;
            this.Select.HeaderText = "Sélection";
            this.Select.Name = "Select";
            // 
            // Hostname
            // 
            this.Hostname.HeaderText = "Nom d\'hôte";
            this.Hostname.Name = "Hostname";
            this.Hostname.ReadOnly = true;
            // 
            // IPAddress
            // 
            this.IPAddress.HeaderText = "Adresse IP";
            this.IPAddress.Name = "IPAddress";
            this.IPAddress.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.HeaderText = "Statut";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // CShareAvailable
            // 
            this.CShareAvailable.HeaderText = "C$ Disponible";
            this.CShareAvailable.Name = "CShareAvailable";
            this.CShareAvailable.ReadOnly = true;
            // 
            // PsExecReady
            // 
            this.PsExecReady.HeaderText = "PsExec Prêt";
            this.PsExecReady.Name = "PsExecReady";
            this.PsExecReady.ReadOnly = true;
            // 
            // grpAuthentication
            // 
            this.grpAuthentication.Controls.Add(this.lblPassword);
            this.grpAuthentication.Controls.Add(this.txtPassword);
            this.grpAuthentication.Controls.Add(this.lblUsername);
            this.grpAuthentication.Controls.Add(this.txtUsername);
            this.grpAuthentication.Controls.Add(this.rbSystem);
            this.grpAuthentication.Controls.Add(this.rbUserAccount);
            this.grpAuthentication.Location = new System.Drawing.Point(10, 410);
            this.grpAuthentication.Name = "grpAuthentication";
            this.grpAuthentication.Size = new System.Drawing.Size(970, 80);
            this.grpAuthentication.TabIndex = 14;
            this.grpAuthentication.TabStop = false;
            this.grpAuthentication.Text = "Authentification PsExec";
            // 
            // rbUserAccount
            // 
            this.rbUserAccount.AutoSize = true;
            this.rbUserAccount.Location = new System.Drawing.Point(15, 25);
            this.rbUserAccount.Name = "rbUserAccount";
            this.rbUserAccount.Size = new System.Drawing.Size(118, 17);
            this.rbUserAccount.TabIndex = 0;
            this.rbUserAccount.Text = "Compte utilisateur";
            this.rbUserAccount.UseVisualStyleBackColor = true;
            this.rbUserAccount.CheckedChanged += new System.EventHandler(this.RbUserAccount_CheckedChanged);
            // 
            // rbSystem
            // 
            this.rbSystem.AutoSize = true;
            this.rbSystem.Checked = true;
            this.rbSystem.Location = new System.Drawing.Point(15, 50);
            this.rbSystem.Name = "rbSystem";
            this.rbSystem.Size = new System.Drawing.Size(147, 17);
            this.rbSystem.TabIndex = 1;
            this.rbSystem.TabStop = true;
            this.rbSystem.Text = "Système (SYSTEM)";
            this.rbSystem.UseVisualStyleBackColor = true;
            this.rbSystem.CheckedChanged += new System.EventHandler(this.RbSystem_CheckedChanged);
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Enabled = false;
            this.lblUsername.Location = new System.Drawing.Point(200, 27);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(63, 13);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Identifiant:";
            // 
            // txtUsername
            // 
            this.txtUsername.Enabled = false;
            this.txtUsername.Location = new System.Drawing.Point(270, 24);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(200, 20);
            this.txtUsername.TabIndex = 3;
            this.txtUsername.Text = WindowsIdentity.GetCurrent().Name;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Enabled = false;
            this.lblPassword.Location = new System.Drawing.Point(480, 27);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(74, 13);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Mot de passe:";
            // 
            // txtPassword
            // 
            this.txtPassword.Enabled = false;
            this.txtPassword.Location = new System.Drawing.Point(560, 24);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Size = new System.Drawing.Size(200, 20);
            this.txtPassword.TabIndex = 5;
            // 
            // lblScript
            // 
            this.lblScript.AutoSize = true;
            this.lblScript.Location = new System.Drawing.Point(10, 505);
            this.lblScript.Name = "lblScript";
            this.lblScript.Size = new System.Drawing.Size(182, 13);
            this.lblScript.TabIndex = 5;
            this.lblScript.Text = "Chemin du script à exécuter:";
            // 
            // txtScriptPath
            // 
            this.txtScriptPath.Location = new System.Drawing.Point(200, 502);
            this.txtScriptPath.Name = "txtScriptPath";
            this.txtScriptPath.Size = new System.Drawing.Size(400, 20);
            this.txtScriptPath.TabIndex = 6;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(610, 500);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(100, 25);
            this.btnBrowse.TabIndex = 7;
            this.btnBrowse.Text = "Parcourir...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.BtnBrowse_Click);
            // 
            // btnExecuteScript
            // 
            this.btnExecuteScript.Enabled = false;
            this.btnExecuteScript.Location = new System.Drawing.Point(10, 535);
            this.btnExecuteScript.Name = "btnExecuteScript";
            this.btnExecuteScript.Size = new System.Drawing.Size(350, 30);
            this.btnExecuteScript.TabIndex = 8;
            this.btnExecuteScript.Text = "Exécuter le script sur les machines sélectionnées";
            this.btnExecuteScript.UseVisualStyleBackColor = true;
            this.btnExecuteScript.Click += new System.EventHandler(this.BtnExecuteScript_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(10, 575);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(970, 20);
            this.progressBar.TabIndex = 9;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 600);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(29, 13);
            this.lblStatus.TabIndex = 10;
            this.lblStatus.Text = "Prêt";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 630);
            this.Controls.Add(this.grpAuthentication);
            this.Controls.Add(this.btnDetectNetwork);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.btnExecuteScript);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtScriptPath);
            this.Controls.Add(this.lblScript);
            this.Controls.Add(this.dgvMachines);
            this.Controls.Add(this.chkSelectAll);
            this.Controls.Add(this.btnScan);
            this.Controls.Add(this.txtSubnet);
            this.Controls.Add(this.lblSubnet);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Network Scanner & PsExec Manager";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).EndInit();
            this.grpAuthentication.ResumeLayout(false);
            this.grpAuthentication.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSubnet;
        private System.Windows.Forms.TextBox txtSubnet;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.Button btnDetectNetwork;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private System.Windows.Forms.DataGridView dgvMachines;
        private System.Windows.Forms.Label lblScript;
        private System.Windows.Forms.TextBox txtScriptPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnExecuteScript;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Select;
        private System.Windows.Forms.DataGridViewTextBoxColumn Hostname;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn CShareAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn PsExecReady;
        private System.Windows.Forms.GroupBox grpAuthentication;
        private System.Windows.Forms.RadioButton rbUserAccount;
        private System.Windows.Forms.RadioButton rbSystem;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
    }
}
