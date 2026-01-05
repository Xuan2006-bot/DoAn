Imports System.Data.SqlClient

Public Class FormQLKhachHang


    Dim conn As New SqlConnection(
        "Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=DoAnVB1;Integrated Security=True")

    Private Sub LoadData()
        Try
            Dim da As New SqlDataAdapter("SELECT * FROM KhachHang", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dvgKhachHang.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi load khách hàng: " & ex.Message)
        End Try
    End Sub


    Private Sub FormQLKhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()

        cboGioiTinh.Items.Clear()
        cboGioiTinh.Items.Add("Nam")
        cboGioiTinh.Items.Add("Nữ")
        cboGioiTinh.SelectedIndex = 0
    End Sub


    Private Sub dvgKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles dvgKhachHang.CellClick

        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dvgKhachHang.Rows(e.RowIndex)

            txtHoTen.Text = If(row.Cells("HoTen").Value IsNot Nothing, row.Cells("HoTen").Value.ToString(), String.Empty)
            cboGioiTinh.Text = If(row.Cells("GioiTinh").Value IsNot Nothing, row.Cells("GioiTinh").Value.ToString(), String.Empty)
            If row.Cells("NgaySinh").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("NgaySinh").Value) Then
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells("NgaySinh").Value)
            Else
                dtpNgaySinh.Value = DateTime.Now
            End If
            txtSoDienThoai.Text = If(row.Cells("SoDienThoai").Value IsNot Nothing, row.Cells("SoDienThoai").Value.ToString(), String.Empty)
            txtEmail.Text = If(row.Cells("Email").Value IsNot Nothing, row.Cells("Email").Value.ToString(), String.Empty)
            txtDiaChi.Text = If(row.Cells("DiaChi").Value IsNot Nothing, row.Cells("DiaChi").Value.ToString(), String.Empty)
            txtTenDangNhap.Text = If(row.Cells("TenDangNhap").Value IsNot Nothing, row.Cells("TenDangNhap").Value.ToString(), String.Empty)
        End If
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Dim sql As String =
                "INSERT INTO KhachHang 
                (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, NgayDangKy, TenDangNhap)
                VALUES
                (@HoTen, @GioiTinh, @NgaySinh, @SDT, @Email, @DiaChi, GETDATE(), @TenDangNhap)"

            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
            cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text)
            cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
            cmd.Parameters.AddWithValue("@SDT", txtSoDienThoai.Text)
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
            cmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            LoadData()
            MessageBox.Show("Thêm khách hàng thành công")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub


    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If dvgKhachHang.CurrentRow Is Nothing Then Exit Sub

        Dim maKH As Integer = dvgKhachHang.CurrentRow.Cells("MaKH").Value

        Try
            Dim sql As String =
                "UPDATE KhachHang SET
                    HoTen = @HoTen,
                    GioiTinh = @GioiTinh,
                    NgaySinh = @NgaySinh,
                    SoDienThoai = @SDT,
                    Email = @Email,
                    DiaChi = @DiaChi,
                    TenDangNhap = @TenDangNhap
                 WHERE MaKH = @MaKH"

            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
            cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text)
            cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
            cmd.Parameters.AddWithValue("@SDT", txtSoDienThoai.Text)
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
            cmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text)
            cmd.Parameters.AddWithValue("@MaKH", maKH)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            LoadData()
            MessageBox.Show("Cập nhật thành công")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub


    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dvgKhachHang.CurrentRow Is Nothing Then Exit Sub

        Dim maKH As Integer = dvgKhachHang.CurrentRow.Cells("MaKH").Value

        If MessageBox.Show("Xóa khách hàng này?", "Xác nhận",
                           MessageBoxButtons.YesNo) = DialogResult.No Then Exit Sub

        Try
            Dim cmd As New SqlCommand(
                "DELETE FROM KhachHang WHERE MaKH = @MaKH", conn)
            cmd.Parameters.AddWithValue("@MaKH", maKH)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            LoadData()
            MessageBox.Show("Đã xóa khách hàng")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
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
