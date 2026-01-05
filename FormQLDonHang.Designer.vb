<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormQLDonHang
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
        Me.dvgChiTietHoaDon = New System.Windows.Forms.DataGridView()
        Me.dvgQLHoaDon = New System.Windows.Forms.DataGridView()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dvgChiTietHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dvgQLHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblinkThoat
        '
        Me.lblinkThoat.AutoSize = True
        Me.lblinkThoat.LinkColor = System.Drawing.Color.Red
        Me.lblinkThoat.Location = New System.Drawing.Point(1032, 517)
        Me.lblinkThoat.Name = "lblinkThoat"
        Me.lblinkThoat.Size = New System.Drawing.Size(42, 16)
        Me.lblinkThoat.TabIndex = 0
        Me.lblinkThoat.TabStop = True
        Me.lblinkThoat.Text = "Thoát"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dvgChiTietHoaDon)
        Me.GroupBox1.Controls.Add(Me.dvgQLHoaDon)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1070, 309)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Quản Lý Đơn Hàng"
        '
        'dvgChiTietHoaDon
        '
        Me.dvgChiTietHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgChiTietHoaDon.Location = New System.Drawing.Point(521, 18)
        Me.dvgChiTietHoaDon.Name = "dvgChiTietHoaDon"
        Me.dvgChiTietHoaDon.RowHeadersWidth = 51
        Me.dvgChiTietHoaDon.RowTemplate.Height = 24
        Me.dvgChiTietHoaDon.Size = New System.Drawing.Size(548, 284)
        Me.dvgChiTietHoaDon.TabIndex = 1
        '
        'dvgQLHoaDon
        '
        Me.dvgQLHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgQLHoaDon.Location = New System.Drawing.Point(5, 18)
        Me.dvgQLHoaDon.Name = "dvgQLHoaDon"
        Me.dvgQLHoaDon.RowHeadersWidth = 51
        Me.dvgQLHoaDon.RowTemplate.Height = 24
        Me.dvgQLHoaDon.Size = New System.Drawing.Size(501, 285)
        Me.dvgQLHoaDon.TabIndex = 0
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(11, 326)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(130, 39)
        Me.btnThem.TabIndex = 2
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(173, 326)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(130, 39)
        Me.btnSua.TabIndex = 3
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(341, 326)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(130, 39)
        Me.btnXoa.TabIndex = 4
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'FormQLDonHang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1087, 542)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblinkThoat)
        Me.Name = "FormQLDonHang"
        Me.Text = "FormQLDonHang"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dvgChiTietHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dvgQLHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblinkThoat As LinkLabel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dvgQLHoaDon As DataGridView
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents dvgChiTietHoaDon As DataGridView
End Class
