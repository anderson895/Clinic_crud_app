# ClinicApp — Patient Records Management System

Windows Forms CRUD application built with **C# (.NET 8)** and **MySQL** (XAMPP).
Submission/Presentation deadline: **April 28, 2026**.

---

## Requirements Summary Checklist

Based on `Instructions.jpg` item #4 (Requirements Summary):

| Requirement | Status | Details |
| --- | --- | --- |
| WinForm Application | Done | .NET 8 Windows Forms, C# |
| Minimum 3 forms | Done | `LoginForm`, `RecordsForm`, `ArchiveForm` |
| LOG-IN form | Done | `Forms/LoginForm.cs` |
| RECORDS MANAGEMENT form | Done | `Forms/RecordsForm.cs` |
| ARCHIVE VIEWING form | Done | `Forms/ArchiveForm.cs` |
| 1 Database | Done | `clinicapp_db` |
| 3 Tables | Done | `users`, `patients`, `archive` |
| `users` — min 4 columns | Done | **5 columns**: `user_id, username, password, full_name, role` |
| `users` — 5 data entries | Done | admin, drsmith, drcruz, nursejane, reception |
| `patients` — min 5 columns | Done | **8 columns**: `patient_id, full_name, age, gender, contact, address, diagnosis, date_admitted` |
| `patients` — 30 data entries | Done | Exactly 30 patients |
| `archive` — same cols as Records | Done | Same 7 data cols + audit fields (`archive_id`, `original_id`, `date_archived`, `archived_by`) |
| `archive` — no minimum entries | Done | Populated only on delete |

## Other Instruction Items

| Item | Status |
| --- | --- |
| #1 CRUD (Create / Read / Update / Delete) | Done |
| #2 DataGridView display | Done — `dgvPatients` |
| #3 Search function with filter | Done — ComboBox (Name / Gender / Diagnosis / Address) + TextBox |
| #3 Soft-delete to archive database | Done — INSERT INTO archive then DELETE FROM patients |
| #3 RESTORE function | Done — `btnRestore_Click` in ArchiveForm |
| #5 Good UI design & theme | Done — blue-accent login, white canvas records, purple archive |
| #6 Clean & commented code | Done — XML doc comments + inline section headers |
| #7 ComboBox | Done — `cboGender`, `cboFilter` |
| #7 Labels | Done — every field labelled |
| #7 MenuStrip | Done — File / View / Help with F5 and Ctrl+A shortcuts |
| #7 StatusStrip | Done — `lblStatus` on all three forms |
| #7 Dialog boxes | Done — MessageBox confirms on Add/Update/Delete/Restore |

## Extra Features (beyond minimum)

- Password show/hide checkbox on login
- Role-based session tracking (`Session.FullName` / `Session.Role`)
- Archive audit trail (who deleted the record and when)
- Permanent-delete option in archive (separate from Restore)
- Input validation (age 1–150, required fields)
- Parameterized SQL queries (SQL-injection safe)
- `DateTimePicker` for `date_admitted`
- Keyboard shortcuts — Enter to log in, F5 refresh, Ctrl+A open archive

---

## Setup (using XAMPP)

### 1. Start the database

1. Open the **XAMPP Control Panel**.
2. Click **Start** next to **Apache** and **MySQL** (both must be green).

### 2. Import the database

Using **phpMyAdmin** (no MySQL Workbench required):

1. Open `http://localhost/phpmyadmin` in your browser.
2. Click the **Import** tab at the top.
3. Click **Choose File** and select:
   ```
   D:\Downloads\MitchNMatch\ClinicApp\Database\clinicapp_db.sql
   ```
4. Scroll down and click **Import** (or **Go**).
5. You should see a green success message and `clinicapp_db` in the left sidebar with three tables (`users`, `patients`, `archive`).

Alternative — **SQL tab**: open the `.sql` file in Notepad, copy everything, paste into the SQL tab of phpMyAdmin, click **Go**.

### 3. Connection string

XAMPP default credentials match the defaults in `Helpers/DatabaseHelper.cs`:

```
Server=localhost;Port=3306;Database=clinicapp_db;Uid=root;Pwd=;SslMode=none;
```

No edits required unless your MySQL user/password is different.

### 4. Run the application

- Open `ClinicApp.sln` in Visual Studio 2022.
- Press **F5** (or `dotnet run` from the project folder).

---

## Login Credentials

| Username | Password | Role |
| --- | --- | --- |
| admin | admin123 | Administrator |
| drsmith | smith123 | Doctor |
| drcruz | cruz123 | Doctor |
| nursejane | jane123 | Nurse |
| reception | recep123 | Receptionist |

---

## Project Structure

```
ClinicApp/
├── ClinicApp.sln
├── ClinicApp.csproj                  -- references MySql.Data 8.3.0
├── Program.cs                        -- entry point + DB connectivity probe
├── README.md
├── Database/
│   └── clinicapp_db.sql              -- MySQL schema + seed data (3 tables)
├── Helpers/
│   └── DatabaseHelper.cs             -- parameterized MySQL wrapper + Session
└── Forms/
    ├── LoginForm.cs / .Designer.cs / .resx
    ├── RecordsForm.cs / .Designer.cs / .resx
    └── ArchiveForm.cs / .Designer.cs / .resx
```

---

## How CRUD and Soft-Delete Work

| Action | SQL flow |
| --- | --- |
| **Create** | `INSERT INTO patients (...) VALUES (...)` |
| **Read** | `SELECT ... FROM patients [WHERE col LIKE @k] ORDER BY patient_id DESC` |
| **Update** | `UPDATE patients SET ... WHERE patient_id = @id` |
| **Delete** | `INSERT INTO archive SELECT ... FROM patients WHERE patient_id = @id`<br>then `DELETE FROM patients WHERE patient_id = @id` |
| **Restore** | `INSERT INTO patients SELECT ... FROM archive WHERE archive_id = @id`<br>then `DELETE FROM archive WHERE archive_id = @id` |
| **Purge (permanent delete)** | `DELETE FROM archive WHERE archive_id = @id` |

All queries use **MySqlParameter** bindings to prevent SQL injection.

---

## Troubleshooting

| Problem | Fix |
| --- | --- |
| "Cannot connect to the MySQL database" on startup | Make sure **MySQL** is running (green) in XAMPP Control Panel. |
| Login always says "Invalid username or password" | Did you import `clinicapp_db.sql`? Check `users` table in phpMyAdmin. |
| "Unknown database 'clinicapp_db'" | The SQL script was not imported yet. See Setup step 2. |
| Custom MySQL password on your XAMPP | Edit `Helpers/DatabaseHelper.cs` line 18 — set `Pwd=yourpassword`. |
| Designer won't open in Visual Studio | Right-click the form `.cs` file → **View Designer** (Shift+F7). |

---

## Tech Stack

- **C# 12 / .NET 8** (`net8.0-windows`)
- **Windows Forms** UI
- **MySql.Data 8.3.0** (Oracle's official ADO.NET connector)
- **MySQL 5.7+ / MariaDB 10.x** (bundled with XAMPP)
