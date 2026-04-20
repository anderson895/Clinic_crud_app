using System;
using System.Data;
using System.Windows.Forms;
using ClinicApp.Helpers;
using MySql.Data.MySqlClient;

namespace ClinicApp.Forms
{
    /// <summary>
    ///  RECORDS MANAGEMENT form. Owns the CRUD workflow on the <c>patients</c> table.
    ///  Delete is a "soft" delete: a copy is moved to the <c>archive</c> table first.
    /// </summary>
    public partial class RecordsForm : Form
    {
        // Currently-selected row id in the grid (0 = none)
        private int _selectedPatientId = 0;

        public RecordsForm()
        {
            InitializeComponent();
        }

        private void RecordsForm_Load(object? sender, EventArgs e)
        {
            lblUser.Text = $"Signed in as: {Session.FullName} ({Session.Role})";
            cboGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cboFilter.Items.AddRange(new object[] { "Name", "Gender", "Diagnosis", "Address" });
            cboFilter.SelectedIndex = 0;
            LoadPatients();
        }

        // -----------------------------------------------------------------
        //  READ  --  load all patients into the grid
        // -----------------------------------------------------------------
        private void LoadPatients(string keyword = "", string filter = "Name")
        {
            try
            {
                string sql = "SELECT patient_id AS 'ID', full_name AS 'Full Name', age AS 'Age', " +
                             "gender AS 'Gender', contact AS 'Contact', address AS 'Address', " +
                             "diagnosis AS 'Diagnosis', date_admitted AS 'Date Admitted' " +
                             "FROM patients";

                MySqlParameter[] parms = Array.Empty<MySqlParameter>();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string column = filter switch
                    {
                        "Gender"    => "gender",
                        "Diagnosis" => "diagnosis",
                        "Address"   => "address",
                        _           => "full_name"
                    };
                    sql += $" WHERE {column} LIKE @k";
                    parms = new[] { new MySqlParameter("@k", "%" + keyword + "%") };
                }

                sql += " ORDER BY patient_id DESC;";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, parms);
                dgvPatients.DataSource = dt;
                lblStatus.Text = $"{dt.Rows.Count} record(s) loaded.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading records: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------------------------------
        //  Grid selection --> fill editable form fields
        // -----------------------------------------------------------------
        private void dgvPatients_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null || dgvPatients.CurrentRow.Index < 0) return;
            if (dgvPatients.CurrentRow.Cells["ID"].Value == null) return;

            _selectedPatientId = Convert.ToInt32(dgvPatients.CurrentRow.Cells["ID"].Value);
            txtName.Text      = dgvPatients.CurrentRow.Cells["Full Name"].Value?.ToString() ?? "";
            txtAge.Text       = dgvPatients.CurrentRow.Cells["Age"].Value?.ToString() ?? "";
            cboGender.Text    = dgvPatients.CurrentRow.Cells["Gender"].Value?.ToString() ?? "";
            txtContact.Text   = dgvPatients.CurrentRow.Cells["Contact"].Value?.ToString() ?? "";
            txtAddress.Text   = dgvPatients.CurrentRow.Cells["Address"].Value?.ToString() ?? "";
            txtDiagnosis.Text = dgvPatients.CurrentRow.Cells["Diagnosis"].Value?.ToString() ?? "";

            object dateVal = dgvPatients.CurrentRow.Cells["Date Admitted"].Value;
            if (dateVal != null && dateVal != DBNull.Value)
                dtpAdmitted.Value = Convert.ToDateTime(dateVal);
        }

        // -----------------------------------------------------------------
        //  Input validation helper
        // -----------------------------------------------------------------
        private bool ValidateInput(out int age)
        {
            age = 0;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Patient full name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtAge.Text, out age) || age <= 0 || age > 150)
            {
                MessageBox.Show("Please enter a valid age (1-150).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(cboGender.Text))
            {
                MessageBox.Show("Please select a gender.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // -----------------------------------------------------------------
        //  CREATE
        // -----------------------------------------------------------------
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out int age)) return;

            try
            {
                const string sql = "INSERT INTO patients (full_name, age, gender, contact, address, diagnosis, date_admitted) " +
                                   "VALUES (@n, @a, @g, @c, @ad, @d, @da);";

                int rows = DatabaseHelper.ExecuteNonQuery(sql,
                    new MySqlParameter("@n",  txtName.Text.Trim()),
                    new MySqlParameter("@a",  age),
                    new MySqlParameter("@g",  cboGender.Text),
                    new MySqlParameter("@c",  txtContact.Text.Trim()),
                    new MySqlParameter("@ad", txtAddress.Text.Trim()),
                    new MySqlParameter("@d",  txtDiagnosis.Text.Trim()),
                    new MySqlParameter("@da", dtpAdmitted.Value.Date));

                if (rows > 0)
                {
                    MessageBox.Show("New patient record added.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadPatients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------------------------------
        //  UPDATE
        // -----------------------------------------------------------------
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedPatientId == 0)
            {
                MessageBox.Show("Please select a record to update.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput(out int age)) return;

            try
            {
                const string sql = "UPDATE patients SET full_name=@n, age=@a, gender=@g, " +
                                   "contact=@c, address=@ad, diagnosis=@d, date_admitted=@da " +
                                   "WHERE patient_id=@id;";

                int rows = DatabaseHelper.ExecuteNonQuery(sql,
                    new MySqlParameter("@n",  txtName.Text.Trim()),
                    new MySqlParameter("@a",  age),
                    new MySqlParameter("@g",  cboGender.Text),
                    new MySqlParameter("@c",  txtContact.Text.Trim()),
                    new MySqlParameter("@ad", txtAddress.Text.Trim()),
                    new MySqlParameter("@d",  txtDiagnosis.Text.Trim()),
                    new MySqlParameter("@da", dtpAdmitted.Value.Date),
                    new MySqlParameter("@id", _selectedPatientId));

                if (rows > 0)
                {
                    MessageBox.Show("Record updated.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadPatients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------------------------------
        //  DELETE (soft)  --  copy row to `archive`, then remove from `patients`
        // -----------------------------------------------------------------
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedPatientId == 0)
            {
                MessageBox.Show("Please select a record to delete.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Move the selected record to the Archive?\nYou can restore it later.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                // 1) copy row to archive
                const string copySql =
                    "INSERT INTO archive (original_id, full_name, age, gender, contact, address, diagnosis, date_admitted, archived_by) " +
                    "SELECT patient_id, full_name, age, gender, contact, address, diagnosis, date_admitted, @by " +
                    "FROM patients WHERE patient_id=@id;";

                DatabaseHelper.ExecuteNonQuery(copySql,
                    new MySqlParameter("@by", Session.Username),
                    new MySqlParameter("@id", _selectedPatientId));

                // 2) delete from patients
                DatabaseHelper.ExecuteNonQuery("DELETE FROM patients WHERE patient_id=@id;",
                    new MySqlParameter("@id", _selectedPatientId));

                MessageBox.Show("Record archived successfully.", "Archived",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------------------------------
        //  SEARCH / RESET / CLEAR
        // -----------------------------------------------------------------
        private void btnSearch_Click(object? sender, EventArgs e)
            => LoadPatients(txtSearch.Text.Trim(), cboFilter.Text);

        private void btnReset_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cboFilter.SelectedIndex = 0;
            LoadPatients();
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            _selectedPatientId = 0;
            txtName.Clear();
            txtAge.Clear();
            cboGender.SelectedIndex = -1;
            txtContact.Clear();
            txtAddress.Clear();
            txtDiagnosis.Clear();
            dtpAdmitted.Value = DateTime.Today;
        }

        // -----------------------------------------------------------------
        //  Menu strip handlers
        // -----------------------------------------------------------------
        private void mnuArchive_Click(object? sender, EventArgs e)
        {
            using var f = new ArchiveForm();
            f.ShowDialog(this);
            LoadPatients(); // refresh if something was restored
        }

        private void mnuRefresh_Click(object? sender, EventArgs e) => LoadPatients();

        private void mnuLogout_Click(object? sender, EventArgs e)
        {
            Session.Clear();
            var login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void mnuExit_Click(object? sender, EventArgs e) => Application.Exit();

        private void mnuAbout_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "ClinicApp - Patient Records Management\n" +
                "Windows Forms + MySQL (C# / .NET 8)\n\n" +
                "Developed as a CRUD demo project.",
                "About ClinicApp", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
