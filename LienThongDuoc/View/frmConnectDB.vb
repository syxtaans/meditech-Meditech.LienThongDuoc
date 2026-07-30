Imports System.Data.SqlClient
Imports System.IO
Imports System.Text

Public Class frmConnectDB
    Private cn As ConnectData
    Private sServerName As String
    Private sUserDB As String
    Private sPassword As String
    Private pathConn As String = Environment.CurrentDirectory + $"\connect.txt"
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub

    Private Sub btnLoadListDB_Click(sender As Object, e As EventArgs) Handles btnLoadListDB.Click
        Me.Cursor = Cursors.WaitCursor
        sServerName = txtServername.Text
        sUserDB = txtUserlogin.Text
        sPassword = txtPassword.Text
        Dim dtDB = GetAllDB(sServerName, sUserDB, sPassword)
        If Not dtDB Is Nothing Then
            cboDBName.DisplayMember = "name"
            cboDBName.ValueMember = "name"
            cboDBName.DataSource = dtDB.Copy
        Else

        End If
        Me.Cursor = Cursors.Default
    End Sub

    Private Function GetAllDB(ServerDB As String, UserDB As String, PassDB As String) As DataTable
        Try
            Dim cn As SqlConnection = New SqlConnection("Server=" + ServerDB + ";User Id=" + UserDB + ";Password=" + PassDB + ";")
            cn.Open()
            Dim da As SqlDataAdapter = New SqlDataAdapter("SELECT name FROM sys.databases WHERE name NOT IN ('master','tempdb','model','msdb','ReportServer','ReportServerTempDB')", cn)
            Dim ds As DataSet = New DataSet
            da.Fill(ds)
            If (ds Is Nothing) Then
                Return Nothing
            End If
            Return ds.Tables(0)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
        Return Nothing
    End Function

    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnLuu.Click
        Me.Cursor = Cursors.WaitCursor
        If Not String.IsNullOrEmpty(sServerName) And Not String.IsNullOrEmpty(sUserDB) And Not String.IsNullOrEmpty(sPassword) And Not cboDBName.SelectedValue Is Nothing Then
            If File.Exists(pathConn) Then
                File.Delete(pathConn)
            End If

            Try
                Dim wFile As System.IO.FileStream
                Dim byteData() As Byte
                byteData = Encoding.ASCII.GetBytes(MaHoa($"Server:{sServerName}|UserDB:{sUserDB}|PassDB:{sPassword}|Database:{cboDBName.SelectedValue}"))
                wFile = New FileStream(pathConn, FileMode.Append)
                wFile.Write(byteData, 0, byteData.Length)
                wFile.Close()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
        End If
        Me.Cursor = Cursors.Default
        MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        DialogResult = DialogResult.OK
    End Sub
End Class