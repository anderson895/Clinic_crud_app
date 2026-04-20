-- =====================================================================
-- ClinicApp Database Setup Script
-- Target RDBMS: MySQL 8.x
-- Usage: run this entire file once in MySQL Workbench (or `mysql -u root -p < clinicapp_db.sql`)
-- =====================================================================

DROP DATABASE IF EXISTS clinicapp_db;
CREATE DATABASE clinicapp_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE clinicapp_db;

-- ---------------------------------------------------------------------
-- TABLE 1: users  (for LOG-IN form; min 4 columns, 5 entries)
-- ---------------------------------------------------------------------
CREATE TABLE users (
    user_id    INT AUTO_INCREMENT PRIMARY KEY,
    username   VARCHAR(50)  NOT NULL UNIQUE,
    password   VARCHAR(100) NOT NULL,
    full_name  VARCHAR(100) NOT NULL,
    role       VARCHAR(30)  NOT NULL
);

INSERT INTO users (username, password, full_name, role) VALUES
('admin',    'admin123', 'System Administrator', 'Administrator'),
('drsmith',  'smith123', 'Dr. John Smith',       'Doctor'),
('drcruz',   'cruz123',  'Dr. Maria Cruz',       'Doctor'),
('nursejane','jane123',  'Nurse Jane Doe',       'Nurse'),
('reception','recep123', 'Liza Mendoza',         'Receptionist');

-- ---------------------------------------------------------------------
-- TABLE 2: patients  (RECORDS MANAGEMENT; min 5 columns, 30 entries)
-- ---------------------------------------------------------------------
CREATE TABLE patients (
    patient_id    INT AUTO_INCREMENT PRIMARY KEY,
    full_name     VARCHAR(100) NOT NULL,
    age           INT          NOT NULL,
    gender        VARCHAR(10)  NOT NULL,
    contact       VARCHAR(20),
    address       VARCHAR(200),
    diagnosis     VARCHAR(200),
    date_admitted DATE
);

INSERT INTO patients (full_name, age, gender, contact, address, diagnosis, date_admitted) VALUES
('Juan Dela Cruz',        35, 'Male',   '09171234567', 'Manila',        'Hypertension',         '2026-01-05'),
('Maria Santos',          28, 'Female', '09181234568', 'Quezon City',   'Common Cold',          '2026-01-06'),
('Pedro Reyes',           52, 'Male',   '09191234569', 'Makati',        'Diabetes Type 2',      '2026-01-08'),
('Ana Garcia',            41, 'Female', '09201234570', 'Pasig',         'Migraine',             '2026-01-10'),
('Jose Rizal',            30, 'Male',   '09211234571', 'Calamba',       'Asthma',               '2026-01-11'),
('Rosa Mendoza',          65, 'Female', '09221234572', 'Taguig',        'Arthritis',            '2026-01-12'),
('Miguel Torres',         24, 'Male',   '09231234573', 'Mandaluyong',   'Flu',                  '2026-01-14'),
('Clarissa Aquino',       33, 'Female', '09241234574', 'Marikina',      'Pneumonia',            '2026-01-15'),
('Ramon Bautista',        48, 'Male',   '09251234575', 'San Juan',      'Kidney Stones',        '2026-01-17'),
('Luz Villanueva',        27, 'Female', '09261234576', 'Paranaque',     'Dengue Fever',         '2026-01-18'),
('Antonio Luna',          45, 'Male',   '09271234577', 'Las Pinas',     'High Cholesterol',     '2026-01-20'),
('Isabel Lopez',          31, 'Female', '09281234578', 'Muntinlupa',    'Anemia',               '2026-01-21'),
('Fernando Cruz',         58, 'Male',   '09291234579', 'Caloocan',      'Heart Disease',        '2026-01-23'),
('Carmen Flores',         39, 'Female', '09301234580', 'Valenzuela',    'Thyroid Disorder',     '2026-01-24'),
('Gabriel Rivera',        22, 'Male',   '09311234581', 'Malabon',       'Allergic Rhinitis',    '2026-01-26'),
('Sofia Lim',             36, 'Female', '09321234582', 'Navotas',       'UTI',                  '2026-01-27'),
('Diego Castillo',        50, 'Male',   '09331234583', 'Pasay',         'Gout',                 '2026-01-29'),
('Beatriz Ocampo',        29, 'Female', '09341234584', 'Manila',        'Food Poisoning',       '2026-01-30'),
('Hector Domingo',        61, 'Male',   '09351234585', 'Quezon City',   'COPD',                 '2026-02-01'),
('Elena Ramos',           43, 'Female', '09361234586', 'Makati',        'Breast Examination',   '2026-02-02'),
('Rafael Navarro',        37, 'Male',   '09371234587', 'Pasig',         'Back Pain',            '2026-02-04'),
('Teresa Morales',        55, 'Female', '09381234588', 'Taguig',        'Osteoporosis',         '2026-02-05'),
('Mario Gutierrez',       26, 'Male',   '09391234589', 'Mandaluyong',   'Sprained Ankle',       '2026-02-07'),
('Alicia Perez',          34, 'Female', '09401234590', 'Marikina',      'Bronchitis',           '2026-02-08'),
('Ernesto Salazar',       47, 'Male',   '09411234591', 'San Juan',      'Ulcer',                '2026-02-10'),
('Patricia Hernandez',    40, 'Female', '09421234592', 'Paranaque',     'Vertigo',              '2026-02-11'),
('Vicente Tolentino',     53, 'Male',   '09431234593', 'Las Pinas',     'Prostate Exam',        '2026-02-13'),
('Corazon Delgado',       68, 'Female', '09441234594', 'Muntinlupa',    'Cataract',             '2026-02-14'),
('Renato Villegas',       32, 'Male',   '09451234595', 'Caloocan',      'Skin Rash',            '2026-02-16'),
('Josefina Castro',       45, 'Female', '09461234596', 'Valenzuela',    'Annual Checkup',       '2026-02-17');

-- ---------------------------------------------------------------------
-- TABLE 3: archive  (same columns as patients + audit fields)
-- ---------------------------------------------------------------------
CREATE TABLE archive (
    archive_id        INT AUTO_INCREMENT PRIMARY KEY,
    original_id       INT,
    full_name         VARCHAR(100) NOT NULL,
    age               INT          NOT NULL,
    gender            VARCHAR(10)  NOT NULL,
    contact           VARCHAR(20),
    address           VARCHAR(200),
    diagnosis         VARCHAR(200),
    date_admitted     DATE,
    date_archived     DATETIME DEFAULT CURRENT_TIMESTAMP,
    archived_by       VARCHAR(50)
);

-- End of script
