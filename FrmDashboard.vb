Imports System.Drawing
Imports System.Windows.Forms
Imports System.Windows.Forms.DataVisualization.Charting
Imports MySqlConnector

Public Class FrmDashboard

    ' Grafik dibuat lewat kode (bukan Designer) supaya Designer tidak error.
    Private chartProdi As Chart

    Public Property NamaPengguna As String = "Admin"

    Private Sub FrmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUser.Text = NamaPengguna & "  |  Semester Ganjil 2026/2027"
        BuatGrafik()
        Segarkan()
    End Sub

    Private Sub BuatGrafik()
        chartProdi = New Chart() With {.Dock = DockStyle.Fill, .BackColor = Color.White}
        Dim area As New ChartArea("ChartArea1")
        area.AxisX.MajorGrid.Enabled = False
        area.AxisY.MajorGrid.LineColor = Color.Gainsboro
        chartProdi.ChartAreas.Add(area)
        pnlGrafik.Controls.Add(chartProdi)
        chartProdi.BringToFront()
    End Sub

    Private Function Hitung(tabel As String) As String
        Return Convert.ToInt32(Db.Skalar("SELECT COUNT(*) FROM " & tabel)).ToString("N0")
    End Function

    Private Sub Segarkan()
        Try
            lblMahasiswa.Text = Hitung("mahasiswa")
            lblDosen.Text = Hitung("dosen")
            lblProdi.Text = Hitung("prodi")
            lblMatkul.Text = Hitung("matakuliah")
            TampilGrafik()
            TampilKrs()
            tslStatus.Text = "Database terhubung"
        Catch ex As MySqlException
            tslStatus.Text = "Database tidak terhubung"
            MessageBox.Show("Koneksi gagal: " & ex.Message & vbCrLf &
                            "Pastikan MySQL di XAMPP sudah Start.")
        End Try
    End Sub

    Private Sub TampilKrs()
        dgvKrs.DataSource = Db.Ambil(
            "SELECT m.nim AS NIM, m.nama AS Nama, mk.nama_mk AS MataKuliah, " &
            "p.nama_prodi AS Prodi, k.status AS StatusKRS " &
            "FROM krs k JOIN mahasiswa m ON k.nim = m.nim " &
            "JOIN matakuliah mk ON k.kode_mk = mk.kode_mk " &
            "JOIN prodi p ON m.kode_prodi = p.kode_prodi " &
            "WHERE m.nim LIKE @cari OR m.nama LIKE @cari ORDER BY k.id_krs DESC",
            New MySqlParameter("@cari", "%" & txtCari.Text.Trim() & "%"))
    End Sub

    Private Sub TampilGrafik()
        Dim dt = Db.Ambil(
            "SELECT p.kode_prodi, COUNT(m.nim) AS total FROM prodi p " &
            "LEFT JOIN mahasiswa m ON p.kode_prodi = m.kode_prodi GROUP BY p.kode_prodi")
        chartProdi.Series.Clear()
        Dim s = chartProdi.Series.Add("Mahasiswa")
        s.ChartType = SeriesChartType.Column
        s.Color = Color.FromArgb(29, 111, 184)
        s.IsValueShownAsLabel = True
        For Each r As DataRow In dt.Rows
            s.Points.AddXY(r("kode_prodi").ToString(), Convert.ToInt32(r("total")))
        Next
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        Try
            TampilKrs()
        Catch ex As MySqlException
            MessageBox.Show("Pencarian gagal: " & ex.Message)
        End Try
    End Sub

    Private Sub Buka(tabel As String, kunci As String, ParamArray kolom As String())
        Using f As New FrmData(tabel, kunci, kolom)
            f.ShowDialog(Me)
        End Using
        Segarkan()
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Segarkan()
    End Sub

    Private Sub btnProdi_Click(sender As Object, e As EventArgs) Handles btnProdi.Click
        Buka("prodi", "kode_prodi", "kode_prodi", "nama_prodi")
    End Sub

    Private Sub btnDosen_Click(sender As Object, e As EventArgs) Handles btnDosen.Click
        Buka("dosen", "nidn", "nidn", "nama", "kode_prodi")
    End Sub

    Private Sub btnMahasiswa_Click(sender As Object, e As EventArgs) Handles btnMahasiswa.Click
        Buka("mahasiswa", "nim", "nim", "nama", "alamat", "kode_prodi")
    End Sub

    Private Sub btnMatkul_Click(sender As Object, e As EventArgs) Handles btnMatkul.Click
        Buka("matakuliah", "kode_mk", "kode_mk", "nama_mk", "sks", "kode_prodi")
    End Sub

    Private Sub btnKrs_Click(sender As Object, e As EventArgs) Handles btnKrs.Click
        Buka("krs", "id_krs", "nim", "kode_mk", "nidn", "semester", "status")
    End Sub

    Private Sub btnNilai_Click(sender As Object, e As EventArgs) Handles btnNilai.Click
        Buka("nilai", "id_nilai", "id_krs", "tugas", "uts", "uas")
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Close()
    End Sub
End Class
