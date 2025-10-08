
Imports System.Data.SqlClient

    Module DatabaseModule
        Public connStr As String = "Server=ADMIN\SQLEXPRESS;Database=LegoShop;Trusted_Connection=True;"
        Public con As New SqlConnection(connStr)
    End Module
