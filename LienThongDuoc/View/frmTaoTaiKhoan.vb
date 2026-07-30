Public Class frmTaoTaiKhoan
    Dim _dtDSNhanVien As DataTable
    Private Sub frmTaoTaiKhoan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _dtDSNhanVien = mData.QueryToDatatable("SELECT * FROM tb_dmnhanvien a")
        dgvDS.DataSource = _dtDSNhanVien
    End Sub
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape Then
            btnThoat.PerformClick()
            Return True
        ElseIf keyData = Keys.Enter Then
            If ActiveControl Is txtloc Then
                If Not String.IsNullOrEmpty(txtloc.Text) Then
                    _dtDSNhanVien.DefaultView.RowFilter = "tennv LIKE '%" & txtloc.Text & "%'"
                Else
                    _dtDSNhanVien.DefaultView.RowFilter = ""
                End If
                Return True
            End If
        End If
        If DiChuyenConTro(keyData, Me.ActiveControl, False) Then Return True
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnLuu.Click
        If dgvDS.CurrentRow IsNot Nothing AndAlso dgvDS.CurrentRow.DataBoundItem IsNot Nothing Then
            Dim dr As DataRow = (DirectCast(dgvDS.CurrentRow.DataBoundItem, DataRowView)).Row
            If String.IsNullOrEmpty(txtUserName.Text) Then
                MessageBox.Show("Tên đăng nhập không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtUserName.Focus()
                Exit Sub
            End If
            If String.IsNullOrEmpty(txtPassword.Text) Then
                MessageBox.Show("Mật khẩu không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPassword.Focus()
                Exit Sub
            End If
            If (dr IsNot Nothing) Then
                dr("username") = txtUserName.Text
                dr("password") = MaHoa(txtUserName.Text.Trim + txtPassword.Text)
                Dim sMsg As String = ""
                mData.StoredUpdateDatarow(dr, "[sptaotaikhoantoolqg]", sMsg)
                If Not String.IsNullOrEmpty(sMsg) Then
                    MessageBox.Show("Có lỗi xảy ra!" & vbNewLine & sMsg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Close()
    End Sub
End Class