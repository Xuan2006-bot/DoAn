Public Class FormAdmin
    Private Sub FormAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub mmDX_Click(sender As Object, e As EventArgs) Handles mmDX.Click
        Me.Hide()
        Dim f As New FormDangNhap()
        f.Show()
    End Sub

    Private Sub mmTT_Click(sender As Object, e As EventArgs) Handles mmTT.Click
        Me.Hide()
        Dim f As New FormThongTin()
        f.Show()
    End Sub

    Private Sub mmQLSP_Click(sender As Object, e As EventArgs) Handles mmQLSP.Click
        Me.Hide()
        Dim f As New FormQLSanPham()
        f.Show()
    End Sub

    Private Sub mmQLKH_Click(sender As Object, e As EventArgs) Handles mmQLKH.Click
        Me.Hide()
        Dim f As New FormQLKhachHang()
        f.Show()
    End Sub

    Private Sub mmQLDH_Click(sender As Object, e As EventArgs) Handles mmQLDH.Click
        Me.Hide()
        Dim f As New FormQLDonHang()
        f.Show()
    End Sub
End Class