Public Class FormStaff
    Private Sub FormStaff_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub mnSP_Click(sender As Object, e As EventArgs) Handles mnSP.Click
        Me.Hide()
        Dim f As New FormSanPham()
        f.Show()
    End Sub

    Private Sub mnGH_Click(sender As Object, e As EventArgs) Handles mnGH.Click
        Me.Hide()
        Dim f As New FormGioHang()
        f.Show()
    End Sub



    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Me.Hide()
        Dim f As New FormDangNhap()
        f.Show()
    End Sub
End Class