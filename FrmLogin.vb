Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms
Imports MySqlConnector

Public Class FrmLogin

    Private Function Hash(teks As String) As String
        Using sha = SHA256.Create()
            Dim b = sha.ComputeHash(Encoding.UTF8.GetBytes(teks))
            Return BitConverter.ToString(b).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub btnMasuk_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
        Dim user = txtUser.Text.Trim()
        If user = "" OrElse txtPass.Text = "" Then
            MessageBox.Show("Isi username dan kata sandi.")
            Return
        End If
        Try
            Dim jumlah = Convert.ToInt32(Db.Skalar(
                "SELECT COUNT(*) FROM pengguna WHERE username=@u AND password_hash=@p",
                New MySqlParameter("@u", user), New MySqlParameter("@p", Hash(txtPass.Text))))
            If jumlah = 1 Then
                Dim f As New FrmDashboard()
                f.NamaPengguna = user
                AddHandler f.FormClosed, Sub(s2, e2) Close()
                f.Show()
                Hide()
            Else
                MessageBox.Show("Username atau kata sandi salah.")
                txtPass.Clear()
                txtPass.Focus()
            End If
        Catch ex As MySqlException
            MessageBox.Show("Koneksi gagal: " & ex.Message & vbCrLf &
                            "Pastikan MySQL di XAMPP sudah Start dan database sudah diimpor.")
        End Try
    End Sub
End Class
