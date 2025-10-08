
Imports System.Data.SqlClient

Public Class LoginForm
    Dim con As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=LegoShop;Trusted_Connection=True;")

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Dim cmd As New SqlCommand("SELECT * FROM Users WHERE Username=@u AND Password=@p", con)
            cmd.Parameters.AddWithValue("@u", txtUser.Text)
            cmd.Parameters.AddWithValue("@p", txtPass.Text)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)

            If dt.Rows.Count > 0 Then
                MessageBox.Show("Đăng nhập thành công!")
                MainForm.Show()
                Me.Hide()
            Else
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!")
            End If
        End Sub

        Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
            RegisterForm.Show()
            Me.Hide()
        End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class


