Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class FormDangNhap
    Private connectionString As String = "Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=DoAnVB1;Integrated Security=True;"

    Private Sub FormDangNhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                If conn.State = ConnectionState.Open Then
                    MsgBox("Kết nối thành công")
                End If
            End Using
        Catch ex As Exception
            MsgBox("Lỗi kết nối: " & ex.Message)
        End Try

        txtTK.ForeColor = Color.Gray
        txtTK.Text = "Account"

        txtMK.ForeColor = Color.Gray
        txtMK.Text = "Password"

    End Sub

    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Dim sql As String = "SELECT Quyen FROM TaiKhoan WHERE TenDangNhap=@TenDangNhap AND MatKhau=@MatKhau"

                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add(New SqlParameter("@TenDangNhap", SqlDbType.NVarChar, 50)).Value = txtTK.Text.Trim()
                    cmd.Parameters.Add(New SqlParameter("@MatKhau", SqlDbType.NVarChar, 50)).Value = txtMK.Text.Trim()

                    Dim role As Object = cmd.ExecuteScalar()

                    If role IsNot Nothing Then

                        Select Case role.ToString()
                            Case "Admin"
                                Dim fAdmin As New FormAdmin()
                                fAdmin.Show()
                            Case "User"
                                Dim fUser As New FormStaff()
                                fUser.Show()
                            Case Else
                                MessageBox.Show("Tài khoản không có quyền truy cập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End Select
                        Me.Hide()
                    Else
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi đăng nhập: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub llbThoat_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles llbThoat.LinkClicked
        Application.Exit()
    End Sub

    Private Sub llbDangKy_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles llbDangKy.LinkClicked
        FormDangKy.Show()
    End Sub

    Private Sub txtTK_GotFocus(sender As Object, e As EventArgs) Handles txtTK.GotFocus
        If txtTK.Text = "Account" Then
            txtTK.Text = ""
            txtTK.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtTK_LostFocus(sender As Object, e As EventArgs) Handles txtTK.LostFocus
        If String.IsNullOrWhiteSpace(txtTK.Text) Then
            txtTK.ForeColor = Color.Gray
            txtTK.Text = "Account"
        End If
    End Sub

    Private Sub txtPassword_GotFocus(sender As Object, e As EventArgs) Handles txtMK.GotFocus

        If txtMK.Text = "Password" Then
            txtMK.Text = ""
            txtMK.ForeColor = Color.Black
            txtMK.PasswordChar = "*"
        End If
    End Sub

    Private Sub txtPassword_LostFocus(sender As Object, e As EventArgs) Handles txtMK.LostFocus

        If String.IsNullOrEmpty(txtMK.Text) Then
            txtMK.Text = "Password"
            txtMK.ForeColor = Color.Gray
            txtMK.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Private Sub txtTK_TextChanged(sender As Object, e As EventArgs) Handles txtTK.TextChanged

    End Sub

    Private Sub txtMK_TextChanged(sender As Object, e As EventArgs) Handles txtMK.TextChanged

    End Sub
End Class