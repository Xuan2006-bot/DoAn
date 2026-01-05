Imports System.Data.SqlClient

Public Class FormGioHang

    Dim conn As New SqlConnection(
        "Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=DoAnVB1;Integrated Security=True")


    Private Sub FormGioHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadGioHang()
        TinhThanhTien()
        CapNhatTongTien()
    End Sub


    Private Sub LoadGioHang()
        Dim da As New SqlDataAdapter("SELECT * FROM GioHang", conn)
        Dim dt As New DataTable()
        da.Fill(dt)
        dvgGioHang.DataSource = dt
    End Sub


    Private Sub TinhThanhTien()

        If Not dvgGioHang.Columns.Contains("ThanhTien") Then
            dvgGioHang.Columns.Add("ThanhTien", "Thành Tiền")
        End If

        For Each row As DataGridViewRow In dvgGioHang.Rows
            row.Cells("ThanhTien").Value =
                CDec(row.Cells("DonGia").Value) *
                CInt(row.Cells("SoLuong").Value)
        Next
    End Sub


    Private Sub CapNhatTongTien()
        Dim tong As Decimal = 0

        For Each row As DataGridViewRow In dvgGioHang.Rows
            tong += CDec(row.Cells("ThanhTien").Value)
        Next

        txtTongTien.Text = tong.ToString("N0")
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click

        If dvgGioHang.CurrentRow Is Nothing Then
            MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!")
            Exit Sub
        End If

        Dim maSP As String = dvgGioHang.CurrentRow.Cells("MaSP").Value.ToString()

        Dim cmd As New SqlCommand("DELETE FROM GioHang WHERE MaSP=@MaSP", conn)
        cmd.Parameters.AddWithValue("@MaSP", maSP)

        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadGioHang()
        TinhThanhTien()
        CapNhatTongTien()
    End Sub

    Private Sub btnReSet_Click(sender As Object, e As EventArgs) Handles btnReSet.Click

        If MessageBox.Show("Xóa toàn bộ giỏ hàng?", "Xác nhận",
                           MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub

        Dim cmd As New SqlCommand("DELETE FROM GioHang", conn)
        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()

        LoadGioHang()
        TinhThanhTien()
        CapNhatTongTien()
    End Sub


    Private Sub btnThanhToan_Click(sender As Object, e As EventArgs) Handles btnThanhToan.Click

        If dvgGioHang.Rows.Count = 0 Then
            MessageBox.Show("Giỏ hàng đang trống!")
            Exit Sub
        End If

        Try
            conn.Open()


            Dim tongTien As Decimal = Decimal.Parse(txtTongTien.Text.Replace(",", ""))

            Dim cmdHD As New SqlCommand(
            "INSERT INTO HoaDon(NgayLap, TongTien)
             OUTPUT INSERTED.MaHoaDon
             VALUES(GETDATE(), @TongTien)", conn)

            cmdHD.Parameters.AddWithValue("@TongTien", tongTien)

            Dim maHoaDon As Integer = cmdHD.ExecuteScalar()

            For Each row As DataGridViewRow In dvgGioHang.Rows

                If row.IsNewRow Then Continue For

                Dim cmdCT As New SqlCommand(
                "INSERT INTO ChiTietHoaDon(MaHoaDon, MaSanPham, SoLuong, DonGia)
                 VALUES(@MaHD, @MaSanPham, @SoLuong, @DonGia)", conn)

                cmdCT.Parameters.AddWithValue("@MaHD", maHoaDon)
                cmdCT.Parameters.AddWithValue("@MaSanPham", row.Cells("MaSP").Value)
                cmdCT.Parameters.AddWithValue("@SoLuong", row.Cells("SoLuong").Value)
                cmdCT.Parameters.AddWithValue("@DonGia", row.Cells("DonGia").Value)

                cmdCT.ExecuteNonQuery()
            Next


            Dim cmdClear As New SqlCommand("DELETE FROM GioHang", conn)
            cmdClear.ExecuteNonQuery()

            MessageBox.Show("Thanh toán thành công!")

            LoadGioHang()
            TinhThanhTien()
            CapNhatTongTien()

        Catch ex As Exception
            MessageBox.Show("Lỗi thanh toán: " & ex.Message)
        Finally
            conn.Close()
        End Try

    End Sub


    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) _
        Handles LinkLabel1.LinkClicked

        Me.Hide()
        Dim f As New FormStaff()
        f.Show()
    End Sub

End Class
