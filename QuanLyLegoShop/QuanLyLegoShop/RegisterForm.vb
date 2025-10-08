
Imports System.Data.SqlClient

Public Class RegisterForm
    Dim con As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=LegoShop;Trusted_Connection=True;")

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim cmd As New SqlCommand("INSERT INTO Users (Username, Password, FullName) VALUES (@u,@p,@f)", con)
        cmd.Parameters.AddWithValue("@u", txtUser.Text)
        cmd.Parameters.AddWithValue("@p", txtPass.Text)
        cmd.Parameters.AddWithValue("@f", txtFullName.Text)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Đăng ký thành công!")
        LoginForm.Show()
        Me.Hide()
    End Sub

    ' Nút Thoát: quay lại LoginForm
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
    Dim result As DialogResult = MessageBox.Show("Bạn có muốn quay lại màn hình đăng nhập không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
    If result = DialogResult.Yes Then
        LoginForm.Show()
        Me.Hide()
    End If
End Sub

    Private Sub RegisterForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

