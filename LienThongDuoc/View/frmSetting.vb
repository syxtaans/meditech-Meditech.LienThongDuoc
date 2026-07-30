Imports System.Reflection

Public Class frmSetting
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape Then
            If dtgti.Visible Then dtgti.Visible = False : Return True
        End If
        If DiChuyenConTro(keyData, ActiveControl, True, , , dtgti) Then
            If keyData = Keys.Enter AndAlso dtgti.Visible AndAlso Not dtgti.CurrentCell Is Nothing Then
                dtgti.Tag.Text = dtgti.CurrentCell.Value
                dtgTLDonthuoc.CurrentCell.Value = dtgti.CurrentCell.Value
                dtgti.Visible = False
            End If
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub UI_Setting_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        mData.QueryExecute("Create Table tblThietLapDQG(id Int Primary Key,loaiphieu int,noisd int,keyColumn nVarchar(50),TableUpdate nVarchar(50),columnUpdate nVarchar(50),url nVarchar(500),IDV nVarchar(500),usID nVarchar(500),pass nVarchar(500),sqlView nVarchar(Max),sqlSend nVarchar(Max),XML_SqlView nVarchar(Max),XML_SqlSend nVarchar(Max));")
        mData.QueryExecute("Create Table tblThietLapDQG_ct(id Int,Key_Value nVarchar(250),Column_Value nVarchar(500),primary key(id,Key_Value))")
        mData.QueryExecute("IF COL_LENGTH('tblThietLapDQG', 'XML_SqlView') IS NULL ALTER TABLE tblThietLapDQG ADD XML_SqlView NVARCHAR(Max);")
        mData.QueryExecute("IF COL_LENGTH('tblThietLapDQG', 'XML_SqlSend') IS NULL ALTER TABLE tblThietLapDQG ADD XML_SqlSend NVARCHAR(Max);")
        dtgSetting.AutoGenerateColumns = False
        dtgSetting.DataSource = mData.QueryToDatatable("Select * From tblThietLapDQG Order By id")
        Dim mdb As New DataTable
        mdb.Columns.Add("id", GetType(Integer)) : mdb.Columns.Add("name", GetType(String))
        For Each s In [Enum].GetValues(GetType(Cls_CheckLTDUOC.LoaiPhieu))
            mdb.Rows.Add(CInt(s), Cls_CheckLTDUOC.GetEnumDescription(s))
        Next
        Loaiphieu.DataSource = mdb.Copy : Loaiphieu.ValueMember = "id" : Loaiphieu.DisplayMember = "name"
        mdb = mdb.Clone
        mdb.Rows.Add(0, "Nhà thuốc")
        mdb.Rows.Add(1, "Bệnh viện")
        noisd.DataSource = mdb.Copy : noisd.ValueMember = "id" : noisd.DisplayMember = "name"
    End Sub
    Public Enum Kieu
        Chuoi = 1
        So = 2
        Ngay = 3
    End Enum
    ''' <summary>
    ''' Chuyển kiểu dữ liệu phù hợ với biến
    ''' </summary>
    ''' <param name="Bien">Dữ liệu muốn chuyển</param>
    ''' <param name="K">Kiểu dữ liệu xẽ nhận để chuyển đổi</param>
    ''' <param name="Def">Giá trị mặc định trả về khi biển không đúng kiểu dữ liệu</param>
    ''' <param name="Dang">Định dạng kiểu dữ liệu muốn trả về</param>
    ''' <param name="hopphapkytu">True: Hợp pháp chuổi đưa ghép vào câu lệnh SQL Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function LocBien(ByVal Bien As Object, ByVal K As Kieu, Optional ByVal Def As Object = "", Optional ByVal Dang As String = "", Optional ByVal hopphapkytu As Boolean = False) As Object
        Dim mV As Object = Bien
        If IsDBNull(Def) OrElse IsNothing(Def) Then Def = ""
        If K = Kieu.Chuoi AndAlso (IsDBNull(Bien) OrElse IsNothing(Bien)) Then Return Def
        If K = Kieu.So AndAlso (IsDBNull(Bien) OrElse IsNothing(Bien) OrElse Not IsNumeric(Bien)) Then
            If Def.ToString <> "" AndAlso IsNumeric(Def) AndAlso Dang <> "" Then Return Format(Def * 1, Dang)
            If Def.ToString <> "" AndAlso IsNumeric(Def) Then Return Def * 1
            Return ""
        End If
        If K = Kieu.So AndAlso hopphapkytu Then Return Bien.ToString.Replace(".", "").Replace(",", ".")
        If K = Kieu.So AndAlso Dang <> "" Then Return Format(Bien * 1, Dang)
        If K = Kieu.So Then Return Bien * 1
        If K = Kieu.Ngay AndAlso (IsDBNull(Bien) OrElse IsNothing(Bien) OrElse Not fKiemTraNgay(Bien, , False, False)) Then
            mV = Def
            If Def.ToString <> "" AndAlso fKiemTraNgay(mV, , False, False) AndAlso Dang <> "" Then Return Format(Convert.ToDateTime(Def), Dang)
            If Def.ToString <> "" AndAlso fKiemTraNgay(mV, , False, False) Then Return Convert.ToDateTime(Def).ToShortDateString
            Return ""
        End If
        If K = Kieu.Ngay AndAlso Dang <> "" Then Return Format(Convert.ToDateTime(Bien), Dang)
        If K = Kieu.Ngay Then Return Convert.ToDateTime(Bien).ToShortDateString
        If K = Kieu.Chuoi AndAlso hopphapkytu Then Return Bien.ToString.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
        Return Bien
    End Function
    Public Function fKiemTraNgay(ByRef D As Object, Optional ByVal msg As String = "", Optional ByVal TrueDate As Boolean = False, Optional ByVal AllowNull As Boolean = True) As Boolean
        If IsDBNull(D) OrElse D Is Nothing OrElse ((D.GetType.Name = "String") AndAlso (D.Replace(" ", "").Replace("/", "") = "")) Then
            If Not AllowNull Then
                If msg <> "" Then
                    MsgBox(msg, MsgBoxStyle.Information)
                    Return False
                Else
                    D = Format(Date.Today, "dd/MM/yyyy")
                    Return True
                End If
            Else
                D = ""
                Return True
            End If
        End If
        Dim mDay As Integer, mArray() As String
        D = Replace(D, ".", "")
        D = Replace(D, ",", "")
        mArray = D.ToString.Split(" ")(0).Split("/")
        If mArray.Length <> 3 Then
            If TrueDate Then
                D = Format(Date.Today, "dd/MM/yyyy")
                Return True
            Else
                If msg <> "" Then MsgBox(msg, MsgBoxStyle.Information)
                Return False
            End If
        End If
        For i As Integer = 0 To mArray.Length - 1
            If Not IsNumeric(mArray(i)) Then
                Select Case i
                    Case 0
                        If TrueDate Then
                            mArray(i) = Date.Today.Day
                        Else
                            If msg <> "" Then MsgBox(msg, MsgBoxStyle.Information)
                            Return False
                        End If
                    Case 1
                        If TrueDate Then
                            mArray(i) = Date.Today.Month
                        Else
                            If msg <> "" Then MsgBox(msg, MsgBoxStyle.Information)
                            Return False
                        End If
                    Case 2
                        If TrueDate Then
                            mArray(i) = Date.Today.Year
                        Else
                            If msg <> "" Then MsgBox(msg, MsgBoxStyle.Information)
                            Return False
                        End If
                End Select
            End If
        Next i
        For i As Integer = mArray.Length - 1 To 0 Step -1
            Select Case i
                Case 2
                    If mArray(i) * 1 < 1900 Or mArray(i) * 1 > 9999 Then
                        If TrueDate Then
                            If mArray(i).Length < 4 Then
                                mArray(i) = Today.Year.ToString.Substring(0, Today.Year.ToString.Length - mArray(i).Length) & mArray(i)
                            Else
                                mArray(i) = Today.Year
                            End If
                        Else
                            If msg <> "" Then MsgBox(msg, MsgBoxStyle.Information)
                            Return False
                        End If
                    End If
                Case 1
                    If mArray(i) * 1 < 1 Or mArray(i) * 1 > 12 Then mDay = mArray(i) : mArray(i) = mArray(i - 1) : mArray(i - 1) = mDay
                    If mArray(i) * 1 < 1 Or mArray(i) * 1 > 12 Then
                        If TrueDate Then
                            mArray(i) = Date.Today.Month
                        Else
                            If msg <> "" Then MsgBox(msg, MsgBoxStyle.Information)
                            Return False
                        End If
                    End If
                Case 0
                    If mArray(i) * 1 < 1 Or mArray(i) * 1 > Date.DaysInMonth(mArray(2) * 1, mArray(1) * 1) Then
                        If TrueDate Then
                            mArray(i) = Date.DaysInMonth(mArray(2) * 1, mArray(1) * 1)
                        Else
                            If msg <> "" Then MsgBox(msg, MsgBoxStyle.Information)
                            Return False
                        End If
                    End If
            End Select
        Next i
        D = Format(CDate(mArray(0) * 1 & "/" & mArray(1) * 1 & "/" & mArray(2) * 1), "dd/MM/yyyy")
        Return True
    End Function

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub dtgSetting_RowValidated(sender As Object, e As DataGridViewCellEventArgs) Handles dtgSetting.RowValidated
        If IsNothing(dtgSetting.Rows(e.RowIndex).DataBoundItem) Then Return
        Dim dt As DataTable = dtgSetting.DataSource.Copy
        Dim mr As DataRow = dtgSetting.Rows(e.RowIndex).DataBoundItem.Row
        If IsDBNull(dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("id")) Then dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("id") = LocBien(dt.Compute("Max(id)", "1=1"), Kieu.So, 0) + 1
        If Not mData.CNDLServer(dtgSetting.DataSource, "Select * From tblThietLapDQG") Then
            MsgBox("Lỗi không cập nhập")
        Else
            If mData.QueryToDatatable("Select name From sys.columns Where object_Name(object_id)='" & mR("TableUpdate") & "' And name='" & mR("columnUpdate") & "'").Rows.Count = 0 Then
                Dim dts As DataTable = mData.QueryToDatatable("Select 'if Not Exists(Select Top 1 1 From sys.columns Where Object_Name(Object_id)='''+Name+''' And Name=''" & mr("columnUpdate") & "'') Begin Alter Table '+ Name +' Add " & mr("columnUpdate") & " nVarchar(50); End' From sys.tables Where (name Like '" & mr("TableUpdate") & "____' And ISNUMERIC (right(name,4))>0) Or name ='" & mr("TableUpdate") & "'")
                For Each r As DataRow In dts.Rows
                    mData.QueryExecute(r(0).ToString)
                Next
            End If
        End If
    End Sub
    Private Sub rtbSqlView_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles rtbSqlView.Validating, rtbSqlSend.Validating
        If sender.Modified Then
            If sender.Text.ToLower.Contains("delete") OrElse sender.Text.ToLower.Contains("update") OrElse sender.Text.ToLower.Contains("drop") Then
                e.Cancel = True
                MsgBox("Trong câu lệnh không được chứa lệnh (Drop, Update, Delete)", MsgBoxStyle.OkOnly Or MsgBoxStyle.Critical)
                Return
            End If
            dtgSetting.CurrentRow.DataBoundItem.Row("SqlView") = rtbSqlView.Text
            dtgSetting.CurrentRow.DataBoundItem.Row("SqlSend") = rtbSqlSend.Text
            If Not mData.CNDLServer(dtgSetting.DataSource, "Select * From tblThietLapDQG") Then
                MsgBox("Lỗi không cập nhập")
            End If
        End If
    End Sub
    Private Sub dtgTLDonthuoc_RowValidated(sender As Object, e As DataGridViewCellEventArgs) Handles dtgTLDonthuoc.RowValidated
        If IsNothing(dtgSetting.CurrentRow) OrElse dtgSetting.CurrentRow.IsNewRow Then Return
        Call mData.CNDLServer(dtgTLDonthuoc.DataSource, "Select * From tblThietLapDQG_ct Where id=" & dtgSetting.CurrentRow.DataBoundItem.Row("id"))
    End Sub
    Private Sub dtgSetting_RowEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dtgSetting.RowEnter
        If dtgSetting.Rows(e.RowIndex).IsNewRow Then
            rtbSqlSend.Text = ""
            rtbSqlView.Text = ""
            rtbSqlSend.AccessibleDescription = ""
            rtbSqlView.AccessibleDescription = ""
        Else
            rtbSqlSend.Text = dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("SqlSend").ToString
            rtbSqlView.Text = dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("SqlView").ToString
            rtbSqlSend.AccessibleDescription = dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("XML_SqlSend").ToString
            rtbSqlView.AccessibleDescription = dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("XML_SqlView").ToString
        End If
        If IsNothing(dtgSetting.CurrentRow) OrElse IsNothing(dtgSetting.Rows(e.RowIndex).DataBoundItem) Then Return
        Dim mObj As Object = Nothing
        Select Case dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("Loaiphieu")
            Case Cls_CheckLTDUOC.LoaiPhieu.Donthuoc
                mObj = GetType(DonThuocCoSo)
            Case Cls_CheckLTDUOC.LoaiPhieu.Hoadon
                mObj = GetType(Hoa_Don)
            Case Cls_CheckLTDUOC.LoaiPhieu.phieunhap
                mObj = GetType(Phieu_Nhap)
            Case Cls_CheckLTDUOC.LoaiPhieu.phieuxuat
                mObj = GetType(Phieu_Xuat)
        End Select
        Dim tbl As DataTable = mData.QueryToDatatable("Select * From tblThietLapDQG_ct Where id=" & dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("id"))
        Dim mf() As FieldInfo = mObj.GetFields
        For Each mInfo As FieldInfo In mf
            If mInfo.FieldType Is GetType(String) AndAlso tbl.Select("Key_Value='" & mInfo.Name & "'").Length = 0 Then
                tbl.Rows.Add(dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("id"), mInfo.Name, "")
            ElseIf Not mInfo.FieldType Is GetType(String) Then
                Dim typ As Type = mInfo.FieldType
                If typ.BaseType Is GetType(Array) Then
                    typ = typ.Assembly.CreateInstance(mInfo.DeclaringType.FullName & "+" & typ.Name.Replace("[]", "")).GetType
                Else
                    Dim mmf() As FieldInfo = typ.GetFields
                    For Each mmInfo As FieldInfo In mmf
                        If mmInfo.FieldType Is GetType(String) AndAlso tbl.Select("Key_Value='" & mInfo.Name & "." & mmInfo.Name & "'").Length = 0 Then
                            tbl.Rows.Add(dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("id"), mInfo.Name & "." & mmInfo.Name, "")
                        End If
                    Next
                    Continue For
                End If
                Dim mm() As FieldInfo = typ.GetFields
                For Each mIn As FieldInfo In mm
                    If mIn.FieldType Is GetType(String) AndAlso tbl.Select("Key_Value='" & mInfo.Name & "." & mIn.Name & "'").Length = 0 Then
                        tbl.Rows.Add(dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("id"), mInfo.Name & "." & mIn.Name, "")
                    End If
                Next
            End If
        Next
        dtgTLDonthuoc.AutoGenerateColumns = False
        dtgTLDonthuoc.DataSource = tbl
        Call mData.CNDLServer(tbl, "Select * From tblThietLapDQG_ct Where id=" & dtgSetting.Rows(e.RowIndex).DataBoundItem.Row("id"))
    End Sub

    Private Sub dtgTLDonthuoc_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles dtgTLDonthuoc.EditingControlShowing
        AddHandler e.Control.TextChanged, AddressOf Dtg_TextChange
    End Sub
    Private Sub Dtg_TextChange(sender As Object, e As EventArgs)
        If sender.Modified Then
            If Not dtgti.Visible Then
                Dim tbl As DataTable = mData.QueryToDatatable(String.Format(rtbSqlSend.Text, 0, "", ""))
                Dim mdt As New DataTable
                mdt.Columns.Add("col")
                For Each c As DataColumn In tbl.Columns
                    mdt.Rows.Add(c.ColumnName)
                Next
                dtgti.DataSource = mdt
                dtgti.Visible = dtgti.RowCount
                dtgti.Tag = sender
            End If
            If dtgti.Visible Then
                DinhViTienIch(dtgti, sender)
                TimKiem(dtgti, "col", sender.Text, sender)
            End If
        End If
    End Sub
#Region "Hàm phục vụ cho việc tìm kiếm dữ liệu"
    Private CotTimCu As String, DoiTuongTimCu As Object
    Private mViTriTimThay As Integer = -1, mKetQuaTim As Integer = -1
    Private BangTimKiem, BangTam As DataTable, mDrFinds() As DataRow = Nothing
    Private Function RefreshSource(ByVal CotTim As String, ByVal DoiTuongTim As Object) As Boolean
        Try
            If IsNothing(DoiTuongTim) Then Return True
            Select Case DoiTuongTim.GetType.Name
                Case "String", "Integer", "Int16", "Int32", "Int64", "Boolean", "Byte", "Char", "Date", "DateTime", "Decimal", "Double", "Long", "New", "Object", "SByte", "Short", "Single", "UInt16", "UInt32", "UInt64", "UInteger", "ULong", "UShort"
                    RefreshSource = Not ((DoiTuongTim = DoiTuongTimCu) AndAlso (CotTimCu = CotTim))
                    DoiTuongTimCu = DoiTuongTim
                Case Else
                    RefreshSource = Not ((DoiTuongTim.Name = DoiTuongTimCu) AndAlso (CotTimCu = CotTim))
                    DoiTuongTimCu = DoiTuongTim.Name
            End Select
        Catch ex As Exception
            RefreshSource = Not ((DoiTuongTim = DoiTuongTimCu) AndAlso (CotTimCu = CotTim))
            DoiTuongTimCu = DoiTuongTim
        End Try
        Return RefreshSource
    End Function
    ''' <summary>
    ''' Hàm trả về:
    ''' Vị trí của dòng dữ liệu trong trường hợp tìm thấy
    ''' -1 Trong trường hợp không tìm thấy
    ''' -2 Trong trường hợp đã tìm thấy ít nhất một lần trước đó
    ''' </summary>
    ''' <param name="NguonTim">Có thể là một DataGridView, DataTable, DataView, DataSet</param>
    ''' <param name="CotTim">Tên cột bạn đang cần tìm (Tên cột phải có trong nguồn)</param>
    ''' <param name="ChuoiTim">Truyền giá trị bạn đang cần tìm</param>
    ''' <param name="DoiTuongTim">Đối tượng bạn đang đứng trên nó để thự hiện tìm kiếm</param>
    ''' <param name="GanDung">False: Tự động di chuyển về ròng 0 nêu không tìm thấy (Trong trường hợp NguonTim là một DataGridView)</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function TimKiem(ByRef NguonTim As Object, ByVal CotTim As String, ByVal ChuoiTim As String, Optional ByVal DoiTuongTim As Object = Nothing, Optional ByVal GanDung As Boolean = True) As Integer
        If (TypeOf NguonTim Is DataGridView AndAlso IsNothing(NguonTim.DataSource)) OrElse IsNothing(NguonTim) Then Return -1
        If ChuoiTim Is Nothing OrElse ChuoiTim = "" Then Return -1
        If TypeOf NguonTim Is DataGridView Then
            If TypeOf NguonTim.DataSource Is DataTable Then
                BangTimKiem = NguonTim.DataSource
            ElseIf TypeOf NguonTim.DataSource Is DataView Then
                BangTimKiem = NguonTim.DataSource.Table
            ElseIf TypeOf NguonTim.DataSource Is DataSet Then
                BangTimKiem = NguonTim.DataSource.Tables(NguonTim.DataMember)
            Else
                Return -1
            End If
        Else
            If TypeOf NguonTim Is DataTable Then
                BangTimKiem = NguonTim
            ElseIf TypeOf NguonTim Is DataView Then
                BangTimKiem = NguonTim.Table
            ElseIf TypeOf NguonTim Is DataSet AndAlso NguonTim.Tables.Count > 0 Then
                BangTimKiem = NguonTim.Tables(0)
            Else
                Return -1
            End If
        End If
        If BangTimKiem.Rows.Count = 0 Then Return -1

        If (CotTim <> CotTimCu) OrElse (Not IsNothing(BangTam) AndAlso BangTam.Rows.Count <> BangTimKiem.DefaultView.Count) OrElse RefreshSource(CotTim, DoiTuongTim) Then BangTam = Nothing
        CotTimCu = CotTim
        If CotTim.Contains(" ") Then CotTim = "[" & CotTim & "]"
        If ChuoiTim.Length = 1 Then mKetQuaTim = -1
        If IsNothing(BangTam) Then BangTam = BangTimKiem.DefaultView.ToTable
        Select Case BangTam.Columns(CotTimCu).DataType.Name
            Case GetType(String).Name
            Case GetType(DateTime).Name : If Not IsDate(ChuoiTim) Then Return -1
            Case Else
                If Not IsNumeric(ChuoiTim) Then
                    Return -1
                ElseIf IsNumeric(ChuoiTim) Then
                    ChuoiTim = ChuoiTim.Replace(".", "").Replace(" ", "")
                End If
        End Select
        mViTriTimThay = -1
        mDrFinds = BangTam.Select(CotTim & "='" & ChuoiTim.Replace("'", "''") & "'")
        If mDrFinds.Length > 0 Then
            mViTriTimThay = BangTam.Rows.IndexOf(mDrFinds(0))
        Else
            mViTriTimThay = -1
            Select Case BangTam.Columns(CotTimCu).DataType.Name
                Case GetType(String).Name
                Case Else : Return mKetQuaTim
            End Select
            If BangTam.Select(CotTim & " Like '" & ChuoiTim.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]") & "%'").Length > 0 Then
                For Each dr As DataRow In BangTam.Rows
                    If InStr(1, dr.Item(CotTimCu).ToString, ChuoiTim, CompareMethod.Text) = 1 OrElse ((dr.Item(CotTimCu).ToString.Length >= ChuoiTim.Length) AndAlso (dr.Item(CotTimCu).ToString.Substring(0, ChuoiTim.Length).ToUpper = ChuoiTim.ToUpper)) Then
                        mViTriTimThay = BangTam.Rows.IndexOf(dr) : Exit For
                    End If
                Next dr
            ElseIf BangTam.Select(CotTim & " Like '%" & ChuoiTim.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]") & "%'").Length > 0 Then
                For Each dr As DataRow In BangTam.Rows
                    If InStr(1, dr.Item(CotTimCu).ToString, ChuoiTim, CompareMethod.Text) >= 1 OrElse ((dr.Item(CotTimCu).ToString.Length >= ChuoiTim.Length) AndAlso (dr.Item(CotTimCu).ToString.Substring(0, ChuoiTim.Length).ToUpper = ChuoiTim.ToUpper)) Then
                        mViTriTimThay = BangTam.Rows.IndexOf(dr) : Exit For
                    End If
                Next dr
            End If
        End If
        If mViTriTimThay >= 0 Then
            If TypeOf NguonTim Is DataGridView Then
                Dim Old As Integer = mViTriTimThay
                NguonTim.CurrentCell = NguonTim.Item(NguonTim.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Name, mViTriTimThay)
                NguonTim.FirstDisplayedScrollingRowIndex = Old
            End If
            mKetQuaTim = -2
            Return mViTriTimThay
        End If
        If Not GanDung AndAlso TypeOf NguonTim Is DataGridView Then
            NguonTim.CurrentCell = NguonTim.Item(NguonTim.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Name, 0)
            NguonTim.FirstDisplayedScrollingRowIndex = 0
        End If
        Return mKetQuaTim
    End Function
#End Region


    Private Sub btnExit_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub
    Private Sub dtgSetting_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dtgSetting.DataError

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) 
        Dim Colp As New Dictionary(Of String, String)
        Dim r As DataRow = dtgSetting.CurrentRow.DataBoundItem.Row
        Colp.Add("{" & r("keycolumn") & "}", r("keycolumn"))
        Dim dlg As New frmDesignSQL(rtbSqlView.AccessibleDescription, Colp)
        If dlg.ShowDialog() = Windows.Forms.DialogResult.OK Then
            rtbSqlView.Text = dlg.SQL
            rtbSqlView.AccessibleDescription = dlg.XML
            dtgSetting.CurrentRow.DataBoundItem.Row("SqlView") = rtbSqlView.Text
            dtgSetting.CurrentRow.DataBoundItem.Row("XML_SqlView") = rtbSqlView.AccessibleDescription
            If Not mData.CNDLServer(dtgSetting.DataSource, "Select * From tblThietLapDQG") Then
                MsgBox("Lỗi không cập nhập")
            End If
        End If
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) 
        Dim Colp As New Dictionary(Of String, String)
        Dim r As DataRow = dtgSetting.CurrentRow.DataBoundItem.Row
        Colp.Add("{" & r("keycolumn") & "}", r("keycolumn"))
        Dim dlg As New frmDesignSQL(rtbSqlSend.AccessibleDescription, Colp)
        If dlg.ShowDialog() = Windows.Forms.DialogResult.OK Then
            rtbSqlSend.Text = dlg.SQL
            rtbSqlSend.AccessibleDescription = dlg.XML
            dtgSetting.CurrentRow.DataBoundItem.Row("SqlSend") = rtbSqlSend.Text
            dtgSetting.CurrentRow.DataBoundItem.Row("XML_SqlSend") = rtbSqlSend.AccessibleDescription
            If Not mData.CNDLServer(dtgSetting.DataSource, "Select * From tblThietLapDQG") Then
                MsgBox("Lỗi không cập nhập")
            End If
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If MsgBox("Bạn có chắc muốn xóa hết thiết lập cấu hình?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question) = MsgBoxResult.No Then Return
        mData.QueryExecute("Delete tblThietLapDQG; Delete tblThietLapDQG_ct")
        Call UI_Setting_Shown(Nothing, Nothing)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim dlg As New OpenFileDialog()
        dlg.Filter = "Xml file|*.xml"
        If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            mData.QueryExecute("Delete tblThietLapDQG; Delete tblThietLapDQG_ct")
            Dim dts As New DataSet
            dts.ReadXml(dlg.FileName, XmlReadMode.ReadSchema)
            If mData.UpdateDataset(dts, {"tblThietLapDQG", "tblThietLapDQG_ct"}) Then
                MsgBox("cập nhập file cấu hình thành công!", MsgBoxStyle.OkOnly Or MsgBoxStyle.Information)
            End If
        End If
        Call UI_Setting_Shown(Nothing, Nothing)
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim dlg As New SaveFileDialog()
        dlg.DefaultExt = "xml"
        dlg.Filter = "Xml file|*.xml"
        If dlg.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim dts As DataSet = mData.QueryToDataset("Select * From tblThietLapDQG ; Select * From tblThietLapDQG_ct")
            dts.WriteXml(dlg.FileName, XmlWriteMode.WriteSchema)
            If IO.File.Exists(dlg.FileName) Then
                MsgBox("Xuất file cấu hình thành công!", MsgBoxStyle.OkOnly Or MsgBoxStyle.Information)
            End If
        End If
    End Sub
End Class