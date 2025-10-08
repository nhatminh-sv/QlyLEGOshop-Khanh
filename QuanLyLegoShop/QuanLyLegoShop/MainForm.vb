
Imports System.Data.SqlClient

Public Class MainForm
    Dim con As New SqlConnection("Server=ADMIN\SQLEXPRESS;Database=LegoShop;Trusted_Connection=True;")
    Private isLoading As Boolean = False

        ' ==== Form Load ====
        Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            isLoading = True
            txtID.ReadOnly = True
            LoadCategories()          ' cho combobox thêm/sửa
            LoadFilterCategories()    ' cho combobox lọc
            LoadProducts()            ' hiển thị lưới
            isLoading = False
        End Sub

        ' ==== LOAD DỮ LIỆU ====
        Private Sub LoadProducts()
            Dim sql As String =
            "SELECT P.ProductID, P.ProductName, P.Price, P.Quantity, 
                    P.CategoryID, C.CategoryName
             FROM Products P 
             INNER JOIN Categories C ON P.CategoryID = C.CategoryID"

            Dim dt As New DataTable()
            Using con As New SqlConnection(connStr)
                Using da As New SqlDataAdapter(sql, con)
                    da.Fill(dt)
                End Using
            End Using
            dgvProducts.DataSource = dt
        End Sub

        Private Sub LoadCategories()
            Dim dt As New DataTable()
            Using con As New SqlConnection(connStr)
                Using da As New SqlDataAdapter("SELECT CategoryID, CategoryName FROM Categories", con)
                    da.Fill(dt)
                End Using
            End Using
            cboCategory.DataSource = dt
            cboCategory.DisplayMember = "CategoryName"
            cboCategory.ValueMember = "CategoryID"
            If dt.Rows.Count > 0 Then cboCategory.SelectedIndex = 0
        End Sub

        Private Sub LoadFilterCategories()
            Dim dt As New DataTable()
            Using con As New SqlConnection(connStr)
                Using da As New SqlDataAdapter("SELECT CategoryID, CategoryName FROM Categories", con)
                    da.Fill(dt)
                End Using
            End Using
            cboFilterCategory.DataSource = dt
            cboFilterCategory.DisplayMember = "CategoryName"
            cboFilterCategory.ValueMember = "CategoryID"
            cboFilterCategory.SelectedIndex = -1   ' chưa lọc mặc định
        End Sub

        ' ==== ĐỔ DỮ LIỆU NGƯỢC LÊN Ô NHẬP ====
        Private Sub dgvProducts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProducts.CellClick
            If e.RowIndex < 0 Then Return
            Dim r = dgvProducts.Rows(e.RowIndex)
            txtID.Text = r.Cells("ProductID").Value.ToString()
            txtName.Text = r.Cells("ProductName").Value.ToString()
            txtPrice.Text = r.Cells("Price").Value.ToString()
            txtQty.Text = r.Cells("Quantity").Value.ToString()
            ' có sẵn cả CategoryID & CategoryName trong SELECT ở trên
            If r.Cells("CategoryID").Value IsNot Nothing Then
                cboCategory.SelectedValue = CInt(r.Cells("CategoryID").Value)
            End If
        End Sub

        ' ==== THÊM / SỬA / XOÁ ====
        Private Function ValidateInputs() As Boolean
            If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Nhập Tên sản phẩm")
        End If

            Dim p As Decimal, q As Integer
            If Not Decimal.TryParse(txtPrice.Text, p) OrElse p < 0 Then
            MessageBox.Show("Giá không hợp lệ")
        End If
            If Not Integer.TryParse(txtQty.Text, q) OrElse q < 0 Then
            MessageBox.Show("Số lượng không hợp lệ")
        End If
            If cboCategory.SelectedValue Is Nothing Then
            MessageBox.Show("Chọn Danh mục")
        End If
            Return True
        End Function

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            If Not ValidateInputs() Then Exit Sub

            Dim sql As String =
            "INSERT INTO Products(ProductName, Price, Quantity, CategoryID)
             VALUES(@n, @p, @q, @c)"
            Using con As New SqlConnection(connStr)
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@n", txtName.Text.Trim())
                    cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(txtPrice.Text))
                    cmd.Parameters.AddWithValue("@q", Convert.ToInt32(txtQty.Text))
                    cmd.Parameters.AddWithValue("@c", Convert.ToInt32(cboCategory.SelectedValue))
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            LoadProducts()
            MessageBox.Show("Đã thêm sản phẩm.")
        End Sub

        Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
            If String.IsNullOrWhiteSpace(txtID.Text) Then
            MessageBox.Show("Chọn sản phẩm cần sửa trong bảng.")
        End If
            If Not ValidateInputs() Then Exit Sub

            Dim sql As String =
            "UPDATE Products
             SET ProductName=@n, Price=@p, Quantity=@q, CategoryID=@c
             WHERE ProductID=@id"
            Using con As New SqlConnection(connStr)
                Using cmd As New SqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@n", txtName.Text.Trim())
                    cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(txtPrice.Text))
                    cmd.Parameters.AddWithValue("@q", Convert.ToInt32(txtQty.Text))
                    cmd.Parameters.AddWithValue("@c", Convert.ToInt32(cboCategory.SelectedValue))
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text))
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            LoadProducts()
            MessageBox.Show("Đã cập nhật sản phẩm.")
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            If String.IsNullOrWhiteSpace(txtID.Text) Then
            MessageBox.Show("Chọn sản phẩm cần xoá.")
        End If
            If MessageBox.Show("Xoá sản phẩm này?", "Xác nhận",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Exit Sub

            Using con As New SqlConnection(connStr)
                Using cmd As New SqlCommand("DELETE FROM Products WHERE ProductID=@id", con)
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text))
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            LoadProducts()
            MessageBox.Show("Đã xoá.")
        End Sub

        ' ==== TÌM KIẾM / LỌC / SẮP XẾP ====
        Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
            Dim dt As New DataTable()
            Using con As New SqlConnection(connStr)
                Dim sql As String =
                "SELECT P.ProductID, P.ProductName, P.Price, P.Quantity, P.CategoryID, C.CategoryName
                 FROM Products P INNER JOIN Categories C ON P.CategoryID=C.CategoryID
                 WHERE P.ProductName LIKE @kw"
                Using da As New SqlDataAdapter(sql, con)
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" & txtSearch.Text.Trim() & "%")
                    da.Fill(dt)
                End Using
            End Using
            dgvProducts.DataSource = dt
        End Sub

        Private Sub cboFilterCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterCategory.SelectedIndexChanged
            If isLoading OrElse cboFilterCategory.SelectedIndex < 0 Then Return

            Dim dt As New DataTable()
            Using con As New SqlConnection(connStr)
                Dim sql As String =
                "SELECT P.ProductID, P.ProductName, P.Price, P.Quantity, P.CategoryID, C.CategoryName
                 FROM Products P INNER JOIN Categories C ON P.CategoryID=C.CategoryID
                 WHERE P.CategoryID=@cid"
                Using da As New SqlDataAdapter(sql, con)
                    da.SelectCommand.Parameters.AddWithValue("@cid", Convert.ToInt32(cboFilterCategory.SelectedValue))
                    da.Fill(dt)
                End Using
            End Using
            dgvProducts.DataSource = dt
        End Sub

        Private Sub btnSortAsc_Click(sender As Object, e As EventArgs) Handles btnSortAsc.Click
            Dim dt As New DataTable()
            Using con As New SqlConnection(connStr)
                Dim sql As String =
                "SELECT P.ProductID, P.ProductName, P.Price, P.Quantity, P.CategoryID, C.CategoryName
                 FROM Products P INNER JOIN Categories C ON P.CategoryID=C.CategoryID
                 ORDER BY P.Price ASC"
                Using da As New SqlDataAdapter(sql, con)
                    da.Fill(dt)
                End Using
            End Using
            dgvProducts.DataSource = dt
        End Sub

        Private Sub btnSortDesc_Click(sender As Object, e As EventArgs) Handles btnSortDesc.Click
            Dim dt As New DataTable()
            Using con As New SqlConnection(connStr)
                Dim sql As String =
                "SELECT P.ProductID, P.ProductName, P.Price, P.Quantity, P.CategoryID, C.CategoryName
                 FROM Products P INNER JOIN Categories C ON P.CategoryID=C.CategoryID
                 ORDER BY P.Price DESC"
                Using da As New SqlDataAdapter(sql, con)
                    da.Fill(dt)
                End Using
            End Using
            dgvProducts.DataSource = dt
        End Sub

        ' ==== THỐNG KÊ / RESET / THOÁT ====
        Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click
            Using con As New SqlConnection(connStr)
                Using cmd As New SqlCommand("SELECT SUM(Quantity) AS TotalQty, SUM(Price*Quantity) AS TotalValue FROM Products", con)
                    con.Open()
                    Using rd = cmd.ExecuteReader()
                        If rd.Read() Then
                            Dim qty = If(IsDBNull(rd("TotalQty")), 0, Convert.ToInt32(rd("TotalQty")))
                            Dim val = If(IsDBNull(rd("TotalValue")), 0D, Convert.ToDecimal(rd("TotalValue")))
                            MessageBox.Show($"Tổng số lượng: {qty}{vbCrLf}Tổng giá trị: {val:N0} VND")
                        End If
                    End Using
                End Using
            End Using
        End Sub

        Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
            txtID.Clear()
            txtName.Clear()
            txtPrice.Clear()
            txtQty.Clear()
            txtSearch.Clear()
            If cboCategory.Items.Count > 0 Then cboCategory.SelectedIndex = 0
            cboFilterCategory.SelectedIndex = -1
            LoadProducts()
        End Sub

        Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
            If MessageBox.Show("Đăng xuất và quay lại màn hình đăng nhập?", "Xác nhận",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                LoginForm.Show()
                Me.Hide()
            End If
        End Sub
    End Class

    