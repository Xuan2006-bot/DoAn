Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class FormDangKy
    Private connectionString As String = "Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=DoAnVB1;Integrated Security=True"

    Private Sub btnTao_Click(sender As Object, e As EventArgs) Handles btnTao.Click

        Dim tenDangNhap As String = txtTK.Text.Trim()
        Dim matKhau As String = txtMK.Text.Trim()
        Dim hoTen As String = txtHoTen.Text.Trim()
        Dim gioiTinh As String = txtGT.Text.Trim()
        Dim ngaySinh As String = txtNS.Text.Trim()
        Dim sdt As String = txtSDT.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim diaChi As String = txtDiaChi.Text.Trim()


        If String.IsNullOrEmpty(tenDangNhap) OrElse String.IsNullOrEmpty(matKhau) OrElse
           String.IsNullOrEmpty(hoTen) OrElse String.IsNullOrEmpty(sdt) Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()


                Dim sqlCheck As String = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap"
                Using cmdCheck As New SqlCommand(sqlCheck, conn)
                    cmdCheck.Parameters.AddWithValue("@TenDangNhap", tenDangNhap)
                    Dim count As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using


                Dim tran As SqlTransaction = conn.BeginTransaction()

                Try

                    Dim sqlTK As String = "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, Quyen)
                                            VALUES (@TenDangNhap, @MatKhau, 'User')"
                    Using cmdTK As New SqlCommand(sqlTK, conn, tran)
                        cmdTK.Parameters.AddWithValue("@TenDangNhap", tenDangNhap)
                        cmdTK.Parameters.AddWithValue("@MatKhau", matKhau)
                        cmdTK.ExecuteNonQuery()
                    End Using


                    Dim sqlKH As String = "INSERT INTO KhachHang (HoTen,GioiTinh, NgaySinh,  SoDienThoai, Email, DiaChi, TenDangNhap)
                                            VALUES (@HoTen,@GioiTinh,@NgaySinh, @SoDienThoai, @Email, @DiaChi, @TenDangNhap)"
                    Using cmdKH As New SqlCommand(sqlKH, conn, tran)
                        cmdKH.Parameters.AddWithValue("@HoTen", hoTen)
                        cmdKH.Parameters.AddWithValue("@GioiTinh", gioiTinh)
                        cmdKH.Parameters.AddWithValue("@NgaySinh", ngaySinh)
                        cmdKH.Parameters.AddWithValue("@SoDienThoai", sdt)
                        cmdKH.Parameters.AddWithValue("@Email", email)
                        cmdKH.Parameters.AddWithValue("@DiaChi", diaChi)
                        cmdKH.Parameters.AddWithValue("@TenDangNhap", tenDangNhap)
                        cmdKH.ExecuteNonQuery()
                    End Using


                    tran.Commit()
                    MessageBox.Show("Tạo tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ClearFields()

                Catch ex As Exception

                    tran.Rollback()
                    MessageBox.Show("Lỗi khi thêm dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi hệ thống: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub ClearFields()
        txtTK.Clear()
        txtMK.Clear()
        txtHoTen.Clear()
        txtGT.Clear()
        txtNS.Clear()
        txtSDT.Clear()
        txtEmail.Clear()
        txtDiaChi.Clear()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    Private Sub FormDangKy_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
