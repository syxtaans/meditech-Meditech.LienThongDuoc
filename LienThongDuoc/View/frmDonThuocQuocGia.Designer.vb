<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDonThuocQuocGia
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
        components = New ComponentModel.Container()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        panDS = New Panel()
        chkAll = New CheckBox()
        dgvDS = New DataGridView()
        DataGridViewCheckBoxColumn1 = New DataGridViewCheckBoxColumn()
        dgvcmadonthuoc = New DataGridViewTextBoxColumn()
        dgvcsophieu = New DataGridViewTextBoxColumn()
        dgvcmakcb = New DataGridViewTextBoxColumn()
        dgvcngay = New DataGridViewTextBoxColumn()
        dgvcghichu = New DataGridViewTextBoxColumn()
        panDStieude = New Panel()
        txtdachon = New Label()
        labdachon = New Label()
        labStatus = New Label()
        Panel1 = New Panel()
        panLoc = New Panel()
        chkLocThanhCong = New CheckBox()
        chkLocLoi = New CheckBox()
        panbtn = New Panel()
        btnXoaBacSi = New Button()
        btnThemBacSi = New Button()
        btnGuiTuDong = New Button()
        btnThoat = New Button()
        btnGuiCong = New Button()
        chkDaDuyet = New CheckBox()
        cbotrangthai = New ComboBox()
        txtmakcb = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        txtdenngay = New TextBox()
        txttungay = New TextBox()
        btnNap = New Button()
        txtloc = New TextBox()
        panvach1 = New Panel()
        ToolTip1 = New ToolTip(components)
        bgw = New ComponentModel.BackgroundWorker()
        panDS.SuspendLayout()
        CType(dgvDS, ComponentModel.ISupportInitialize).BeginInit()
        panDStieude.SuspendLayout()
        Panel1.SuspendLayout()
        panLoc.SuspendLayout()
        panbtn.SuspendLayout()
        SuspendLayout()
        ' 
        ' panDS
        ' 
        panDS.Controls.Add(chkAll)
        panDS.Controls.Add(dgvDS)
        panDS.Controls.Add(panDStieude)
        panDS.Controls.Add(Panel1)
        panDS.Controls.Add(panvach1)
        panDS.Dock = DockStyle.Fill
        panDS.Location = New Point(0, 0)
        panDS.Margin = New Padding(4, 3, 4, 3)
        panDS.Name = "panDS"
        panDS.Size = New Size(1575, 519)
        panDS.TabIndex = 0
        ' 
        ' chkAll
        ' 
        chkAll.AutoSize = True
        chkAll.Location = New Point(10, 30)
        chkAll.Margin = New Padding(4, 3, 4, 3)
        chkAll.Name = "chkAll"
        chkAll.Size = New Size(15, 14)
        chkAll.TabIndex = 7
        chkAll.UseVisualStyleBackColor = True
        ' 
        ' dgvDS
        ' 
        dgvDS.AllowUserToAddRows = False
        dgvDS.AllowUserToDeleteRows = False
        dgvDS.AllowUserToResizeRows = False
        dgvDS.BackgroundColor = Color.WhiteSmoke
        dgvDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDS.Columns.AddRange(New DataGridViewColumn() {DataGridViewCheckBoxColumn1, dgvcmadonthuoc, dgvcsophieu, dgvcmakcb, dgvcngay, dgvcghichu})
        dgvDS.Dock = DockStyle.Fill
        dgvDS.EditMode = DataGridViewEditMode.EditOnEnter
        dgvDS.Location = New Point(0, 25)
        dgvDS.Margin = New Padding(4, 3, 4, 3)
        dgvDS.Name = "dgvDS"
        dgvDS.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        dgvDS.RowHeadersVisible = False
        dgvDS.Size = New Size(1574, 432)
        dgvDS.TabIndex = 0
        ' 
        ' DataGridViewCheckBoxColumn1
        ' 
        DataGridViewCheckBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        DataGridViewCheckBoxColumn1.DataPropertyName = "chon"
        DataGridViewCheckBoxColumn1.Frozen = True
        DataGridViewCheckBoxColumn1.HeaderText = ""
        DataGridViewCheckBoxColumn1.Name = "DataGridViewCheckBoxColumn1"
        DataGridViewCheckBoxColumn1.Resizable = DataGridViewTriState.True
        DataGridViewCheckBoxColumn1.Width = 30
        ' 
        ' dgvcmadonthuoc
        ' 
        dgvcmadonthuoc.DataPropertyName = "madonthuoc"
        dgvcmadonthuoc.Frozen = True
        dgvcmadonthuoc.HeaderText = "Mã đơn thuốc"
        dgvcmadonthuoc.Name = "dgvcmadonthuoc"
        dgvcmadonthuoc.ReadOnly = True
        ' 
        ' dgvcsophieu
        ' 
        dgvcsophieu.DataPropertyName = "sophieu"
        dgvcsophieu.Frozen = True
        dgvcsophieu.HeaderText = "Số phiếu"
        dgvcsophieu.Name = "dgvcsophieu"
        dgvcsophieu.ReadOnly = True
        dgvcsophieu.Width = 80
        ' 
        ' dgvcmakcb
        ' 
        dgvcmakcb.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        dgvcmakcb.DataPropertyName = "tennv"
        dgvcmakcb.HeaderText = "Tên bác sĩ"
        dgvcmakcb.Name = "dgvcmakcb"
        dgvcmakcb.ReadOnly = True
        dgvcmakcb.Resizable = DataGridViewTriState.True
        dgvcmakcb.SortMode = DataGridViewColumnSortMode.NotSortable
        dgvcmakcb.Width = 120
        ' 
        ' dgvcngay
        ' 
        dgvcngay.DataPropertyName = "ngay"
        DataGridViewCellStyle2.Format = "dd/MM/yyyy HH:mm"
        dgvcngay.DefaultCellStyle = DataGridViewCellStyle2
        dgvcngay.HeaderText = "Ngày kê"
        dgvcngay.Name = "dgvcngay"
        dgvcngay.ReadOnly = True
        dgvcngay.Width = 110
        ' 
        ' dgvcghichu
        ' 
        dgvcghichu.DataPropertyName = "ghichu"
        dgvcghichu.HeaderText = "Ghi chú"
        dgvcghichu.Name = "dgvcghichu"
        dgvcghichu.ReadOnly = True
        dgvcghichu.Width = 700
        ' 
        ' panDStieude
        ' 
        panDStieude.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        panDStieude.Controls.Add(txtdachon)
        panDStieude.Controls.Add(labdachon)
        panDStieude.Controls.Add(labStatus)
        panDStieude.Dock = DockStyle.Top
        panDStieude.Location = New Point(0, 0)
        panDStieude.Margin = New Padding(4, 3, 4, 3)
        panDStieude.Name = "panDStieude"
        panDStieude.Size = New Size(1574, 25)
        panDStieude.TabIndex = 8
        ' 
        ' txtdachon
        ' 
        txtdachon.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(192))
        txtdachon.ForeColor = Color.Red
        txtdachon.Location = New Point(534, 3)
        txtdachon.Margin = New Padding(4, 0, 4, 0)
        txtdachon.Name = "txtdachon"
        txtdachon.Size = New Size(98, 18)
        txtdachon.TabIndex = 10
        txtdachon.Text = "0/0"
        txtdachon.TextAlign = ContentAlignment.MiddleCenter
        ToolTip1.SetToolTip(txtdachon, "Phiếu đã chọn/Tổng số")
        ' 
        ' labdachon
        ' 
        labdachon.AutoSize = True
        labdachon.Location = New Point(469, 5)
        labdachon.Margin = New Padding(4, 0, 4, 0)
        labdachon.Name = "labdachon"
        labdachon.Size = New Size(54, 15)
        labdachon.TabIndex = 10
        labdachon.Text = "Đã chọn:"
        ToolTip1.SetToolTip(labdachon, "Phiếu đã chọn/Tổng số")
        ' 
        ' labStatus
        ' 
        labStatus.AutoSize = True
        labStatus.Location = New Point(4, 5)
        labStatus.Margin = New Padding(4, 0, 4, 0)
        labStatus.Name = "labStatus"
        labStatus.Size = New Size(147, 15)
        labStatus.TabIndex = 9
        labStatus.Text = "DANH SÁCH ĐƠN THUỐC"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(panLoc)
        Panel1.Controls.Add(panbtn)
        Panel1.Controls.Add(chkDaDuyet)
        Panel1.Controls.Add(cbotrangthai)
        Panel1.Controls.Add(txtmakcb)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(txtdenngay)
        Panel1.Controls.Add(txttungay)
        Panel1.Controls.Add(btnNap)
        Panel1.Controls.Add(txtloc)
        Panel1.Dock = DockStyle.Bottom
        Panel1.Location = New Point(0, 457)
        Panel1.Margin = New Padding(4, 3, 4, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1574, 62)
        Panel1.TabIndex = 1
        ' 
        ' panLoc
        ' 
        panLoc.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        panLoc.Controls.Add(chkLocThanhCong)
        panLoc.Controls.Add(chkLocLoi)
        panLoc.Location = New Point(989, 0)
        panLoc.Margin = New Padding(4, 3, 4, 3)
        panLoc.Name = "panLoc"
        panLoc.Size = New Size(149, 61)
        panLoc.TabIndex = 16
        ' 
        ' chkLocThanhCong
        ' 
        chkLocThanhCong.AutoSize = True
        chkLocThanhCong.Location = New Point(5, 38)
        chkLocThanhCong.Margin = New Padding(4, 3, 4, 3)
        chkLocThanhCong.Name = "chkLocThanhCong"
        chkLocThanhCong.Size = New Size(142, 19)
        chkLocThanhCong.TabIndex = 16
        chkLocThanhCong.Text = "Lọc phiếu thành công"
        ToolTip1.SetToolTip(chkLocThanhCong, "Chỉ lấy những đơn thuốc đã duyệt cấp")
        chkLocThanhCong.UseVisualStyleBackColor = True
        ' 
        ' chkLocLoi
        ' 
        chkLocLoi.AutoSize = True
        chkLocLoi.Location = New Point(5, 6)
        chkLocLoi.Margin = New Padding(4, 3, 4, 3)
        chkLocLoi.Name = "chkLocLoi"
        chkLocLoi.Size = New Size(94, 19)
        chkLocLoi.TabIndex = 15
        chkLocLoi.Text = "Lọc phiếu lỗi"
        ToolTip1.SetToolTip(chkLocLoi, "Chỉ lấy những đơn thuốc đã duyệt cấp")
        chkLocLoi.UseVisualStyleBackColor = True
        ' 
        ' panbtn
        ' 
        panbtn.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        panbtn.Controls.Add(btnXoaBacSi)
        panbtn.Controls.Add(btnThemBacSi)
        panbtn.Controls.Add(btnGuiTuDong)
        panbtn.Controls.Add(btnThoat)
        panbtn.Controls.Add(btnGuiCong)
        panbtn.Location = New Point(1141, 27)
        panbtn.Margin = New Padding(4, 3, 4, 3)
        panbtn.Name = "panbtn"
        panbtn.Size = New Size(433, 35)
        panbtn.TabIndex = 0
        ' 
        ' btnXoaBacSi
        ' 
        btnXoaBacSi.FlatStyle = FlatStyle.Flat
        btnXoaBacSi.ForeColor = Color.Red
        btnXoaBacSi.Location = New Point(86, 0)
        btnXoaBacSi.Margin = New Padding(4, 3, 4, 3)
        btnXoaBacSi.Name = "btnXoaBacSi"
        btnXoaBacSi.Size = New Size(70, 35)
        btnXoaBacSi.TabIndex = 4
        btnXoaBacSi.TabStop = False
        btnXoaBacSi.Text = "Xóa BS"
        ToolTip1.SetToolTip(btnXoaBacSi, "Xóa bác sĩ")
        btnXoaBacSi.UseVisualStyleBackColor = True
        ' 
        ' btnThemBacSi
        ' 
        btnThemBacSi.FlatStyle = FlatStyle.Flat
        btnThemBacSi.ForeColor = Color.Green
        btnThemBacSi.Location = New Point(2, 0)
        btnThemBacSi.Margin = New Padding(4, 3, 4, 3)
        btnThemBacSi.Name = "btnThemBacSi"
        btnThemBacSi.Size = New Size(78, 35)
        btnThemBacSi.TabIndex = 0
        btnThemBacSi.TabStop = False
        btnThemBacSi.Text = "Thêm BS"
        ToolTip1.SetToolTip(btnThemBacSi, "Thêm bác sĩ vào Cơ sở KCB")
        btnThemBacSi.UseVisualStyleBackColor = True
        ' 
        ' btnGuiTuDong
        ' 
        btnGuiTuDong.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnGuiTuDong.FlatStyle = FlatStyle.Flat
        btnGuiTuDong.ForeColor = Color.Green
        btnGuiTuDong.Location = New Point(185, 0)
        btnGuiTuDong.Margin = New Padding(4, 3, 4, 3)
        btnGuiTuDong.Name = "btnGuiTuDong"
        btnGuiTuDong.Size = New Size(75, 35)
        btnGuiTuDong.TabIndex = 1
        btnGuiTuDong.TabStop = False
        btnGuiTuDong.Text = "Tự động"
        btnGuiTuDong.UseVisualStyleBackColor = True
        ' 
        ' btnThoat
        ' 
        btnThoat.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnThoat.FlatStyle = FlatStyle.Flat
        btnThoat.Location = New Point(345, 0)
        btnThoat.Margin = New Padding(4, 3, 4, 3)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(88, 35)
        btnThoat.TabIndex = 3
        btnThoat.TabStop = False
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' btnGuiCong
        ' 
        btnGuiCong.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnGuiCong.FlatStyle = FlatStyle.Flat
        btnGuiCong.Location = New Point(264, 0)
        btnGuiCong.Margin = New Padding(4, 3, 4, 3)
        btnGuiCong.Name = "btnGuiCong"
        btnGuiCong.Size = New Size(78, 35)
        btnGuiCong.TabIndex = 2
        btnGuiCong.TabStop = False
        btnGuiCong.Text = "Gửi cổng"
        btnGuiCong.UseVisualStyleBackColor = True
        ' 
        ' chkDaDuyet
        ' 
        chkDaDuyet.AutoSize = True
        chkDaDuyet.Location = New Point(455, 9)
        chkDaDuyet.Margin = New Padding(4, 3, 4, 3)
        chkDaDuyet.Name = "chkDaDuyet"
        chkDaDuyet.Size = New Size(73, 19)
        chkDaDuyet.TabIndex = 14
        chkDaDuyet.Text = "Đã duyệt"
        ToolTip1.SetToolTip(chkDaDuyet, "Chỉ lấy những đơn thuốc đã duyệt cấp")
        chkDaDuyet.UseVisualStyleBackColor = True
        ' 
        ' cbotrangthai
        ' 
        cbotrangthai.DropDownStyle = ComboBoxStyle.DropDownList
        cbotrangthai.FormattingEnabled = True
        cbotrangthai.Items.AddRange(New Object() {"Chưa gửi", "Đã gửi"})
        cbotrangthai.Location = New Point(320, 6)
        cbotrangthai.Margin = New Padding(4, 3, 4, 3)
        cbotrangthai.Name = "cbotrangthai"
        cbotrangthai.Size = New Size(128, 23)
        cbotrangthai.TabIndex = 13
        ' 
        ' txtmakcb
        ' 
        txtmakcb.Location = New Point(318, 35)
        txtmakcb.Margin = New Padding(4, 3, 4, 3)
        txtmakcb.Name = "txtmakcb"
        txtmakcb.Size = New Size(221, 23)
        txtmakcb.TabIndex = 12
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(182, 39)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(12, 15)
        Label7.TabIndex = 11
        Label7.Text = "-"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(4, 39)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(52, 15)
        Label6.TabIndex = 10
        Label6.Text = "Từ ngày:"
        ' 
        ' txtdenngay
        ' 
        txtdenngay.Location = New Point(197, 36)
        txtdenngay.Margin = New Padding(4, 3, 4, 3)
        txtdenngay.Name = "txtdenngay"
        txtdenngay.Size = New Size(114, 23)
        txtdenngay.TabIndex = 3
        txtdenngay.Text = "00/00/0000 23:59"
        txtdenngay.TextAlign = HorizontalAlignment.Center
        ' 
        ' txttungay
        ' 
        txttungay.Location = New Point(64, 36)
        txttungay.Margin = New Padding(4, 3, 4, 3)
        txttungay.Name = "txttungay"
        txttungay.Size = New Size(114, 23)
        txttungay.TabIndex = 2
        txttungay.Text = "00/00/0000 00:00"
        txttungay.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnNap
        ' 
        btnNap.FlatStyle = FlatStyle.Flat
        btnNap.Location = New Point(546, 8)
        btnNap.Margin = New Padding(4, 3, 4, 3)
        btnNap.Name = "btnNap"
        btnNap.Size = New Size(41, 50)
        btnNap.TabIndex = 4
        btnNap.Text = "Nạp"
        btnNap.UseVisualStyleBackColor = True
        ' 
        ' txtloc
        ' 
        txtloc.Location = New Point(5, 6)
        txtloc.Margin = New Padding(4, 3, 4, 3)
        txtloc.Name = "txtloc"
        txtloc.Size = New Size(306, 23)
        txtloc.TabIndex = 0
        txtloc.TabStop = False
        ' 
        ' panvach1
        ' 
        panvach1.BackColor = Color.DimGray
        panvach1.Dock = DockStyle.Right
        panvach1.Location = New Point(1574, 0)
        panvach1.Margin = New Padding(4, 3, 4, 3)
        panvach1.Name = "panvach1"
        panvach1.Size = New Size(1, 519)
        panvach1.TabIndex = 0
        ' 
        ' bgw
        ' 
        ' 
        ' frmDonThuocQuocGia
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1575, 519)
        Controls.Add(panDS)
        Margin = New Padding(4, 3, 4, 3)
        Name = "frmDonThuocQuocGia"
        Text = "Đơn thuốc QG"
        panDS.ResumeLayout(False)
        panDS.PerformLayout()
        CType(dgvDS, ComponentModel.ISupportInitialize).EndInit()
        panDStieude.ResumeLayout(False)
        panDStieude.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        panLoc.ResumeLayout(False)
        panLoc.PerformLayout()
        panbtn.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents panDS As Panel
    Friend WithEvents panbtn As Panel
    Friend WithEvents txtloc As TextBox
    Friend WithEvents panvach1 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnThoat As Button
    Friend WithEvents btnGuiCong As Button
    Friend WithEvents btnNap As Button
    Friend WithEvents chkAll As CheckBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtdenngay As TextBox
    Friend WithEvents txttungay As TextBox
    Friend WithEvents btnThemBacSi As Button
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents btnGuiTuDong As Button
    Friend WithEvents txtmakcb As TextBox
    Friend WithEvents panDStieude As Panel
    Friend WithEvents labStatus As Label
    Friend WithEvents dgvDS As DataGridView
    Friend WithEvents cbotrangthai As ComboBox
    Friend WithEvents chkDaDuyet As CheckBox
    Friend WithEvents labdachon As Label
    Friend WithEvents txtdachon As Label
    Friend WithEvents bgw As System.ComponentModel.BackgroundWorker
    Friend WithEvents DataGridViewCheckBoxColumn1 As DataGridViewCheckBoxColumn
    Friend WithEvents dgvcmadonthuoc As DataGridViewTextBoxColumn
    Friend WithEvents dgvcsophieu As DataGridViewTextBoxColumn
    Friend WithEvents dgvcmakcb As DataGridViewTextBoxColumn
    Friend WithEvents dgvcngay As DataGridViewTextBoxColumn
    Friend WithEvents dgvcghichu As DataGridViewTextBoxColumn
    Friend WithEvents panLoc As Panel
    Friend WithEvents chkLocThanhCong As CheckBox
    Friend WithEvents chkLocLoi As CheckBox
    Friend WithEvents btnXoaBacSi As Button
End Class
