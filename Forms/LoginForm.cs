using System;
using System.Data;
using System.Windows.Forms;
using ClinicApp.Helpers;
using MySql.Data.MySqlClient;

namespace ClinicApp.Forms
{
    /// <summary>
    ///  LOG-IN form. Authenticates against the `users` table and launches the main records form.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        /// <summary>Try to authenticate the username/password combination.</summary>
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.",
                    "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                const string sql = "SELECT user_id, username, full_name, role " +
                                   "FROM users WHERE username=@u AND password=@p LIMIT 1;";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql,
                    new MySqlParameter("@u", username),
                    new MySqlParameter("@p", password));

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Invalid username or password.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Save credentials in the session object
                DataRow row = dt.Rows[0];
                Session.UserId   = Convert.ToInt32(row["user_id"]);
                Session.Username = row["username"].ToString() ?? "";
                Session.FullName = row["full_name"].ToString() ?? "";
                Session.Role     = row["role"].ToString() ?? "";

                // Launch main form and hide login
                var main = new RecordsForm();
                main.FormClosed += (_, __) => this.Close();
                this.Hide();
                main.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Connection Problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e) => Application.Exit();

        private void chkShow_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
        }
    }
}
