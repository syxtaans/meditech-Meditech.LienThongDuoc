Public Class frmDesignSQL
    Private grKhois As Dictionary(Of String, GrUni)
    Private pr As New Dictionary(Of String, String)
    Private _xmlOut As String = ""
    Private _SqlOut As String = ""
    Public Property XML As String
        Set(value As String)
            _xmlOut = value
        End Set
        Get
            Return _xmlOut
        End Get
    End Property
    Public Property SQL As String
        Set(value As String)
            _SqlOut = value
        End Set
        Get
            Return _SqlOut
        End Get
    End Property
    Sub New(sXml As String, p As Dictionary(Of String, String))
        InitializeComponent()
        If sXml = "" Then Return
        pr = p
        Dim m_Xml As New DataSet
        m_Xml.ReadXml(New IO.StringReader(sXml), XmlReadMode.ReadSchema)
        ReadByDataSet(m_Xml)
    End Sub
    Sub New(sXml As DataSet, p As Dictionary(Of String, String))
        InitializeComponent()
        pr = p
        ReadByDataSet(sXml)
    End Sub
    Private Sub ReadByDataSet(sXml As DataSet)
        Dim m_Xml As DataSet = sXml.Copy
        dtgCot.RowCount = m_Xml.Tables("TableTmp").Rows.Count + 1
        Dim Cols() As String = {}
        For Each dr As DataGridViewRow In dtgCot.Rows
            If dr.IsNewRow Then Continue For
            For Each c As DataColumn In m_Xml.Tables("TableTmp").Columns
                If m_Xml.Tables("TableTmp").Rows(dr.Index)(c.ColumnName).ToString = "-1" Then m_Xml.Tables("TableTmp").Rows(dr.Index)(c.ColumnName) = DBNull.Value
                dr.Cells(c.ColumnName).Value = m_Xml.Tables("TableTmp").Rows(dr.Index)(c.ColumnName)
            Next
            ReDim Preserve Cols(Cols.Length)
            Cols(UBound(Cols)) = dr.Cells(tencot.Name).Value
        Next
        Dim r As DataRow = m_Xml.Tables("Setting").Rows(0)
        grKhois = New Dictionary(Of String, GrUni)
        Gr.Controls.Clear()
        For i As Integer = 1 To r("sobang")
            Dim grss As New GrUni
            grss.NapThamSo(pr)
            grss.Dock = DockStyle.Top
            Gr.Controls.Add(grss)
            grss.BringToFront()
            grss.Load_Cautruc(i, m_Xml)
            grss.SetColumnOut(Cols)
            grKhois.Add("GR_" & i, grss)
        Next
    End Sub
    Private Sub TI_DesignSQL_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim tbl As New DataTable
        tbl.Columns.Add("SqlCom", GetType(String))
        tbl.Rows.Add("Group By")
        tbl.Rows.Add("Max")
        tbl.Rows.Add("Min")
        tbl.Rows.Add("Avg")
        tbl.Rows.Add("Count")
        tbl.Rows.Add("Sum")
        tbl.Rows.Add("STT")
        groupBy.DataSource = tbl.Copy : groupBy.DisplayMember = "SqlCom" : groupBy.ValueMember = "SqlCom"
        tbl.Clear()
        tbl.Rows.Add("Ascending")
        tbl.Rows.Add("Descending")
        tbl.Rows.Add(" ")
        SortType.DataSource = tbl.Copy : SortType.DisplayMember = "SqlCom" : SortType.ValueMember = "SqlCom"
    End Sub
    Private Sub TAddKhoi_Click(sender As Object, e As EventArgs) Handles TAddKhoi.Click
        If IsNothing(grKhois) Then
            grKhois = New Dictionary(Of String, GrUni)
        End If
        Dim Cols() As String = (From r As DataGridViewRow In dtgCot.Rows Select r.Cells("tencot").Value).OfType(Of String).ToArray
        Dim grss As New GrUni
        grss.NapThamSo(pr)
        grss.Dock = DockStyle.Top
        Gr.Controls.Add(grss)
        grss.BringToFront()
        grss.SetColumnOut(Cols)
        grKhois.Add("GR_" & grKhois.Count, grss)
    End Sub
    Function GetXML() As String
        Dim m_Xml As New DataSet
        Dim tbl As DataTable
        Dim dr As DataRow, i As Integer = 0
        tbl = New DataTable
        tbl.TableName = "Setting"
        tbl.Columns.Add("sobang", GetType(Integer))
        tbl.Columns.Add("SqlBoSung", GetType(String))
        dr = tbl.NewRow : tbl.Rows.Add(dr)
        dr("sobang") = grKhois.Count
        m_Xml.Merge(tbl)
        tbl = New DataTable
        tbl.TableName = "TableTmp"
        For Each c As DataGridViewColumn In dtgCot.Columns
            tbl.Columns.Add(c.Name, IIf(c.CellType.Name = "DataGridViewCheckBoxCell", GetType(Boolean), GetType(String)))
        Next
        For Each r As DataGridViewRow In dtgCot.Rows
            If r.IsNewRow Then Continue For
            dr = tbl.NewRow : tbl.Rows.Add(dr)
            For Each c As DataGridViewColumn In dtgCot.Columns
                dr(c.Name) = If(r.Cells(c.Name).Value Is Nothing, -1, r.Cells(c.Name).Value)
            Next
        Next
        m_Xml.Merge(tbl)
        For Each k As KeyValuePair(Of String, GrUni) In grKhois
            i += 1
            k.Value.LayTable(i, m_Xml)
        Next
        Dim ts As New IO.StringWriter
        m_Xml.WriteXml(ts, XmlWriteMode.WriteSchema)
        Return ts.ToString
    End Function
    Function GetXMLToSQL(sXml As String) As String
        Dim mSql As String = ""
        Dim Cols() As String = {}
        Dim GrCols() As String = {}
        Dim tbl As DataTable
        Dim m_Xml As New DataSet
        m_Xml.ReadXml(New IO.StringReader(sXml), XmlReadMode.ReadSchema)
        mSql = vbNewLine
        For i As Integer = 1 To m_Xml.Tables("Setting").Rows(0)("sobang")
            tbl = m_Xml.Tables("Select" & i)
            Dim mSSelect() As String = {}, mGroup() As String = {}, mHaving() As String = {}, mFrom As String = "", mWhere As String = ""
            For j As Integer = 0 To tbl.Rows.Count - 1
                Dim r As DataRow = tbl.Rows(j)
                If r("hamtk").ToString = "Group By" Then
                    ReDim Preserve mSSelect(mSSelect.Length)
                    mSSelect(UBound(mSSelect)) = r("congthuc").ToString & " " & r("cot").ToString
                    ReDim Preserve mGroup(mGroup.Length)
                    mGroup(UBound(mGroup)) = r("congthuc").ToString
                    If r("Where").ToString <> "" Then
                        mWhere &= IIf(mWhere = "", "Where ", " ") & r("Where").ToString
                    End If
                ElseIf r("hamtk").ToString = " " OrElse r("hamtk").ToString = "" Then
                    If r("Where").ToString <> "" Then
                        mWhere &= IIf(mWhere = "", "Where ", " ") & r("Where").ToString
                    End If
                Else
                    ReDim Preserve mSSelect(mSSelect.Length)
                    mSSelect(UBound(mSSelect)) = r("hamtk").ToString & "(" & r("congthuc").ToString & ") " & r("cot").ToString
                    If r("Where").ToString <> "" Then
                        ReDim Preserve mHaving(mHaving.Length)
                        mHaving(UBound(mHaving)) = r("hamtk").ToString & "(" & r("congthuc").ToString & ")" & r("Where").ToString
                    End If
                End If
            Next
            tbl = m_Xml.Tables("From" & i)
            For Each r As DataRow In tbl.Rows
                mFrom &= r("lienket").ToString & " " & r("bangsd").ToString & " " & r("bidanh").ToString & " " & IIf(r("dieukien").ToString = "", "", " On ") & r("dieukien").ToString
            Next
            mSql &= "Select " & Join(mSSelect, ",") & vbNewLine & "From" & mFrom & IIf(mWhere <> "", vbNewLine & mWhere, "") & vbNewLine & "Group By " & Join(mGroup, ",") & IIf(mHaving.Length > 0, vbNewLine & "Having " & Join(mHaving, ","), "") & vbNewLine
        Next
        tbl = m_Xml.Tables("TableTmp")
        Dim Order() As String = (From r As DataRow In tbl.Rows Where IsNumeric(r("thutu").ToString) AndAlso Convert.ToInt16(r("thutu")) > -1 Order By Convert.ToInt16(r("thutu")) Ascending Select r("tencot") & " " & IIf(r("SortType").ToString = "Descending", "Desc", "Asc")).OfType(Of String).ToArray
        For Each r As DataRow In tbl.Rows
            If Not r("SDIn") Then Continue For
            ReDim Preserve Cols(Cols.Length)
            If r("groupBy").ToString = "Group By" Then
                Cols(UBound(Cols)) = r("tencot").ToString
                ReDim Preserve GrCols(GrCols.Length)
                GrCols(UBound(GrCols)) = r("tencot").ToString
            ElseIf r("groupBy").ToString = "STT" Then
                If Order.Length = 0 Then
                    Cols(UBound(Cols)) = r("tencot").ToString
                Else
                    Cols(UBound(Cols)) = "Row_Number()Over(Order By " & Join(Order, ",") & ") " & r("tencot").ToString
                End If
            ElseIf r("groupBy").ToString = " " Then
                Cols(UBound(Cols)) = r("tencot").ToString
            Else
                Cols(UBound(Cols)) = r("groupBy").ToString & "(" & r("tencot").ToString & ") " & r("tencot").ToString
            End If
        Next

        Return String.Format(<sql>Set dateformat dmy
Select {0}
From (
{1}
) tbl
Group By {2}</sql>.Value, Join(Cols, ","), mSql, Join(GrCols, ",")) & vbNewLine & IIf(Order.Length > 0, vbNewLine & " Order By " & Join(Order, ","), "")
    End Function
    Private Sub btnluu_Click(sender As Object, e As EventArgs) Handles btnluu.Click
        _xmlOut = GetXML()
        _SqlOut = GetXMLToSQL(_xmlOut)
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        DialogResult = Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub dtgCot_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dtgCot.DataError
        TStatus.Text = e.Exception.Message
    End Sub
End Class
Public Class GrUni
    Inherits UserControl
    Private DsCotDL() As String = {}
    Private dtgti As New DataGridView
    Private txt As DataGridViewTextBoxEditingControl
    Private pr As New Dictionary(Of String, String)
    Sub New()
        InitializeComponent()
        dtgti.AutoGenerateColumns = False
        dtgti.AllowUserToAddRows = False
        dtgti.ColumnHeadersVisible = False
        dtgti.RowHeadersVisible = False
        dtgti.Hide()
        Dim tbl As New DataTable
        tbl.Columns.Add("SqlCom", GetType(String))
        tbl.Rows.Add("Group By")
        tbl.Rows.Add("Max")
        tbl.Rows.Add("Min")
        tbl.Rows.Add("Avg")
        tbl.Rows.Add("Count")
        tbl.Rows.Add("Sum")
        tbl.Rows.Add(" ")
        hamtk.DataSource = tbl.Copy : hamtk.DisplayMember = "SqlCom" : hamtk.ValueMember = "SqlCom"
        tbl.Clear()
        tbl.Rows.Add("Join")
        tbl.Rows.Add("Inner Join")
        tbl.Rows.Add("Left Join")
        tbl.Rows.Add("Right Join")
        tbl.Rows.Add("Full Join")
        tbl.Rows.Add(" ")
        lienket.DataSource = tbl.Copy : lienket.DisplayMember = "SqlCom" : lienket.ValueMember = "SqlCom"

    End Sub
    Sub NapThamSo(_p As Dictionary(Of String, String))
        pr = _p
    End Sub
    Private Function napThamSo() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("KeyWord", GetType(String))
        dt.Columns.Add("KeyWords", GetType(String))
        For Each c As KeyValuePair(Of String, String) In pr
            dt.Rows.Add(c.Key, c.Key)
        Next
        Return dt
    End Function
    Sub SetColumnOut(Cols() As String)
        DsCotDL = Cols
        dtgSelect.RowCount = DsCotDL.Length
        For Each r As DataGridViewRow In dtgSelect.Rows
            r.Cells(cot.Name).Value = DsCotDL(r.Index)
        Next
    End Sub
    ReadOnly Property ToSql As String
        Get
            Dim mSSelect() As String = {}, mGroup() As String = {}, mHaving() As String = {}, mFrom As String = "", mWhere As String = ""
            For i As Integer = 0 To dtgSelect.Rows.Count - 1
                Dim r As DataGridViewRow = dtgSelect.Rows(i)
                ReDim Preserve mSSelect(mSSelect.Length)
                If r.Cells(hamtk.Name).Value.ToString = "Group By" OrElse r.Cells(hamtk.Name).Value.ToString = " " Then
                    mSSelect(UBound(mSSelect)) = r.Cells(congthuc.Name).Value & " " & r.Cells(cot.Name).Value
                    ReDim Preserve mGroup(mGroup.Length)
                    mGroup(UBound(mGroup)) = r.Cells(congthuc.Name).Value
                    If r.Cells(Where.Name).Value.ToString <> "" Then
                        mWhere &= IIf(mWhere = "", "Where ", " ") & r.Cells(Where.Name).Value.ToString
                    End If
                Else
                    mSSelect(UBound(mSSelect)) = r.Cells(hamtk.Name).Value & "(" & r.Cells(congthuc.Name).Value & ") " & r.Cells(cot.Name).Value
                    If r.Cells(Where.Name).Value.ToString <> "" Then
                        ReDim Preserve mHaving(mHaving.Length)
                        mHaving(UBound(mHaving)) = r.Cells(hamtk.Name).Value & "(" & r.Cells(congthuc.Name).Value & ")" & r.Cells(Where.Name).Value
                    End If
                End If
            Next

            For Each r As DataGridViewRow In dtgFrom.Rows
                If r.IsNewRow Then Continue For
                mFrom &= r.Cells(lienket.Name).Value & " " & r.Cells(bangsd.Name).Value & " " & r.Cells(bidanh.Name).Value & " " & IIf(r.Cells(dieukien.Name).Value.ToString = "", "", " On ") & r.Cells(dieukien.Name).Value.ToString
            Next
            Return "Select " & Join(mSSelect, ",") & vbNewLine & "From" & mFrom & vbNewLine & mWhere & vbNewLine & "Group By " & Join(mGroup, ",") & IIf(mHaving.Length > 0, vbNewLine & "Having " & Join(mHaving, ","), "")
        End Get
    End Property
    Function LayLenhSql() As DataTable
        Dim _KeyWords() As String = {"ADD", "EXTERNAL", "PROCEDURE", "ALL", "FETCH", "PUBLIC", "ALTER", "FILE", "RAISERROR", "AND", "FILLFACTOR", "READ", "ANY", "FOR", "READTEXT", "AS", "FOREIGN", "RECONFIGURE", "ASC", "FREETEXT", "REFERENCES", "AUTHORIZATION", "FREETEXTTABLE", "REPLICATION", "BACKUP", "FROM", "RESTORE", "BEGIN", "FULL", "RESTRICT", "BETWEEN", "FUNCTION", "RETURN", "BREAK", "GOTO", "REVERT", "BROWSE", "GRANT", "REVOKE", "BULK", "GROUP", "RIGHT", "BY", "HAVING", "ROLLBACK", "CASCADE", "HOLDLOCK", "ROWCOUNT", "CASE", "IDENTITY", "ROWGUIDCOL", "CHECK", "IDENTITY_INSERT", "RULE", "CHECKPOINT", "IDENTITYCOL", "SAVE", "CLOSE", "IF", "SCHEMA", "CLUSTERED", "IN", "SECURITYAUDIT", "COALESCE", "INDEX", "SELECT", "COLLATE", "INNER", "SEMANTICKEYPHRASETABLE", "COLUMN", "INSERT", "SEMANTICSIMILARITYDETAILSTABLE", "COMMIT", "INTERSECT", "SEMANTICSIMILARITYTABLE", "COMPUTE", "INTO", "SESSION_USER", "CONSTRAINT", "IS", "SET", "CONTAINS", "JOIN", "SETUSER", "CONTAINSTABLE", "KEY", "SHUTDOWN", "CONTINUE", "KILL", "SOME", "CONVERT", "LEFT", "STATISTICS", "CREATE", "LIKE", "SYSTEM_USER", "CROSS", "LINENO", "TABLE", "CURRENT", "LOAD", "TABLESAMPLE", "CURRENT_DATE", "MERGE", "TEXTSIZE", "CURRENT_TIME", "NATIONAL", "THEN", "CURRENT_TIMESTAMP", "NOCHECK", "TO", "CURRENT_USER", "NONCLUSTERED", "TOP", "CURSOR", "NOT", "TRAN", "DATABASE", "NULL", "TRANSACTION", "DBCC", "NULLIF", "TRIGGER", "DEALLOCATE", "OF", "TRUNCATE", "DECLARE", "OFF", "TRY_CONVERT", "DEFAULT", "OFFSETS", "TSEQUAL", "DELETE", "ON", "UNION", "DENY", "OPEN", "UNIQUE", "DESC", "OPENDATASOURCE", "UNPIVOT", "DISK", "OPENQUERY", "UPDATE", "DISTINCT", "OPENROWSET", "UPDATETEXT", "DISTRIBUTED", "OPENXML", "USE", "DOUBLE", "OPTION", "USER", "DROP", "OR", "VALUES", "DUMP", "ORDER", "VARYING", "ELSE", "OUTER", "VIEW", "END", "OVER", "WAITFOR", "ERRLVL", "PERCENT", "WHEN", "ESCAPE", "PIVOT", "WHERE", "EXCEPT", "PLAN", "WHILE", "EXEC", "PRECISION", "WITH", "EXECUTE", "PRIMARY", "WITHIN GROUP", "EXISTS", "PRINT", "WRITETEXT", "EXIT", "PROC"}
        Dim _tblKeyword As New DataTable
        _tblKeyword.Columns.Add("KeyWord", GetType(String))
        _tblKeyword.Columns.Add("KeyWords", GetType(String))
        For Each r As String In _KeyWords
            _tblKeyword.Rows.Add(Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(r.ToLower), Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(r.ToLower))
        Next
        Return _tblKeyword
    End Function
    Function LayCotSD(bang As String, Optional bidanh As String = "") As DataTable
        Dim dtg As DataTable = mData.QueryToDatatable("Select top 0 * From " & bang & " a")
        Dim dt As New DataTable
        dt.Columns.Add("KeyWord", GetType(String))
        dt.Columns.Add("KeyWords", GetType(String))
        For Each c As DataColumn In dtg.Columns
            dt.Rows.Add(bidanh & c.ColumnName, c.ColumnName)
        Next
        Return dt
    End Function
    Function layCotTheoBiDanh(N As String) As DataTable
        Dim tenbang As String = ""
        For Each r As DataGridViewRow In dtgFrom.Rows
            If (r.Cells(bidanh.Name).Value.ToString = N) Then tenbang = r.Cells(bangsd.Name).Value.ToString : Exit For
        Next
        Return LayCotSD(tenbang, N & ".")
    End Function
    Function LayBangs() As DataTable
        Return mData.QueryToDatatable("Select name KeyWord,name KeyWords From sys.tables")
    End Function
    Sub Load_Cautruc(i As Integer, ds As DataSet)
        Dim tbl As DataTable = ds.Tables("Select" & i)
        ReDim DsCotDL(tbl.Rows.Count - 1)
        dtgSelect.RowCount = tbl.Rows.Count
        For Each r As DataRow In tbl.Rows
            DsCotDL(tbl.Rows.IndexOf(r)) = r("Cot").ToString
            For Each c As DataColumn In tbl.Columns
                If dtgSelect.Columns.Contains(c.ColumnName) Then dtgSelect.Rows(tbl.Rows.IndexOf(r)).Cells(c.ColumnName).Value = r(c.ColumnName)
            Next
        Next
        tbl = ds.Tables("From" & i)
        dtgFrom.RowCount = tbl.Rows.Count + 1
        For Each r As DataRow In tbl.Rows
            For Each c As DataColumn In tbl.Columns
                dtgFrom.Rows(tbl.Rows.IndexOf(r)).Cells(c.ColumnName).Value = r(c.ColumnName)
            Next
        Next
    End Sub
    Sub LayTable(i As Integer, ds As DataSet)
        Dim tbl As New DataTable
        Dim dr As DataRow
        tbl.TableName = "Select" & i
        For Each c As DataGridViewColumn In dtgSelect.Columns
            tbl.Columns.Add(c.Name, GetType(String))
        Next
        For Each r As DataGridViewRow In dtgSelect.Rows
            dr = tbl.NewRow
            For Each c As DataGridViewColumn In dtgSelect.Columns
                dr(c.Name) = r.Cells(c.Name).Value
            Next
            tbl.Rows.Add(dr)
        Next
        ds.Merge(tbl)
        tbl = New DataTable
        tbl.TableName = "From" & i
        For Each c As DataGridViewColumn In dtgFrom.Columns
            tbl.Columns.Add(c.Name, GetType(String))
        Next
        For Each r As DataGridViewRow In dtgFrom.Rows
            If r.IsNewRow Then Continue For
            dr = tbl.NewRow
            For Each c As DataGridViewColumn In dtgFrom.Columns
                dr(c.Name) = r.Cells(c.Name).Value
            Next
            tbl.Rows.Add(dr)
        Next
        ds.Merge(tbl)
    End Sub
    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        dtgFrom.Rows.Remove(dtgFrom.CurrentRow)
    End Sub
    Private Sub dtgSelect_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dtgSelect.DataError, dtgFrom.DataError

    End Sub
    Private Sub dtgFrom_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles dtgFrom.EditingControlShowing, dtgSelect.EditingControlShowing
        If Not TypeOf e.Control Is DataGridViewTextBoxEditingControl Then
            Return
        End If
        e.Control.Name = sender.Columns(sender.CurrentCell.ColumnIndex).Name
        AddHandler e.Control.TextChanged, AddressOf Txt_Changed
    End Sub
    Private Sub Txt_Changed(sender As Object, e As EventArgs)
        If Not sender.Modified Then Return
        Dim dt As New DataTable
        dt.Columns.Add("KeyWord", GetType(String))
        dt.Columns.Add("KeyWords", GetType(String))
        Dim Word As String = CType(sender, TextBox).Text
        Dim mI As Integer = CType(sender, TextBox).SelectionStart
        Dim mX As Integer = 0, mFind As String = ""
        For Each st As String In {"+", "-", "*", "/", ")", "(", " ", "=", ","}
            mX = Math.Max(mX, Word.Substring(0, mI).LastIndexOf(st) + 1)
        Next
        Word = Word.Substring(mX, mI - mX)
        Select Case sender.Name
            Case bangsd.Name
                txt = sender
                mFind = Word
                dt.Merge(LayBangs)
                dt.Merge(LayLenhSql)
            Case dieukien.Name, congthuc.Name, Where.Name
                txt = sender
                If Word.Contains(".") Then
                    Dim mss() As String = Word.Split(".")
                    dt.Merge(layCotTheoBiDanh(mss(0)))
                    mFind = mss(1)
                Else
                    mFind = Word
                End If
                dt.Merge(LayLenhSql)
        End Select
        dt.Merge(NapThamSo)
        If dt.Rows.Count > 0 Then
            dtgti.DataSource = dt
            If Not dtgti.Columns.Contains("KeyWords") Then
                dtgti.Columns.Add("KeyWords", "KeyWords")
                dtgti.Columns("KeyWords").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                dtgti.Columns("KeyWords").DataPropertyName = "KeyWords"
            End If
            dtgti.AutoGenerateColumns = False
            dtgti.DataSource = dt
            sender.focus()
            DinhViTienIch(dtgti, sender)
            dt.DefaultView.RowFilter = "KeyWords Like '" & mFind.Replace("'", "''").Replace("[", "[[]") & "%'"
            dtgti.Visible = dt.DefaultView.Count > 0
        End If
    End Sub
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, ByVal keyData As Keys) As Boolean

        If keyData = Keys.Tab Then keyData = Keys.Enter
        If keyData = Keys.Escape AndAlso dtgti.Visible Then
            dtgti.Visible = False
            Return True
        End If
        If dtgti.Visible AndAlso (keyData = Keys.Left OrElse keyData = Keys.Right) Then
            Dim mCr As Char = IIf(keyData = Keys.Right, txt.Text.Substring(txt.SelectionStart, 1), IIf(txt.SelectionStart = 0, Chr(10), txt.Text.Substring(txt.SelectionStart - 1, 1)))
            If mCr = Chr(10) OrElse mCr = Chr(32) Then
                dtgti.Hide()
            End If
            Return False
        End If
        If DiChuyenConTro(keyData, ActiveControl, True, , , dtgti) Then
            If keyData = Keys.Enter AndAlso dtgti.Visible Then
                If Not dtgti.CurrentRow Is Nothing Then
                    Dim Word As String = txt.Text
                    Dim mI As Integer = txt.SelectionStart
                    Dim mX As Integer = 0
                    For Each st As String In {"+", "-", "*", "/", ")", "(", " ", "=", ","}
                        mX = Math.Max(mX, Word.Substring(0, mI).LastIndexOf(st) + 1)
                    Next
                    Word = Word.Substring(mX, mI - mX)
                    txt.Select(mX, mI - mX)
                    txt.SelectedText = dtgti.CurrentRow.DataBoundItem.row("KeyWord").ToString
                End If
                dtgti.Visible = False
            End If
            Return True
        End If
        Return False
    End Function
#Region "Design"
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
    Private components As System.ComponentModel.IContainer
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.dtgSelect = New System.Windows.Forms.DataGridView()
        Me.cot = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.congthuc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.hamtk = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Where = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtgFrom = New System.Windows.Forms.DataGridView()
        Me.bangsd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.bidanh = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lienket = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.dieukien = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnDel = New System.Windows.Forms.Button()
        CType(Me.dtgSelect, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dtgSelect
        '
        Me.dtgSelect.AllowUserToAddRows = False
        Me.dtgSelect.AllowUserToDeleteRows = False
        Me.dtgSelect.AllowUserToResizeColumns = False
        Me.dtgSelect.AllowUserToResizeRows = False
        Me.dtgSelect.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dtgSelect.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dtgSelect.ColumnHeadersHeight = 22
        Me.dtgSelect.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dtgSelect.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cot, Me.congthuc, Me.hamtk, Me.Where})
        Me.dtgSelect.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgSelect.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtgSelect.Location = New System.Drawing.Point(0, 20)
        Me.dtgSelect.Name = "dtgSelect"
        Me.dtgSelect.RowHeadersVisible = False
        Me.dtgSelect.RowTemplate.Height = 23
        Me.dtgSelect.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dtgSelect.Size = New System.Drawing.Size(1062, 180)
        Me.dtgSelect.TabIndex = 0
        '
        'cot
        '
        Me.cot.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.cot.HeaderText = "Cột sử dụng"
        Me.cot.Name = "cot"
        Me.cot.ReadOnly = True
        '
        'congthuc
        '
        Me.congthuc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.congthuc.HeaderText = "Công thức"
        Me.congthuc.Name = "congthuc"
        '
        'hamtk
        '
        Me.hamtk.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.hamtk.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.hamtk.HeaderText = "Hàm thống kê"
        Me.hamtk.Name = "hamtk"
        '
        'Where
        '
        Me.Where.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Where.HeaderText = "Điều kiện"
        Me.Where.Name = "Where"
        Me.Where.Width = 200
        '
        'Label2
        '
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(0, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(1062, 20)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Select"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 200)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1062, 26)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "From "
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dtgFrom
        '
        Me.dtgFrom.AllowUserToDeleteRows = False
        Me.dtgFrom.AllowUserToResizeColumns = False
        Me.dtgFrom.AllowUserToResizeRows = False
        Me.dtgFrom.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dtgFrom.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dtgFrom.ColumnHeadersHeight = 22
        Me.dtgFrom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dtgFrom.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.bangsd, Me.bidanh, Me.lienket, Me.dieukien})
        Me.dtgFrom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dtgFrom.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtgFrom.Location = New System.Drawing.Point(0, 226)
        Me.dtgFrom.Name = "dtgFrom"
        Me.dtgFrom.RowHeadersVisible = False
        Me.dtgFrom.RowTemplate.Height = 23
        Me.dtgFrom.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dtgFrom.Size = New System.Drawing.Size(1062, 142)
        Me.dtgFrom.TabIndex = 5
        '
        'bangsd
        '
        Me.bangsd.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.bangsd.HeaderText = "Bảng sử dụng"
        Me.bangsd.Name = "bangsd"
        Me.bangsd.Width = 150
        '
        'bidanh
        '
        Me.bidanh.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.bidanh.HeaderText = "Bí danh"
        Me.bidanh.Name = "bidanh"
        Me.bidanh.Width = 80
        '
        'lienket
        '
        Me.lienket.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.lienket.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.lienket.HeaderText = "Liên kết"
        Me.lienket.Name = "lienket"
        Me.lienket.Width = 150
        '
        'dieukien
        '
        Me.dieukien.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.dieukien.HeaderText = "ĐK liên kết"
        Me.dieukien.Name = "dieukien"
        '
        'btnDel
        '
        Me.btnDel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDel.FlatAppearance.BorderColor = System.Drawing.Color.Gray
        Me.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDel.ForeColor = System.Drawing.Color.Red
        Me.btnDel.Location = New System.Drawing.Point(1030, 204)
        Me.btnDel.Name = "btnDel"
        Me.btnDel.Size = New System.Drawing.Size(30, 20)
        Me.btnDel.TabIndex = 6
        Me.btnDel.Text = "X"
        Me.btnDel.UseVisualStyleBackColor = True
        '
        'GrUni
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.btnDel)
        Me.Controls.Add(Me.dtgSelect)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dtgFrom)
        Me.Name = "GrUni"
        Me.Size = New System.Drawing.Size(1062, 368)
        CType(Me.dtgSelect, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgFrom, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents dtgSelect As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents dtgFrom As System.Windows.Forms.DataGridView
    Friend WithEvents bangsd As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents bidanh As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents lienket As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dieukien As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnDel As System.Windows.Forms.Button
    Friend WithEvents cot As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents congthuc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents hamtk As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents Where As System.Windows.Forms.DataGridViewTextBoxColumn
#End Region
End Class