# Aplikasi Kampus (VB.NET + MySQL)

Aplikasi desktop Windows Forms untuk mengelola data kampus dengan database MySQL.

## Fitur

- Form login sebagai halaman pertama
- Satu form generik (`FrmData`) untuk tambah, ubah, dan hapus data di berbagai tabel
- Pilihan otomatis (ComboBox) untuk kolom yang merujuk ke tabel lain
- Konfirmasi sebelum menghapus data
- Query memakai parameter untuk nilai input

## Teknologi

- VB.NET (Windows Forms)
- MySQL
- Library `MySqlConnector` (NuGet)

## Struktur Kode

| Bagian | Fungsi |
|---|---|
| `Program` | Titik awal aplikasi, membuka `FrmLogin` |
| `Db` | Koneksi dan akses database |
| `FrmData` | Form generik pengelolaan data |

## Cara Menjalankan

1. Pastikan server MySQL sudah aktif.
2. Buat database `db_kampus`, lalu impor file `.sql` proyek ini.
3. Buka proyek di Visual Studio.
4. Pasang paket NuGet `MySqlConnector` jika belum terpasang.
5. Sesuaikan konstanta `KONEKSI` di modul `Db` jika user, password, atau port berbeda.
6. Tekan **F5** untuk menjalankan.

## Pembuat

Wira
