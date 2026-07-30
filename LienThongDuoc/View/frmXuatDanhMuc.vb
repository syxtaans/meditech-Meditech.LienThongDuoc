Public Class frmXuatDanhMuc
    Private MeZCheck As Cls_CheckLTDUOC
    Private bDangLoad_ As Boolean = True
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If (PalConnect.Enabled) Then
            MessageBox.Show("Chưa thiết lập kết nối, hãy bấm Kết nối cổng!")
            Return
        End If
        Dim p = (From r As DataGridViewRow In dtg.Rows Where CBool(r.Cells(chon.Name).Value) Select r).ToArray
        For Each rs As DataGridViewRow In p
            Dim m As New ThuocInfor
            m.ma_co_so = txtid.Text
            m.ma_thuoc = rs.Cells(ma_thuoc.Name).Value
            m.ten_thuoc = rs.Cells(tenhh.Name).Value
            m.so_dang_ky = rs.Cells(sodangky.Name).Value
            m.ten_hoat_chat = rs.Cells(tengoc.Name).Value.ToString
            m.ham_luong = rs.Cells(hamluong.Name).Value.ToString
            m.dong_goi = rs.Cells(quycachdonggoi.Name).Value.ToString
            m.hang_san_xuat = rs.Cells(nhasanxuat.Name).Value.ToString
            m.nuoc_san_xuat = rs.Cells(nuocsanxuat.Name).Value.ToString
            m.don_vi_tinh = rs.Cells(dvt.Name).Value.ToString
            Dim mSg = IIf(chkdaday.Checked, MeZCheck.Sua_Danh_Muc(m), MeZCheck.Them_Danh_Muc(m))
            If mSg.Value <> "" Then
                If Not mSg.Value.ToString.Contains("message") Then
                    mData.QueryExecute("Update tb_dmthuocvattu Set maduocquocgia=N'" & mSg.Value & "' Where mahh='" & rs.Cells(mahh.Name).Value & "'")
                End If

                If IO.File.Exists("FileDM.txt") Then
                    IO.File.AppendAllText("FileDM.txt", vbNewLine & mSg.Data & "(" & rs.Cells(mahh.Name).Value & ")")
                Else
                    IO.File.WriteAllText("FileDM.txt", vbNewLine & mSg.Data & "(" & rs.Cells(mahh.Name).Value & ")")
                End If

                rs.Cells(maqg.Name).Value = mSg.Value
                rs.Cells(tt.Name).Value = SystemIcons.Information.ToBitmap
            Else
                rs.Tag = mSg.Msg
                rs.Cells(tt.Name).Value = SystemIcons.Error.ToBitmap
            End If
        Next
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub
    Private Sub XuatDanhMuc_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub chkdaday_CheckedChanged(sender As Object, e As EventArgs) Handles chkdaday.CheckedChanged, cboloaidichvu.SelectedIndexChanged
        dtg.AutoGenerateColumns = False
        If chkdaday.Checked Then
            Dim sSql As String = <pre>
SELECT	a.mahh
		,a.maduocquocgia
		,a.maview mahh1
		,a.tenhh
		,c.tenhoatchat tengoc
		,b.tendonvitinh dvt
		,d.nuocsanxuat
		,d.hangsanxuat nhasanxuat
		,a.hamluong
		,a.quycachdonggoi
		,d.sodangky
        ,a.maloaidichvu
FROM	tb_dmthuocvattu a
	JOIN tb_dmdonvitinh b ON a.madonvitinh = b.madonvitinh
	LEFT JOIN tb_dmhoatchat c ON a.mahoatchat = c.mahoatchat
WHERE	ISNULL(maduocquocgia,'') != ''
<%= If(IsNumeric(cboloaidichvu.SelectedValue), " AND a.maloaidichvu = " & cboloaidichvu.SelectedValue.ToString, "") %>
                                 </pre>.Value
            dtg.DataSource = mData.QueryToDatatable(sSql)
        Else
            Dim sSql As String = <pre>
SELECT	a.mahh
		,a.maduocquocgia
		,a.maview mahh1
		,a.tenhh
		,c.tenhoatchat tengoc
		,b.tendonvitinh dvt
		,d.nuocsanxuat
		,d.hangsanxuat nhasanxuat
		,a.hamluong
		,a.quycachdonggoi
		,d.sodangky
        ,a.maloaidichvu
FROM	tb_dmthuocvattu a
	JOIN tb_dmdonvitinh b ON a.madonvitinh = b.madonvitinh
	LEFT JOIN tb_dmhoatchat c ON a.mahoatchat = c.mahoatchat
WHERE	ISNULL(maduocquocgia,'') = ''
<%= If(IsNumeric(cboloaidichvu.SelectedValue), " AND a.maloaidichvu = " & cboloaidichvu.SelectedValue.ToString, "") %>
                                 </pre>.Value
            dtg.DataSource = mData.QueryToDatatable(sSql)
        End If
    End Sub
    Private Sub dtg_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtg.CellMouseDoubleClick
        If e.RowIndex = -1 Then
            If dtg.Columns(e.ColumnIndex).Name = chon.Name Then
                For Each r As DataGridViewRow In dtg.Rows
                    r.Cells(chon.Name).Value = 1
                Next
            End If
        Else
            MsgBox(dtg.Rows(e.RowIndex).Tag)
        End If

    End Sub

    Private Sub XuatDanhMuc_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        If Not IO.File.Exists("STData.sys") Then Return
        Dim sT As String = IO.File.ReadAllText("STData.sys")
        Dim mS() As String = sT.Split("|".ToCharArray, StringSplitOptions.RemoveEmptyEntries)
        If mS.Length > 1 Then
            txturl.Text = mS(0)
            txtid.Text = mS(1)
            txtuser.Text = mS(2)
            txtpass.Text = mS(3)
        End If
        With cboloaidichvu
            .DisplayMember = "tenloaidichvu"
            .ValueMember = "maloaidichvu"
            .DataSource = mData.QueryToDatatable("SELECT NULL maloaidichvu, N'--Tất cả--' tenloaidichvu UNION ALL SELECT maloaidichvu, tenloaidichvu FROM tb_dmloaidichvu a WHERE a.matldv IN (12,13,14)")
        End With
        Call chkdaday_CheckedChanged(Nothing, Nothing)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        MeZCheck = New Cls_CheckLTDUOC(txturl.Text, txtuser.Text, txtpass.Text)
        IO.File.WriteAllText("STData.sys", txturl.Text & "|" & txtid.Text & "|" & txtuser.Text & "|" & txtpass.Text)
        If Not MeZCheck.Lay_Phien_Lam_Viec() Then
            MsgBox("Không lấy được Token vui lòng kiểm tra lại tài khoản!", MsgBoxStyle.OkOnly Or MsgBoxStyle.Critical)
            Return
        End If
        PalConnect.Enabled = False
    End Sub
End Class