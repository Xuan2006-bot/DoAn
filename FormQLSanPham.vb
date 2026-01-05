Imports System.Data.SqlClient

Public Class FormQLSanPham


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


    Private Sub FormQLSanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim sql As String = "INSERT INTO SanPham(MaSanPham, TenSanPham, DonGia, HSD, MoTa)
                                 VALUES(@MaSP, @TenSP, @DonGia, @HSD, @MoTa)"
        Try
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
                cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text)
                cmd.Parameters.AddWithValue("@DonGia", Decimal.Parse(txtDonGia.Text))
                cmd.Parameters.AddWithValue("@HSD", dtpHSD.Value)
                cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text)

                conn.Open()
                cmd.ExecuteNonQuery()
                MessageBox.Show("Thêm thành công")
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm sản phẩm: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            LoadData()
        End Try
    End Sub


    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Dim sql As String = "UPDATE SanPham 
                                 SET TenSanPham=@TenSP, DonGia=@DonGia, HSD=@HSD, MoTa=@MoTa
                                 WHERE MaSanPham=@MaSP"
        Try
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
                cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text)
                cmd.Parameters.AddWithValue("@DonGia", Decimal.Parse(txtDonGia.Text))
                cmd.Parameters.AddWithValue("@HSD", dtpHSD.Value)
                cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text)

                conn.Open()
                If cmd.ExecuteNonQuery() > 0 Then
                    MessageBox.Show("Sửa thành công")
                Else
                    MessageBox.Show("Không tìm thấy sản phẩm để sửa")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa sản phẩm: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            LoadData()
        End Try
    End Sub


    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim sql As String = "DELETE FROM SanPham WHERE MaSanPham=@MaSP"
        Try
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)

                conn.Open()
                If cmd.ExecuteNonQuery() > 0 Then
                    MessageBox.Show("Xóa thành công")
                Else
                    MessageBox.Show("Không tìm thấy sản phẩm để xóa")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa sản phẩm: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            LoadData()
        End Try
    End Sub


    Private Sub dvgSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvgSanPham.CellClick
        Dim row As Integer = e.RowIndex
        If row >= 0 Then
            Try
                txtMaSP.Text = dvgSanPham.Rows(row).Cells("MaSanPham").Value.ToString()
                txtTenSP.Text = dvgSanPham.Rows(row).Cells("TenSanPham").Value.ToString()
                txtDonGia.Text = dvgSanPham.Rows(row).Cells("DonGia").Value.ToString()
                dtpHSD.Value = Convert.ToDateTime(dvgSanPham.Rows(row).Cells("HSD").Value)
                txtMoTa.Text = dvgSanPham.Rows(row).Cells("MoTa").Value.ToString()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi chọn dòng: " & ex.Message)
            End Try
        End If
    End Sub


    Private Sub lblinkThoat_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblinkThoat.LinkClicked
        Me.Hide()
        Dim f As New FormAdmin()
        f.Show()
    End Sub

    Private Sub dvgSanPham_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvgSanPham.CellContentClick

    End Sub
End Class
