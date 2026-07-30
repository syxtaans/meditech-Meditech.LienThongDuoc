Imports System.IO
Imports System.Net
Imports System.Reflection
Imports System.Text

Public Class frmDonThuocQuocGia
    Private _dtDSDon As DataTable
    Private _dtCTDon As DataTable
    Private _dtCauHinhDangNhapDonThuocQuocGia As DataTable
    Private _dtCauHinhDonThuocQuocGia As DataTable
    Private _cn As ConnectData
    Private _sTenBang As String = "tb_donthuoc", sKeyGuiDon = "sKeyGuiDonThuocDT", sKeyLogin = "sKeyLogin", sKeyLoginCoSoKCB = "sKeyLoginCoSoKCB", sKeyThemBacSi = "sKeyThemBacSi", sUrldonthuocquocgia = "https://donthuocquocgia.vn", sKeyXoaBacSi = "sKeyXoaBacSi"
    Private _bIgnore As Boolean
    Public Sub New()
        InitializeComponent()
        Me.WindowState = FormWindowState.Minimized
    End Sub
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape Then
            btnThoat.PerformClick()
            Return True
        ElseIf keyData = Keys.Enter Then
            If ActiveControl Is txtloc Then
                If Not String.IsNullOrEmpty(txtloc.Text) Then
                    _dtDSDon.DefaultView.RowFilter = "makcb LIKE '%" & txtloc.Text & "%' OR sophieu LIKE '%" & txtloc.Text & "%' OR tennv LIKE '%" & txtloc.Text & "%'"
                Else
                    _dtDSDon.DefaultView.RowFilter = ""
                End If
                Return True
            End If
        End If
        If DiChuyenConTro(keyData, Me.ActiveControl, False) Then Return True
        If NhapNgayGio(keyData, ActiveControl, False, txtdenngay, txttungay) Then Return True
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function
    Private Sub frmDonThuocQuocGia_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        txttungay.Text = DateTime.Now.ToString("dd/MM/yyyy 00:00")
        txtdenngay.Text = DateTime.Now.ToString("dd/MM/yyyy 23:59")
        DataGridViewCustom(dgv:=dgvDS)
        _dtCauHinhDangNhapDonThuocQuocGia = mData.QueryToDatatable("SELECT * FROM tb_cauhinhdonthuocquocgia WHERE FormDataName = N'" + sKeyLogin + "'")

        If _dtCauHinhDangNhapDonThuocQuocGia Is Nothing Or _dtCauHinhDangNhapDonThuocQuocGia.Rows.Count = 0 Then
            MessageBox.Show("Chưa có tồn tại thông tin login hệ thống đơn thuốc quốc gia. tb_cauhinhdonthuocquocgia => FormDataName= " + sKeyLogin + "!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        sUrldonthuocquocgia = _dtCauHinhDangNhapDonThuocQuocGia.Rows(0)!url.ToString()

        _dtCauHinhDonThuocQuocGia = mData.QueryToDatatable("SELECT * FROM tb_cauhinhdonthuocquocgia WHERE FormDataName = N'" + sKeyGuiDon + "'")

        If _dtCauHinhDonThuocQuocGia Is Nothing Or _dtCauHinhDonThuocQuocGia.Rows.Count = 0 Then
            MessageBox.Show("Chưa có tồn tại thông tin cấu hình hệ thống đơn thuốc quốc gia. tb_cauhinhdonthuocquocgia => FormDataName= " + sKeyGuiDon + "!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
    End Sub
    Private Sub btnNap_Click(sender As Object, e As EventArgs) Handles btnNap.Click
        Dim sErrMsg_ As String = ""
        Dim dtungay As Object = DBNull.Value
        Dim ddenngay As Object = DBNull.Value
        If IsDate(txttungay.Text) Then
            dtungay = CDate(txttungay.Text)
        End If
        If IsDate(txtdenngay.Text) Then
            ddenngay = CDate(txtdenngay.Text)
        End If
        Dim bDaGui As Boolean = False
        If cbotrangthai.Text = "Đã gửi" Then
            bDaGui = True
        End If
        Dim oDaDuyet As Object = DBNull.Value
        If chkDaDuyet.Checked Then
            oDaDuyet = True
        End If
        Cursor = Cursors.WaitCursor
        _dtDSDon = mData.StoredToDatatable("[spgetdonthuocquocgia]",
                                        sErrMsg_,
                                        "madonthuoc", SqlDbType.Int, DBNull.Value,
                                        "makcb", SqlDbType.NVarChar, "",
                                        "makk", SqlDbType.NVarChar, "",
                                        "makhoa", SqlDbType.NVarChar, "",
                                        "maphong", SqlDbType.NVarChar, "",
                                        "tungay", SqlDbType.DateTime, dtungay,
                                        "denngay", SqlDbType.DateTime, ddenngay,
                                        "daduyet", SqlDbType.Bit, oDaDuyet,
                                        "daguidonthuocquocgia", SqlDbType.Bit, bDaGui
                                        )

        dgvDS.DataSource = _dtDSDon
        Dim drs As DataRow() = _dtDSDon.Select("chon = 1")
        txtdachon.Text = drs.Length.ToString() & "/" & _dtDSDon.Rows.Count
        Dim fchk As Boolean = False
        FlagCheck(fchk, _bIgnore)
        chkAll.Checked = True
        FlagCheck(fchk, _bIgnore)
        If _dtDSDon Is Nothing Then
            MessageBox.Show("Có lỗi khi lấy danh sách đơn thuốc!" + vbNewLine + sErrMsg_, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        Cursor = Cursors.Default
    End Sub

    Private Sub btnThemBacSi_Click(sender As Object, e As EventArgs) Handles btnThemBacSi.Click
        If dgvDS.CurrentRow IsNot Nothing AndAlso dgvDS.CurrentRow.DataBoundItem IsNot Nothing Then
            Dim data As DataRow = (DirectCast(dgvDS.CurrentRow.DataBoundItem, DataRowView)).Row
            Dim dtCauHinhThemBacSi As DataTable = mData.QueryToDatatable("SELECT * FROM tb_cauhinhdonthuocquocgia WHERE FormDataName = N'" & sKeyThemBacSi & "'")

            If dtCauHinhThemBacSi Is Nothing OrElse dtCauHinhThemBacSi.Rows.Count = 0 Then
                MessageBox.Show("Chưa cấu hình API thêm bác sĩ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                Return
            End If
            Dim sErrMsg As String = ""
            Dim nv As DataTable = mData.StoredToDatatable(dtCauHinhThemBacSi.Rows(0)("sqlSend").ToString(), sErrMsg, "manv", SqlDbType.Int, data("manv"))

            If nv IsNot Nothing AndAlso nv.Rows.Count > 0 AndAlso Not String.IsNullOrEmpty(nv.Rows(0)(0).ToString()) Then
                Dim dtCauHinhCoSoKCB As DataTable = mData.QueryToDatatable("SELECT * FROM tb_cauhinhdonthuocquocgia WHERE FormDataName = N'" & sKeyLoginCoSoKCB & "'")

                If dtCauHinhCoSoKCB Is Nothing OrElse dtCauHinhCoSoKCB.Rows.Count = 0 Then
                    MessageBox.Show("Chưa cấu hình API đăng nhập cơ sở khám chữa bệnh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                    Return
                End If

                Dim sOut As String = "", stokenthembacsi As String = ""
                Dim outz = RequestSevice(_Url:=sUrldonthuocquocgia, _Api:=dtCauHinhCoSoKCB.Rows(0)("api").ToString(), _json:=dtCauHinhCoSoKCB.Rows(0)("SqlSend").ToString(), _token:="", _Method:="POST", _Status:=sOut)

                If sOut = "OK" Then
                    Dim oAuth As AuthenticationModel = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AuthenticationModel)(CStr(outz))
                    stokenthembacsi = oAuth.Token
                Else
                    Dim sMsg As String = JsonConvert.DeserializeObject(CStr(outz)).ToString()
                    MessageBox.Show(sMsg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                    Return
                End If

                sOut = ""
                outz = RequestSevice(_Url:=sUrldonthuocquocgia, _Api:=dtCauHinhThemBacSi.Rows(0)("api").ToString(), _json:=nv.Rows(0)("kq").ToString(), _token:=stokenthembacsi, _Method:="POST", _Status:=sOut)

                If sOut = "OK" Then
                    Dim sMsg As String = JsonConvert.DeserializeObject(CStr(outz)).ToString()
                    MessageBox.Show(sMsg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                Else
                    Dim sMsg As String = JsonConvert.DeserializeObject(CStr(outz)).ToString()
                    MessageBox.Show(sMsg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                    Return
                End If
            Else
                MessageBox.Show("Bác sĩ chưa khai báo trên cổng Đơn thuốc quốc gia!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                Return
            End If
        End If
    End Sub

    Private Sub dgvDS_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvDS.CurrentCellDirtyStateChanged
        dgvDS.EndEdit()
        Dim drs As DataRow() = _dtDSDon.DefaultView.ToTable.Select("chon = 1")
        txtdachon.Text = drs.Length.ToString() & "/" & _dtDSDon.Rows.Count
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    Private Sub chkLocThanhCong_CheckedChanged(sender As Object, e As EventArgs) Handles chkLocThanhCong.CheckedChanged
        If chkLocThanhCong.Checked Then
            _dtDSDon.DefaultView.RowFilter = "chon = 1 AND ghichu = 'Gửi thành công!'"
        Else
            _dtDSDon.DefaultView.RowFilter = ""
        End If
    End Sub

    Private Sub chkLocLoi_CheckedChanged(sender As Object, e As EventArgs) Handles chkLocLoi.CheckedChanged
        If chkLocLoi.Checked Then
            _dtDSDon.DefaultView.RowFilter = "chon = 1 AND ghichu <> 'Gửi thành công!'"
        Else
            _dtDSDon.DefaultView.RowFilter = ""
        End If
    End Sub

    Private Sub btnGuiCong_Click(sender As Object, e As EventArgs) Handles btnGuiCong.Click
        Dim drsGui As DataRow() = _dtDSDon.[Select]("chon = 1")
        Dim isDonThuoc As Integer = 0

        If drsGui.Length > 0 Then
            _dtDSDon.DefaultView.RowFilter = ""
            isDonThuoc = GuiDonThuocQuocGia(New Object() {drsGui.CopyToDataTable})
        Else
            MessageBox.Show("Chưa chọn đơn thuốc nào trên danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        MessageBox.Show("Đã gửi thành công <" & isDonThuoc & "> đơn thuốc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Function RequestSevice(_Url As String, _Api As String, _json As String, ByRef _Status As String, Optional _token As String = "", Optional _Method As String = "POST") As Object
        Dim baseAddress As String = _Url + _Api
        Dim http As HttpWebRequest = HttpWebRequest.Create(New Uri(baseAddress))
        If Not String.IsNullOrEmpty(_token) Then
            http.Headers.Add("Authorization", "bearer " + _token + "")
        End If
        http.ContentType = "application/json"
        http.MediaType = "application/json"
        http.Accept = "application/json"
        http.Method = _Method

        If Not String.IsNullOrEmpty(_json) Then
            Dim encoding As UTF8Encoding = New UTF8Encoding
            Dim bytes As Byte() = encoding.GetBytes(_json)
            Dim newStream As Stream = http.GetRequestStream
            newStream.Write(bytes, 0, bytes.Length)
            newStream.Close()
        End If

        Try
            Dim response = http.GetResponse
            Dim stream = response.GetResponseStream
            Dim sr As StreamReader = New StreamReader(stream)
            Dim content = sr.ReadToEnd
            Dim outz = DirectCast(response, System.Net.HttpWebResponse).StatusCode
            _Status = outz.ToString
            Return content
        Catch ex As WebException
            Dim m As Stream = ex.Response.GetResponseStream
            Dim b As StreamReader = New StreamReader(m, Encoding.UTF8)
            Dim _s As String = b.ReadToEnd
            Dim outz = DirectCast(ex.Response, System.Net.HttpWebResponse).StatusCode
            _Status = outz.ToString
            mData.SaveLog("RequestSevice: " & vbNewLine & "_______________________________________" & vbNewLine & _json & vbNewLine & _s & vbNewLine & "_____________________________________")
            Return _s
        End Try
        Return 0
    End Function

    Private Function GuiDonThuocQuocGia(ByVal _ds As Object()) As Integer
        Dim iSoDonDaGui As Integer = 0
        Dim iSoDonDaGuiThanhCong As Integer = 0
        Dim rowIndex As Integer = -1
        Me.Cursor = Cursors.WaitCursor
        Dim idongcapnhat As Integer = 1
        For Each dr As DataRow In DirectCast(_ds(0), DataTable).Rows
            iSoDonDaGui += 1
            Dim drsDS = _dtDSDon.Select("madonthuoc = " & dr!madonthuoc)
            Dim _token As String = ""
            Dim _sloi As String = ""
            Dim _smakcb As String = dr!makcb, _tenbang As String = "tb_donthuoc", _sophieu As String = dr!sophieu, _manv As Integer = dr!manv
            _sloi = vbNewLine & "Gửi phiếu: <" & iSoDonDaGui & "> " & _sophieu
            If drsDS.Length = 1 Then
                drsDS(0)!ghichu = "Đang gửi..."
                drsDS(0).AcceptChanges()
                Dim row As DataGridViewRow = dgvDS.Rows.Cast(Of DataGridViewRow)().Where(Function(r) r.Cells(dgvcmadonthuoc.Name).Value.Equals(dr!madonthuoc)).First()
                rowIndex = row.Index
                dgvDS.CurrentCell = row.Cells(0)
            End If
            Application.DoEvents()
            Dim ichaylan As Integer = 1
            Dim dtDL As DataTable = mData.QueryToDatatable("SELECT TOP 1 1 FROM " & _sTenBang & " Where sophieu = N'" & _sophieu & "' AND guidtqg IS NOT NULL")

            If dtDL IsNot Nothing AndAlso dtDL.Rows.Count > 0 Then
                _sloi = "Đơn thuốc đã được gửi đi bạn không thể gửi tiếp!"

                If drsDS.Length = 1 Then
                    drsDS(0)!ghichu = "Lỗi: " & _sloi
                    drsDS(0).AcceptChanges()
                    dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                End If
                Continue For
            End If

            Dim sErrMsg_ As String = ""
            Dim nv As DataTable = mData.StoredToDatatable(_dtCauHinhDangNhapDonThuocQuocGia.Rows(0)("sqlSend").ToString(), sErrMsg_, "manv", SqlDbType.Int, _manv)

            If nv IsNot Nothing AndAlso nv.Rows.Count > 0 AndAlso Not String.IsNullOrEmpty(nv.Rows(0)(0).ToString()) Then
                Dim sOut As String = ""
                Dim outz = RequestSevice(_Url:=sUrldonthuocquocgia, _Api:=_dtCauHinhDangNhapDonThuocQuocGia.Rows(0)("api").ToString(), _json:=nv.Rows(0)("kq").ToString(), _Method:="POST", _Status:=sOut)
                If sOut = "OK" Then
                    Dim oAuth As AuthenticationModel = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AuthenticationModel)(CStr(outz))
                    _token = oAuth.Token
                Else
                    If outz.ToString().Contains("<html>") Then
                        _sloi = outz
                        If drsDS.Length = 1 Then
                            drsDS(0)!ghichu = "Lỗi: " & _sloi
                            drsDS(0).AcceptChanges()
                            dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                        End If
                        Continue For
                    End If
                    Dim sMsg As String = JsonConvert.DeserializeObject(CStr(outz)).ToString()
                    _sloi = sMsg
                    If drsDS.Length = 1 Then
                        drsDS(0)!ghichu = "Lỗi: " & _sloi
                        drsDS(0).AcceptChanges()
                        dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                    End If
                    Continue For
                End If
            Else
                _sloi = "Bác sĩ chưa khai báo trên cổng Đơn thuốc quốc gia!"

                If drsDS.Length = 1 Then
                    drsDS(0)!ghichu = "Lỗi: " & _sloi
                    drsDS(0).AcceptChanges()
                    dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                End If
                Continue For
            End If

            If _token <> "" Then
                Dim dtNewSoPhieu As DataTable = mData.QueryToDatatable("SELECT NEWID() newid")

                If dtNewSoPhieu Is Nothing OrElse dtNewSoPhieu.Rows.Count = 0 Then
                    _sloi = "Không sinh được ID!"

                    If drsDS.Length = 1 Then
                        drsDS(0)!ghichu = "Lỗi: " & _sloi
                        drsDS(0).AcceptChanges()
                        dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                    End If
                    Continue For
                End If

                Dim sophieu As String = dtNewSoPhieu.Rows(0)("newid").ToString()
                Dim r As DataRow = _dtCauHinhDonThuocQuocGia.Rows(0)
                Dim rCode As String = ""
                sErrMsg_ = ""
                Dim dtSql As DataTable = mData.StoredToDatatable(_dtCauHinhDonThuocQuocGia.Rows(0)("sqlSend").ToString(), sErrMsg_, "ma", SqlDbType.NVarChar, _sophieu, "manv", SqlDbType.Int, _manv)

                If dtSql IsNot Nothing AndAlso dtSql.Rows.Count > 0 Then
                    Dim JKQ As String = ""
                    Dim jSon As String = dtSql.Rows(0)("kq").ToString()

                    For i As Integer = 0 To jSon.Length - 1

                        If (i - 1) < 0 Then
                            JKQ = jSon(i).ToString()
                            Continue For
                        End If

                        If jSon(i).ToString() = " " And jSon(i).ToString() = jSon(i - 1).ToString() Then
                        Else
                            JKQ = JKQ & jSon(i).ToString()
                        End If
                    Next

                    jSon = JKQ
                    JKQ = ""

                    For i1 As Integer = 0 To jSon.Length - 1

                        If i1 + 1 <= jSon.Length - 1 Then

                            If jSon(i1).ToString() = " " And jSon(i1 + 1).ToString() = """" Then
                            Else
                                JKQ = JKQ & jSon(i1).ToString()
                            End If
                        Else
                            JKQ = JKQ & jSon(i1).ToString()
                        End If
                    Next

                    jSon = JKQ
chaylai:
                    Dim jSonRespose = RequestSevice(_Url:=r("url").ToString(), _Api:=r("api").ToString(), _json:=jSon, _token:=_token, _Method:="POST", _Status:=rCode)

                    If rCode = "OK" Then
                        If Not mData.QueryExecute("Update " & _sTenBang & " Set guidtqg = " & _manv & " Where sophieu = N'" & _sophieu & "'") Then
                            _sloi = "Có lỗi khi lấy dữ liệu đơn thuốc!" & vbNewLine & sErrMsg_

                            If drsDS.Length = 1 Then
                                drsDS(0)!ghichu = "Lỗi: " & _sloi
                                drsDS(0).AcceptChanges()
                                dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                            End If
                            Continue For
                        End If
                        iSoDonDaGuiThanhCong += 1

                        If drsDS.Length = 1 Then
                            drsDS(0)!ghichu = "Gửi thành công!"
                            drsDS(0).AcceptChanges()
                            dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Green
                        End If
                    Else
                        If jSonRespose.ToString().Contains("<html>") Then
                            If ichaylan <= 3 Then
                                ichaylan += 1
                                GoTo chaylai
                            Else
                                _sloi = jSonRespose
                                If drsDS.Length = 1 Then
                                    drsDS(0)!ghichu = "Lỗi: " & _sloi
                                    drsDS(0).AcceptChanges()
                                    dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                                End If
                                Continue For
                            End If
                        End If
                        Dim oEx As ErroMsgModel = Newtonsoft.Json.JsonConvert.DeserializeObject(Of ErroMsgModel)(CStr(jSonRespose))
                        If oEx.Error Is Nothing AndAlso jSonRespose.GetType().FullName = "System.String" Then
                            If ichaylan <= 3 Then
                                ichaylan += 1
                                GoTo chaylai
                            Else
                                _sloi = jSonRespose
                                If drsDS.Length = 1 Then
                                    drsDS(0)!ghichu = "Lỗi: " & _sloi
                                    drsDS(0).AcceptChanges()
                                    dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                                End If
                                Continue For
                            End If
                        Else
                            Dim sError As String = ""
                            For Each prop In oEx.[GetType]().GetProperties(BindingFlags.Instance Or BindingFlags.[Public])
                                Try
                                    sError &= prop.GetValue(oEx, Nothing).ToString
                                Catch ex As Exception
                                    If ichaylan <= 3 Then
                                        ichaylan += 1
                                        GoTo chaylai
                                    End If
                                End Try
                            Next

                            If Not String.IsNullOrEmpty(sError) Then
                                _sloi = sError

                                If drsDS.Length = 1 Then
                                    drsDS(0)!ghichu = "Lỗi: " & _sloi
                                    drsDS(0).AcceptChanges()
                                    dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                                End If
                                Continue For
                            Else
                                If ichaylan <= 3 Then
                                    ichaylan += 1
                                    GoTo chaylai
                                End If

                                Try
                                    Dim sMsg As String = JsonConvert.DeserializeObject(CStr(jSonRespose)).ToString()

                                    If sMsg.ToLower().Contains("đã được sử dụng") Then
                                        mData.QueryExecute("Update " & _sTenBang & " Set guidtqg = " + _manv & " Where sophieu = N'" & _sophieu & "'")
                                    Else
                                        iSoDonDaGuiThanhCong += 1
                                        If drsDS.Length = 1 Then
                                            drsDS(0)!ghichu = "Gửi thành công!"
                                            drsDS(0).AcceptChanges()
                                            dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Green
                                        End If
                                    End If

                                Catch __unusedException1__ As Exception
                                    _sloi = __unusedException1__.Message

                                    If drsDS.Length = 1 Then
                                        drsDS(0)!ghichu = "Lỗi: " & _sloi
                                        drsDS(0).AcceptChanges()
                                        dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                                    End If
                                    Continue For
                                End Try
                            End If
                        End If
                    End If
                Else
                    _sloi = "Có lỗi khi lấy dữ liệu đơn thuốc!" & vbNewLine & sErrMsg_

                    If drsDS.Length = 1 Then
                        drsDS(0)!ghichu = "Lỗi: " & _sloi
                        drsDS(0).AcceptChanges()
                        dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                    End If
                    Return iSoDonDaGuiThanhCong
                End If
            Else
                _sloi = "Lỗi đăng nhập hệ thống!"
                If drsDS.Length = 1 Then
                    drsDS(0)!ghichu = "Lỗi: " & _sloi
                    drsDS(0).AcceptChanges()
                    dgvDS.Rows(rowIndex).DefaultCellStyle.ForeColor = Color.Red
                End If
                Return iSoDonDaGuiThanhCong
            End If
        Next
        Me.Cursor = Cursors.Default
        Return iSoDonDaGuiThanhCong
    End Function

    Private Sub chkAll_CheckedChanged(sender As Object, e As EventArgs) Handles chkAll.CheckedChanged
        If _bIgnore Then
            Return
        End If
        Cursor = Cursors.WaitCursor
        If Not chkAll.Checked Then
            For Each dr As DataRow In _dtDSDon.Rows
                dr!chon = False
                txtdachon.Text = "0/" & _dtDSDon.DefaultView.ToTable.Rows.Count
                dr.AcceptChanges()
            Next
        Else
            Dim iCountChon = 0
            For Each dr As DataRow In _dtDSDon.DefaultView.ToTable.Rows
                Dim drDS As DataRow() = _dtDSDon.[Select]("madonthuoc = " & dr!madonthuoc)
                If drDS.Length = 1 Then
                    If drDS(0)!chophepchon Then
                        drDS(0)!chon = True
                        iCountChon += 1
                    Else
                        drDS(0)!chon = False
                    End If

                End If
                dr.AcceptChanges()
            Next
            txtdachon.Text = iCountChon.ToString() & "/" & _dtDSDon.DefaultView.ToTable.Rows.Count
        End If
        Cursor = Cursors.Default
    End Sub
    Private Sub bgw_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bgw.DoWork
        GuiDonThuocQuocGia(CType(e.Argument, Object()))
    End Sub

    Private Sub btnXoaBacSi_Click(sender As Object, e As EventArgs) Handles btnXoaBacSi.Click
        If dgvDS.CurrentRow IsNot Nothing AndAlso dgvDS.CurrentRow.DataBoundItem IsNot Nothing Then
            Dim data As DataRow = (DirectCast(dgvDS.CurrentRow.DataBoundItem, DataRowView)).Row
            Dim dtCauHinhXoaBacSi As DataTable = mData.QueryToDatatable("SELECT * FROM tb_cauhinhdonthuocquocgia WHERE FormDataName = N'" & sKeyXoaBacSi & "'")

            If dtCauHinhXoaBacSi Is Nothing OrElse dtCauHinhXoaBacSi.Rows.Count = 0 Then
                MessageBox.Show("Chưa cấu hình API xóa bác sĩ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                Return
            End If
            If MessageBox.Show("Bạn chắc chắn muốn xóa bác sĩ?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) = DialogResult.Cancel Then
                Return
            End If
            Dim sErrMsg As String = ""
            Dim nv As DataTable = mData.StoredToDatatable(dtCauHinhXoaBacSi.Rows(0)("sqlSend").ToString(), sErrMsg, "manv", SqlDbType.Int, data("manv"))

            If nv IsNot Nothing AndAlso nv.Rows.Count > 0 AndAlso Not String.IsNullOrEmpty(nv.Rows(0)(0).ToString()) Then
                Dim dtCauHinhCoSoKCB As DataTable = mData.QueryToDatatable("SELECT * FROM tb_cauhinhdonthuocquocgia WHERE FormDataName = N'" & sKeyLoginCoSoKCB & "'")

                If dtCauHinhCoSoKCB Is Nothing OrElse dtCauHinhCoSoKCB.Rows.Count = 0 Then
                    MessageBox.Show("Chưa cấu hình API đăng nhập cơ sở khám chữa bệnh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                    Return
                End If

                Dim sOut As String = "", stokenxoabacsi As String = ""
                Dim outz = RequestSevice(_Url:=sUrldonthuocquocgia, _Api:=dtCauHinhCoSoKCB.Rows(0)("api").ToString(), _json:=dtCauHinhCoSoKCB.Rows(0)("SqlSend").ToString(), _token:="", _Method:="POST", _Status:=sOut)

                If sOut = "OK" Then
                    Dim oAuth As AuthenticationModel = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AuthenticationModel)(CStr(outz))
                    stokenxoabacsi = oAuth.Token
                Else
                    Dim sMsg As String = JsonConvert.DeserializeObject(CStr(outz)).ToString()
                    MessageBox.Show(sMsg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                    Return
                End If

                sOut = ""
                outz = RequestSevice(_Url:=sUrldonthuocquocgia, _Api:=dtCauHinhXoaBacSi.Rows(0)("api").ToString(), _json:=nv.Rows(0)("kq").ToString(), _token:=stokenxoabacsi, _Method:="POST", _Status:=sOut)

                If sOut = "OK" Then
                    Dim sMsg As String = JsonConvert.DeserializeObject(CStr(outz)).ToString()
                    MessageBox.Show(sMsg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                Else
                    Dim sMsg As String = JsonConvert.DeserializeObject(CStr(outz)).ToString()
                    MessageBox.Show(sMsg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                    Return
                End If
            Else
                MessageBox.Show("Bác sĩ chưa khai báo trên cổng Đơn thuốc quốc gia!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                Return
            End If
        End If
    End Sub
End Class