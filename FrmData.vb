Imports System.ComponentModel
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports MySqlConnector

' Form generik untuk tambah / ubah / hapus data di semua tabel.
' Seluruh kontrol dibuat lewat kode, jadi tidak perlu Designer.
<DesignerCategory("Code")>
Public Class FrmData
    Inherits Form

    Private ReadOnly tabel As String
    Private ReadOnly kunci As String
    Private ReadOnly kolom As String()
    Private ReadOnly input As New Dictionary(Of String, Control)
    Private ReadOnly grid As New DataGridView()
    Private kunciLama As Object = Nothing

    Public Sub New(namaTabel As String, namaKunci As String, ParamArray namaKolom As String())
        tabel = namaTabel
        kunci = namaKunci
        kolom = namaKolom

        Text = "Data " & tabel
        ClientSize = New Size(800, 600)
        StartPosition = FormStartPosition.CenterParent
        BackColor = Color.FromArgb(238, 242, 247)
        Font = New Font("Segoe UI", 10.0F)

        Dim isian As New TableLayoutPanel With {
            .Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 2,
            .Padding = New Padding(16), .BackColor = Color.White}
        For Each k In kolom
            isian.Controls.Add(New Label With {
                .Text = k, .AutoSize = True, .Anchor = AnchorStyles.Left,
                .Margin = New Padding(0, 6, 16, 6)})
            input(k) = BuatInput(k)
            isian.Controls.Add(input(k))
        Next

        Dim tombol As New FlowLayoutPanel With {
            .Dock = DockStyle.Top, .AutoSize = True, .Padding = New Padding(12, 10, 0, 10)}
        TambahTombol(tombol, "Simpan", Color.FromArgb(15, 76, 129), Color.White, AddressOf Simpan)
        TambahTombol(tombol, "Ubah", Color.FromArgb(242, 177, 52), Color.FromArgb(20, 33, 61), AddressOf Ubah)
        TambahTombol(tombol, "Hapus", Color.FromArgb(155, 44, 44), Color.White, AddressOf Hapus)
        TambahTombol(tombol, "Bersihkan", Color.FromArgb(226, 232, 240), Color.FromArgb(20, 33, 61), AddressOf Bersihkan)

        grid.Dock = DockStyle.Fill
        grid.ReadOnly = True
        grid.AllowUserToAddRows = False
        grid.RowHeadersVisible = False
        grid.BackgroundColor = Color.White
        grid.BorderStyle = BorderStyle.None
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 238, 247)
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 238, 247)
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(20, 33, 61)
        AddHandler grid.CellClick, AddressOf PilihBaris

        Controls.Add(grid)
        Controls.Add(tombol)
        Controls.Add(isian)
        AddHandler Load, Sub(s2, e2) Muat()
    End Sub

    Private Function BuatInput(k As String) As Control
        Dim sumber As String = ""
        If k <> kunci Then
            Select Case k
                Case "kode_prodi" : sumber = "SELECT kode_prodi FROM prodi ORDER BY 1"
                Case "nidn" : sumber = "SELECT nidn FROM dosen ORDER BY 1"
                Case "nim" : sumber = "SELECT nim FROM mahasiswa ORDER BY 1"
                Case "kode_mk" : sumber = "SELECT kode_mk FROM matakuliah ORDER BY 1"
                Case "id_krs" : sumber = "SELECT id_krs FROM krs ORDER BY 1"
            End Select
        End If
        If sumber = "" AndAlso k <> "status" Then Return New TextBox With {.Width = 300}

        Dim cb As New ComboBox With {.Width = 300, .DropDownStyle = ComboBoxStyle.DropDownList}
        If k = "status" Then
            cb.Items.AddRange(New Object() {"Menunggu", "Disetujui"})
        Else
            Try
                For Each r As DataRow In Db.Ambil(sumber).Rows
                    cb.Items.Add(r(0).ToString())
                Next
            Catch ex As MySqlException
                MessageBox.Show(ex.Message)
            End Try
        End If
        Return cb
    End Function

    Private Sub TambahTombol(wadah As Control, teks As String, latar As Color, huruf As Color, aksi As Action)
        Dim b As New Button With {
            .Text = teks, .Width = 100, .Height = 34, .FlatStyle = FlatStyle.Flat,
            .BackColor = latar, .ForeColor = huruf, .UseVisualStyleBackColor = False}
        b.FlatAppearance.BorderSize = 0
        AddHandler b.Click, Sub(s2, e2) aksi()
        wadah.Controls.Add(b)
    End Sub

    Private Sub Muat()
        Try
            grid.DataSource = Db.Ambil("SELECT * FROM " & tabel)
        Catch ex As MySqlException
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function NilaiInput(k As String) As String
        Dim v = input(k).Text.Trim()
        If k = "tugas" OrElse k = "uts" OrElse k = "uas" Then v = v.Replace(",", ".")
        Return v
    End Function

    Private Sub Eksekusi(sql As String)
        Try
            Dim ps As New List(Of MySqlParameter)
            For Each k In kolom
                ps.Add(New MySqlParameter("@" & k, NilaiInput(k)))
            Next
            ps.Add(New MySqlParameter("@lama", If(kunciLama, CObj(DBNull.Value))))
            Db.Jalankan(sql, ps.ToArray())
            Bersihkan()
            Muat()
        Catch ex As MySqlException
            MessageBox.Show("Gagal: " & ex.Message)
        End Try
    End Sub

    Private Function Lengkap() As Boolean
        For Each k In kolom
            If k <> "alamat" AndAlso input(k).Text.Trim() = "" Then
                MessageBox.Show("Isi dulu kolom " & k)
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub Simpan()
        If Not Lengkap() Then Return
        Eksekusi("INSERT INTO " & tabel & " (" & String.Join(",", kolom) & ") VALUES (@" &
                 String.Join(",@", kolom) & ")")
    End Sub

    Private Sub Ubah()
        If kunciLama Is Nothing Then
            MessageBox.Show("Pilih data di tabel dulu.")
            Return
        End If
        If Not Lengkap() Then Return
        Dim pasangan = String.Join(",", kolom.Select(Function(k) k & "=@" & k))
        Eksekusi("UPDATE " & tabel & " SET " & pasangan & " WHERE " & kunci & "=@lama")
    End Sub

    Private Sub Hapus()
        If kunciLama Is Nothing Then
            MessageBox.Show("Pilih data di tabel dulu.")
            Return
        End If
        If MessageBox.Show("Hapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Eksekusi("DELETE FROM " & tabel & " WHERE " & kunci & "=@lama")
        End If
    End Sub

    Private Sub Bersihkan()
        kunciLama = Nothing
        For Each c In input.Values
            If TypeOf c Is ComboBox Then
                DirectCast(c, ComboBox).SelectedIndex = -1
            Else
                c.Text = ""
            End If
        Next
    End Sub

    Private Sub PilihBaris(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim baris = grid.Rows(e.RowIndex)
        kunciLama = baris.Cells(kunci).Value
        For Each k In kolom
            input(k).Text = Convert.ToString(baris.Cells(k).Value, CultureInfo.InvariantCulture)
        Next
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'FrmData
        '
        Me.ClientSize = New System.Drawing.Size(862, 509)
        Me.Name = "FrmData"
        Me.ResumeLayout(False)

    End Sub
End Class
