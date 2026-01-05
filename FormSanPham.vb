Imports System.Data.SqlClient

Public Class FormSanPham


    Dim conn As New SqlConnection(
        "Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=DoAnVB1;Integrated Security=True")


    Private Sub LoadData()
        Try
            Dim da As New SqlDataAdapter("SELECT * FROM SanPham", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dvgSanPham.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub


    Private Sub FormSanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        txtSoLuong.Text = "1"
    End Sub


    Private Sub dvgSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles dvgSanPham.CellClick

        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dvgSanPham.Rows(e.RowIndex)

            txtMaSP.Text = row.Cells("MaSanPham").Value.ToString()
            txtTenSP.Text = row.Cells("TenSanPham").Value.ToString()
            txtDonGia.Text = row.Cells("DonGia").Value.ToString()

            txtSoLuong.Text = "1"
        End If
    End Sub

    Private Sub txtSoLuong_KeyPress(sender As Object, e As KeyPressEventArgs) _
        Handles txtSoLuong.KeyPress

        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub


    Private Sub btnThemGio_Click(sender As Object, e As EventArgs) Handles btnThemGio.Click

        If txtMaSP.Text = "" Then
            MessageBox.Show("Vui lòng chọn sản phẩm!")
            Exit Sub
        End If

        If txtSoLuong.Text = "" OrElse CInt(txtSoLuong.Text) <= 0 Then
            MessageBox.Show("Số lượng không hợp lệ!")
            Exit Sub
        End If

        Try
            conn.Open()


            Dim cmdCheck As New SqlCommand(
            "SELECT COUNT(*) FROM GioHang WHERE MaSP=@MaSP", conn)

            cmdCheck.Parameters.AddWithValue("@MaSP", txtMaSP.Text)

            Dim tonTai As Integer = cmdCheck.ExecuteScalar()

            If tonTai > 0 Then

                Dim cmdUpdate As New SqlCommand(
                "UPDATE GioHang
                 SET SoLuong = SoLuong + @SoLuong
                 WHERE MaSP = @MaSP", conn)

                cmdUpdate.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)
                cmdUpdate.Parameters.AddWithValue("@MaSP", txtMaSP.Text)

                cmdUpdate.ExecuteNonQuery()

            Else

                Dim cmdInsert As New SqlCommand(
                "INSERT INTO GioHang(MaSP, TenSP, DonGia, SoLuong)
                 VALUES(@MaSP, @TenSP, @DonGia, @SoLuong)", conn)

                cmdInsert.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
                cmdInsert.Parameters.AddWithValue("@TenSP", txtTenSP.Text)
                cmdInsert.Parameters.AddWithValue("@DonGia", txtDonGia.Text)
                cmdInsert.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text)

                cmdInsert.ExecuteNonQuery()
            End If

            MessageBox.Show("Đã thêm sản phẩm vào giỏ hàng!")

        Catch ex As Exception
            MessageBox.Show("Lỗi thêm giỏ hàng: " & ex.Message)
        Finally
            conn.Close()
        End Try

    End Sub


    Private Sub btnMoGioHang_Click(sender As Object, e As EventArgs) Handles btnMoGioHang.Click
        Dim f As New FormGioHang()
        f.Show()
    End Sub


    Private Sub lbThoat_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) _
        Handles lbThoat.LinkClicked

        Me.Hide()
        Dim f As New FormStaff()
        f.Show()
    End Sub

End Class
