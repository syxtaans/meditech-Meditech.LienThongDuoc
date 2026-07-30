Public Class frmInput
    Public Shared Function ShowInputBox(tilte As String, Caption As String, sorce As DataTable, valueMember As String, DisplayMember As String) As String
        Dim dlg As New frmInput()
        dlg.Text = tilte
        dlg.Label1.Text = Caption
        dlg.ComboBox1.DataSource = sorce
        dlg.ComboBox1.ValueMember = valueMember
        dlg.ComboBox1.DisplayMember = DisplayMember
        If dlg.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Return dlg.ComboBox1.SelectedValue
        Else
            Return "OFO"
        End If
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub
End Class