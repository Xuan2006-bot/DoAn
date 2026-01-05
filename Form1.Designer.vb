<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDangNhap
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtTK = New System.Windows.Forms.TextBox()
        Me.txtMK = New System.Windows.Forms.TextBox()
        Me.btnDangNhap = New System.Windows.Forms.Button()
        Me.llbDangKy = New System.Windows.Forms.LinkLabel()
        Me.llbThoat = New System.Windows.Forms.LinkLabel()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(135, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(157, 32)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Đăng Nhập"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(35, 100)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 22)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Account"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(35, 172)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(93, 22)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "PassWord"
        '
        'txtTK
        '
        Me.txtTK.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTK.Location = New System.Drawing.Point(141, 97)
        Me.txtTK.Name = "txtTK"
        Me.txtTK.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtTK.Size = New System.Drawing.Size(244, 28)
        Me.txtTK.TabIndex = 3
        Me.txtTK.Text = "Account"
        '
        'txtMK
        '
        Me.txtMK.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMK.Location = New System.Drawing.Point(141, 166)
        Me.txtMK.Name = "txtMK"
        Me.txtMK.Size = New System.Drawing.Size(244, 28)
        Me.txtMK.TabIndex = 4
        Me.txtMK.Text = "PassWord"
        '
        'btnDangNhap
        '
        Me.btnDangNhap.Location = New System.Drawing.Point(39, 234)
        Me.btnDangNhap.Name = "btnDangNhap"
        Me.btnDangNhap.Size = New System.Drawing.Size(346, 42)
        Me.btnDangNhap.TabIndex = 5
        Me.btnDangNhap.Text = "Đăng Nhập"
        Me.btnDangNhap.UseVisualStyleBackColor = True
        '
        'llbDangKy
        '
        Me.llbDangKy.AutoSize = True
        Me.llbDangKy.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.llbDangKy.LinkColor = System.Drawing.Color.Black
        Me.llbDangKy.Location = New System.Drawing.Point(275, 302)
        Me.llbDangKy.Name = "llbDangKy"
        Me.llbDangKy.Size = New System.Drawing.Size(64, 18)
        Me.llbDangKy.TabIndex = 6
        Me.llbDangKy.TabStop = True
        Me.llbDangKy.Text = "Đăng Ký"
        '
        'llbThoat
        '
        Me.llbThoat.AutoSize = True
        Me.llbThoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.llbThoat.LinkColor = System.Drawing.Color.Black
        Me.llbThoat.Location = New System.Drawing.Point(82, 302)
        Me.llbThoat.Name = "llbThoat"
        Me.llbThoat.Size = New System.Drawing.Size(46, 18)
        Me.llbThoat.TabIndex = 7
        Me.llbThoat.TabStop = True
        Me.llbThoat.Text = "Thoát"
        '
        'FormDangNhap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(456, 361)
        Me.Controls.Add(Me.llbThoat)
        Me.Controls.Add(Me.llbDangKy)
        Me.Controls.Add(Me.btnDangNhap)
        Me.Controls.Add(Me.txtMK)
        Me.Controls.Add(Me.txtTK)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormDangNhap"
        Me.Text = "FormDangNhap"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTK As TextBox
    Friend WithEvents txtMK As TextBox
    Friend WithEvents btnDangNhap As Button
    Friend WithEvents llbDangKy As LinkLabel
    Friend WithEvents llbThoat As LinkLabel
End Class
