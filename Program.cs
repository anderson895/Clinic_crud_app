using System;
using System.Windows.Forms;
using ClinicApp.Forms;
using ClinicApp.Helpers;

namespace ClinicApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        ///  Validates the MySQL connection, then launches the Login form.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Probe the database once at startup so the user gets a clear error up-front
            // instead of cryptic failures deeper in the UI.
            if (!DatabaseHelper.TestConnection(out string error))
            {
                MessageBox.Show(
                    "Cannot connect to the MySQL database.\n\n" +
                    "Details: " + error + "\n\n" +
                    "1) Make sure MySQL Server is running.\n" +
                    "2) Run the script Database\\clinicapp_db.sql once to create the schema.\n" +
                    "3) Edit DatabaseHelper.ConnectionString in Helpers\\DatabaseHelper.cs\n" +
                    "    (server, port, user, password).",
                    "ClinicApp - Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
