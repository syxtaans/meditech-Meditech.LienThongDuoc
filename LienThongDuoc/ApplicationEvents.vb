Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Namespace My
    Partial Friend Class MyApplication
        Sub UpdateData()
            Dim fcOld = System.Threading.Thread.CurrentThread.CurrentCulture
            Dim fc As New System.Globalization.CultureInfo("en-NZ", True)
            fc.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy"
            fc.DateTimeFormat.ShortTimePattern = "HH:mm:ss"
            fc.DateTimeFormat.AMDesignator = "SA"
            fc.DateTimeFormat.PMDesignator = "CH"
            System.Threading.Thread.CurrentThread.CurrentCulture = fc
            System.Threading.Thread.CurrentThread.CurrentUICulture = fc
        End Sub


        Private Sub MyApplication_Startup(sender As Object, e As ApplicationServices.StartupEventArgs) Handles Me.Startup
            UpdateData()
            Dim mConfig As String = ""
labKetNoi:
            If IO.File.Exists(My.Application.Info.DirectoryPath & "\connect.txt") Then
                mConfig = (My.Application.Info.DirectoryPath & "\connect.txt").Replace("\\", "\")
                Dim sr As StreamReader = New StreamReader(mConfig)
                Dim line As String = sr.ReadLine()
                sr.Dispose()
                If line Is Nothing Then Return
                Dim chuoi As String() = GiaiMa(line).Split({"|"}, StringSplitOptions.RemoveEmptyEntries)

                For Each item In chuoi
                    Dim i As String() = item.Split({":"}, StringSplitOptions.RemoveEmptyEntries)

                    Select Case i(0)
                        Case "Server"
                            mData.Server = i(1)
                        Case "UserDB"
                            mData.UserID = i(1)
                        Case "PassDB"
                            mData.Password = i(1)
                        Case "Database"
                            mData.DataSource = i(1)
                        Case Else
                    End Select
                Next
                bConnected = True
            Else
                Dim frm As New frmConnectDB()
                frm.StartPosition = FormStartPosition.CenterScreen
                If frm.ShowDialog() = DialogResult.OK Then
                    frm.Close()
                    frm.Dispose()
                    GoTo labKetNoi
                End If

                Return
            End If
        End Sub
    End Class


End Namespace