<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        MenuStrip1 = New MenuStrip()
        HệThốngToolStripMenuItem = New ToolStripMenuItem()
        DanhMụcToolStripMenuItem = New ToolStripMenuItem()
        ThiếtLậpToolStripMenuItem = New ToolStripMenuItem()
        kKetNoi = New ToolStripMenuItem()
        mnuDonThuocQG = New ToolStripMenuItem()
        ThoátToolStripMenuItem = New ToolStripMenuItem()
        labStatus = New Label()
        CấpTàiKhoảnToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {HệThốngToolStripMenuItem, kKetNoi, mnuDonThuocQG, ThoátToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(7, 2, 0, 2)
        MenuStrip1.Size = New Size(1463, 24)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' HệThốngToolStripMenuItem
        ' 
        HệThốngToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DanhMụcToolStripMenuItem, ThiếtLậpToolStripMenuItem, CấpTàiKhoảnToolStripMenuItem})
        HệThốngToolStripMenuItem.Name = "HệThốngToolStripMenuItem"
        HệThốngToolStripMenuItem.Size = New Size(69, 20)
        HệThốngToolStripMenuItem.Text = "Hệ thống"
        ' 
        ' DanhMụcToolStripMenuItem
        ' 
        DanhMụcToolStripMenuItem.Name = "DanhMụcToolStripMenuItem"
        DanhMụcToolStripMenuItem.Size = New Size(180, 22)
        DanhMụcToolStripMenuItem.Text = "Danh mục"
        ' 
        ' ThiếtLậpToolStripMenuItem
        ' 
        ThiếtLậpToolStripMenuItem.Name = "ThiếtLậpToolStripMenuItem"
        ThiếtLậpToolStripMenuItem.Size = New Size(180, 22)
        ThiếtLậpToolStripMenuItem.Text = "Thiết lập"
        ' 
        ' kKetNoi
        ' 
        kKetNoi.Name = "kKetNoi"
        kKetNoi.Size = New Size(56, 20)
        kKetNoi.Text = "Kết nối"
        ' 
        ' mnuDonThuocQG
        ' 
        mnuDonThuocQG.Name = "mnuDonThuocQG"
        mnuDonThuocQG.Size = New Size(124, 20)
        mnuDonThuocQG.Text = "Đơn thuốc quốc gia"
        ' 
        ' ThoátToolStripMenuItem
        ' 
        ThoátToolStripMenuItem.Name = "ThoátToolStripMenuItem"
        ThoátToolStripMenuItem.Size = New Size(49, 20)
        ThoátToolStripMenuItem.Text = "Thoát"
        ' 
        ' labStatus
        ' 
        labStatus.Dock = DockStyle.Bottom
        labStatus.Location = New Point(0, 706)
        labStatus.Margin = New Padding(4, 0, 4, 0)
        labStatus.Name = "labStatus"
        labStatus.Padding = New Padding(0, 3, 0, 0)
        labStatus.Size = New Size(1463, 23)
        labStatus.TabIndex = 4
        labStatus.Text = "Server:"
        ' 
        ' CấpTàiKhoảnToolStripMenuItem
        ' 
        CấpTàiKhoảnToolStripMenuItem.Name = "CấpTàiKhoảnToolStripMenuItem"
        CấpTàiKhoảnToolStripMenuItem.Size = New Size(180, 22)
        CấpTàiKhoảnToolStripMenuItem.Text = "Cấp tài khoản"
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1463, 729)
        Controls.Add(labStatus)
        Controls.Add(MenuStrip1)
        IsMdiContainer = True
        MainMenuStrip = MenuStrip1
        Margin = New Padding(4, 3, 4, 3)
        Name = "frmMain"
        Text = "DƯỢC QUỐC GIA"
        WindowState = FormWindowState.Maximized
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents HệThốngToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DanhMụcToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThiếtLậpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents kKetNoi As ToolStripMenuItem
    Friend WithEvents ThoátToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuDonThuocQG As ToolStripMenuItem
    Friend WithEvents labStatus As Label
    Friend WithEvents CấpTàiKhoảnToolStripMenuItem As ToolStripMenuItem
End Class
