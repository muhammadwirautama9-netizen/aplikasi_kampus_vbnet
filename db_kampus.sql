-- Database Sistem Informasi Kampus (XAMPP / MariaDB / MySQL)
-- Cara pakai: phpMyAdmin > tab Import > pilih file ini > Go
CREATE DATABASE IF NOT EXISTS db_kampus CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE db_kampus;

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS nilai, krs, matakuliah, mahasiswa, dosen, prodi, pengguna;
SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE prodi (
  kode_prodi VARCHAR(5) PRIMARY KEY,
  nama_prodi VARCHAR(50) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE dosen (
  nidn VARCHAR(10) PRIMARY KEY,
  nama VARCHAR(100) NOT NULL,
  kode_prodi VARCHAR(5) NOT NULL,
  FOREIGN KEY (kode_prodi) REFERENCES prodi(kode_prodi)
) ENGINE=InnoDB;

CREATE TABLE mahasiswa (
  nim VARCHAR(12) PRIMARY KEY,
  nama VARCHAR(100) NOT NULL,
  alamat VARCHAR(200),
  kode_prodi VARCHAR(5) NOT NULL,
  FOREIGN KEY (kode_prodi) REFERENCES prodi(kode_prodi)
) ENGINE=InnoDB;

CREATE TABLE matakuliah (
  kode_mk VARCHAR(8) PRIMARY KEY,
  nama_mk VARCHAR(100) NOT NULL,
  sks INT NOT NULL,
  kode_prodi VARCHAR(5) NOT NULL,
  FOREIGN KEY (kode_prodi) REFERENCES prodi(kode_prodi)
) ENGINE=InnoDB;

CREATE TABLE krs (
  id_krs INT AUTO_INCREMENT PRIMARY KEY,
  nim VARCHAR(12) NOT NULL,
  kode_mk VARCHAR(8) NOT NULL,
  nidn VARCHAR(10) NOT NULL,
  semester VARCHAR(20) NOT NULL,
  status ENUM('Menunggu','Disetujui') DEFAULT 'Menunggu',
  UNIQUE (nim, kode_mk, semester),
  FOREIGN KEY (nim) REFERENCES mahasiswa(nim),
  FOREIGN KEY (kode_mk) REFERENCES matakuliah(kode_mk),
  FOREIGN KEY (nidn) REFERENCES dosen(nidn)
) ENGINE=InnoDB;

CREATE TABLE nilai (
  id_nilai INT AUTO_INCREMENT PRIMARY KEY,
  id_krs INT NOT NULL UNIQUE,
  tugas DECIMAL(5,2) DEFAULT 0,
  uts DECIMAL(5,2) DEFAULT 0,
  uas DECIMAL(5,2) DEFAULT 0,
  nilai_akhir DECIMAL(5,2) AS (tugas*0.3 + uts*0.3 + uas*0.4) STORED,
  FOREIGN KEY (id_krs) REFERENCES krs(id_krs)
) ENGINE=InnoDB;

-- Tabel tambahan untuk login (di luar 6 tabel utama)
CREATE TABLE pengguna (
  username VARCHAR(30) PRIMARY KEY,
  password_hash CHAR(64) NOT NULL
) ENGINE=InnoDB;

-- ---------- Data contoh ----------
INSERT INTO prodi VALUES
('TI','Teknik Informatika'),('SI','Sistem Informasi'),('MI','Manajemen Informatika'),
('AK','Akuntansi'),('MN','Manajemen');

INSERT INTO dosen VALUES
('0001','Andi Pratama','TI'),('0002','Siti Rahma','SI'),('0003','Budi Santoso','MI'),
('0004','Rina Wulandari','AK'),('0005','Hendra Putra','MN'),('0006','Maya Sari','TI');

INSERT INTO mahasiswa VALUES
('230101','Rizki Ananda','Bukittinggi','TI'),('230102','Dewi Lestari','Padang','SI'),
('230103','Fajar Nugroho','Payakumbuh','TI'),('230104','Putri Amelia','Agam','MI'),
('230105','Yoga Prasetyo','Padang Panjang','AK'),('230106','Nadia Safitri','Bukittinggi','MN'),
('230107','Doni Saputra','Solok','TI'),('230108','Intan Permata','Pariaman','SI'),
('230109','Rafi Maulana','Bukittinggi','MI'),('230110','Citra Dewi','Payakumbuh','AK'),
('230111','Aldo Firmansyah','Agam','MN'),('230112','Salsa Rahmadani','Padang','SI');

INSERT INTO matakuliah VALUES
('TI101','Pemrograman Visual',3,'TI'),('TI102','Basis Data',3,'TI'),('TI103','Jaringan Komputer',3,'TI'),
('SI101','Analisis Sistem',3,'SI'),('SI102','Manajemen Proyek TI',2,'SI'),('MI101','Pemrograman Web',3,'MI'),
('AK101','Akuntansi Dasar',3,'AK'),('AK102','Perpajakan',2,'AK'),
('MN101','Pengantar Manajemen',3,'MN'),('MN102','Pemasaran',3,'MN');

INSERT INTO krs (id_krs,nim,kode_mk,nidn,semester,status) VALUES
(1,'230101','TI101','0001','Ganjil 2026/2027','Disetujui'),
(2,'230101','TI102','0006','Ganjil 2026/2027','Disetujui'),
(3,'230103','TI101','0001','Ganjil 2026/2027','Disetujui'),
(4,'230103','TI103','0006','Ganjil 2026/2027','Menunggu'),
(5,'230107','TI102','0006','Ganjil 2026/2027','Disetujui'),
(6,'230102','SI101','0002','Ganjil 2026/2027','Disetujui'),
(7,'230108','SI101','0002','Ganjil 2026/2027','Menunggu'),
(8,'230112','SI102','0002','Ganjil 2026/2027','Disetujui'),
(9,'230104','MI101','0003','Ganjil 2026/2027','Disetujui'),
(10,'230109','MI101','0003','Ganjil 2026/2027','Menunggu'),
(11,'230105','AK101','0004','Ganjil 2026/2027','Disetujui'),
(12,'230110','AK102','0004','Ganjil 2026/2027','Menunggu'),
(13,'230106','MN101','0005','Ganjil 2026/2027','Disetujui'),
(14,'230111','MN102','0005','Ganjil 2026/2027','Menunggu'),
(15,'230107','TI101','0001','Ganjil 2026/2027','Disetujui');

INSERT INTO nilai (id_krs,tugas,uts,uas) VALUES
(1,85,80,90),(2,78,82,80),(3,90,85,88),(5,70,75,72),(6,88,84,90),
(8,80,78,85),(9,92,90,94),(11,75,70,78),(13,83,80,86),(15,76,74,79);

INSERT INTO pengguna VALUES ('admin', SHA2('admin123', 256));
