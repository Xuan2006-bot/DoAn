<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSanPham
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lbThoat = New System.Windows.Forms.LinkLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dvgSanPham = New System.Windows.Forms.DataGridView()
        Me.btnThemGio = New System.Windows.Forms.Button()
        Me.btnMoGioHang = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtMaSP = New System.Windows.Forms.TextBox()
        Me.txtTenSP = New System.Windows.Forms.TextBox()
        Me.txtDonGia = New System.Windows.Forms.TextBox()
        Me.txtSoLuong = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dvgSanPham, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbThoat
        '
        Me.lbThoat.AutoSize = True
        Me.lbThoat.LinkColor = System.Drawing.Color.Red
        Me.lbThoat.Location = New System.Drawing.Point(746, 519)
        Me.lbThoat.Name = "lbThoat"
        Me.lbThoat.Size = New System.Drawing.Size(42, 16)
        Me.lbThoat.TabIndex = 0
        Me.lbThoat.TabStop = True
        Me.lbThoat.Text = "Thoát"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dvgSanPham)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(793, 302)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Sản Phẩm"
        '
        'dvgSanPham
        '
        Me.dvgSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgSanPham.Location = New System.Drawing.Point(5, 18)
        Me.dvgSanPham.Name = "dvgSanPham"
        Me.dvgSanPham.RowHeadersWidth = 51
        Me.dvgSanPham.RowTemplate.Height = 24
        Me.dvgSanPham.Size = New System.Drawing.Size(782, 278)
        Me.dvgSanPham.TabIndex = 0
        '
        'btnThemGio
        '
        Me.btnThemGio.Location = New System.Drawing.Point(670, 320)
        Me.btnThemGio.Name = "btnThemGio"
        Me.btnThemGio.Size = New System.Drawing.Size(127, 59)
        Me.btnThemGio.TabIndex = 3
        Me.btnThemGio.Text = "Thêm Giỏ Hàng"
        Me.btnThemGio.UseVisualStyleBackColor = True
        '
        'btnMoGioHang
        '
        Me.btnMoGioHang.Location = New System.Drawing.Point(670, 409)
        Me.btnMoGioHang.Name = "btnMoGioHang"
        Me.btnMoGioHang.Size = New System.Drawing.Size(127, 59)
        Me.btnMoGioHang.TabIndex = 4
        Me.btnMoGioHang.Text = "Mở Giỏ Hàng"
        Me.btnMoGioHang.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(39, 326)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(91, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Mã Sản Phẩm"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(39, 366)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 16)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Tên Sản Phẩm"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(39, 409)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 16)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Đơn Giá"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(39, 450)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(64, 16)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Số Lượng"
        '
        'txtMaSP
        '
        Me.txtMaSP.Location = New System.Drawing.Point(136, 320)
        Me.txtMaSP.Name = "txtMaSP"
        Me.txtMaSP.Size = New System.Drawing.Size(252, 22)
        Me.txtMaSP.TabIndex = 9
        '
        'txtTenSP
        '
        Me.txtTenSP.Location = New System.Drawing.Point(136, 360)
        Me.txtTenSP.Name = "txtTenSP"
        Me.txtTenSP.Size = New System.Drawing.Size(252, 22)
        Me.txtTenSP.TabIndex = 10
        '
        'txtDonGia
        '
        Me.txtDonGia.Location = New System.Drawing.Point(136, 403)
        Me.txtDonGia.Name = "txtDonGia"
        Me.txtDonGia.Size = New System.Drawing.Size(252, 22)
        Me.txtDonGia.TabIndex = 11
        '
        'txtSoLuong
        '
        Me.txtSoLuong.Location = New System.Drawing.Point(136, 444)
        Me.txtSoLuong.Name = "txtSoLuong"
        Me.txtSoLuong.Size = New System.Drawing.Size(252, 22)
        Me.txtSoLuong.TabIndex = 12
        '
        'FormSanPham
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 544)
        Me.Controls.Add(Me.txtSoLuong)
        Me.Controls.Add(Me.txtDonGia)
        Me.Controls.Add(Me.txtTenSP)
        Me.Controls.Add(Me.txtMaSP)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnMoGioHang)
        Me.Controls.Add(Me.btnThemGio)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lbThoat)
        Me.Name = "FormSanPham"
        Me.Text = "La"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dvgSanPham, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbThoat As LinkLabel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dvgSanPham As DataGridView
    Friend WithEvents btnThemGio As Button
    Friend WithEvents btnMoGioHang As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtMaSP As TextBox
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents txtDonGia As TextBox
    Friend WithEvents txtSoLuong As TextBox
End Class
