Imports System.Reflection
Public Class frmLienThongDuoc
    Private mLoad As Boolean = False, mSave As Boolean = False
    Private mLoaiPhieu As Cls_CheckLTDUOC.LoaiPhieu
    Private MeZCheck As Cls_CheckLTDUOC
    Private mR As DataRow
    Private mDanggui As Boolean = False
    Sub New(r As DataRow)
        InitializeComponent()
        mR = r
        MeZCheck = New Cls_CheckLTDUOC(mR("url").ToString(), mR("usID").ToString(), mR("pass").ToString())
    End Sub
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If NhapNgayGio(keyData, ActiveControl, False, txtdenngay, txttungay) Then Return True
        If DiChuyenConTro(keyData, Me.ActiveControl, False) Then Return True
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function
    Private Sub UI_LienThongDuoc_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        MeZCheck.Lay_Phien_Lam_Viec()
    End Sub
    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Close()
    End Sub
    Private Sub UI_LienThongDuoc_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        mLoad = True
        txttungay.Text = Now.ToShortDateString & " 00:00"
        txtdenngay.Text = Now.ToShortDateString & " 23:59"
        cbotrangthai.SelectedIndex = 0
        mLoad = False
        Call cbodangphieu_SelectedIndexChanged(Nothing, Nothing)
    End Sub
    Private Sub cbodangphieu_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbotrangthai.SelectedIndexChanged, btnnapdl.Click
        If mLoad Then Return
        'bổ xung trường dữ liệu thiếu
        If mData.QueryToDatatable("Select name From sys.columns Where object_Name(object_id)='" & mR("TableUpdate") & "' And name='" & mR("columnUpdate") & "'").Rows.Count = 0 Then
            Dim dt As DataTable = mData.QueryToDatatable("Select 'if Not Exists(Select Top 1 1 From sys.columns Where Object_Name(Object_id)='''+Name+''' And Name=''" & mR("columnUpdate") & "'') Begin Alter Table '+ Name +' Add " & mR("columnUpdate") & " nVarchar(50); End' From sys.tables Where (name Like '" & mR("TableUpdate") & "____' And ISNUMERIC (right(name,4))>0) Or name ='" & mR("TableUpdate") & "'")
            For Each r As DataRow In dt.Rows
                mData.QueryExecute(r(0).ToString)
            Next
        End If
        Dim mSql As String = "Set dateformat Dmy "
        mSql &= vbNewLine & String.Format(mR("SqlView").ToString(), cbotrangthai.SelectedIndex, txttungay.Text, txtdenngay.Text)
        Dim mSg As String = ""
        dtg.DataSource = mData.QueryToDatatable(mSql, mSg)
        If dtg.DataSource Is Nothing Then
            MsgBox(mSg, MsgBoxStyle.OkOnly Or MsgBoxStyle.Critical)
            Return
        End If
        dtg.Columns("sophieu").Visible = False
        For Each c As DataGridViewColumn In dtg.Columns
            If c Is chon Then Continue For Else c.ReadOnly = True
        Next
        lblSoDong.Text = dtg.RowCount
    End Sub
    Private Sub btnduyetdon_Click(sender As Object, e As EventArgs) Handles btnduyetdon.Click
        Dim p = (From r As DataGridViewRow In dtg.Rows Where CBool(r.Cells(chon.Name).Value) Select r).ToArray
        Dim mSg, mCode, mKey As String
        For Each rs As DataGridViewRow In p
            mCode = "" : mSg = ""
            mKey = rs.Cells(mR("keyColumn")).Value.ToString
            If Gui1HoSo(mKey, mCode, mSg) Then
                rs.Cells(tt.Name).Value = SystemIcons.Information.ToBitmap
                rs.Cells(mR("columnUpdate")).Value = mCode
            Else
                rs.Cells(tt.Name).Value = SystemIcons.Error.ToBitmap
                rs.Tag = mSg
            End If
        Next
    End Sub
    Private Function Gui1HoSo(sDon As String, ByRef mOut As String, ByRef mSg As String) As Boolean
        Dim mSql As String = "Set dateformat Dmy "
        Dim rtt As DataRow = mR
        Dim r As String = sDon
        'rk.Cells(rtt("keyColumn")).value
        Select Case rtt("loaiphieu")
            Case Cls_CheckLTDUOC.LoaiPhieu.Donthuoc
                mSql = "Set dateformat Dmy "
                mSql &= vbNewLine & mR("SqlSend").ToString()
                Dim tbl As DataTable = mData.QueryToDatatable("Select * From tblThietLapDQG_ct Where id=" & rtt("id"))
                Dim Path As String = ""
                Dim _Donthuoc As New DonThuocCoSo(r)
                Dim _dt As DataTable = mData.QueryToDatatable(String.Format(mSql, r.ToString))
                If _dt.Rows.Count = 0 Then Return False
                Path = ""
                If tbl.Rows.Count > 2 Then
                    Dim mSS() As String = {}, rs() As DataRow = {}
                    For Each rt As DataRow In tbl.Rows
                        mSS = rt("Key_Value").Split(".".ToArray, StringSplitOptions.RemoveEmptyEntries)
                        Dim mMe As Object = _Donthuoc
                        Dim i As Integer = 0
                        While True
                            If mMe.GetType.GetField(mSS(i)).FieldType Is GetType(String) Then
                                If _dt.Columns.Contains(rt("Column_Value").ToString) Then
                                    mMe.GetType.GetField(mSS(i)).SetValue(mMe, _dt.Rows(0)(rt("Column_Value").ToString).ToString)
                                Else
                                    mMe.GetType.GetField(mSS(i)).SetValue(mMe, rt("Column_Value").ToString)
                                End If

                                Exit While
                            Else
                                mMe = mMe.GetType.GetField(mSS(i)).GetValue(mMe)
                                i += 1
                            End If
                            If mMe.GetType.BaseType Is GetType(Array) Then
                                ReDim Preserve mSS(UBound(mSS) - 1)
                                If Join(mSS, ".") <> Path Then
                                    Path = Join(mSS, ".")
                                    ReDim Preserve _Donthuoc.thong_tin_don_thuoc(_dt.Rows.Count - 1)
                                    For ix As Integer = 0 To UBound(_Donthuoc.thong_tin_don_thuoc)
                                        _Donthuoc.thong_tin_don_thuoc(ix) = New DonThuocCoSo.Chitietdon()
                                        Dim it = _Donthuoc.thong_tin_don_thuoc(ix)
                                        Dim sXs() As DataRow = (From ss As DataRow In tbl.Rows Where ss("Key_Value").Contains(Path) Select ss).ToArray
                                        For Each sb As DataRow In sXs
                                            Dim mCot As String = sb("Key_Value").Replace(Path & ".", "")
                                            If Not _dt.Columns.Contains(sb("Column_Value").ToString) Then
                                                it.GetType.GetField(mCot).SetValue(it, sb("Column_Value").ToString)
                                            Else
                                                it.GetType.GetField(mCot).SetValue(it, _dt.Rows(ix)(sb("Column_Value").ToString).ToString)
                                            End If

                                        Next
                                    Next
                                End If
                                Exit While
                            End If
                        End While
                    Next
                End If
                Dim m = MeZCheck.Them_Don(_Donthuoc)
                If m.Value <> "" Then
                    mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=N'" & m.Value & "' Where " & rtt("keyColumn") & "='" & r & "'")
                    mOut = m.Value
                    'mOut = m.Value
                Else
                    mSg = m.Msg
                    'mSg = m.Msg
                    Return False
                End If
            Case Cls_CheckLTDUOC.LoaiPhieu.Hoadon
                mSql = "Set dateformat Dmy "
                mSql &= vbNewLine & mR("SqlSend").ToString()
                Dim tbl As DataTable = mData.QueryToDatatable("Select * From tblThietLapDQG_ct Where id=" & rtt("id"))
                Dim Path As String = ""
                Dim _Donthuoc As New Hoa_Don
                Dim _dt As DataTable = mData.QueryToDatatable(String.Format(mSql, r.ToString))
                If _dt.Rows.Count = 0 Then Return False
                Path = ""
                If tbl.Rows.Count > 2 Then
                    Dim mSS() As String = {}, rs() As DataRow = {}
                    For Each rt As DataRow In tbl.Rows
                        mSS = rt("Key_Value").Split(".".ToArray, StringSplitOptions.RemoveEmptyEntries)
                        Dim mMe As Object = _Donthuoc
                        Dim i As Integer = 0
                        While True
                            If mMe.GetType.GetField(mSS(i)).FieldType Is GetType(String) Then
                                If _dt.Columns.Contains(rt("Column_Value").ToString) Then
                                    mMe.GetType.GetField(mSS(i)).SetValue(mMe, _dt.Rows(0)(rt("Column_Value")).ToString)
                                Else
                                    mMe.GetType.GetField(mSS(i)).SetValue(mMe, rt("Column_Value").ToString)
                                End If

                                Exit While
                            Else
                                mMe = mMe.GetType.GetField(mSS(i)).GetValue(mMe)
                                i += 1
                            End If
                            If mMe.GetType.BaseType Is GetType(Array) Then
                                ReDim Preserve mSS(UBound(mSS) - 1)
                                If Join(mSS, ".") <> Path Then
                                    Path = Join(mSS, ".")
                                    ReDim Preserve _Donthuoc.hoa_don_chi_tiet(_dt.Rows.Count - 1)
                                    For ix As Integer = 0 To UBound(_Donthuoc.hoa_don_chi_tiet)
                                        _Donthuoc.hoa_don_chi_tiet(ix) = New Hoa_Don.Thong_tin_thuoc()
                                        Dim it = _Donthuoc.hoa_don_chi_tiet(ix)
                                        Dim sXs() As DataRow = (From ss As DataRow In tbl.Rows Where ss("Key_Value").Contains(Path) Select ss).ToArray
                                        For Each sb As DataRow In sXs
                                            Dim mCot As String = sb("Key_Value").Replace(Path & ".", "")
                                            If Not it.ContentField(mCot) Then Continue For
                                            If Not _dt.Columns.Contains(sb("Column_Value").ToString) Then
                                                it.GetType.GetField(mCot).SetValue(it, sb("Column_Value").ToString)
                                            Else
                                                it.GetType.GetField(mCot).SetValue(it, _dt.Rows(ix)(sb("Column_Value")).ToString)
                                            End If

                                        Next
                                    Next
                                End If
                                Exit While
                            End If
                        End While
                    Next
                End If
                Dim m = MeZCheck.Them_Hoa_Don(_Donthuoc)
                If m.Value <> "" Then
                    mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=N'" & m.Value & "' Where " & rtt("keyColumn") & "='" & r & "'")
                    mOut = m.Value
                Else
                    mSg = m.Msg
                    Return False
                End If
            Case Cls_CheckLTDUOC.LoaiPhieu.phieunhap
                mSql = "Set dateformat Dmy "
                mSql &= vbNewLine & mR("SqlSend").ToString()
                Dim tbl As DataTable = mData.QueryToDatatable("Select * From tblThietLapDQG_ct Where id=" & rtt("id"))
                Dim Path As String = ""
                Dim _Donthuoc As New Phieu_Nhap
                Dim _dt As DataTable = mData.QueryToDatatable(String.Format(mSql, r.ToString))
                If _dt.Rows.Count = 0 Then Return False
                Path = ""
                If tbl.Rows.Count > 2 Then
                    Dim mSS() As String = {}, rs() As DataRow = {}
                    For Each rt As DataRow In tbl.Rows
                        mSS = rt("Key_Value").Split(".".ToArray, StringSplitOptions.RemoveEmptyEntries)
                        Dim mMe As Object = _Donthuoc
                        Dim i As Integer = 0
                        While True
                            If mMe.GetType.GetField(mSS(i)).FieldType Is GetType(String) Then
                                If _dt.Columns.Contains(rt("Column_Value")) Then
                                    mMe.GetType.GetField(mSS(i)).SetValue(mMe, _dt.Rows(0)(rt("Column_Value")).ToString)
                                Else
                                    mMe.GetType.GetField(mSS(i)).SetValue(mMe, rt("Column_Value"))
                                End If

                                Exit While
                            Else
                                mMe = mMe.GetType.GetField(mSS(i)).GetValue(mMe)
                                i += 1
                            End If
                            If mMe.GetType.BaseType Is GetType(Array) Then
                                ReDim Preserve mSS(UBound(mSS) - 1)
                                If Join(mSS, ".") <> Path Then
                                    Path = Join(mSS, ".")
                                    ReDim Preserve _Donthuoc.chi_tiet(_dt.Rows.Count - 1)
                                    For ix As Integer = 0 To UBound(_Donthuoc.chi_tiet)
                                        _Donthuoc.chi_tiet(ix) = New Phieu_Nhap.Chitiet()
                                        Dim it = _Donthuoc.chi_tiet(ix)
                                        Dim sXs() As DataRow = (From ss As DataRow In tbl.Rows Where ss("Key_Value").Contains(Path) Select ss).ToArray
                                        For Each sb As DataRow In sXs
                                            Dim mCot As String = sb("Key_Value").Replace(Path & ".", "")
                                            If Not _dt.Columns.Contains(sb("Column_Value")) Then
                                                it.GetType.GetField(mCot).SetValue(it, sb("Column_Value"))
                                            Else
                                                it.GetType.GetField(mCot).SetValue(it, _dt.Rows(ix)(sb("Column_Value")).ToString)
                                            End If

                                        Next
                                    Next
                                End If
                                Exit While
                            End If
                        End While
                    Next
                End If
                Dim m = MeZCheck.Them_Phieu_Nhap(_Donthuoc)
                If m.Value <> "" Then
                    mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=N'" & m.Value & "' Where " & rtt("keyColumn") & "='" & r & "'")
                    mOut = m.Value
                Else
                    mSg = m.Msg
                    Return False
                End If
            Case Cls_CheckLTDUOC.LoaiPhieu.phieuxuat
                mSql = "Set dateformat Dmy "
                mSql &= vbNewLine & mR("SqlSend").ToString()
                Dim tbl As DataTable = mData.QueryToDatatable("Select * From tblThietLapDQG_ct Where id=" & rtt("id"))
                Dim Path As String = ""
                Dim _Donthuoc As New Phieu_Xuat
                Dim _dt As DataTable = mData.QueryToDatatable(String.Format(mSql, r.ToString))
                If _dt.Rows.Count = 0 Then Return False
                Path = ""
                If tbl.Rows.Count > 2 Then
                    Dim mSS() As String = {}, rs() As DataRow = {}
                    For Each rt As DataRow In tbl.Rows
                        mSS = rt("Key_Value").Split(".".ToArray, StringSplitOptions.RemoveEmptyEntries)
                        Dim mMe As Object = _Donthuoc
                        Dim i As Integer = 0
                        While True
                            If mMe.GetType.GetField(mSS(i)).FieldType Is GetType(String) Then
                                If _dt.Columns.Contains(rt("Column_Value")) Then
                                    mMe.GetType.GetField(mSS(i)).SetValue(mMe, _dt.Rows(0)(rt("Column_Value")).ToString)
                                Else
                                    mMe.GetType.GetField(mSS(i)).SetValue(mMe, rt("Column_Value"))
                                End If

                                Exit While
                            Else
                                mMe = mMe.GetType.GetField(mSS(i)).GetValue(mMe)
                                i += 1
                            End If
                            If mMe.GetType.BaseType Is GetType(Array) Then
                                ReDim Preserve mSS(UBound(mSS) - 1)
                                If Join(mSS, ".") <> Path Then
                                    Path = Join(mSS, ".")
                                    ReDim Preserve _Donthuoc.chi_tiet(_dt.Rows.Count - 1)
                                    For ix As Integer = 0 To UBound(_Donthuoc.chi_tiet)
                                        _Donthuoc.chi_tiet(ix) = New Phieu_Xuat.Chitiet()
                                        Dim it = _Donthuoc.chi_tiet(ix)
                                        Dim sXs() As DataRow = (From ss As DataRow In tbl.Rows Where ss("Key_Value").Contains(Path) Select ss).ToArray
                                        For Each sb As DataRow In sXs
                                            Dim mCot As String = sb("Key_Value").Replace(Path & ".", "")
                                            If Not _dt.Columns.Contains(sb("Column_Value")) Then
                                                it.GetType.GetField(mCot).SetValue(it, sb("Column_Value"))
                                            Else
                                                it.GetType.GetField(mCot).SetValue(it, _dt.Rows(ix)(sb("Column_Value")).ToString)
                                            End If

                                        Next
                                    Next
                                End If
                                Exit While
                            End If
                        End While
                    Next
                End If
                Dim m = MeZCheck.Them_Phieu_xuat(_Donthuoc)
                If m.Value <> "" Then
                    mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=N'" & m.Value & "' Where " & rtt("keyColumn") & "='" & r & "'")
                    mOut = m.Value
                Else
                    mSg = m.Msg
                    Return False
                End If
        End Select
        Return True
    End Function
    Private Sub dtgTLDonthuoc_DataError(sender As Object, e As DataGridViewDataErrorEventArgs)

    End Sub
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim mP As String = ""
        If Control.ModifierKeys = Keys.Control Then
            mP = InputBox("Nhập mã quốc gia cần xóa:", "", "")
        End If
        Dim rtt As DataRow = mR
        Dim m As Cls_CheckLTDUOC.OutResult
        Select Case mR("loaiphieu")
            Case Cls_CheckLTDUOC.LoaiPhieu.Donthuoc
                If mP = "" Then
                    Dim p = (From r As DataGridViewRow In dtg.Rows Where r.Cells(chon.Name).Value Select r).ToArray
                    Dim Path As String = ""
                    For Each r In p
                        m = MeZCheck.Xoa_Don(r.Cells(rtt("columnUpdate")).Value.ToString)
                        If m.Key = "200" Then
                            mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=Null Where " & rtt("keyColumn") & "='" & r.Cells(rtt("keyColumn")).Value & "'")
                        Else

                        End If
                    Next
                Else
                    m = MeZCheck.Xoa_Don(mP)
                    If m.Key = "200" Then
                        mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=Null Where " & rtt("columnUpdate") & "='" & mP & "'")
                    Else

                    End If
                End If

            Case Cls_CheckLTDUOC.LoaiPhieu.Hoadon
                If mP = "" Then
                    Dim p = (From r As DataGridViewRow In dtg.Rows Where r.Cells(chon.Name).Value Select r).ToArray
                    Dim Path As String = ""
                    For Each r In p
                        m = MeZCheck.Xoa_Hoa_Don(mR("IDV"), r.DataBoundItem.Row(rtt("keyColumn")))
                        If m.Value = "200" Then
                            mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=Null Where " & rtt("keyColumn") & "='" & r.DataBoundItem.Row(rtt("keyColumn")) & "'")
                        Else
                            MsgBox(m.Msg)
                        End If
                    Next
                Else
                    m = MeZCheck.Xoa_Hoa_Don(mR("IDV"), mP)
                    If m.Key = "200" Then
                        mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=Null Where " & rtt("columnUpdate") & "='" & mP & "'")
                    Else

                    End If
                End If

            Case Cls_CheckLTDUOC.LoaiPhieu.phieunhap
                If mP = "" Then
                    Dim p = (From r As DataGridViewRow In dtg.Rows Where r.Cells(chon.Name).Value Select r).ToArray
                    Dim Path As String = ""
                    For Each r In p
                        m = MeZCheck.Xoa_Phieu_Nhap(rtt("IDV"), r.Cells(rtt("keyColumn").ToString).Value)
                        If m.Key = "200" Then
                            mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=Null Where " & rtt("keyColumn") & "='" & r.Cells(rtt("keyColumn")).Value & "'")
                        Else
                            MsgBox(m.Msg)
                        End If
                    Next
                Else
                    m = MeZCheck.Xoa_Phieu_Nhap(rtt("IDV"), mP)
                    If m.Key = "200" Then
                        mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=Null Where " & rtt("columnUpdate") & "='" & mP & "'")
                    Else

                    End If
                End If

            Case Cls_CheckLTDUOC.LoaiPhieu.phieuxuat
                If mP = "" Then
                    Dim p = (From r As DataGridViewRow In dtg.Rows Where r.Cells(chon.Name).Value Select r).ToArray
                    Dim Path As String = ""
                    For Each r In p
                        m = MeZCheck.Xoa_Phieu_xuat(rtt("IDV"), r.Cells(rtt("keyColumn").ToString).Value)
                        If m.Value <> "" Then
                            mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=Null Where " & rtt("keyColumn") & "='" & r.Cells(rtt("keyColumn")).Value & "'")
                        Else
                            MsgBox(m.Msg)
                        End If
                    Next
                Else
                    m = MeZCheck.Xoa_Phieu_xuat(rtt("IDV"), mP)
                    If m.Key = "200" Then
                        mData.QueryExecute("Update " & rtt("TableUpdate") & " Set " & rtt("columnUpdate") & "=Null Where " & rtt("columnUpdate") & "='" & mP & "'")
                    Else

                    End If
                End If

        End Select
        Call cbodangphieu_SelectedIndexChanged(Nothing, Nothing)
    End Sub
    Private Sub btnTuDong_Click(sender As Object, e As EventArgs) Handles btnTuDong.Click
        Panel3.Enabled = Not Panel3.Enabled
        btnduyetdon.Enabled = Not btnduyetdon.Enabled
        btnthoat.Enabled = Not btnthoat.Enabled
        btnXoa.Enabled = Not btnXoa.Enabled
        cbotrangthai.SelectedIndex = 0
        If btnXoa.Enabled Then
            btnTuDong.Text = "Start Auto"
            btnTuDong.Image = SystemIcons.Information.ToBitmap
            If bgGuiDon.IsBusy Then bgGuiDon.CancelAsync()
            TQDon.Stop()
        Else
            TQDon.Start()
            btnTuDong.Text = "Stop Auto"
            btnTuDong.Image = SystemIcons.Error.ToBitmap
        End If

    End Sub
    Private Sub dtg_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtg.CellMouseDoubleClick
        If e.RowIndex = -1 AndAlso e.ColumnIndex = 0 Then
            dtg.Columns(0).HeaderText = IIf(dtg.Columns(0).HeaderText = "", "X", "")
            For Each r As DataGridViewRow In dtg.Rows
                r.Cells(chon.Name).Value = dtg.Columns(0).HeaderText = "X"
            Next
        Else
            MsgBox(dtg.Rows(e.RowIndex).Tag)
        End If

    End Sub
    Private Sub XXemchitiet_Click(sender As Object, e As EventArgs) Handles XXemchitiet.Click
        If mR Is Nothing Then Return
        Dim r As DataRow = mR
        dtgChitiet.DataSource = mData.QueryToDatatable(String.Format(r("SqlSend").ToString, dtg.CurrentRow.Cells(r("keyColumn")).Value))
        dtgChitiet.Show()
        dtgChitiet.BringToFront()
        dtgChitiet.Focus()
    End Sub
    Private Sub dtgChitiet_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dtgChitiet.Validating
        dtgChitiet.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim mSql As String = "Set dateformat Dmy "
        Dim p = (From r As DataGridViewRow In dtg.Rows Where CBool(r.Cells(chon.Name).Value) Select r).ToArray
        Dim tbl As DataTable = Nothing
        For Each rs As DataGridViewRow In p
            Dim s As String = rs.Cells(mR("keyColumn")).value
            Dim r As DataRow = rs.DataBoundItem.Row
            mSql = "Set dateformat Dmy "
            mSql &= vbNewLine & mR("SqlSend").ToString()
            Dim _dt As DataTable = mData.QueryToDatatable(String.Format(mSql, s))
            If _dt.Rows.Count = 0 Then
                Continue For
            End If
            Dim rc = (From c As DataColumn In r.Table.Columns Where Not _dt.Columns.Contains(c.ColumnName) Select c)
            Dim mCols() As String = (From sr As DataColumn In rc Select sr.ColumnName).OfType(Of String).ToArray
            For Each c As DataColumn In rc
                _dt.Columns.Add(c.ColumnName, c.DataType)
            Next
            For Each i As DataRow In _dt.Rows
                For Each c As String In mCols
                    i(c) = r(c)
                Next
            Next
            If IsNothing(tbl) Then tbl = _dt Else tbl.Merge(_dt)
        Next
        Call ToExcell(tbl)
    End Sub
    Private Sub bgGuiDon_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bgGuiDon.DoWork
        Dim dt As DataTable = e.Argument
        Dim mSg, mCode, mKey As String
        For Each r As DataRow In dt.Rows
            mCode = "" : mSg = ""
            mKey = r(mR("keyColumn")).ToString
            Try

                If Gui1HoSo(mKey, mCode, mSg) Then
                    bgGuiDon.ReportProgress(dt.Rows.IndexOf(r), {0, mCode, mSg})
                Else
                    bgGuiDon.ReportProgress(dt.Rows.IndexOf(r), {1, mCode, mSg})
                End If
            Catch ex As Exception
                IO.File.AppendAllText("xxlog.txt", vbNewLine & ex.Message)
            End Try

        Next
    End Sub
    Private Sub bgGuiDon_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles bgGuiDon.ProgressChanged
        TStatus.Text = "Đang gửi đơn (" & e.ProgressPercentage & ")"
        Dim mO() As Object = e.UserState
        If mO(0) = 0 Then
            dtg.Rows(e.ProgressPercentage).Cells(tt.Name).Value = SystemIcons.Information.ToBitmap
            dtg.Rows(e.ProgressPercentage).Cells(mR("columnUpdate")).Value = mO(1)
        Else
            dtg.Rows(e.ProgressPercentage).Cells(tt.Name).Value = SystemIcons.Error.ToBitmap
            dtg.Rows(e.ProgressPercentage).Tag = mO(2)
        End If
        If dtg.Rows.Count > e.ProgressPercentage Then
            dtg.FirstDisplayedScrollingRowIndex = Math.Max(e.ProgressPercentage - 5, 0)
        End If
    End Sub
    Private Sub bgGuiDon_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bgGuiDon.RunWorkerCompleted
        TStatus.Text = "Gửi đơn kết thúc"
        TQDon.Start()
    End Sub

    Private Sub dtg_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dtg.DataError

    End Sub

    Private Sub TQDon_Tick(sender As Object, e As EventArgs) Handles TQDon.Tick
        Try
            If CDate(txttungay.Text).ToShortDateString <> Now.ToShortDateString Then
                txttungay.Text = Now.ToShortDateString & " 00:00"
                txtdenngay.Text = Now.ToShortDateString & " 23:59"
            End If
            cbotrangthai.SelectedIndex = 0
            TStatus.Text = "Lấy danh sách đơn"
            Call cbodangphieu_SelectedIndexChanged(Nothing, Nothing)
            Dim dt As DataTable = dtg.DataSource.Copy
            If dt.Rows.Count > 0 Then

                Call MeZCheck.Lay_Phien_Lam_Viec()
                TStatus.Text = "Tổng số đơn(" & dt.Rows.Count & ")"
                TQDon.Stop()
                TStatus.Text = "Bắt đầu gửi đơn"
                bgGuiDon.RunWorkerAsync(dt)
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class