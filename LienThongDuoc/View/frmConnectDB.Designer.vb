<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConnectDB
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
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.btnLuu = New System.Windows.Forms.Button()
        Me.panbtn = New System.Windows.Forms.Panel()
        Me.lblMatkhau = New System.Windows.Forms.Label()
        Me.lblTendangnhap = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.txtServername = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cboDBName = New System.Windows.Forms.ComboBox()
        Me.btnLoadListDB = New System.Windows.Forms.Button()
        Me.txtUserlogin = New System.Windows.Forms.TextBox()
        Me.panbtn.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnThoat
        '
        Me.btnThoat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnThoat.Location = New System.Drawing.Point(376, 0)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(75, 30)
        Me.btnThoat.TabIndex = 1
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = True
        '
        'btnLuu
        '
        Me.btnLuu.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLuu.Location = New System.Drawing.Point(295, 0)
        Me.btnLuu.Name = "btnLuu"
        Me.btnLuu.Size = New System.Drawing.Size(75, 30)
        Me.btnLuu.TabIndex = 0
        Me.btnLuu.Text = "Lưu"
        Me.btnLuu.UseVisualStyleBackColor = True
        '
        'panbtn
        '
        Me.panbtn.Controls.Add(Me.btnThoat)
        Me.panbtn.Controls.Add(Me.btnLuu)
        Me.panbtn.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.panbtn.Location = New System.Drawing.Point(0, 240)
        Me.panbtn.Name = "panbtn"
        Me.panbtn.Size = New System.Drawing.Size(453, 30)
        Me.panbtn.TabIndex = 3
        '
        'lblMatkhau
        '
        Me.lblMatkhau.AutoSize = True
        Me.lblMatkhau.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMatkhau.Location = New System.Drawing.Point(48, 183)
        Me.lblMatkhau.Name = "lblMatkhau"
        Me.lblMatkhau.Size = New System.Drawing.Size(63, 16)
        Me.lblMatkhau.TabIndex = 6
        Me.lblMatkhau.Text = "DB name"
        '
        'lblTendangnhap
        '
        Me.lblTendangnhap.AutoSize = True
        Me.lblTendangnhap.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTendangnhap.Location = New System.Drawing.Point(48, 69)
        Me.lblTendangnhap.Name = "lblTendangnhap"
        Me.lblTendangnhap.Size = New System.Drawing.Size(75, 16)
        Me.lblTendangnhap.TabIndex = 7
        Me.lblTendangnhap.Text = "User Login:"
        '
        'txtPassword
        '
        Me.txtPassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.Location = New System.Drawing.Point(139, 121)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(229, 22)
        Me.txtPassword.TabIndex = 2
        '
        'txtServername
        '
        Me.txtServername.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtServername.Location = New System.Drawing.Point(139, 16)
        Me.txtServername.Name = "txtServername"
        Me.txtServername.Size = New System.Drawing.Size(229, 22)
        Me.txtServername.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(48, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(87, 16)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Server name:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(48, 124)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 16)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Password:"
        '
        'cboDBName
        '
        Me.cboDBName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDBName.FormattingEnabled = True
        Me.cboDBName.Location = New System.Drawing.Point(139, 177)
        Me.cboDBName.Name = "cboDBName"
        Me.cboDBName.Size = New System.Drawing.Size(229, 21)
        Me.cboDBName.TabIndex = 3
        '
        'btnLoadListDB
        '
        Me.btnLoadListDB.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLoadListDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLoadListDB.Location = New System.Drawing.Point(374, 171)
        Me.btnLoadListDB.Name = "btnLoadListDB"
        Me.btnLoadListDB.Size = New System.Drawing.Size(52, 30)
        Me.btnLoadListDB.TabIndex = 4
        Me.btnLoadListDB.TabStop = False
        Me.btnLoadListDB.Text = "Nạp"
        Me.btnLoadListDB.UseVisualStyleBackColor = True
        '
        'txtUserlogin
        '
        Me.txtUserlogin.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserlogin.Location = New System.Drawing.Point(139, 66)
        Me.txtUserlogin.Name = "txtUserlogin"
        Me.txtUserlogin.Size = New System.Drawing.Size(229, 22)
        Me.txtUserlogin.TabIndex = 1
        '
        'frmConnectDB
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(453, 270)
        Me.Controls.Add(Me.txtUserlogin)
        Me.Controls.Add(Me.btnLoadListDB)
        Me.Controls.Add(Me.cboDBName)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblMatkhau)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtServername)
        Me.Controls.Add(Me.lblTendangnhap)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.panbtn)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmConnectDB"
        Me.Text = "Thiết lập kết nối CSDL"
        Me.panbtn.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnThoat As Button
    Friend WithEvents btnLuu As Button
    Friend WithEvents panbtn As Panel
    Friend WithEvents lblMatkhau As Label
    Friend WithEvents lblTendangnhap As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtServername As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cboDBName As ComboBox
    Friend WithEvents btnLoadListDB As Button
    Friend WithEvents txtUserlogin As TextBox
End Class
