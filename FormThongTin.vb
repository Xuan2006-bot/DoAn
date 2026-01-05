Imports System.Data.SqlClient

Public Class FormThongTin
    Private conn As New SqlConnection("Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=DoAnVB1;Integrated Security=True;")

    Private Sub FormThongTin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If conn.State = ConnectionState.Closed Then conn.Open()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadData()

        Dim sql As String = "SELECT TenDangNhap, MatKhau, Quyen FROM TaiKhoan WHERE Quyen = 'Admin'"
        Dim adapter As New SqlDataAdapter(sql, conn)
        Dim table As New DataTable()
        adapter.Fill(table)
        dvgThongTin.DataSource = table
    End Sub

    Private Sub dvgThongTin_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvgThongTin.CellClick
        Dim rowIndex As Integer = e.RowIndex
        If rowIndex >= 0 AndAlso rowIndex < dvgThongTin.Rows.Count Then
            Dim selectedRow As DataGridViewRow = dvgThongTin.Rows(rowIndex)
            txtTK.Text = selectedRow.Cells("TenDangNhap").Value.ToString()
            txtMK.Text = selectedRow.Cells("MatKhau").Value.ToString()
        End If
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Hide()
        Dim f As New FormAdmin()
        f.Show()
    End Sub
End Class
