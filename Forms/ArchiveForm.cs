using System;
using System.Data;
using System.Windows.Forms;
using ClinicApp.Helpers;
using MySql.Data.MySqlClient;

namespace ClinicApp.Forms
{
    /// <summary>
    ///  ARCHIVE VIEWING form. Shows soft-deleted patient rows and offers
    ///  RESTORE (move back to <c>patients</c>) and PERMANENT DELETE.
    /// </summary>
    public partial class ArchiveForm : Form
    {
        private int _selectedArchiveId = 0;

        public ArchiveForm()
        {
            InitializeComponent();
        }

        private void ArchiveForm_Load(object? sender, EventArgs e)
        {
            cboFilter.Items.AddRange(new object[] { "Name", "Gender", "Diagnosis", "Archived By" });
            cboFilter.SelectedIndex = 0;
            LoadArchive();
        }

        private void LoadArchive(string keyword = "", string filter = "Name")
        {
            try
            {
                string sql = "SELECT archive_id AS 'ID', original_id AS 'Orig. ID', full_name AS 'Full Name', " +
                             "age AS 'Age', gender AS 'Gender', contact AS 'Contact', address AS 'Address', " +
                             "diagnosis AS 'Diagnosis', date_admitted AS 'Date Admitted', " +
                             "date_archived AS 'Date Archived', archived_by AS 'Archived By' " +
                             "FROM archive";

                MySqlParameter[] parms = Array.Empty<MySqlParameter>();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string column = filter switch
                    {
                        "Gender"      => "gender",
                        "Diagnosis"   => "diagnosis",
                        "Archived By" => "archived_by",
                        _             => "full_name"
                    };
                    sql += $" WHERE {column} LIKE @k";
                    parms = new[] { new MySqlParameter("@k", "%" + keyword + "%") };
                }

                sql += " ORDER BY date_archived DESC;";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, parms);
                dgvArchive.DataSource = dt;
                lblStatus.Text = $"{dt.Rows.Count} archived record(s).";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading archive: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvArchive_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvArchive.CurrentRow == null || dgvArchive.CurrentRow.Index < 0) return;
            if (dgvArchive.CurrentRow.Cells["ID"].Value == null) return;

            _selectedArchiveId = Convert.ToInt32(dgvArchive.CurrentRow.Cells["ID"].Value);
        }

        // -----------------------------------------------------------------
        //  RESTORE  --  copy row back to `patients`, then remove from `archive`
        // -----------------------------------------------------------------
        private void btnRestore_Click(object? sender, EventArgs e)
        {
            if (_selectedArchiveId == 0)
            {
                MessageBox.Show("Select a record to restore.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Restore this record back to active patients?",
                "Confirm Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                const string restoreSql =
                    "INSERT INTO patients (full_name, age, gender, contact, address, diagnosis, date_admitted) " +
                    "SELECT full_name, age, gender, contact, address, diagnosis, date_admitted " +
                    "FROM archive WHERE archive_id=@id;";

                DatabaseHelper.ExecuteNonQuery(restoreSql,
                    new MySqlParameter("@id", _selectedArchiveId));

                DatabaseHelper.ExecuteNonQuery("DELETE FROM archive WHERE archive_id=@id;",
                    new MySqlParameter("@id", _selectedArchiveId));

                MessageBox.Show("Record restored to active patients.", "Restored",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadArchive();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restore failed: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------------------------------
        //  PERMANENT DELETE  --  remove the archive row forever
        // -----------------------------------------------------------------
        private void btnPurge_Click(object? sender, EventArgs e)
        {
            if (_selectedArchiveId == 0)
            {
                MessageBox.Show("Select a record to delete permanently.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "This will permanently remove the selected record.\nContinue?",
                "Confirm Permanent Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (answer != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM archive WHERE archive_id=@id;",
                    new MySqlParameter("@id", _selectedArchiveId));

                MessageBox.Show("Record permanently deleted.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadArchive();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
            => LoadArchive(txtSearch.Text.Trim(), cboFilter.Text);

        private void btnReset_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cboFilter.SelectedIndex = 0;
            LoadArchive();
        }

        private void btnClose_Click(object? sender, EventArgs e) => this.Close();
    }
}
