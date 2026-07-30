<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmXuatDanhMuc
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
        Me.dtg = New System.Windows.Forms.DataGridView()
        Me.mahh = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.chon = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.tt = New System.Windows.Forms.DataGridViewImageColumn()
        Me.ma_thuoc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tenhh = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dvt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.sodangky = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tengoc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.hamluong = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.quycachdonggoi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nhasanxuat = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nuocsanxuat = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.maqg = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.chkdaday = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txturl = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtuser = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtpass = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtid = New System.Windows.Forms.TextBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.PalConnect = New System.Windows.Forms.Panel()
        Me.cboloaidichvu = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        CType(Me.dtg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PalConnect.SuspendLayout()
        Me.SuspendLayout()
        '
        'dtg
        '
        Me.dtg.AllowUserToAddRows = False
        Me.dtg.AllowUserToDeleteRows = False
        Me.dtg.AllowUserToResizeColumns = False
        Me.dtg.AllowUserToResizeRows = False
        Me.dtg.BackgroundColor = System.Drawing.Color.White
        Me.dtg.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dtg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dtg.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.mahh, Me.chon, Me.tt, Me.ma_thuoc, Me.tenhh, Me.dvt, Me.sodangky, Me.tengoc, Me.hamluong, Me.quycachdonggoi, Me.nhasanxuat, Me.nuocsanxuat, Me.maqg})
        Me.dtg.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtg.EnableHeadersVisualStyles = False
        Me.dtg.Location = New System.Drawing.Point(6, 79)
        Me.dtg.Name = "dtg"
        Me.dtg.RowHeadersVisible = False
        Me.dtg.Size = New System.Drawing.Size(813, 500)
        Me.dtg.TabIndex = 0
        '
        'mahh
        '
        Me.mahh.DataPropertyName = "mahh"
        Me.mahh.HeaderText = "mahh"
        Me.mahh.Name = "mahh"
        Me.mahh.Visible = False
        '
        'chon
        '
        Me.chon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.chon.DataPropertyName = "chon"
        Me.chon.HeaderText = ""
        Me.chon.Name = "chon"
        Me.chon.Width = 30
        '
        'tt
        '
        Me.tt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.tt.HeaderText = "TT"
        Me.tt.Name = "tt"
        Me.tt.Width = 30
        '
        'ma_thuoc
        '
        Me.ma_thuoc.DataPropertyName = "mahh1"
        Me.ma_thuoc.HeaderText = "ma_thuoc"
        Me.ma_thuoc.Name = "ma_thuoc"
        Me.ma_thuoc.ReadOnly = True
        '
        'tenhh
        '
        Me.tenhh.DataPropertyName = "tenhh"
        Me.tenhh.HeaderText = "ten_thuoc"
        Me.tenhh.Name = "tenhh"
        Me.tenhh.ReadOnly = True
        '
        'dvt
        '
        Me.dvt.DataPropertyName = "dvt"
        Me.dvt.HeaderText = "don_vi_tinh"
        Me.dvt.Name = "dvt"
        Me.dvt.ReadOnly = True
        '
        'sodangky
        '
        Me.sodangky.DataPropertyName = "sodangky"
        Me.sodangky.HeaderText = "so_dang_ky"
        Me.sodangky.Name = "sodangky"
        Me.sodangky.ReadOnly = True
        '
        'tengoc
        '
        Me.tengoc.DataPropertyName = "tengoc"
        Me.tengoc.HeaderText = "ten_hoat_chat"
        Me.tengoc.Name = "tengoc"
        Me.tengoc.ReadOnly = True
        '
        'hamluong
        '
        Me.hamluong.DataPropertyName = "hamluong"
        Me.hamluong.HeaderText = "ham_luong"
        Me.hamluong.Name = "hamluong"
        Me.hamluong.ReadOnly = True
        '
        'quycachdonggoi
        '
        Me.quycachdonggoi.DataPropertyName = "quycachdonggoi"
        Me.quycachdonggoi.HeaderText = "dong_goi"
        Me.quycachdonggoi.Name = "quycachdonggoi"
        Me.quycachdonggoi.ReadOnly = True
        '
        'nhasanxuat
        '
        Me.nhasanxuat.DataPropertyName = "nhasanxuat"
        Me.nhasanxuat.HeaderText = "hang_san_xuat"
        Me.nhasanxuat.Name = "nhasanxuat"
        Me.nhasanxuat.ReadOnly = True
        '
        'nuocsanxuat
        '
        Me.nuocsanxuat.DataPropertyName = "nuocsanxuat"
        Me.nuocsanxuat.HeaderText = "nuoc_san_xuat"
        Me.nuocsanxuat.Name = "nuocsanxuat"
        Me.nuocsanxuat.ReadOnly = True
        '
        'maqg
        '
        Me.maqg.DataPropertyName = "maduocquocgia"
        Me.maqg.HeaderText = "Mã QG"
        Me.maqg.Name = "maqg"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(6, 583)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 33)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Cập nhật"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(87, 583)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 33)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "Xóa thuốc"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(737, 583)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 33)
        Me.Button3.TabIndex = 1
        Me.Button3.Text = "Thoát"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'chkdaday
        '
        Me.chkdaday.AutoSize = True
        Me.chkdaday.Location = New System.Drawing.Point(6, 51)
        Me.chkdaday.Name = "chkdaday"
        Me.chkdaday.Size = New System.Drawing.Size(211, 17)
        Me.chkdaday.TabIndex = 2
        Me.chkdaday.Text = "Danh sách thuốc có mã dược quốc gia"
        Me.chkdaday.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(23, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Url:"
        '
        'txturl
        '
        Me.txturl.Location = New System.Drawing.Point(29, 9)
        Me.txturl.Name = "txturl"
        Me.txturl.Size = New System.Drawing.Size(160, 20)
        Me.txturl.TabIndex = 4
        Me.txturl.Text = "https://duocquocgia.com.vn/"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(347, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "User Name:"
        '
        'txtuser
        '
        Me.txtuser.Location = New System.Drawing.Point(416, 10)
        Me.txtuser.Name = "txtuser"
        Me.txtuser.Size = New System.Drawing.Size(122, 20)
        Me.txtuser.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(548, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(56, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Password:"
        '
        'txtpass
        '
        Me.txtpass.Location = New System.Drawing.Point(608, 11)
        Me.txtpass.Name = "txtpass"
        Me.txtpass.Size = New System.Drawing.Size(122, 20)
        Me.txtpass.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(191, 13)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(24, 13)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "ID :"
        '
        'txtid
        '
        Me.txtid.Location = New System.Drawing.Point(221, 9)
        Me.txtid.Name = "txtid"
        Me.txtid.Size = New System.Drawing.Size(122, 20)
        Me.txtid.TabIndex = 6
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(736, 9)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(76, 24)
        Me.Button4.TabIndex = 7
        Me.Button4.Text = "Kết nối cổng"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'PalConnect
        '
        Me.PalConnect.Controls.Add(Me.Label1)
        Me.PalConnect.Controls.Add(Me.Button4)
        Me.PalConnect.Controls.Add(Me.txturl)
        Me.PalConnect.Controls.Add(Me.txtpass)
        Me.PalConnect.Controls.Add(Me.Label2)
        Me.PalConnect.Controls.Add(Me.Label3)
        Me.PalConnect.Controls.Add(Me.txtuser)
        Me.PalConnect.Controls.Add(Me.txtid)
        Me.PalConnect.Controls.Add(Me.Label4)
        Me.PalConnect.Location = New System.Drawing.Point(1, 1)
        Me.PalConnect.Name = "PalConnect"
        Me.PalConnect.Size = New System.Drawing.Size(818, 37)
        Me.PalConnect.TabIndex = 8
        '
        'cboloaidichvu
        '
        Me.cboloaidichvu.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cboloaidichvu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboloaidichvu.FormattingEnabled = True
        Me.cboloaidichvu.Location = New System.Drawing.Point(471, 51)
        Me.cboloaidichvu.Name = "cboloaidichvu"
        Me.cboloaidichvu.Size = New System.Drawing.Size(341, 21)
        Me.cboloaidichvu.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(396, 55)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(68, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Loại dịch vụ:"
        '
        'XuatDanhMuc
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(820, 620)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.cboloaidichvu)
        Me.Controls.Add(Me.PalConnect)
        Me.Controls.Add(Me.chkdaday)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.dtg)
        Me.Name = "XuatDanhMuc"
        Me.Text = "Xuất danh mục"
        CType(Me.dtg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PalConnect.ResumeLayout(False)
        Me.PalConnect.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dtg As System.Windows.Forms.DataGridView
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents chkdaday As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txturl As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtuser As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtpass As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtid As System.Windows.Forms.TextBox
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents PalConnect As System.Windows.Forms.Panel
    Friend WithEvents mahh As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents chon As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents tt As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents ma_thuoc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents tenhh As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dvt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents sodangky As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents tengoc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents hamluong As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents quycachdonggoi As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nhasanxuat As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nuocsanxuat As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents maqg As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cboloaidichvu As ComboBox
    Friend WithEvents Label5 As Label
End Class
