Imports System.Data.SqlClient
Module Module1
    'Public conn As New SqlConnection("Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=DoAnVB;Integrated Security=True;")'
    Public ConnectionString As String = "Data Source=ADMIN-PC\SQLEXPRESS.;Initial Catalog=DoAnVB1;Integrated Security=True"
    Public CurrentUser As String
    Public CurrentRole As String

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnectionString)
    End Function


End Module
