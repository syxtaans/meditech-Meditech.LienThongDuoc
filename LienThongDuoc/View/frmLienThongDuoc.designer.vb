<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLienThongDuoc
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
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dtg = New System.Windows.Forms.DataGridView()
        Me.chon = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.tt = New System.Windows.Forms.DataGridViewImageColumn()
        Me.ctmenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.XXemchitiet = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnnapdl = New System.Windows.Forms.Button()
        Me.txtdenngay = New System.Windows.Forms.TextBox()
        Me.txttungay = New System.Windows.Forms.TextBox()
        Me.cbotrangthai = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dtgChitiet = New System.Windows.Forms.DataGridView()
        Me.lblSoDong = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnTuDong = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnduyetdon = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.TQDon = New System.Windows.Forms.Timer(Me.components)
        Me.TRunS = New System.Windows.Forms.Timer(Me.components)
        Me.TStart = New System.Windows.Forms.Timer(Me.components)
        Me.bgGuiDon = New System.ComponentModel.BackgroundWorker()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.TStatus = New System.Windows.Forms.ToolStripStatusLabel()
        CType(Me.dtg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ctmenu.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.dtgChitiet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dtg
        '
        Me.dtg.AllowUserToAddRows = False
        Me.dtg.AllowUserToDeleteRows = False
        Me.dtg.AllowUserToResizeColumns = False
        Me.dtg.AllowUserToResizeRows = False
        Me.dtg.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dtg.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dtg.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dtg.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dtg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dtg.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.chon, Me.tt})
        Me.dtg.ContextMenuStrip = Me.ctmenu
        Me.dtg.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtg.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtg.EnableHeadersVisualStyles = False
        Me.dtg.Location = New System.Drawing.Point(0, 32)
        Me.dtg.Name = "dtg"
        Me.dtg.RowHeadersVisible = False
        Me.dtg.Size = New System.Drawing.Size(641, 499)
        Me.dtg.TabIndex = 2
        '
        'chon
        '
        Me.chon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.chon.DataPropertyName = "chon"
        Me.chon.HeaderText = ""
        Me.chon.Name = "chon"
        Me.chon.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.chon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.chon.Width = 30
        '
        'tt
        '
        Me.tt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.tt.DataPropertyName = "tt"
        Me.tt.HeaderText = "TT"
        Me.tt.Name = "tt"
        Me.tt.Width = 30
        '
        'ctmenu
        '
        Me.ctmenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.XXemchitiet})
        Me.ctmenu.Name = "ctmenu"
        Me.ctmenu.Size = New System.Drawing.Size(138, 26)
        '
        'XXemchitiet
        '
        Me.XXemchitiet.Name = "XXemchitiet"
        Me.XXemchitiet.Size = New System.Drawing.Size(137, 22)
        Me.XXemchitiet.Text = "Xem chi tiết"
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.dtg)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.dtgChitiet)
        Me.Panel1.Controls.Add(Me.lblSoDong)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(643, 560)
        Me.Panel1.TabIndex = 3
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnnapdl)
        Me.Panel3.Controls.Add(Me.txtdenngay)
        Me.Panel3.Controls.Add(Me.txttungay)
        Me.Panel3.Controls.Add(Me.cbotrangthai)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Controls.Add(Me.Label2)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(641, 32)
        Me.Panel3.TabIndex = 3
        '
        'btnnapdl
        '
        Me.btnnapdl.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnnapdl.FlatAppearance.BorderColor = System.Drawing.Color.Silver
        Me.btnnapdl.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnnapdl.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnnapdl.Location = New System.Drawing.Point(543, 3)
        Me.btnnapdl.Name = "btnnapdl"
        Me.btnnapdl.Size = New System.Drawing.Size(96, 26)
        Me.btnnapdl.TabIndex = 4
        Me.btnnapdl.Text = "Nạp dữ liệu"
        Me.btnnapdl.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnnapdl.UseVisualStyleBackColor = True
        '
        'txtdenngay
        '
        Me.txtdenngay.Location = New System.Drawing.Point(396, 5)
        Me.txtdenngay.Name = "txtdenngay"
        Me.txtdenngay.Size = New System.Drawing.Size(113, 22)
        Me.txtdenngay.TabIndex = 3
        Me.txtdenngay.Text = "00/00/0000 23:59"
        Me.txtdenngay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txttungay
        '
        Me.txttungay.Location = New System.Drawing.Point(279, 5)
        Me.txttungay.Name = "txttungay"
        Me.txttungay.Size = New System.Drawing.Size(113, 22)
        Me.txttungay.TabIndex = 2
        Me.txttungay.Text = "00/00/0000 00:00"
        Me.txttungay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'cbotrangthai
        '
        Me.cbotrangthai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbotrangthai.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.cbotrangthai.FormattingEnabled = True
        Me.cbotrangthai.Items.AddRange(New Object() {"Chưa xuất", "Đã xuất"})
        Me.cbotrangthai.Location = New System.Drawing.Point(83, 4)
        Me.cbotrangthai.Name = "cbotrangthai"
        Me.cbotrangthai.Size = New System.Drawing.Size(118, 24)
        Me.cbotrangthai.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(203, 8)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 16)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Ngày xem:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(4, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(73, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Trạng thái :"
        '
        'dtgChitiet
        '
        Me.dtgChitiet.AllowUserToAddRows = False
        Me.dtgChitiet.AllowUserToDeleteRows = False
        Me.dtgChitiet.AllowUserToResizeColumns = False
        Me.dtgChitiet.AllowUserToResizeRows = False
        Me.dtgChitiet.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dtgChitiet.ColumnHeadersHeight = 25
        Me.dtgChitiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dtgChitiet.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtgChitiet.EnableHeadersVisualStyles = False
        Me.dtgChitiet.Location = New System.Drawing.Point(64, 82)
        Me.dtgChitiet.Name = "dtgChitiet"
        Me.dtgChitiet.RowHeadersVisible = False
        Me.dtgChitiet.Size = New System.Drawing.Size(574, 435)
        Me.dtgChitiet.TabIndex = 5
        Me.dtgChitiet.Visible = False
        '
        'lblSoDong
        '
        Me.lblSoDong.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblSoDong.Location = New System.Drawing.Point(0, 531)
        Me.lblSoDong.Name = "lblSoDong"
        Me.lblSoDong.Size = New System.Drawing.Size(641, 27)
        Me.lblSoDong.TabIndex = 6
        Me.lblSoDong.Text = "Label1"
        Me.lblSoDong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Button1)
        Me.Panel2.Controls.Add(Me.btnTuDong)
        Me.Panel2.Controls.Add(Me.btnXoa)
        Me.Panel2.Controls.Add(Me.btnduyetdon)
        Me.Panel2.Controls.Add(Me.btnthoat)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 582)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(643, 45)
        Me.Panel2.TabIndex = 4
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.FlatAppearance.BorderColor = System.Drawing.Color.Silver
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.Green
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.Location = New System.Drawing.Point(204, 7)
        Me.Button1.Margin = New System.Windows.Forms.Padding(2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(95, 33)
        Me.Button1.TabIndex = 13
        Me.Button1.TabStop = False
        Me.Button1.Text = "Excel"
        Me.Button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'btnTuDong
        '
        Me.btnTuDong.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTuDong.FlatAppearance.BorderColor = System.Drawing.Color.Silver
        Me.btnTuDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTuDong.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTuDong.ForeColor = System.Drawing.Color.Black
        Me.btnTuDong.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTuDong.Location = New System.Drawing.Point(424, 5)
        Me.btnTuDong.Margin = New System.Windows.Forms.Padding(2)
        Me.btnTuDong.Name = "btnTuDong"
        Me.btnTuDong.Size = New System.Drawing.Size(104, 33)
        Me.btnTuDong.TabIndex = 12
        Me.btnTuDong.TabStop = False
        Me.btnTuDong.Text = "Start Auto"
        Me.btnTuDong.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnTuDong.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.Silver
        Me.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnXoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.ForeColor = System.Drawing.Color.Red
        Me.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnXoa.Location = New System.Drawing.Point(104, 6)
        Me.btnXoa.Margin = New System.Windows.Forms.Padding(2)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(98, 33)
        Me.btnXoa.TabIndex = 11
        Me.btnXoa.TabStop = False
        Me.btnXoa.Text = "Xóa phiếu"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnduyetdon
        '
        Me.btnduyetdon.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnduyetdon.FlatAppearance.BorderColor = System.Drawing.Color.Silver
        Me.btnduyetdon.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnduyetdon.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnduyetdon.ForeColor = System.Drawing.Color.Black
        Me.btnduyetdon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnduyetdon.Location = New System.Drawing.Point(2, 6)
        Me.btnduyetdon.Margin = New System.Windows.Forms.Padding(2)
        Me.btnduyetdon.Name = "btnduyetdon"
        Me.btnduyetdon.Size = New System.Drawing.Size(98, 33)
        Me.btnduyetdon.TabIndex = 9
        Me.btnduyetdon.TabStop = False
        Me.btnduyetdon.Text = "Xuất phiếu"
        Me.btnduyetdon.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnthoat.FlatAppearance.BorderColor = System.Drawing.Color.Silver
        Me.btnthoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnthoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.ForeColor = System.Drawing.Color.Black
        Me.btnthoat.Location = New System.Drawing.Point(532, 5)
        Me.btnthoat.Margin = New System.Windows.Forms.Padding(2)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(107, 33)
        Me.btnthoat.TabIndex = 8
        Me.btnthoat.TabStop = False
        Me.btnthoat.Text = "Thoát (Esc)"
        Me.btnthoat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'TQDon
        '
        Me.TQDon.Interval = 12000
        '
        'TStart
        '
        Me.TStart.Enabled = True
        Me.TStart.Interval = 9000
        '
        'bgGuiDon
        '
        Me.bgGuiDon.WorkerReportsProgress = True
        Me.bgGuiDon.WorkerSupportsCancellation = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TStatus})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 560)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(643, 22)
        Me.StatusStrip1.TabIndex = 5
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'TStatus
        '
        Me.TStatus.Name = "TStatus"
        Me.TStatus.Size = New System.Drawing.Size(0, 17)
        '
        'UI_LienThongDuoc
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(643, 627)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.Panel2)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "UI_LienThongDuoc"
        CType(Me.dtg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ctmenu.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.dtgChitiet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dtg As System.Windows.Forms.DataGridView
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnduyetdon As System.Windows.Forms.Button
    Friend WithEvents btnthoat As System.Windows.Forms.Button
    Friend WithEvents cbotrangthai As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtdenngay As System.Windows.Forms.TextBox
    Friend WithEvents txttungay As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnnapdl As System.Windows.Forms.Button
    Friend WithEvents btnXoa As System.Windows.Forms.Button
    Friend WithEvents TQDon As System.Windows.Forms.Timer
    Friend WithEvents btnTuDong As System.Windows.Forms.Button
    Friend WithEvents TRunS As System.Windows.Forms.Timer
    Friend WithEvents TStart As System.Windows.Forms.Timer
    Friend WithEvents ctmenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents XXemchitiet As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents dtgChitiet As System.Windows.Forms.DataGridView
    Friend WithEvents lblSoDong As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents chon As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents tt As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents bgGuiDon As System.ComponentModel.BackgroundWorker
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents TStatus As System.Windows.Forms.ToolStripStatusLabel
End Class
