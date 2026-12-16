Imports Microsoft.VisualBasic.CompilerServices

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDashboard
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim HeaderStyle As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlIsi = New System.Windows.Forms.Panel()
        Me.pnlBawah = New System.Windows.Forms.Panel()
        Me.pnlTabel = New System.Windows.Forms.Panel()
        Me.dgvKrs = New System.Windows.Forms.DataGridView()
        Me.pnlJarak = New System.Windows.Forms.Panel()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblTabel = New System.Windows.Forms.Label()
        Me.pnlGrafikWrap = New System.Windows.Forms.Panel()
        Me.pnlGrafik = New System.Windows.Forms.Panel()
        Me.lblGrafik = New System.Windows.Forms.Label()
        Me.tlpKartu = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlK1 = New System.Windows.Forms.Panel()
        Me.lblMahasiswa = New System.Windows.Forms.Label()
        Me.lblCap1 = New System.Windows.Forms.Label()
        Me.pnlGaris1 = New System.Windows.Forms.Panel()
        Me.pnlK2 = New System.Windows.Forms.Panel()
        Me.lblDosen = New System.Windows.Forms.Label()
        Me.lblCap2 = New System.Windows.Forms.Label()
        Me.pnlGaris2 = New System.Windows.Forms.Panel()
        Me.pnlK3 = New System.Windows.Forms.Panel()
        Me.lblProdi = New System.Windows.Forms.Label()
        Me.lblCap3 = New System.Windows.Forms.Label()
        Me.pnlGaris3 = New System.Windows.Forms.Panel()
        Me.pnlK4 = New System.Windows.Forms.Panel()
        Me.lblMatkul = New System.Windows.Forms.Label()
        Me.lblCap4 = New System.Windows.Forms.Label()
        Me.pnlGaris4 = New System.Windows.Forms.Panel()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.btnNilai = New System.Windows.Forms.Button()
        Me.btnKrs = New System.Windows.Forms.Button()
        Me.btnMatkul = New System.Windows.Forms.Button()
        Me.btnProdi = New System.Windows.Forms.Button()
        Me.btnDosen = New System.Windows.Forms.Button()
        Me.btnMahasiswa = New System.Windows.Forms.Button()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.ssStatus = New System.Windows.Forms.StatusStrip()
        Me.tslStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ssStatus.SuspendLayout()
        Me.SuspendLayout()
        'pnlIsi
        Me.pnlIsi.Name = "pnlIsi"
        Me.pnlIsi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlIsi.Padding = New System.Windows.Forms.Padding(22)
        Me.pnlIsi.Controls.Add(Me.pnlBawah)
        Me.pnlIsi.Controls.Add(Me.tlpKartu)
        Me.pnlIsi.Controls.Add(Me.pnlHeader)
        'pnlBawah
        Me.pnlBawah.Name = "pnlBawah"
        Me.pnlBawah.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBawah.Padding = New System.Windows.Forms.Padding(0, 16, 0, 0)
        Me.pnlBawah.Controls.Add(Me.pnlTabel)
        Me.pnlBawah.Controls.Add(Me.pnlGrafikWrap)
        'pnlTabel
        Me.pnlTabel.Name = "pnlTabel"
        Me.pnlTabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTabel.BackColor = System.Drawing.Color.White
        Me.pnlTabel.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlTabel.Controls.Add(Me.dgvKrs)
        Me.pnlTabel.Controls.Add(Me.pnlJarak)
        Me.pnlTabel.Controls.Add(Me.txtCari)
        Me.pnlTabel.Controls.Add(Me.lblTabel)
        'dgvKrs
        Me.dgvKrs.Name = "dgvKrs"
        Me.dgvKrs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvKrs.BackgroundColor = System.Drawing.Color.White
        Me.dgvKrs.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvKrs.RowHeadersVisible = False
        Me.dgvKrs.AllowUserToAddRows = False
        Me.dgvKrs.AllowUserToDeleteRows = False
        Me.dgvKrs.ReadOnly = True
        Me.dgvKrs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvKrs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvKrs.EnableHeadersVisualStyles = False
        Me.dgvKrs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvKrs.ColumnHeadersHeight = 34
        Me.dgvKrs.ColumnHeadersDefaultCellStyle = HeaderStyle
        HeaderStyle.BackColor = System.Drawing.Color.FromArgb(230, 238, 247)
        HeaderStyle.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61)
        HeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(230, 238, 247)
        HeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 33, 61)
        'pnlJarak
        Me.pnlJarak.Name = "pnlJarak"
        Me.pnlJarak.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlJarak.Size = New System.Drawing.Size(100, 10)
        'txtCari
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Dock = System.Windows.Forms.DockStyle.Top
        'lblTabel
        Me.lblTabel.Name = "lblTabel"
        Me.lblTabel.Text = "KRS terbaru (cari berdasarkan NIM atau nama)"
        Me.lblTabel.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTabel.Size = New System.Drawing.Size(100, 30)
        Me.lblTabel.AutoSize = False
        Me.lblTabel.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        'pnlGrafikWrap
        Me.pnlGrafikWrap.Name = "pnlGrafikWrap"
        Me.pnlGrafikWrap.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlGrafikWrap.Size = New System.Drawing.Size(354, 100)
        Me.pnlGrafikWrap.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.pnlGrafikWrap.Controls.Add(Me.pnlGrafik)
        'pnlGrafik
        Me.pnlGrafik.Name = "pnlGrafik"
        Me.pnlGrafik.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrafik.BackColor = System.Drawing.Color.White
        Me.pnlGrafik.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlGrafik.Controls.Add(Me.lblGrafik)
        'lblGrafik
        Me.lblGrafik.Name = "lblGrafik"
        Me.lblGrafik.Text = "Mahasiswa per prodi"
        Me.lblGrafik.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblGrafik.Size = New System.Drawing.Size(100, 30)
        Me.lblGrafik.AutoSize = False
        Me.lblGrafik.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblGrafik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        'tlpKartu
        Me.tlpKartu.Name = "tlpKartu"
        Me.tlpKartu.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpKartu.Size = New System.Drawing.Size(800, 100)
        Me.tlpKartu.ColumnCount = 4
        Me.tlpKartu.RowCount = 1
        Me.tlpKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpKartu.Controls.Add(Me.pnlK1, 0, 0)
        Me.tlpKartu.Controls.Add(Me.pnlK2, 1, 0)
        Me.tlpKartu.Controls.Add(Me.pnlK3, 2, 0)
        Me.tlpKartu.Controls.Add(Me.pnlK4, 3, 0)
        'pnlK1
        Me.pnlK1.Name = "pnlK1"
        Me.pnlK1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlK1.BackColor = System.Drawing.Color.White
        Me.pnlK1.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
        Me.pnlK1.Controls.Add(Me.lblMahasiswa)
        Me.pnlK1.Controls.Add(Me.lblCap1)
        Me.pnlK1.Controls.Add(Me.pnlGaris1)
        'lblMahasiswa
        Me.lblMahasiswa.Name = "lblMahasiswa"
        Me.lblMahasiswa.Text = "0"
        Me.lblMahasiswa.AutoSize = True
        Me.lblMahasiswa.Font = New System.Drawing.Font("Segoe UI", 22!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblMahasiswa.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.lblMahasiswa.Location = New System.Drawing.Point(14, 36)
        'lblCap1
        Me.lblCap1.Name = "lblCap1"
        Me.lblCap1.Text = "Mahasiswa"
        Me.lblCap1.AutoSize = True
        Me.lblCap1.ForeColor = System.Drawing.Color.FromArgb(74, 85, 104)
        Me.lblCap1.Location = New System.Drawing.Point(16, 12)
        'pnlGaris1
        Me.pnlGaris1.Name = "pnlGaris1"
        Me.pnlGaris1.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGaris1.Size = New System.Drawing.Size(100, 4)
        Me.pnlGaris1.BackColor = System.Drawing.Color.FromArgb(29, 111, 184)
        'pnlK2
        Me.pnlK2.Name = "pnlK2"
        Me.pnlK2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlK2.BackColor = System.Drawing.Color.White
        Me.pnlK2.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
        Me.pnlK2.Controls.Add(Me.lblDosen)
        Me.pnlK2.Controls.Add(Me.lblCap2)
        Me.pnlK2.Controls.Add(Me.pnlGaris2)
        'lblDosen
        Me.lblDosen.Name = "lblDosen"
        Me.lblDosen.Text = "0"
        Me.lblDosen.AutoSize = True
        Me.lblDosen.Font = New System.Drawing.Font("Segoe UI", 22!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblDosen.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.lblDosen.Location = New System.Drawing.Point(14, 36)
        'lblCap2
        Me.lblCap2.Name = "lblCap2"
        Me.lblCap2.Text = "Dosen"
        Me.lblCap2.AutoSize = True
        Me.lblCap2.ForeColor = System.Drawing.Color.FromArgb(74, 85, 104)
        Me.lblCap2.Location = New System.Drawing.Point(16, 12)
        'pnlGaris2
        Me.pnlGaris2.Name = "pnlGaris2"
        Me.pnlGaris2.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGaris2.Size = New System.Drawing.Size(100, 4)
        Me.pnlGaris2.BackColor = System.Drawing.Color.FromArgb(15, 118, 110)
        'pnlK3
        Me.pnlK3.Name = "pnlK3"
        Me.pnlK3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlK3.BackColor = System.Drawing.Color.White
        Me.pnlK3.Margin = New System.Windows.Forms.Padding(0, 0, 14, 0)
        Me.pnlK3.Controls.Add(Me.lblProdi)
        Me.pnlK3.Controls.Add(Me.lblCap3)
        Me.pnlK3.Controls.Add(Me.pnlGaris3)
        'lblProdi
        Me.lblProdi.Name = "lblProdi"
        Me.lblProdi.Text = "0"
        Me.lblProdi.AutoSize = True
        Me.lblProdi.Font = New System.Drawing.Font("Segoe UI", 22!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblProdi.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.lblProdi.Location = New System.Drawing.Point(14, 36)
        'lblCap3
        Me.lblCap3.Name = "lblCap3"
        Me.lblCap3.Text = "Program Studi"
        Me.lblCap3.AutoSize = True
        Me.lblCap3.ForeColor = System.Drawing.Color.FromArgb(74, 85, 104)
        Me.lblCap3.Location = New System.Drawing.Point(16, 12)
        'pnlGaris3
        Me.pnlGaris3.Name = "pnlGaris3"
        Me.pnlGaris3.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGaris3.Size = New System.Drawing.Size(100, 4)
        Me.pnlGaris3.BackColor = System.Drawing.Color.FromArgb(242, 177, 52)
        'pnlK4
        Me.pnlK4.Name = "pnlK4"
        Me.pnlK4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlK4.BackColor = System.Drawing.Color.White
        Me.pnlK4.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.pnlK4.Controls.Add(Me.lblMatkul)
        Me.pnlK4.Controls.Add(Me.lblCap4)
        Me.pnlK4.Controls.Add(Me.pnlGaris4)
        'lblMatkul
        Me.lblMatkul.Name = "lblMatkul"
        Me.lblMatkul.Text = "0"
        Me.lblMatkul.AutoSize = True
        Me.lblMatkul.Font = New System.Drawing.Font("Segoe UI", 22!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblMatkul.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.lblMatkul.Location = New System.Drawing.Point(14, 36)
        'lblCap4
        Me.lblCap4.Name = "lblCap4"
        Me.lblCap4.Text = "Mata Kuliah"
        Me.lblCap4.AutoSize = True
        Me.lblCap4.ForeColor = System.Drawing.Color.FromArgb(74, 85, 104)
        Me.lblCap4.Location = New System.Drawing.Point(16, 12)
        'pnlGaris4
        Me.pnlGaris4.Name = "pnlGaris4"
        Me.pnlGaris4.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlGaris4.Size = New System.Drawing.Size(100, 4)
        Me.pnlGaris4.BackColor = System.Drawing.Color.FromArgb(184, 50, 128)
        'pnlHeader
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Size = New System.Drawing.Size(800, 50)
        Me.pnlHeader.Controls.Add(Me.lblJudul)
        Me.pnlHeader.Controls.Add(Me.lblUser)
        'lblJudul
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Text = "Ringkasan akademik"
        Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblJudul.Size = New System.Drawing.Size(420, 50)
        Me.lblJudul.AutoSize = False
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 18!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        'lblUser
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Text = "Admin"
        Me.lblUser.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblUser.Size = New System.Drawing.Size(360, 50)
        Me.lblUser.AutoSize = False
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        'pnlSidebar
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Size = New System.Drawing.Size(220, 700)
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.pnlSidebar.Padding = New System.Windows.Forms.Padding(12, 0, 12, 12)
        Me.pnlSidebar.Controls.Add(Me.btnKeluar)
        Me.pnlSidebar.Controls.Add(Me.btnNilai)
        Me.pnlSidebar.Controls.Add(Me.btnKrs)
        Me.pnlSidebar.Controls.Add(Me.btnMatkul)
        Me.pnlSidebar.Controls.Add(Me.btnProdi)
        Me.pnlSidebar.Controls.Add(Me.btnDosen)
        Me.pnlSidebar.Controls.Add(Me.btnMahasiswa)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.lblLogo)
        'btnKeluar
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnKeluar.Size = New System.Drawing.Size(196, 44)
        Me.btnKeluar.Text = "Keluar"
        Me.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKeluar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKeluar.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKeluar.BackColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.btnKeluar.ForeColor = System.Drawing.Color.White
        Me.btnKeluar.UseVisualStyleBackColor = False
        Me.btnKeluar.FlatAppearance.BorderSize = 0
        Me.btnKeluar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 58, 98)
        'btnNilai
        Me.btnNilai.Name = "btnNilai"
        Me.btnNilai.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNilai.Size = New System.Drawing.Size(196, 44)
        Me.btnNilai.Text = "Nilai"
        Me.btnNilai.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNilai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNilai.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnNilai.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNilai.BackColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.btnNilai.ForeColor = System.Drawing.Color.White
        Me.btnNilai.UseVisualStyleBackColor = False
        Me.btnNilai.FlatAppearance.BorderSize = 0
        Me.btnNilai.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 58, 98)
        'btnKrs
        Me.btnKrs.Name = "btnKrs"
        Me.btnKrs.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnKrs.Size = New System.Drawing.Size(196, 44)
        Me.btnKrs.Text = "KRS"
        Me.btnKrs.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKrs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKrs.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnKrs.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKrs.BackColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.btnKrs.ForeColor = System.Drawing.Color.White
        Me.btnKrs.UseVisualStyleBackColor = False
        Me.btnKrs.FlatAppearance.BorderSize = 0
        Me.btnKrs.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 58, 98)
        'btnMatkul
        Me.btnMatkul.Name = "btnMatkul"
        Me.btnMatkul.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMatkul.Size = New System.Drawing.Size(196, 44)
        Me.btnMatkul.Text = "Mata Kuliah"
        Me.btnMatkul.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMatkul.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMatkul.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnMatkul.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMatkul.BackColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.btnMatkul.ForeColor = System.Drawing.Color.White
        Me.btnMatkul.UseVisualStyleBackColor = False
        Me.btnMatkul.FlatAppearance.BorderSize = 0
        Me.btnMatkul.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 58, 98)
        'btnProdi
        Me.btnProdi.Name = "btnProdi"
        Me.btnProdi.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnProdi.Size = New System.Drawing.Size(196, 44)
        Me.btnProdi.Text = "Program Studi"
        Me.btnProdi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProdi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnProdi.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnProdi.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnProdi.BackColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.btnProdi.ForeColor = System.Drawing.Color.White
        Me.btnProdi.UseVisualStyleBackColor = False
        Me.btnProdi.FlatAppearance.BorderSize = 0
        Me.btnProdi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 58, 98)
        'btnDosen
        Me.btnDosen.Name = "btnDosen"
        Me.btnDosen.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnDosen.Size = New System.Drawing.Size(196, 44)
        Me.btnDosen.Text = "Dosen"
        Me.btnDosen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDosen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDosen.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnDosen.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDosen.BackColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.btnDosen.ForeColor = System.Drawing.Color.White
        Me.btnDosen.UseVisualStyleBackColor = False
        Me.btnDosen.FlatAppearance.BorderSize = 0
        Me.btnDosen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 58, 98)
        'btnMahasiswa
        Me.btnMahasiswa.Name = "btnMahasiswa"
        Me.btnMahasiswa.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMahasiswa.Size = New System.Drawing.Size(196, 44)
        Me.btnMahasiswa.Text = "Mahasiswa"
        Me.btnMahasiswa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMahasiswa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMahasiswa.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnMahasiswa.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMahasiswa.BackColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.btnMahasiswa.ForeColor = System.Drawing.Color.White
        Me.btnMahasiswa.UseVisualStyleBackColor = False
        Me.btnMahasiswa.FlatAppearance.BorderSize = 0
        Me.btnMahasiswa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(42, 58, 98)
        'btnDashboard
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnDashboard.Size = New System.Drawing.Size(196, 44)
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDashboard.BackColor = System.Drawing.Color.FromArgb(242, 177, 52)
        Me.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(20, 33, 61)
        Me.btnDashboard.UseVisualStyleBackColor = False
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(242, 177, 52)
        'lblLogo
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Text = "SIAKAD Kampus"
        Me.lblLogo.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblLogo.Size = New System.Drawing.Size(196, 70)
        Me.lblLogo.AutoSize = False
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 14!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblLogo.ForeColor = System.Drawing.Color.White
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        'ssStatus
        Me.ssStatus.Name = "ssStatus"
        Me.ssStatus.BackColor = System.Drawing.Color.FromArgb(15, 76, 129)
        Me.ssStatus.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.tslStatus.Name = "tslStatus"
        Me.tslStatus.ForeColor = System.Drawing.Color.White
        Me.tslStatus.Text = "Menghubungkan..."
        Me.ssStatus.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tslStatus})
        'FrmDashboard
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(238, 242, 247)
        Me.ClientSize = New System.Drawing.Size(1200, 760)
        Me.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.MinimumSize = New System.Drawing.Size(1000, 640)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistem Informasi Kampus"
        Me.Controls.Add(Me.pnlIsi)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.ssStatus)
        Me.ssStatus.ResumeLayout(False)
        Me.ssStatus.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlIsi As System.Windows.Forms.Panel
    Friend WithEvents pnlBawah As System.Windows.Forms.Panel
    Friend WithEvents pnlTabel As System.Windows.Forms.Panel
    Friend WithEvents dgvKrs As System.Windows.Forms.DataGridView
    Friend WithEvents pnlJarak As System.Windows.Forms.Panel
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents lblTabel As System.Windows.Forms.Label
    Friend WithEvents pnlGrafikWrap As System.Windows.Forms.Panel
    Friend WithEvents pnlGrafik As System.Windows.Forms.Panel
    Friend WithEvents lblGrafik As System.Windows.Forms.Label
    Friend WithEvents tlpKartu As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents pnlK1 As System.Windows.Forms.Panel
    Friend WithEvents lblMahasiswa As System.Windows.Forms.Label
    Friend WithEvents lblCap1 As System.Windows.Forms.Label
    Friend WithEvents pnlGaris1 As System.Windows.Forms.Panel
    Friend WithEvents pnlK2 As System.Windows.Forms.Panel
    Friend WithEvents lblDosen As System.Windows.Forms.Label
    Friend WithEvents lblCap2 As System.Windows.Forms.Label
    Friend WithEvents pnlGaris2 As System.Windows.Forms.Panel
    Friend WithEvents pnlK3 As System.Windows.Forms.Panel
    Friend WithEvents lblProdi As System.Windows.Forms.Label
    Friend WithEvents lblCap3 As System.Windows.Forms.Label
    Friend WithEvents pnlGaris3 As System.Windows.Forms.Panel
    Friend WithEvents pnlK4 As System.Windows.Forms.Panel
    Friend WithEvents lblMatkul As System.Windows.Forms.Label
    Friend WithEvents lblCap4 As System.Windows.Forms.Label
    Friend WithEvents pnlGaris4 As System.Windows.Forms.Panel
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents btnKeluar As System.Windows.Forms.Button
    Friend WithEvents btnNilai As System.Windows.Forms.Button
    Friend WithEvents btnKrs As System.Windows.Forms.Button
    Friend WithEvents btnMatkul As System.Windows.Forms.Button
    Friend WithEvents btnProdi As System.Windows.Forms.Button
    Friend WithEvents btnDosen As System.Windows.Forms.Button
    Friend WithEvents btnMahasiswa As System.Windows.Forms.Button
    Friend WithEvents btnDashboard As System.Windows.Forms.Button
    Friend WithEvents lblLogo As System.Windows.Forms.Label
    Friend WithEvents ssStatus As System.Windows.Forms.StatusStrip
    Friend WithEvents tslStatus As System.Windows.Forms.ToolStripStatusLabel
End Class
