<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormGioHang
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
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dvgGioHang = New System.Windows.Forms.DataGridView()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnThanhToan = New System.Windows.Forms.Button()
        Me.btnReSet = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtTongTien = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dvgGioHang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.LinkColor = System.Drawing.Color.Red
        Me.LinkLabel1.Location = New System.Drawing.Point(729, 409)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(42, 16)
        Me.LinkLabel1.TabIndex = 1
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Thoát"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dvgGioHang)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(789, 235)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Giỏ Hàng"
        '
        'dvgGioHang
        '
        Me.dvgGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dvgGioHang.Location = New System.Drawing.Point(8, 21)
        Me.dvgGioHang.Name = "dvgGioHang"
        Me.dvgGioHang.RowHeadersWidth = 51
        Me.dvgGioHang.RowTemplate.Height = 24
        Me.dvgGioHang.Size = New System.Drawing.Size(780, 213)
        Me.dvgGioHang.TabIndex = 0
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(634, 263)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(98, 34)
        Me.btnXoa.TabIndex = 4
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnThanhToan
        '
        Me.btnThanhToan.Location = New System.Drawing.Point(634, 343)
        Me.btnThanhToan.Name = "btnThanhToan"
        Me.btnThanhToan.Size = New System.Drawing.Size(98, 34)
        Me.btnThanhToan.TabIndex = 5
        Me.btnThanhToan.Text = "Thanh toán"
        Me.btnThanhToan.UseVisualStyleBackColor = True
        '
        'btnReSet
        '
        Me.btnReSet.Location = New System.Drawing.Point(634, 303)
        Me.btnReSet.Name = "btnReSet"
        Me.btnReSet.Size = New System.Drawing.Size(98, 34)
        Me.btnReSet.TabIndex = 6
        Me.btnReSet.Text = "ReSet"
        Me.btnReSet.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 290)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 16)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Tổng Tiền : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(32, 263)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 16)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Tax ( 4% ) : "
        '
        'txtTongTien
        '
        Me.txtTongTien.Location = New System.Drawing.Point(134, 285)
        Me.txtTongTien.Name = "txtTongTien"
        Me.txtTongTien.ReadOnly = True
        Me.txtTongTien.Size = New System.Drawing.Size(295, 22)
        Me.txtTongTien.TabIndex = 9
        '
        'FormGioHang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtTongTien)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnReSet)
        Me.Controls.Add(Me.btnThanhToan)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.LinkLabel1)
        Me.Name = "FormGioHang"
        Me.Text = "FormGioHang"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dvgGioHang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dvgGioHang As DataGridView
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnThanhToan As Button
    Friend WithEvents btnReSet As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtTongTien As TextBox
End Class
