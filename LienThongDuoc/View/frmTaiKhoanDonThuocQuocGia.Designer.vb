<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTaiKhoanDonThuocQuocGia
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
        panbtn = New Panel()
        btnLuu = New Button()
        txtloc = New TextBox()
        btnThoat = New Button()
        panmain = New Panel()
        lblMatkhau = New Label()
        lblTendangnhap = New Label()
        txtUserName = New TextBox()
        txtPassword = New TextBox()
        dgvDS = New DataGridView()
        dgvcmanv = New DataGridViewTextBoxColumn()
        dgvctennv = New DataGridViewTextBoxColumn()
        dgvcmakcb = New DataGridViewTextBoxColumn()
        panbtn.SuspendLayout()
        panmain.SuspendLayout()
        CType(dgvDS, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' panbtn
        ' 
        panbtn.Controls.Add(btnLuu)
        panbtn.Controls.Add(txtloc)
        panbtn.Controls.Add(btnThoat)
        panbtn.Dock = DockStyle.Bottom
        panbtn.Location = New Point(0, 382)
        panbtn.Name = "panbtn"
        panbtn.Size = New Size(719, 30)
        panbtn.TabIndex = 0
        ' 
        ' btnLuu
        ' 
        btnLuu.FlatStyle = FlatStyle.Flat
        btnLuu.ForeColor = Color.Green
        btnLuu.Location = New Point(534, -1)
        btnLuu.Margin = New Padding(4, 3, 4, 3)
        btnLuu.Name = "btnLuu"
        btnLuu.Size = New Size(88, 30)
        btnLuu.TabIndex = 4
        btnLuu.TabStop = False
        btnLuu.Text = "Lưu"
        btnLuu.UseVisualStyleBackColor = True
        ' 
        ' txtloc
        ' 
        txtloc.Location = New Point(4, 4)
        txtloc.Margin = New Padding(4, 3, 4, 3)
        txtloc.Name = "txtloc"
        txtloc.Size = New Size(427, 23)
        txtloc.TabIndex = 1
        txtloc.TabStop = False
        ' 
        ' btnThoat
        ' 
        btnThoat.FlatStyle = FlatStyle.Flat
        btnThoat.ForeColor = Color.Red
        btnThoat.Location = New Point(627, -1)
        btnThoat.Margin = New Padding(4, 3, 4, 3)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(88, 30)
        btnThoat.TabIndex = 4
        btnThoat.TabStop = False
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' panmain
        ' 
        panmain.Controls.Add(lblMatkhau)
        panmain.Controls.Add(lblTendangnhap)
        panmain.Controls.Add(txtUserName)
        panmain.Controls.Add(txtPassword)
        panmain.Controls.Add(dgvDS)
        panmain.Dock = DockStyle.Fill
        panmain.Location = New Point(0, 0)
        panmain.Name = "panmain"
        panmain.Size = New Size(719, 382)
        panmain.TabIndex = 1
        ' 
        ' lblMatkhau
        ' 
        lblMatkhau.AutoSize = True
        lblMatkhau.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point)
        lblMatkhau.Location = New Point(435, 43)
        lblMatkhau.Margin = New Padding(4, 0, 4, 0)
        lblMatkhau.Name = "lblMatkhau"
        lblMatkhau.Size = New Size(70, 16)
        lblMatkhau.TabIndex = 5
        lblMatkhau.Text = "Password:"
        ' 
        ' lblTendangnhap
        ' 
        lblTendangnhap.AutoSize = True
        lblTendangnhap.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point)
        lblTendangnhap.Location = New Point(435, 12)
        lblTendangnhap.Margin = New Padding(4, 0, 4, 0)
        lblTendangnhap.Name = "lblTendangnhap"
        lblTendangnhap.Size = New Size(76, 16)
        lblTendangnhap.TabIndex = 6
        lblTendangnhap.Text = "User name:"
        ' 
        ' txtUserName
        ' 
        txtUserName.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point)
        txtUserName.Location = New Point(518, 12)
        txtUserName.Margin = New Padding(4, 3, 4, 3)
        txtUserName.Name = "txtUserName"
        txtUserName.Size = New Size(188, 22)
        txtUserName.TabIndex = 3
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point)
        txtPassword.Location = New Point(518, 42)
        txtPassword.Margin = New Padding(4, 3, 4, 3)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(188, 22)
        txtPassword.TabIndex = 4
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' dgvDS
        ' 
        dgvDS.AllowUserToAddRows = False
        dgvDS.AllowUserToDeleteRows = False
        dgvDS.AllowUserToResizeRows = False
        dgvDS.BackgroundColor = Color.WhiteSmoke
        dgvDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDS.Columns.AddRange(New DataGridViewColumn() {dgvcmanv, dgvctennv, dgvcmakcb})
        dgvDS.EditMode = DataGridViewEditMode.EditOnEnter
        dgvDS.Location = New Point(3, 3)
        dgvDS.Margin = New Padding(4, 3, 4, 3)
        dgvDS.Name = "dgvDS"
        dgvDS.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        dgvDS.RowHeadersVisible = False
        dgvDS.Size = New Size(428, 377)
        dgvDS.TabIndex = 2
        ' 
        ' dgvcmanv
        ' 
        dgvcmanv.DataPropertyName = "manv"
        dgvcmanv.Frozen = True
        dgvcmanv.HeaderText = "Mã NV"
        dgvcmanv.Name = "dgvcmanv"
        dgvcmanv.ReadOnly = True
        dgvcmanv.ToolTipText = "Mã nhân viên"
        ' 
        ' dgvctennv
        ' 
        dgvctennv.DataPropertyName = "tennv"
        dgvctennv.Frozen = True
        dgvctennv.HeaderText = "Họ tên"
        dgvctennv.Name = "dgvctennv"
        dgvctennv.ReadOnly = True
        dgvctennv.Width = 200
        ' 
        ' dgvcmakcb
        ' 
        dgvcmakcb.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        dgvcmakcb.DataPropertyName = "tennv"
        dgvcmakcb.HeaderText = "CHHN"
        dgvcmakcb.Name = "dgvcmakcb"
        dgvcmakcb.ReadOnly = True
        dgvcmakcb.Resizable = DataGridViewTriState.True
        dgvcmakcb.SortMode = DataGridViewColumnSortMode.NotSortable
        dgvcmakcb.ToolTipText = "Chứng chỉ hành nghề"
        dgvcmakcb.Width = 120
        ' 
        ' frmTaiKhoanDonThuocQuocGia
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(719, 412)
        Controls.Add(panmain)
        Controls.Add(panbtn)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmTaiKhoanDonThuocQuocGia"
        Text = "Tạo tài khoản"
        panbtn.ResumeLayout(False)
        panbtn.PerformLayout()
        panmain.ResumeLayout(False)
        panmain.PerformLayout()
        CType(dgvDS, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents panbtn As Panel
    Friend WithEvents panmain As Panel
    Friend WithEvents btnLuu As Button
    Friend WithEvents btnThoat As Button
    Friend WithEvents txtloc As TextBox
    Friend WithEvents dgvDS As DataGridView
    Friend WithEvents dgvcmanv As DataGridViewTextBoxColumn
    Friend WithEvents dgvctennv As DataGridViewTextBoxColumn
    Friend WithEvents dgvcmakcb As DataGridViewTextBoxColumn
    Friend WithEvents lblMatkhau As Label
    Friend WithEvents lblTendangnhap As Label
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents txtPassword As TextBox
End Class
