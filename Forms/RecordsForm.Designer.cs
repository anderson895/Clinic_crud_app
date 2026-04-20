namespace ClinicApp.Forms
{
    partial class RecordsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuRefresh;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuView;
        private System.Windows.Forms.ToolStripMenuItem mnuArchive;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblUser;

        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.Label lblAdmitted;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.DateTimePicker dtpAdmitted;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;

        private System.Windows.Forms.DataGridView dgvPatients;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuArchive = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();

            this.pnlForm = new System.Windows.Forms.Panel();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.lblAdmitted = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.dtpAdmitted = new System.Windows.Forms.DateTimePicker();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cboFilter = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();

            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();

            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuFile, this.mnuView, this.mnuHelp });
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(0, 120, 170);
            this.menuStrip.ForeColor = System.Drawing.Color.White;
            this.menuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;

            this.mnuFile.Text = "&File";
            this.mnuFile.ForeColor = System.Drawing.Color.White;
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuRefresh, this.mnuLogout, this.mnuExit });

            this.mnuRefresh.Text = "&Refresh";
            this.mnuRefresh.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuRefresh.Click += new System.EventHandler(this.mnuRefresh_Click);

            this.mnuLogout.Text = "&Logout";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);

            this.mnuExit.Text = "E&xit";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);

            this.mnuView.Text = "&View";
            this.mnuView.ForeColor = System.Drawing.Color.White;
            this.mnuView.DropDownItems.Add(this.mnuArchive);

            this.mnuArchive.Text = "&Archive";
            this.mnuArchive.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A;
            this.mnuArchive.Click += new System.EventHandler(this.mnuArchive_Click);

            this.mnuHelp.Text = "&Help";
            this.mnuHelp.ForeColor = System.Drawing.Color.White;
            this.mnuHelp.DropDownItems.Add(this.mnuAbout);

            this.mnuAbout.Text = "&About";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);

            //
            // pnlHeader
            //
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 70;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(238, 244, 250);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblUser);

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(30, 60, 85);
            this.lblHeader.Location = new System.Drawing.Point(20, 14);
            this.lblHeader.Text = "Patient Records Management";

            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblUser.Location = new System.Drawing.Point(22, 45);
            this.lblUser.Text = "Signed in as: -";

            //
            // grpDetails
            //
            this.grpDetails.Text = "Patient Details";
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.grpDetails.Location = new System.Drawing.Point(15, 85);
            this.grpDetails.Size = new System.Drawing.Size(380, 345);

            // labels
            this.lblName.AutoSize = true;     this.lblName.Location      = new System.Drawing.Point(15, 35);   this.lblName.Text = "Full Name:";
            this.lblAge.AutoSize = true;      this.lblAge.Location       = new System.Drawing.Point(15, 75);   this.lblAge.Text = "Age:";
            this.lblGender.AutoSize = true;   this.lblGender.Location    = new System.Drawing.Point(195, 75);  this.lblGender.Text = "Gender:";
            this.lblContact.AutoSize = true;  this.lblContact.Location   = new System.Drawing.Point(15, 115);  this.lblContact.Text = "Contact:";
            this.lblAddress.AutoSize = true;  this.lblAddress.Location   = new System.Drawing.Point(15, 155);  this.lblAddress.Text = "Address:";
            this.lblDiagnosis.AutoSize = true;this.lblDiagnosis.Location = new System.Drawing.Point(15, 200);  this.lblDiagnosis.Text = "Diagnosis:";
            this.lblAdmitted.AutoSize = true; this.lblAdmitted.Location  = new System.Drawing.Point(15, 245);  this.lblAdmitted.Text = "Date Admitted:";

            // inputs
            this.txtName.Location     = new System.Drawing.Point(110, 32);  this.txtName.Size    = new System.Drawing.Size(250, 23);
            this.txtAge.Location      = new System.Drawing.Point(110, 72);  this.txtAge.Size     = new System.Drawing.Size(70, 23);
            this.cboGender.Location   = new System.Drawing.Point(255, 72);  this.cboGender.Size  = new System.Drawing.Size(105, 23);
            this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtContact.Location  = new System.Drawing.Point(110, 112); this.txtContact.Size = new System.Drawing.Size(250, 23);
            this.txtAddress.Location  = new System.Drawing.Point(110, 152); this.txtAddress.Size = new System.Drawing.Size(250, 23);
            this.txtDiagnosis.Location= new System.Drawing.Point(110, 197); this.txtDiagnosis.Size = new System.Drawing.Size(250, 23);
            this.dtpAdmitted.Location = new System.Drawing.Point(110, 242); this.dtpAdmitted.Size  = new System.Drawing.Size(250, 23);
            this.dtpAdmitted.Format   = System.Windows.Forms.DateTimePickerFormat.Short;

            // action buttons inside details panel
            this.btnAdd.Text = "ADD"; this.btnAdd.Location = new System.Drawing.Point(15, 290);
            this.btnAdd.Size = new System.Drawing.Size(80, 35);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(40, 150, 90);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Text = "UPDATE"; this.btnUpdate.Location = new System.Drawing.Point(105, 290);
            this.btnUpdate.Size = new System.Drawing.Size(80, 35);
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(0, 120, 170);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Text = "DELETE"; this.btnDelete.Location = new System.Drawing.Point(195, 290);
            this.btnDelete.Size = new System.Drawing.Size(80, 35);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Text = "CLEAR"; this.btnClear.Location = new System.Drawing.Point(285, 290);
            this.btnClear.Size = new System.Drawing.Size(80, 35);
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(130, 130, 130);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.lblAge);
            this.grpDetails.Controls.Add(this.lblGender);
            this.grpDetails.Controls.Add(this.lblContact);
            this.grpDetails.Controls.Add(this.lblAddress);
            this.grpDetails.Controls.Add(this.lblDiagnosis);
            this.grpDetails.Controls.Add(this.lblAdmitted);
            this.grpDetails.Controls.Add(this.txtName);
            this.grpDetails.Controls.Add(this.txtAge);
            this.grpDetails.Controls.Add(this.cboGender);
            this.grpDetails.Controls.Add(this.txtContact);
            this.grpDetails.Controls.Add(this.txtAddress);
            this.grpDetails.Controls.Add(this.txtDiagnosis);
            this.grpDetails.Controls.Add(this.dtpAdmitted);
            this.grpDetails.Controls.Add(this.btnAdd);
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Controls.Add(this.btnClear);

            //
            // grpSearch
            //
            this.grpSearch.Text = "Search";
            this.grpSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.grpSearch.Location = new System.Drawing.Point(410, 85);
            this.grpSearch.Size = new System.Drawing.Size(640, 70);

            this.lblFilter.AutoSize = true; this.lblFilter.Location = new System.Drawing.Point(15, 30);
            this.lblFilter.Text = "Search by:";

            this.cboFilter.Location = new System.Drawing.Point(90, 27);
            this.cboFilter.Size = new System.Drawing.Size(110, 23);
            this.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.txtSearch.Location = new System.Drawing.Point(215, 27);
            this.txtSearch.Size = new System.Drawing.Size(270, 23);

            this.btnSearch.Text = "SEARCH"; this.btnSearch.Location = new System.Drawing.Point(495, 25);
            this.btnSearch.Size = new System.Drawing.Size(65, 28);
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(0, 120, 170);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnReset.Text = "RESET"; this.btnReset.Location = new System.Drawing.Point(565, 25);
            this.btnReset.Size = new System.Drawing.Size(65, 28);
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(130, 130, 130);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            this.grpSearch.Controls.Add(this.lblFilter);
            this.grpSearch.Controls.Add(this.cboFilter);
            this.grpSearch.Controls.Add(this.txtSearch);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);

            //
            // dgvPatients
            //
            this.dgvPatients.Location = new System.Drawing.Point(410, 165);
            this.dgvPatients.Size = new System.Drawing.Size(640, 265);
            this.dgvPatients.AllowUserToAddRows = false;
            this.dgvPatients.AllowUserToDeleteRows = false;
            this.dgvPatients.ReadOnly = true;
            this.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatients.BackgroundColor = System.Drawing.Color.White;
            this.dgvPatients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPatients.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 120, 170);
            this.dgvPatients.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPatients.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.dgvPatients.EnableHeadersVisualStyles = false;
            this.dgvPatients.RowHeadersVisible = false;
            this.dgvPatients.SelectionChanged += new System.EventHandler(this.dgvPatients_SelectionChanged);

            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatus });
            this.lblStatus.Text = "Ready.";

            //
            // pnlForm (content area container)
            //
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.dgvPatients);
            this.pnlForm.Controls.Add(this.grpSearch);
            this.pnlForm.Controls.Add(this.grpDetails);

            //
            // RecordsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1070, 560);
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ClinicApp - Records Management";
            this.Load += new System.EventHandler(this.RecordsForm_Load);
        }

        #endregion
    }
}
