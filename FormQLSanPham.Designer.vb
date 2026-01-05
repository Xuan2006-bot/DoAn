<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormQLSanPham
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblinkThoat = New System.Windows.Forms.LinkLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dvgSanPham = New System.Windows.Forms.DataGridView()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dtpHSD = New System.Windows.Forms.DateTimePicker()
        Me.txtMaSP = New System.Windows.Forms.TextBox()
        Me.txtTenSP = New System.Windows.Forms.TextBox()
        Me.txtDonGia = New System.Windows.Forms.TextBox()
        Me.txtMoTa = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dvgSanPham, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblinkThoat
        '
        Me.lblinkThoat.AutoSize = True
        Me.lblinkThoat.LinkColor = System.Drawing.Color.Red
        Me.lblinkThoat.Location = New System.Drawing.Point(723, 511)
        Me.lblinkThoat.Name = "lblinkThoat"
        Me.lblinkThoat.Size = New System.Drawing.Size(42, 16)
        Me.lblinkThoat.TabIndex = 0
        Me.lblinkThoat.TabStop = True
        Me.lblinkThoat.Text = "Thoát"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dvgSanPham)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 8)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(788, 286)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Quản Lý Sản Phẩm"
        '
        'dvgSanPham
        '
        Me.dvgSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgSanPham.Location = New System.Drawing.Point(6, 19)
        Me.dvgSanPham.Name = "dvgSanPham"
        Me.dvgSanPham.RowHeadersWidth = 51
        Me.dvgSanPham.RowTemplate.Height = 24
        Me.dvgSanPham.Size = New System.Drawing.Size(781, 261)
        Me.dvgSanPham.TabIndex = 0
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(694, 309)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(94, 42)
        Me.btnThem.TabIndex = 2
        Me.btnThem.Text = "Thêm "
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(694, 370)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(94, 42)
        Me.btnSua.TabIndex = 3
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(694, 434)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(94, 42)
        Me.btnXoa.TabIndex = 4
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 309)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(91, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Mã Sản Phẩm"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 347)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(99, 16)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Tên Sản Phẩm "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(16, 393)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 16)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Đơn Giá"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(16, 434)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(36, 16)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "HSD"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(16, 481)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(46, 16)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Mô Tả"
        '
        'dtpHSD
        '
        Me.dtpHSD.Location = New System.Drawing.Point(113, 429)
        Me.dtpHSD.Name = "dtpHSD"
        Me.dtpHSD.Size = New System.Drawing.Size(302, 22)
        Me.dtpHSD.TabIndex = 10
        '
        'txtMaSP
        '
        Me.txtMaSP.Location = New System.Drawing.Point(113, 303)
        Me.txtMaSP.Name = "txtMaSP"
        Me.txtMaSP.Size = New System.Drawing.Size(302, 22)
        Me.txtMaSP.TabIndex = 11
        '
        'txtTenSP
        '
        Me.txtTenSP.Location = New System.Drawing.Point(113, 341)
        Me.txtTenSP.Name = "txtTenSP"
        Me.txtTenSP.Size = New System.Drawing.Size(302, 22)
        Me.txtTenSP.TabIndex = 12
        '
        'txtDonGia
        '
        Me.txtDonGia.Location = New System.Drawing.Point(113, 390)
        Me.txtDonGia.Name = "txtDonGia"
        Me.txtDonGia.Size = New System.Drawing.Size(302, 22)
        Me.txtDonGia.TabIndex = 13
        '
        'txtMoTa
        '
        Me.txtMoTa.Location = New System.Drawing.Point(113, 475)
        Me.txtMoTa.Name = "txtMoTa"
        Me.txtMoTa.Size = New System.Drawing.Size(302, 22)
        Me.txtMoTa.TabIndex = 14
        '
        'FormQLSanPham
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 536)
        Me.Controls.Add(Me.txtMoTa)
        Me.Controls.Add(Me.txtDonGia)
        Me.Controls.Add(Me.txtTenSP)
        Me.Controls.Add(Me.txtMaSP)
        Me.Controls.Add(Me.dtpHSD)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblinkThoat)
        Me.Name = "FormQLSanPham"
        Me.Text = "FormQLSanPham"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dvgSanPham, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblinkThoat As LinkLabel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dvgSanPham As DataGridView
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents dtpHSD As DateTimePicker
    Friend WithEvents txtMaSP As TextBox
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents txtDonGia As TextBox
    Friend WithEvents txtMoTa As TextBox
End Class
