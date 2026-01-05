<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormAdmin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormAdmin))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mmHT = New System.Windows.Forms.ToolStripMenuItem()
        Me.mmTT = New System.Windows.Forms.ToolStripMenuItem()
        Me.mmDX = New System.Windows.Forms.ToolStripMenuItem()
        Me.mmQLSP = New System.Windows.Forms.ToolStripMenuItem()
        Me.mmQLKH = New System.Windows.Forms.ToolStripMenuItem()
        Me.mmQLDH = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(189, 90)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(0, 16)
        Me.Label1.TabIndex = 0
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mmHT, Me.mmQLSP, Me.mmQLKH, Me.mmQLDH})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(5, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(812, 30)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'mmHT
        '
        Me.mmHT.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mmTT, Me.mmDX})
        Me.mmHT.Image = Global.WindowsApp1.My.Resources.Resources._1904675_configuration_edit_gear_options_preferences_setting_settings_122525
        Me.mmHT.Name = "mmHT"
        Me.mmHT.Size = New System.Drawing.Size(108, 26)
        Me.mmHT.Text = "Hệ Thống"
        '
        'mmTT
        '
        Me.mmTT.Name = "mmTT"
        Me.mmTT.Size = New System.Drawing.Size(162, 26)
        Me.mmTT.Text = "Thông Tin"
        '
        'mmDX
        '
        Me.mmDX.Name = "mmDX"
        Me.mmDX.Size = New System.Drawing.Size(162, 26)
        Me.mmDX.Text = "Đăng Xuất"
        '
        'mmQLSP
        '
        Me.mmQLSP.Image = Global.WindowsApp1.My.Resources.Resources.bag_buy_cart_market_shop_shopping_tote_icon_123191
        Me.mmQLSP.Name = "mmQLSP"
        Me.mmQLSP.Size = New System.Drawing.Size(164, 26)
        Me.mmQLSP.Text = "Quản Lý Sản Phẩm"
        '
        'mmQLKH
        '
        Me.mmQLKH.Image = Global.WindowsApp1.My.Resources.Resources.account_avatar_face_man_people_profile_user_icon_123197
        Me.mmQLKH.Name = "mmQLKH"
        Me.mmQLKH.Size = New System.Drawing.Size(179, 26)
        Me.mmQLKH.Text = "Quản Lý Khách Hàng"
        '
        'mmQLDH
        '
        Me.mmQLDH.Image = Global.WindowsApp1.My.Resources.Resources.medical_record_file_document_icon_266427
        Me.mmQLDH.Name = "mmQLDH"
        Me.mmQLDH.Size = New System.Drawing.Size(167, 26)
        Me.mmQLDH.Text = "Quản Lý Đơn Hàng"
        '
        'FormAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(812, 410)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "FormAdmin"
        Me.Text = "FormAdmin"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mmHT As ToolStripMenuItem
    Friend WithEvents mmQLSP As ToolStripMenuItem
    Friend WithEvents mmQLKH As ToolStripMenuItem
    Friend WithEvents mmQLDH As ToolStripMenuItem
    Friend WithEvents mmTT As ToolStripMenuItem
    Friend WithEvents mmDX As ToolStripMenuItem
End Class
