Imports Microsoft.VisualBasic.CompilerServices

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLogin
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
        Me.pnlJudul = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblUserCap = New System.Windows.Forms.Label()
        Me.txtUser = New System.Windows.Forms.TextBox()
        Me.lblPassCap = New System.Windows.Forms.Label()
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.btnMasuk = New System.Windows.Forms.Button()
        Me.pnlJudul.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlJudul
        '
        Me.pnlJudul.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.pnlJudul.Controls.Add(Me.lblJudul)
        Me.pnlJudul.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlJudul.Location = New System.Drawing.Point(0, 0)
        Me.pnlJudul.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlJudul.Name = "pnlJudul"
        Me.pnlJudul.Size = New System.Drawing.Size(570, 135)
        Me.pnlJudul.TabIndex = 0
        '
        'lblJudul
        '
        Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Location = New System.Drawing.Point(0, 0)
        Me.lblJudul.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(570, 135)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "SIAKAD Kampus"
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblUserCap
        '
        Me.lblUserCap.AutoSize = True
        Me.lblUserCap.Location = New System.Drawing.Point(60, 168)
        Me.lblUserCap.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblUserCap.Name = "lblUserCap"
        Me.lblUserCap.Size = New System.Drawing.Size(99, 28)
        Me.lblUserCap.TabIndex = 1
        Me.lblUserCap.Text = "Username"
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(60, 204)
        Me.txtUser.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(448, 34)
        Me.txtUser.TabIndex = 1
        '
        'lblPassCap
        '
        Me.lblPassCap.AutoSize = True
        Me.lblPassCap.Location = New System.Drawing.Point(60, 270)
        Me.lblPassCap.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPassCap.Name = "lblPassCap"
        Me.lblPassCap.Size = New System.Drawing.Size(102, 28)
        Me.lblPassCap.TabIndex = 2
        Me.lblPassCap.Text = "Kata sandi"
        '
        'txtPass
        '
        Me.txtPass.Location = New System.Drawing.Point(60, 306)
        Me.txtPass.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.Size = New System.Drawing.Size(448, 34)
        Me.txtPass.TabIndex = 2
        Me.txtPass.UseSystemPasswordChar = True
        '
        'btnMasuk
        '
        Me.btnMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.btnMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMasuk.FlatAppearance.BorderSize = 0
        Me.btnMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.btnMasuk.Location = New System.Drawing.Point(60, 381)
        Me.btnMasuk.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnMasuk.Name = "btnMasuk"
        Me.btnMasuk.Size = New System.Drawing.Size(450, 60)
        Me.btnMasuk.TabIndex = 3
        Me.btnMasuk.Text = "Masuk"
        Me.btnMasuk.UseVisualStyleBackColor = False
        '
        'FrmLogin
        '
        Me.AcceptButton = Me.btnMasuk
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(570, 495)
        Me.Controls.Add(Me.pnlJudul)
        Me.Controls.Add(Me.lblUserCap)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.lblPassCap)
        Me.Controls.Add(Me.txtPass)
        Me.Controls.Add(Me.btnMasuk)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.Name = "FrmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login SIAKAD"
        Me.pnlJudul.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlJudul As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblUserCap As System.Windows.Forms.Label
    Friend WithEvents txtUser As System.Windows.Forms.TextBox
    Friend WithEvents lblPassCap As System.Windows.Forms.Label
    Friend WithEvents txtPass As System.Windows.Forms.TextBox
    Friend WithEvents btnMasuk As System.Windows.Forms.Button
End Class
