Public Class GioHangItem
    Public Property MaSanPham As String
    Public Property TenSanPham As String
    Public Property DonGia As Decimal
    Public Property SoLuong As Integer

    Public ReadOnly Property ThanhTien As Decimal
        Get
            Return DonGia * SoLuong
        End Get
    End Property
End Class