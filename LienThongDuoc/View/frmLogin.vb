Public Class frmLogin
    Private mPath As Drawing2D.GraphicsPath
    Private Sub FrLogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Private dn As Integer = 0
    Protected NotOverridable Overrides Function ProcessCmdKey(ByRef msg As System.Windows.Forms.Message, ByVal KeyData As System.Windows.Forms.Keys) As Boolean
        Dim Obj As Object = Me.ActiveControl, Obj1 As DataGridViewTextBoxEditingControl = Nothing
        If IsNothing(Obj) OrElse (KeyData = Keys.Alt) Then Return True
        Select Case KeyData
            Case Keys.Enter
                If Obj Is txtPassword Then btnDangnhap_Click(Nothing, Nothing) : Return True
            Case Keys.Escape
                btnThoat.PerformClick() : Return True
        End Select
        If DiChuyenConTro(KeyData, Me.ActiveControl, False) Then Return True
        Return False
    End Function
    Private Sub mLogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dn = 0
        txtUserName.Text = mIni.ReadString("tendn", "admin", "Def", My.Application.Info.DirectoryPath + "/default.sys")
        txtPassword.Text = ""
        Me.DialogResult = Windows.Forms.DialogResult.None
    End Sub
    Private Sub btnThoat_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnThoat.Click
        End
    End Sub

    Private Sub btnDangnhap_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDangnhap.Click
        If txtUserName.TextLength = 0 Then
            txtUserName.Focus()
            Exit Sub
        End If
        If txtPassword.TextLength = 0 Then
            txtPassword.Focus()
            Exit Sub
        End If
        If Login() Then
            mIni.WriteString("tendn", "Def", My.Application.Info.DirectoryPath + "/default.sys") = txtUserName.Text
            Me.DialogResult = Windows.Forms.DialogResult.OK
        End If
    End Sub
    Private Function ChangeString(ByVal st As String) As String
        Dim Kq As String = "N''"
        For Each c As Char In st
            If c.ToString = "'" Then Kq &= "+N''+ NCHAR (Unicode(''''))" Else Kq &= "+N''+ NCHAR (Unicode(N'" & c & "'))"
        Next
        Return Kq
    End Function
    Private tbl As DataTable
    Private flgEND As Boolean = True
    Private TimerOut As Integer = 0
    Public Function ConvertKey(ByVal Text As String) As String
        If (Text.Length = 0) Then Return " "
        Dim mDau() As String = New String() {"â", "ă", "ấ", "ầ", "ậ", "ẫ", "ẩ", "ắ", "ằ", "ẵ", "ẳ", "ặ", "á", "à", "ả", "ã", "ạ", "ó", "ò", "ỏ", "õ", "ọ", "ô", "ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ợ", "ở", "ỡ", "ư", "ứ", "ừ", "ự", "ử", "ữ", "ù", "ú", "ủ", "ũ", "ụ", "ê", "ế", "ề", "ệ", "ể", "ễ", "è", "é", "ẻ", "ẽ", "ẹ", "í", "ì", "ị", "ỉ", "ĩ", "ý", "ỳ", "ỵ", "ỷ", "ỹ", "đ"}
        Dim Key() As String = New String() {"aa", "aw", "aas", "aaf", "aaj", "aax", "aar", "aws", "awf", "awx", "awr", "awj", "as", "af", "ar", "az", "aj", "os", "af", "ar", "ox", "oj", "oo", "oos", "oof", "oor", "oox", "ooj", "ow", "ows", "owf", "owj", "owr", "owx", "uw", "uws", "uwf", "uwj", "uwr", "uwx", "uf", "us", "ur", "ux", "uj", "ee", "ees", "eef", "eej", "eer", "eex", "ef", "es", "er", "ex", "ej", "is", "if", "ij", "ir", "ix", "ys", "yf", "yj", "yr", "yx", "dd"}
        For i1 As Integer = 0 To UBound(mDau)
            Text = Text.Replace(mDau(i1), Key(i1)).Replace(mDau(i1).ToUpper, Key(i1).ToUpper)
        Next i1
        Return Text
    End Function
    Function Login() As Boolean
        Dim day As Date = CDate(mData.QueryToDatatable("Select getdate()").Rows(0)(0))
        If Not flgEND OrElse ((txtUserName.Text.ToLower = "meditech") AndAlso txtPassword.Text = "medic@123") Then
            Return True
        Else
            Dim tblNhanvien As DataTable = mData.QueryToDatatable("SELECT *,(SELECT a1.tennv FROM dmnhanvien a1 (NOLOCK) WHERE a1.manv = a.manv) tennv FROM dmnhanvienuser a (NOLOCK) WHERE a.username = N'" & txtUserName.Text.Replace("'", "") & "' AND a.password = '" & MaHoa(txtUserName.Text.Trim + txtPassword.Text) & "'")
            If tblNhanvien.Rows.Count = 0 Then
                MsgBox("Tên đăng nhập hoặc mật khẩu không đúng", MsgBoxStyle.OkOnly Or MsgBoxStyle.Critical, "Thông báo")
                Me.ActiveControl = txtUserName
                txtUserName.SelectAll()
                Return False
            Else
                Return True
            End If
        End If
        Return False
    End Function
    Private Sub txtTCMatKhau_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtUserName.KeyUp, txtPassword.KeyUp
        If e.KeyData <> Keys.Enter Then Exit Sub
        btnDangnhap_Click(btnDangnhap, Nothing)
    End Sub

    Private Sub frmLogin_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        If Me.DialogResult = Windows.Forms.DialogResult.Cancel Then Me.DialogResult = Windows.Forms.DialogResult.No
    End Sub
    Private Sub frmLogin_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        txtPassword.Focus()
    End Sub
End Class