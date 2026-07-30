<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSetting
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
        Me.pal_Setting = New System.Windows.Forms.Panel()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dtgti = New System.Windows.Forms.DataGridView()
        Me.col = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.rtbSqlView = New System.Windows.Forms.RichTextBox()
        Me.rtbSqlSend = New System.Windows.Forms.RichTextBox()
        Me.dtgSetting = New System.Windows.Forms.DataGridView()
        Me.Loaiphieu = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.noisd = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Key = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.bangdl = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.columnUP = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.service = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.user = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pass = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dtgTLDonthuoc = New System.Windows.Forms.DataGridView()
        Me.fieldName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cotgtri = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pal_Setting.SuspendLayout()
        CType(Me.dtgti, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgSetting, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgTLDonthuoc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pal_Setting
        '
        Me.pal_Setting.BackColor = System.Drawing.SystemColors.Control
        Me.pal_Setting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pal_Setting.Controls.Add(Me.Button3)
        Me.pal_Setting.Controls.Add(Me.Button2)
        Me.pal_Setting.Controls.Add(Me.Button1)
        Me.pal_Setting.Controls.Add(Me.Label6)
        Me.pal_Setting.Controls.Add(Me.dtgti)
        Me.pal_Setting.Controls.Add(Me.PictureBox3)
        Me.pal_Setting.Controls.Add(Me.PictureBox2)
        Me.pal_Setting.Controls.Add(Me.Label5)
        Me.pal_Setting.Controls.Add(Me.btnExit)
        Me.pal_Setting.Controls.Add(Me.Label10)
        Me.pal_Setting.Controls.Add(Me.Label3)
        Me.pal_Setting.Controls.Add(Me.Label4)
        Me.pal_Setting.Controls.Add(Me.Label9)
        Me.pal_Setting.Controls.Add(Me.rtbSqlView)
        Me.pal_Setting.Controls.Add(Me.rtbSqlSend)
        Me.pal_Setting.Controls.Add(Me.dtgSetting)
        Me.pal_Setting.Controls.Add(Me.Label8)
        Me.pal_Setting.Controls.Add(Me.dtgTLDonthuoc)
        Me.pal_Setting.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pal_Setting.Location = New System.Drawing.Point(0, 0)
        Me.pal_Setting.Name = "pal_Setting"
        Me.pal_Setting.Size = New System.Drawing.Size(939, 576)
        Me.pal_Setting.TabIndex = 5
        '
        'Button3
        '
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Location = New System.Drawing.Point(247, 544)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(109, 27)
        Me.Button3.TabIndex = 24
        Me.Button3.Text = "Xuất file cấu hình"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Location = New System.Drawing.Point(101, 543)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(142, 27)
        Me.Button2.TabIndex = 23
        Me.Button2.Text = "Nạp file cấu hình đã có"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Location = New System.Drawing.Point(3, 543)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(95, 27)
        Me.Button1.TabIndex = 22
        Me.Button1.Text = "Xóa thiết lập"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(134, 370)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(100, 13)
        Me.Label6.TabIndex = 21
        Me.Label6.Text = "Tham số (phiếu {0})"
        '
        'dtgti
        '
        Me.dtgti.AllowUserToAddRows = False
        Me.dtgti.AllowUserToDeleteRows = False
        Me.dtgti.AllowUserToResizeColumns = False
        Me.dtgti.AllowUserToResizeRows = False
        Me.dtgti.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dtgti.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dtgti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtgti.ColumnHeadersVisible = False
        Me.dtgti.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col})
        Me.dtgti.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtgti.Location = New System.Drawing.Point(774, 244)
        Me.dtgti.Name = "dtgti"
        Me.dtgti.RowHeadersVisible = False
        Me.dtgti.Size = New System.Drawing.Size(156, 260)
        Me.dtgti.TabIndex = 18
        Me.dtgti.Visible = False
        '
        'col
        '
        Me.col.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.col.DataPropertyName = "col"
        Me.col.HeaderText = "col"
        Me.col.Name = "col"
        '
        'PictureBox3
        '
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.PictureBox3.Location = New System.Drawing.Point(-1, 365)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(23, 22)
        Me.PictureBox3.TabIndex = 16
        Me.PictureBox3.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.PictureBox2.Location = New System.Drawing.Point(2, 187)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(23, 22)
        Me.PictureBox2.TabIndex = 16
        Me.PictureBox2.TabStop = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(6, 6)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(118, 13)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "Đăng ký dược quốc gia"
        '
        'btnExit
        '
        Me.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnExit.Location = New System.Drawing.Point(850, 544)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(82, 27)
        Me.btnExit.TabIndex = 12
        Me.btnExit.Text = "Thoát"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(523, 189)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(49, 13)
        Me.Label10.TabIndex = 11
        Me.Label10.Text = "Cấu hình"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(134, 192)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(250, 13)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "Tham số (Trạng thái {0},Từ ngày {1}, Đến ngày {2})"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(23, 192)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(48, 13)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Sql View"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(19, 369)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(50, 13)
        Me.Label9.TabIndex = 11
        Me.Label9.Text = "Sql Send"
        '
        'rtbSqlView
        '
        Me.rtbSqlView.Location = New System.Drawing.Point(2, 212)
        Me.rtbSqlView.Name = "rtbSqlView"
        Me.rtbSqlView.Size = New System.Drawing.Size(516, 150)
        Me.rtbSqlView.TabIndex = 10
        Me.rtbSqlView.Text = ""
        '
        'rtbSqlSend
        '
        Me.rtbSqlSend.Location = New System.Drawing.Point(3, 390)
        Me.rtbSqlSend.Name = "rtbSqlSend"
        Me.rtbSqlSend.Size = New System.Drawing.Size(516, 150)
        Me.rtbSqlSend.TabIndex = 10
        Me.rtbSqlSend.Text = ""
        '
        'dtgSetting
        '
        Me.dtgSetting.AllowUserToDeleteRows = False
        Me.dtgSetting.AllowUserToResizeColumns = False
        Me.dtgSetting.AllowUserToResizeRows = False
        Me.dtgSetting.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dtgSetting.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dtgSetting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dtgSetting.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Loaiphieu, Me.noisd, Me.Key, Me.bangdl, Me.columnUP, Me.service, Me.user, Me.pass, Me.ID})
        Me.dtgSetting.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtgSetting.EnableHeadersVisualStyles = False
        Me.dtgSetting.Location = New System.Drawing.Point(0, 31)
        Me.dtgSetting.Name = "dtgSetting"
        Me.dtgSetting.RowHeadersVisible = False
        Me.dtgSetting.Size = New System.Drawing.Size(932, 155)
        Me.dtgSetting.TabIndex = 9
        '
        'Loaiphieu
        '
        Me.Loaiphieu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Loaiphieu.DataPropertyName = "Loaiphieu"
        Me.Loaiphieu.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.Loaiphieu.HeaderText = "Loại phiếu"
        Me.Loaiphieu.Name = "Loaiphieu"
        '
        'noisd
        '
        Me.noisd.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.noisd.DataPropertyName = "noisd"
        Me.noisd.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.noisd.HeaderText = "Nơi sử dụng"
        Me.noisd.Name = "noisd"
        '
        'Key
        '
        Me.Key.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Key.DataPropertyName = "keyColumn"
        Me.Key.HeaderText = "Số phiếu"
        Me.Key.Name = "Key"
        '
        'bangdl
        '
        Me.bangdl.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.bangdl.DataPropertyName = "TableUpdate"
        Me.bangdl.HeaderText = "Bảng DL"
        Me.bangdl.Name = "bangdl"
        '
        'columnUP
        '
        Me.columnUP.DataPropertyName = "columnUpdate"
        Me.columnUP.HeaderText = "Cột CN"
        Me.columnUP.Name = "columnUP"
        Me.columnUP.ToolTipText = "Cột lưu mã quốc gia"
        '
        'service
        '
        Me.service.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.service.DataPropertyName = "url"
        Me.service.HeaderText = "Url"
        Me.service.Name = "service"
        '
        'user
        '
        Me.user.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.user.DataPropertyName = "usID"
        Me.user.HeaderText = "User"
        Me.user.Name = "user"
        '
        'pass
        '
        Me.pass.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.pass.DataPropertyName = "pass"
        Me.pass.HeaderText = "Password"
        Me.pass.Name = "pass"
        '
        'ID
        '
        Me.ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.ID.DataPropertyName = "IDV"
        Me.ID.HeaderText = "ID"
        Me.ID.Name = "ID"
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.Color.DimGray
        Me.Label8.Location = New System.Drawing.Point(-13, 27)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(961, 1)
        Me.Label8.TabIndex = 7
        '
        'dtgTLDonthuoc
        '
        Me.dtgTLDonthuoc.AllowUserToAddRows = False
        Me.dtgTLDonthuoc.AllowUserToDeleteRows = False
        Me.dtgTLDonthuoc.AllowUserToResizeColumns = False
        Me.dtgTLDonthuoc.AllowUserToResizeRows = False
        Me.dtgTLDonthuoc.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dtgTLDonthuoc.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dtgTLDonthuoc.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.[Single]
        Me.dtgTLDonthuoc.ColumnHeadersHeight = 25
        Me.dtgTLDonthuoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dtgTLDonthuoc.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.fieldName, Me.cotgtri})
        Me.dtgTLDonthuoc.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtgTLDonthuoc.EnableHeadersVisualStyles = False
        Me.dtgTLDonthuoc.Location = New System.Drawing.Point(525, 208)
        Me.dtgTLDonthuoc.Name = "dtgTLDonthuoc"
        Me.dtgTLDonthuoc.RowHeadersVisible = False
        Me.dtgTLDonthuoc.Size = New System.Drawing.Size(407, 332)
        Me.dtgTLDonthuoc.TabIndex = 0
        '
        'fieldName
        '
        Me.fieldName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.fieldName.DataPropertyName = "Key_Value"
        Me.fieldName.HeaderText = "Cột QG"
        Me.fieldName.Name = "fieldName"
        Me.fieldName.ReadOnly = True
        Me.fieldName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic
        Me.fieldName.Width = 250
        '
        'cotgtri
        '
        Me.cotgtri.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.cotgtri.DataPropertyName = "Column_Value"
        Me.cotgtri.HeaderText = "Dữ liệu"
        Me.cotgtri.Name = "cotgtri"
        Me.cotgtri.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.cotgtri.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'UI_Setting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(939, 576)
        Me.Controls.Add(Me.pal_Setting)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "UI_Setting"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "UI_Setting"
        Me.pal_Setting.ResumeLayout(False)
        Me.pal_Setting.PerformLayout()
        CType(Me.dtgti, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgSetting, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgTLDonthuoc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pal_Setting As System.Windows.Forms.Panel
    Friend WithEvents dtgti As System.Windows.Forms.DataGridView
    Friend WithEvents col As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents rtbSqlView As System.Windows.Forms.RichTextBox
    Friend WithEvents rtbSqlSend As System.Windows.Forms.RichTextBox
    Friend WithEvents dtgSetting As System.Windows.Forms.DataGridView
    Friend WithEvents Loaiphieu As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents noisd As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents Key As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents bangdl As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents columnUP As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents service As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents user As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pass As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents dtgTLDonthuoc As System.Windows.Forms.DataGridView
    Friend WithEvents fieldName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents cotgtri As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
End Class
