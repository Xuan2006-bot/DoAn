Imports System.Data.SqlClient

Public Class FormQLDonHang


    Dim conn As New SqlConnection(
        "Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=DoAnVB1;Integrated Security=True")


    Private Sub LoadHoaDon()
        Try
            Dim da As New SqlDataAdapter("SELECT * FROM HoaDon", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dvgQLHoaDon.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi load hóa đơn: " & ex.Message)
        End Try
    End Sub


    Private Sub LoadChiTietHoaDon(maHD As Integer)
        Try
            Dim sql As String = "SELECT * FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon"
            Dim da As New SqlDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@MaHoaDon", maHD)

            Dim dt As New DataTable()
            da.Fill(dt)
            dvgChiTietHoaDon.DataSource = dt


            If dvgChiTietHoaDon.Columns.Contains("ThanhTien") Then
                dvgChiTietHoaDon.Columns("ThanhTien").ReadOnly = True
            End If
            If dvgChiTietHoaDon.Columns.Contains("MaHoaDon") Then
                dvgChiTietHoaDon.Columns("MaHoaDon").ReadOnly = True
            End If

        Catch ex As Exception
            MessageBox.Show("Lỗi load chi tiết: " & ex.Message)
        End Try
    End Sub


    Private Sub FormQLDonHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadHoaDon()
        dvgChiTietHoaDon.DataSource = Nothing
    End Sub


    Private Sub dvgQLHoaDon_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles dvgQLHoaDon.CellClick

        If e.RowIndex >= 0 Then
            Dim maHD As Integer = dvgQLHoaDon.Rows(e.RowIndex).Cells("MaHoaDon").Value
            LoadChiTietHoaDon(maHD)
        End If
    End Sub


    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Dim sql As String = "INSERT INTO HoaDon(NgayLap, TongTien) VALUES (GETDATE(), 0)"
            Dim cmd As New SqlCommand(sql, conn)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            LoadHoaDon()
            MessageBox.Show("Đã thêm hóa đơn mới")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub


    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dvgQLHoaDon.CurrentRow Is Nothing Then Exit Sub

        Dim maHD As Integer = dvgQLHoaDon.CurrentRow.Cells("MaHoaDon").Value

        If MessageBox.Show("Xóa hóa đơn này?", "Xác nhận",
                           MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub

        Try
            conn.Open()

            Dim cmdCT As New SqlCommand(
                "DELETE FROM ChiTietHoaDon WHERE MaHoaDon=@MaHD", conn)
            cmdCT.Parameters.AddWithValue("@MaHD", maHD)
            cmdCT.ExecuteNonQuery()

            Dim cmdHD As New SqlCommand(
                "DELETE FROM HoaDon WHERE MaHoaDon=@MaHD", conn)
            cmdHD.Parameters.AddWithValue("@MaHD", maHD)
            cmdHD.ExecuteNonQuery()

            conn.Close()

            LoadHoaDon()
            dvgChiTietHoaDon.DataSource = Nothing

            MessageBox.Show("Đã xóa hóa đơn")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub


    Private Sub CapNhatTongTien(maHD As Integer)
        Try
            Dim sql As String =
                "UPDATE HoaDon SET TongTien = (
                    SELECT ISNULL(SUM(ThanhTien),0)
                    FROM ChiTietHoaDon
                    WHERE MaHoaDon = @MaHD
                ) WHERE MaHoaDon = @MaHD"

            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaHD", maHD)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        Catch
            conn.Close()
        End Try
    End Sub

    Private Sub lblinkThoat_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) _
        Handles lblinkThoat.LinkClicked
        Me.Hide()
        Dim f As New FormAdmin()
        f.Show()
    End Sub

End Class
