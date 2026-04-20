namespace ClinicApp.Forms
{
    partial class ArchiveForm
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

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubheader;

        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cboFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;

        private System.Windows.Forms.DataGridView dgvArchive;

        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnPurge;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblSubheader = new Label();
            lblHeader = new Label();
            grpSearch = new GroupBox();
            lblFilter = new Label();
            cboFilter = new ComboBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnReset = new Button();
            dgvArchive = new DataGridView();
            btnRestore = new Button();
            btnPurge = new Button();
            btnClose = new Button();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            pnlHeader.SuspendLayout();
            grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArchive).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(120, 70, 140);
            pnlHeader.Controls.Add(lblSubheader);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(935, 70);
            pnlHeader.TabIndex = 5;
            // 
            // lblSubheader
            // 
            lblSubheader.AutoSize = true;
            lblSubheader.Font = new Font("Segoe UI", 9F);
            lblSubheader.ForeColor = Color.FromArgb(230, 220, 240);
            lblSubheader.Location = new Point(22, 42);
            lblSubheader.Name = "lblSubheader";
            lblSubheader.Size = new Size(398, 15);
            lblSubheader.TabIndex = 0;
            lblSubheader.Text = "Soft-deleted patient records. Select a row to restore or permanently delete.";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI Semibold", 18F);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(20, 10);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(201, 32);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "Archived Records";
            // 
            // grpSearch
            // 
            grpSearch.Controls.Add(lblFilter);
            grpSearch.Controls.Add(cboFilter);
            grpSearch.Controls.Add(txtSearch);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(btnReset);
            grpSearch.Font = new Font("Segoe UI Semibold", 9.5F);
            grpSearch.Location = new Point(15, 85);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new Size(900, 70);
            grpSearch.TabIndex = 4;
            grpSearch.TabStop = false;
            grpSearch.Text = "Search archive";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(15, 30);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(70, 17);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Search by:";
            // 
            // cboFilter
            // 
            cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilter.Location = new Point(90, 27);
            cboFilter.Name = "cboFilter";
            cboFilter.Size = new Size(130, 25);
            cboFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(235, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(500, 24);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(120, 70, 140);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(745, 25);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(70, 28);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(130, 130, 130);
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(820, 25);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(70, 28);
            btnReset.TabIndex = 4;
            btnReset.Text = "RESET";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // dgvArchive
            // 
            dgvArchive.AllowUserToAddRows = false;
            dgvArchive.AllowUserToDeleteRows = false;
            dgvArchive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArchive.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(120, 70, 140);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvArchive.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvArchive.EnableHeadersVisualStyles = false;
            dgvArchive.Location = new Point(15, 165);
            dgvArchive.MultiSelect = false;
            dgvArchive.Name = "dgvArchive";
            dgvArchive.ReadOnly = true;
            dgvArchive.RowHeadersVisible = false;
            dgvArchive.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArchive.Size = new Size(900, 320);
            dgvArchive.TabIndex = 3;
            dgvArchive.SelectionChanged += dgvArchive_SelectionChanged;
            // 
            // btnRestore
            // 
            btnRestore.BackColor = Color.FromArgb(40, 150, 90);
            btnRestore.FlatAppearance.BorderSize = 0;
            btnRestore.FlatStyle = FlatStyle.Flat;
            btnRestore.Font = new Font("Segoe UI Semibold", 9.5F);
            btnRestore.ForeColor = Color.White;
            btnRestore.Location = new Point(15, 495);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(120, 38);
            btnRestore.TabIndex = 2;
            btnRestore.Text = "RESTORE";
            btnRestore.UseVisualStyleBackColor = false;
            btnRestore.Click += btnRestore_Click;
            // 
            // btnPurge
            // 
            btnPurge.BackColor = Color.FromArgb(200, 60, 60);
            btnPurge.FlatAppearance.BorderSize = 0;
            btnPurge.FlatStyle = FlatStyle.Flat;
            btnPurge.Font = new Font("Segoe UI Semibold", 9.5F);
            btnPurge.ForeColor = Color.White;
            btnPurge.Location = new Point(145, 495);
            btnPurge.Name = "btnPurge";
            btnPurge.Size = new Size(175, 38);
            btnPurge.TabIndex = 1;
            btnPurge.Text = "DELETE PERMANENTLY";
            btnPurge.UseVisualStyleBackColor = false;
            btnPurge.Click += btnPurge_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(130, 130, 130);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 9.5F);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(815, 495);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 38);
            btnClose.TabIndex = 0;
            btnClose.Text = "CLOSE";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 558);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(935, 22);
            statusStrip.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 17);
            lblStatus.Text = "Ready.";
            // 
            // ArchiveForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(935, 580);
            Controls.Add(btnClose);
            Controls.Add(btnPurge);
            Controls.Add(btnRestore);
            Controls.Add(dgvArchive);
            Controls.Add(grpSearch);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ArchiveForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ClinicApp - Archive Viewing";
            Load += ArchiveForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArchive).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
