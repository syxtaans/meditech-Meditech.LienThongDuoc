Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class ConnectData
#Region "Property"
#Region "Var"
    Private sServer_ As String = ""
    Private sDataSource_ As String = ""
    Private sUserID_ As String = ""
    Private sPassword_ As String = ""
#End Region
#Region "Prp"
    ''' <summary>
    ''' Máy chủ
    ''' </summary>
    ''' <returns></returns>
    Public Property Server As String
        Get
            Return sServer_
        End Get
        Set(value As String)
            sServer_ = value
        End Set
    End Property
    ''' <summary>
    ''' Dữ liệu
    ''' </summary>
    ''' <returns></returns>
    Public Property DataSource As String
        Get
            Return sDataSource_
        End Get
        Set(value As String)
            sDataSource_ = value
        End Set
    End Property
    ''' <summary>
    ''' Tài khoản
    ''' </summary>
    ''' <returns></returns>
    Public Property UserID As String
        Get
            Return sUserID_
        End Get
        Set(value As String)
            sUserID_ = value
        End Set
    End Property
    ''' <summary>
    ''' Mật khẩu
    ''' </summary>
    ''' <returns></returns>
    Public Property Password As String
        Get
            Return sPassword_
        End Get
        Set(value As String)
            sPassword_ = value
        End Set
    End Property
#End Region
#End Region
#Region "Var"
    Public clcSchema_ As New Collection
    Private sConn_ As SqlConnection
    Private clcTable_ As New Dictionary(Of String, TabCache)
#End Region
#Region "Func"
#Region "Sử dụng qua stored"
    Private Sub GanParameterWithOutput(ByRef cmd As SqlCommand, OutputParam() As String, ByVal ParamArray pc() As Object)
        For i = 0 To pc.Length - 3 Step 3
            Dim sqlPR As New SqlParameter()
            sqlPR.ParameterName = pc(i)
            If pc(i + 1) IsNot Nothing Then
                sqlPR.SqlDbType = pc(i + 1)
            End If

            If pc(i + 2) IsNot Nothing Then sqlPR.Value = pc(i + 2) Else sqlPR.Value = DBNull.Value
            Dim idx = Array.IndexOf(OutputParam, pc(i))
            If idx >= 0 AndAlso idx < OutputParam.Length - 1 Then
                sqlPR.Size = CInt(OutputParam(idx + 1))
                sqlPR.Precision = 18
                sqlPR.Scale = 5
                sqlPR.Direction = ParameterDirection.Output
            Else
                sqlPR.Direction = ParameterDirection.Input
            End If
            cmd.Parameters.Add(sqlPR)
        Next
    End Sub
    Private Sub GanParameter(ByRef cmd As SqlCommand, ByVal ParamArray pc() As Object)
        For i = 0 To pc.Length - 3 Step 3
            Dim sqlPR As New SqlParameter()
            sqlPR.ParameterName = pc(i)
            If pc(i + 1) IsNot Nothing Then
                sqlPR.SqlDbType = pc(i + 1)
            End If
            If pc(i + 2) IsNot Nothing Then sqlPR.Value = pc(i + 2) Else sqlPR.Value = DBNull.Value
            cmd.Parameters.Add(sqlPR)
        Next
    End Sub
    ''' <summary>
    ''' Run 1 store (Không trả về dữ liệu)
    ''' </summary>
    ''' <param name="StoreName"></param>
    ''' <param name="Msg"></param>
    ''' <param name="pc"></param>
    ''' <returns></returns>
    Public Function StoredExec(StoreName As String, ByRef Msg As String, ByVal ParamArray pc() As Object) As Boolean
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand()
            cmd.CommandTimeout = 3000
            cmd.Connection = sConn_
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = StoreName
            GanParameter(cmd, pc)
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            Return True
        Catch ex As Exception
            Msg = StoreName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return False
        End Try
    End Function
    ''' <summary>
    ''' Run 1 store (trả về dataset)
    ''' </summary>
    ''' <param name="StoredName"></param>
    ''' <param name="Msg"></param>
    ''' <param name="dr"></param>
    ''' <returns></returns>
    Public Function StoredToDataset(StoredName As String, ByRef Msg As String, ByVal dr As DataRow) As DataSet
        Try
            Dim pc(-1) As Object
            Dim ds As DataSet = GetSchemaStore(StoredName)
            For Each item As DataRow In ds.Tables(0).Rows
                Dim prName As String = item!name.ToString.Substring(1)
                If dr.Table.Columns.Contains(prName) Then
                    ReDim Preserve pc(pc.Length + 2)
                    pc(pc.Length - 3) = prName
                    pc(pc.Length - 2) = GetSQLDBType(item!kieu.ToString)
                    pc(pc.Length - 1) = dr(prName)
                Else
                    Msg = "Không tìm thấy param " & prName & " trong dòng dữ liệu."
                    'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                    Return Nothing
                End If
            Next
            Return StoredToDataset(StoredName, Msg, pc)
        Catch ex As Exception
            Msg = StoredName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Run 1 store (trả về dataset)
    ''' </summary>
    ''' <param name="StoreName"></param>
    ''' <param name="Msg"></param>
    ''' <param name="pc"></param>
    ''' <returns></returns>
    Public Function StoredToDataset(StoreName As String, ByRef Msg As String, ByVal ParamArray pc() As Object) As DataSet
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand()
            cmd.CommandTimeout = 3000
            cmd.Connection = sConn_
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = StoreName
            GanParameter(cmd, pc)
            Dim sda As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            sda.Fill(ds)
            cmd.Dispose()
            sda.Dispose()
            Return ds
        Catch ex As Exception
            Msg = StoreName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Run 1 store (trả về dataset)
    ''' </summary>
    ''' <param name="StoreName"></param>
    ''' <param name="Msg"></param>
    ''' <param name="pc"></param>
    ''' <returns></returns>
    Public Function StoredToDatatable(StoreName As String, ByRef Msg As String, ByVal ParamArray pc() As Object) As DataTable
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand()
            cmd.CommandTimeout = 3000
            cmd.Connection = sConn_
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = StoreName
            GanParameter(cmd, pc)
            Dim sda As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            sda.Fill(ds)
            Dim dt As DataTable
            dt = ds.Tables(0)
            ds.Tables.Remove(dt)
            cmd.Dispose()
            ds.Dispose()
            sda.Dispose()
            Return dt
        Catch ex As Exception
            Msg = StoreName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Run 1 store (trả về datatable)
    ''' </summary>
    ''' <param name="StoredName">tên store</param>
    ''' <param name="Msg"></param>
    ''' <param name="dr">Datarow chứa các giá trị tương ứng các biến dữ liệu trong stored</param>
    ''' <returns></returns>
    Public Function StoredToDatatable(StoredName As String, ByRef Msg As String, ByVal dr As DataRow) As DataTable
        Try
            Dim pc(-1) As Object
            Dim ds As DataSet = GetSchemaStore(StoredName)
            For Each item As DataRow In ds.Tables(0).Rows
                Dim prName As String = item!name.ToString.Substring(1)
                If dr.Table.Columns.Contains(prName) Then
                    ReDim Preserve pc(pc.Length + 2)
                    pc(pc.Length - 3) = prName
                    pc(pc.Length - 2) = GetSQLDBType(item!kieu.ToString)
                    pc(pc.Length - 1) = dr(prName)
                Else
                    Msg = "Không tìm thấy param " & prName & " trong dòng dữ liệu."
                    'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                    Return Nothing
                End If
            Next
            Return StoredToDatatable(StoredName, Msg, pc)
        Catch ex As Exception
            Msg = StoredName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Run 1 store (trả về 1 giá trị)
    ''' </summary>
    ''' <param name="StoreName"></param>
    ''' <param name="Msg"></param>
    ''' <param name="pc"></param>
    ''' <returns></returns>
    Public Function StoredExecuteScalar(StoreName As String, ByRef Msg As String, ByVal ParamArray pc() As Object) As Object
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand()
            cmd.Connection = sConn_
            cmd.CommandTimeout = 3000
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = StoreName
            GanParameter(cmd, pc)
            Return cmd.ExecuteScalar
        Catch ex As Exception
            Msg = StoreName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Run 1 store (có biến output)
    ''' </summary>
    ''' <param name="StoreName">Tên store</param>
    ''' <param name="Msg">Message trả ra</param>
    ''' <param name="OutParam">Các biến cần output: Tên bến,Size</param>
    ''' <param name="pc">Các Parameter truyền vào: Tên parameter,Kiểu Parameter,Giá trị Parameter</param>
    ''' <returns></returns>
    Public Function StoredExecReturn(StoreName As String, ByRef Msg As String, ByVal OutParam() As String, ByVal ParamArray pc() As Object) As Object
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand()
            cmd.Connection = sConn_
            cmd.CommandTimeout = 3000
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = StoreName
            GanParameterWithOutput(cmd, OutParam, pc)
            cmd.ExecuteNonQuery()
            ' HieuLQ edit:
            Dim dsObject() As Object = Nothing
            For i = 0 To UBound(OutParam) Step 2
                ReDim Preserve dsObject(If(dsObject Is Nothing, 0, dsObject.Length))
                dsObject(dsObject.Length - 1) = cmd.Parameters(OutParam(i)).Value
            Next
            ' Backup
            'Dim dsObject(OutParam.Length / 2 - 1) As Object
            'For i = 0 To UBound(OutParam) Step 2
            '    dsObject(i) = cmd.Parameters(OutParam(i)).Value
            'Next
            Return dsObject
        Catch ex As Exception
            Msg = StoreName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Cập nhật 1 datarow bằng stored
    ''' </summary>
    ''' <param name="dr"></param>
    ''' <param name="StoredName"></param>
    ''' <param name="Msg"></param>
    ''' <returns></returns>
    Public Function StoredUpdateDatarow(dr As DataRow, StoredName As String, Optional ByRef Msg As String = "") As Boolean
        Try
            Dim pc(-1) As Object
            Dim ds As DataSet = GetSchemaStore(StoredName)
            For Each item As DataRow In ds.Tables(0).Rows
                Dim prName As String = item!name.ToString.Substring(1)
                If dr.Table.Columns.Contains(prName) Then
                    ReDim Preserve pc(pc.Length + 2)
                    pc(pc.Length - 3) = prName
                    pc(pc.Length - 2) = GetSQLDBType(item!kieu.ToString)
                    pc(pc.Length - 1) = dr(prName)
                Else
                    Msg = "Không tìm thấy param " & prName & " trong dòng dữ liệu."
                    'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                    Return False
                End If
            Next
            Dim bThanhCong = StoredExec(StoredName, Msg, pc)
            If bThanhCong Then
                dr.AcceptChanges()
            End If
            Return bThanhCong
        Catch ex As Exception
            Msg = StoredName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return False
        End Try
    End Function
    ''' <summary>
    ''' Cập nhật 1 datatable bằng stored
    ''' </summary>
    ''' <param name="dt"></param>
    ''' <param name="StoredName"></param>
    ''' <param name="Msg"></param>
    ''' <returns></returns>
    Public Function StoredUpdateDatatable(dt As DataTable, StoredName As String, Optional ByRef Msg As String = "") As Boolean
        Try
            Msg = ""
            ' Dim dtChange As DataTable = dt.GetChanges()
            For Each item As DataRow In dt.Rows
                Dim msg1Row As String = ""
                StoredUpdateDatarow(item, StoredName, msg1Row)
                If Not String.IsNullOrEmpty(msg1Row) Then
                    Msg &= vbNewLine & msg1Row
                Else
                    item.AcceptChanges()
                End If
            Next
            If Not String.IsNullOrEmpty(Msg) Then
                'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            End If
            Return String.IsNullOrEmpty(Msg.Trim)
        Catch ex As Exception
            Msg = StoredName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return False
        End Try
    End Function
    ''' <summary>
    ''' Cập nhật 1 dataset bằng stored
    ''' </summary>
    ''' <param name="ds"></param>
    ''' <param name="StoredName"></param>
    ''' <param name="Msg"></param>
    ''' <returns></returns>
    Public Function StoredUpdateDataset(ds As DataSet, StoredName() As String, Optional ByRef Msg As String = "") As Boolean
        Try
            Msg = ""
            For i = 0 To ds.Tables.Count - 1
                Dim msg1Row As String = ""
                StoredUpdateDatatable(ds.Tables(i), StoredName(i), msg1Row)
                If Not String.IsNullOrEmpty(msg1Row) Then
                    Msg &= vbNewLine & msg1Row
                End If
            Next
            If Not String.IsNullOrEmpty(Msg) Then
                'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            End If
            Return String.IsNullOrEmpty(Msg.Trim)
        Catch ex As Exception
            Msg = ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return False
        End Try
    End Function
    ''' <summary>
    ''' Caapj nhat 1 datarow bang stored voi bien output
    ''' </summary>
    ''' <param name="dr"></param>
    ''' <param name="StoredName"></param>
    ''' <param name="OutParam"></param>
    ''' <param name="Msg"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function StoredUpdateDatarowWithOut(dr As DataRow, StoredName As String, OutParam() As String, Optional ByRef Msg As String = "") As Object
        Try
            Dim pc(-1) As Object
            Dim ds As DataSet = GetSchemaStore(StoredName)
            For Each item As DataRow In ds.Tables(0).Rows
                Dim prName As String = item!name.ToString.Substring(1)
                If dr.Table.Columns.Contains(prName) Then
                    ReDim Preserve pc(pc.Length + 2)
                    pc(pc.Length - 3) = prName
                    pc(pc.Length - 2) = GetSQLDBType(item!kieu.ToString)
                    pc(pc.Length - 1) = dr(prName)
                ElseIf item!is_output Then
                    ReDim Preserve pc(pc.Length + 2)
                    pc(pc.Length - 3) = prName
                    pc(pc.Length - 2) = GetSQLDBType(item!kieu.ToString)
                    pc(pc.Length - 1) = DBNull.Value
                Else
                    Msg = "Không tìm thấy param " & prName & " trong dòng dữ liệu."
                    'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                    Return Nothing
                End If
            Next
            Dim bThanhCong As Object = StoredExecReturn(StoredName, Msg, OutParam, pc)
            If bThanhCong IsNot Nothing Then dr.AcceptChanges()
            Return bThanhCong
        Catch ex As Exception
            Msg = StoredName & ":" & vbNewLine & ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return Nothing
        End Try
    End Function
#End Region
#Region "Không qua stored"
    ''' <summary>
    ''' Lấy ra 1 bảng dữ liệu
    ''' </summary>
    ''' <param name="SQL">Chuỗi sql lấy dữ liệu</param>
    ''' <param name="Msg">Message Lỗi</param>
    ''' <returns></returns>
    Public Function QueryToDatatable(SQL As String, Optional ByRef Msg As String = "") As DataTable
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand(SQL, sConn_)
            cmd.CommandTimeout = 3000
            Dim sda As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            sda.Fill(ds)
            If ds.Tables.Count = 0 Then Return Nothing
            Dim dt As DataTable = ds.Tables(0)
            ds.Tables.Remove(dt)
            cmd.Dispose()
            sda.Dispose()
            ds.Dispose()
            Return dt
        Catch ex As Exception
            Msg = ex.Message
            SaveLog("Lỗi thao tác dữ liệu: " & Msg & vbNewLine & "_______________________________________" & vbNewLine & SQL & "_____________________________________")
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Lấy ra 1 dataset
    ''' </summary>
    ''' <param name="SQL">Chuỗi sql lấy dữ liệu</param>
    ''' <param name="Msg">Message Lỗi</param>
    ''' <returns></returns>
    Public Function QueryToDataset(SQL As String, Optional ByRef Msg As String = "") As DataSet
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand(SQL, sConn_)
            cmd.CommandTimeout = 3000
            Dim sda As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            sda.Fill(ds)
            If ds.Tables.Count = 0 Then Return Nothing
            Dim dt As DataTable = ds.Tables(0)
            cmd.Dispose()
            sda.Dispose()
            Return ds
        Catch ex As Exception
            Msg = ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg & vbNewLine & "_______________________________________" & vbNewLine & SQL & "_____________________________________")
            Return Nothing
        End Try
    End Function
    ''' <summary>
    ''' Chạy 1 lệnh sql
    ''' </summary>
    ''' <param name="SQL"></param>
    ''' <param name="Msg"></param>
    ''' <returns></returns>
    Public Function QueryExecute(SQL As String, Optional ByRef Msg As String = "") As Boolean
        Try
            If Not Debugger.IsAttached Then
                If SQL.ToLower.Contains("alter proc") AndAlso Not SQL.ToLower.Contains("with encryption") Then
                    Dim idxAs As Integer = SQL.ToLower.IndexOf("begin", SQL.ToLower.IndexOf("alter proc")) - 3
                    If idxAs >= 0 Then
                        SQL = SQL.Insert(idxAs, " with encryption ")
                    End If
                End If
            End If
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand(SQL, sConn_)
            cmd.CommandTimeout = 3000
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            Return True
        Catch ex As Exception
            Msg = ex.Message

            Return False
        End Try
    End Function
    ''' <summary>
    ''' Cập nhật 1 bảng dữ liệu xuống
    ''' </summary>
    ''' <returns></returns>
    Public Function CNDLServer(dt As Object, SQL As String, Optional ByRef Msg As String = "") As Boolean
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim sda As New SqlClient.SqlDataAdapter(SQL, sConn_)
            If SQL.Contains(";") Then
                Dim SQLSP() = SQL.Split(";")
                For i As Integer = 0 To dt.Tables.Count - 1
                    sda.SelectCommand.CommandText = SQLSP(i)
                    Dim scb As New SqlClient.SqlCommandBuilder(sda)
                    sda.Update(dt.Tables(i))
                    scb.DataAdapter = Nothing
                Next
            Else
                Dim scb = New SqlClient.SqlCommandBuilder(sda)
                If TypeOf dt Is DataSet AndAlso dt.ExtendedProperties.Count <> 0 Then
                    sda.InsertCommand = dt.ExtendedProperties("Insert")
                    sda.DeleteCommand = dt.ExtendedProperties("Delete")
                    sda.UpdateCommand = dt.ExtendedProperties("Update")
                Else
                    sda.SelectCommand.CommandText = SQL
                End If
                sda.SelectCommand.CommandTimeout = 900
                sda.Update(dt)
                scb.DataAdapter = Nothing
            End If
            Return True
        Catch ex As Exception
            Msg = ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg & vbNewLine & "_______________________________________" & vbNewLine & SQL & "_____________________________________")
            Return False
        End Try
    End Function
    ''' <summary>
    ''' Cập nhật 1 datarow
    ''' </summary>
    ''' <param name="dr"></param>
    ''' <param name="TableName"></param>
    ''' <param name="Msg"></param>
    ''' <returns></returns>
    Public Function CNDatarow(dr As DataRow, TableName As String, Optional ByRef Msg As String = "", Optional GetIdent As String = "", Optional ByRef ValIdent As Integer = -1) As Boolean
        Try
            ValIdent = -1
            If dr.RowState = DataRowState.Unchanged Then
                Msg = "Không có gì thay đổi trong dòng dữ liệu."
                'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                Return True
            End If
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim ds As DataSet = GetSchemaTable(TableName)
            Dim dsPK() As DataRow = ds.Tables(2).Select("CONSTRAINT_TYPE='PRIMARY KEY'")
            If dsPK.Length = 0 Then
                Msg = "Không tìm thấy khóa chính cho bảng dữ liệu: " & TableName
                'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                Return False
            Else
                Dim pkName As String = dsPK(0)("CONSTRAINT_NAME").ToString
                Dim dsColPK = ds.Tables(1).Select("CONSTRAINT_NAME='" & pkName & "'")
                If dsColPK.Length = 0 Then
                    Msg = "Không tìm thấy các cột khóa chính cho bảng dữ liệu: " & TableName
                    'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                    Return False
                Else
                    Dim dtColPK As DataTable = dsColPK.CopyToDataTable
                    Dim sql As String = ""
                    Dim cmd As New SqlCommand
                    cmd.Connection = sConn_
                    cmd.CommandTimeout = 3000
                    If dr.RowState = DataRowState.Added Then
                        Dim sCol As String = ""
                        Dim sVal As String = ""
                        For Each item In ds.Tables(0).Rows
                            If dr.Table.Columns.Contains(item!COLUMN_Name.ToString) AndAlso Not IsDBNull(dr(item!COLUMN_NAME)) Then
                                sCol &= If(String.IsNullOrEmpty(sCol), "", ",") & "[" & item!COLUMN_NAME & "]"
                                sVal &= If(String.IsNullOrEmpty(sVal), "", ",") & "@" & item!COLUMN_NAME & ""
                                Dim sqlPR As New SqlParameter(item!COLUMN_NAME.ToString, dr(item!COLUMN_NAME))
                                sqlPR.SqlDbType = GetSQLDBType(item!Data_Type.ToString)
                                cmd.Parameters.Add(sqlPR)
                            End If
                        Next
                        If Not String.IsNullOrEmpty(GetIdent) Then
                            sql = "insert into " & TableName & " (" & sCol & ") values (" & sVal & ")"
                            sql &= vbNewLine & "SELECT SCOPE_IDENTITY()"
                            ValIdent = 0
                        Else
                            sql = "insert into " & TableName & " (" & sCol & ") values (" & sVal & ")"
                        End If
                        cmd.CommandText = sql
                    ElseIf dr.RowState = DataRowState.Deleted Then
                        Dim sWhere As String = ""
                        For Each item In dsColPK
                            If Not dr.Table.Columns.Contains(item!COLUMN_NAME.ToString) Then
                                Msg = "Không có cột " & item!Column_Name.ToString & " trong bảng dữ liệu"
                                'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                                Return False
                            End If
                            Dim colInfor() As DataRow = ds.Tables(0).Select("COLUMN_NAME='" & item!COLUMN_NAME.ToString & "'")
                            sWhere &= " and [" & item!COLUMN_NAME.ToString & "] = @" & item!COLUMN_NAME.ToString
                            Dim sqlPR As New SqlParameter(item!COLUMN_NAME.ToString, dr(item!COLUMN_NAME, DataRowVersion.Original))

                            cmd.Parameters.Add(sqlPR)
                        Next
                        sql = "delete " & TableName & " where 1=1 " & sWhere
                        cmd.CommandText = sql
                    ElseIf dr.RowState = DataRowState.Modified Then
                        Dim sWhere As String = "", sUpdate As String = ""
                        For Each item In dsColPK
                            If Not dr.Table.Columns.Contains(item!COLUMN_NAME.ToString) Then
                                Msg = "Không có cột " & item!Column_Name.ToString & " trong bảng dữ liệu"
                                'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                                Return False
                            End If
                            Dim colInfor() As DataRow = ds.Tables(0).Select("COLUMN_NAME='" & item!COLUMN_NAME.ToString & "'")
                            sWhere &= " and [" & item!COLUMN_NAME.ToString & "] = @" & item!COLUMN_NAME.ToString
                            Dim sqlPR As New SqlParameter(item!COLUMN_NAME.ToString, dr(item!COLUMN_NAME))
                            cmd.Parameters.Add(sqlPR)
                        Next
                        For Each item In ds.Tables(0).Rows
                            If dtColPK.Select("COLUMN_NAME='" & item!COLUMN_NAME & "'").Length = 0 AndAlso dr.Table.Columns.Contains(item!COLUMN_Name.ToString) Then
                                If Not dr(item!COLUMN_NAME).Equals(dr(item!COLUMN_NAME, DataRowVersion.Original)) Then
                                    sUpdate &= If(String.IsNullOrEmpty(sUpdate), "set ", ",") & " [" & item!COLUMN_NAME & "] = @" & item!COLUMN_NAME
                                    Dim sqlPR As New SqlParameter(item!COLUMN_NAME.ToString, dr(item!COLUMN_NAME))
                                    sqlPR.SqlDbType = GetSQLDBType(item!Data_Type.ToString)
                                    cmd.Parameters.Add(sqlPR)
                                End If
                            End If
                        Next
                        If String.IsNullOrEmpty(sUpdate) Then
                            Msg = "Không có gì thay đổi trong dòng dữ liệu."
                            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
                            cmd.Dispose()
                            Return True
                        End If
                        sql = "update " & TableName & " " & sUpdate & " where 1=1 " & sWhere
                        cmd.CommandText = sql
                    End If
                    If ValIdent < 0 Then
                        cmd.ExecuteNonQuery()
                        cmd.Dispose()
                    Else
                        ValIdent = cmd.ExecuteScalar()
                    End If
                End If
            End If
            If dr.RowState <> DataRowState.Deleted Then dr.AcceptChanges()
            Return True
        Catch ex As Exception
            Msg = ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return False
        End Try
    End Function
    ''' <summary>
    ''' Cập nhặt 1 datatable
    ''' </summary>
    ''' <param name="dt"></param>
    ''' <param name="TableName"></param>
    ''' <param name="Msg"></param>
    ''' <returns></returns>
    Public Function UpdateDatatable(dt As DataTable, TableName As String, Optional ByRef Msg As String = "") As Boolean
        Try
            Msg = ""
            Dim dtChange As DataTable = dt.GetChanges()
            If dtChange Is Nothing Then Return True
            Dim dsRowDelete(-1) As DataRow
            For Each item As DataRow In dt.Rows
                If item.RowState = DataRowState.Unchanged Then Continue For
                Dim msg1Row As String = ""
                If Not CNDatarow(item, TableName, msg1Row) Then
                    Msg &= vbNewLine & msg1Row
                Else
                    If item.RowState = DataRowState.Deleted Then
                        ReDim Preserve dsRowDelete(dsRowDelete.Length)
                        dsRowDelete(dsRowDelete.Length - 1) = item
                    Else
                        item.AcceptChanges()
                    End If
                End If
            Next
            For Each item As DataRow In dsRowDelete
                item.AcceptChanges()
            Next
            If Not String.IsNullOrEmpty(Msg) Then
                'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            End If
            Return String.IsNullOrEmpty(Msg.Trim)
        Catch ex As Exception
            Msg = ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return False
        End Try
    End Function
    ''' <summary>
    ''' Cập nhật 1 dataset
    ''' </summary>
    ''' <param name="ds"></param>
    ''' <param name="TableName"></param>
    ''' <param name="Msg"></param>
    ''' <returns></returns>
    Public Function UpdateDataset(ds As DataSet, TableName() As String, Optional ByRef Msg As String = "") As Boolean
        Try
            Msg = ""
            For i = 0 To ds.Tables.Count - 1
                Dim msg1Row As String = ""
                UpdateDatatable(ds.Tables(i), TableName(i), msg1Row)
                If Not String.IsNullOrEmpty(msg1Row) Then
                    Msg &= vbNewLine & msg1Row
                End If
            Next
            If Not String.IsNullOrEmpty(Msg) Then
                'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            End If
            Return String.IsNullOrEmpty(Msg.Trim)
        Catch ex As Exception
            Msg = ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & Msg)
            Return False
        End Try
    End Function
    ''' <summary>
    ''' Lấy giá trị identity trong dữ liệu
    ''' </summary>
    ''' <param name="TableName"></param>
    ''' <param name="ColumnName"></param>
    ''' <returns></returns>
    Public Function GetIdentityValue(TableName As String, ColumnName As String) As String
        Dim dt = QueryToDatatable("select top 1 " & ColumnName & " from " & TableName & " order by " & ColumnName & " desc")
        If dt.Rows.Count = 0 Then
            Return "1"
        Else
            Return CInt(dt.Rows(0)(0)) + 1
        End If
        Return "1"
    End Function
    ''' <summary>
    ''' Chạy 1 câu lệnh sql với parameter
    ''' </summary>
    ''' <param name="SQL"></param>
    ''' <param name="msg"></param>
    ''' <param name="pc"></param>
    ''' <returns></returns>
    Public Function RunSqlByParam(SQL As String, msg As String, ParamArray pc() As Object) As Boolean
        Try
            If sConn_ Is Nothing Then
                sConn_ = New SqlConnection(GetSqlConn())
            End If
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Dim cmd As New SqlCommand
            cmd.Connection = sConn_
            cmd.CommandTimeout = 3000
            cmd.CommandText = SQL
            GanParameter(cmd, pc)
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            Return True
        Catch ex As Exception
            msg = ex.Message
            'SaveLog("Lỗi thao tác dữ liệu: " & msg)
            Return False
        End Try
    End Function
#End Region
#Region "Hàm khác"
    ''' <summary>
    ''' Lưu log ra file
    ''' </summary>
    ''' <param name="content">Nội dung cần lưu</param>
    ''' <param name="fileName">Tên file để lưu (Để trống mặc định là [Now.ToString("ddMMyy")].log)</param>
    ''' <param name="dir">Thư mục cần lưu (Để trống mặc định trong thư mục Log)</param>
    ''' <param name="split">True: Thêm dòng phân cách vào rồi mới lưu; False: Chỉ nối thêm nội dung vào</param>
    ''' <remarks></remarks>
    Public Sub SaveLog(ByVal content As String, Optional ByVal fileName As String = "", Optional dir As String = "", Optional ByVal split As Boolean = True)
        Try
            Dim oDate As Date = If(String.IsNullOrEmpty(fileName) OrElse split, Now, Nothing)
            If String.IsNullOrEmpty(dir) Then dir = IO.Path.Combine(My.Application.Info.DirectoryPath, "Log")
            If String.IsNullOrEmpty(fileName) Then fileName = oDate.ToString("ddMMyy") & ".log"
            If Not IO.Directory.Exists(dir) Then IO.Directory.CreateDirectory(dir)
            If split Then content = vbNewLine & "[" & oDate.ToString("dd/MM/yyyy HH:mm:ss") & "] ----------------------------------------------" & vbNewLine & content
            IO.File.AppendAllText(IO.Path.Combine(dir, fileName), content)
        Catch ex As Exception
            ' Không lưu được thì thôi
        End Try
    End Sub
    ''' <summary>
    ''' Trả về chuỗi kết nối dữ liệu
    ''' </summary>
    ''' <returns></returns>
    Public Function GetSqlConn() As String
        Return "Data Source=" & sServer_ & ";Initial Catalog=" & sDataSource_ & ";User ID=" & sUserID_ & ";Password=" & sPassword_ & ";Application Name=LienThongDuocQG_;"
    End Function
    ''' <summary>
    ''' Trả về kiểu dữ liệu SQL DB Type
    ''' </summary>
    ''' <param name="s">Kiểu dữ liệu trong sql</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetSQLDBType(s As String) As SqlDbType
        Select Case s.ToLower
            Case "nvarchar" : Return SqlDbType.NVarChar
            Case "bigint" : Return SqlDbType.BigInt
            Case "binary" : Return SqlDbType.Binary
            Case "bit" : Return SqlDbType.Bit
            Case "char" : Return SqlDbType.Char
            Case "date" : Return SqlDbType.Date
            Case "datetime" : Return SqlDbType.DateTime
            Case "datetime2" : Return SqlDbType.DateTime2
            Case "datetimeoffset" : Return SqlDbType.DateTimeOffset
            Case "decimal" : Return SqlDbType.Decimal
            Case "float" : Return SqlDbType.Float
            Case "image" : Return SqlDbType.Image
            Case "int" : Return SqlDbType.Int
            Case "money" : Return SqlDbType.Money
            Case "nchar" : Return SqlDbType.NChar
            Case "ntext" : Return SqlDbType.NText
            Case "nvarchar" : Return SqlDbType.NVarChar
            Case "real" : Return SqlDbType.Real
            Case "smalldatetime" : Return SqlDbType.SmallDateTime
            Case "smallint" : Return SqlDbType.SmallInt
            Case "smallmoney" : Return SqlDbType.SmallMoney
            Case "structured" : Return SqlDbType.Structured
            Case "text" : Return SqlDbType.Text
            Case "time" : Return SqlDbType.Time
            Case "timestamp" : Return SqlDbType.Timestamp
            Case "tinyint" : Return SqlDbType.TinyInt
            Case "udt" : Return SqlDbType.Udt
            Case "uniqueidentifier" : Return SqlDbType.UniqueIdentifier
            Case "varbinary" : Return SqlDbType.VarBinary
            Case "varchar" : Return SqlDbType.VarChar
            Case "variant" : Return SqlDbType.Variant
            Case "xml" : Return SqlDbType.Xml
            Case Else : Return SqlDbType.NVarChar
        End Select
    End Function
    ''' <summary>
    ''' Trả về dataset Schema của bảng
    ''' </summary>
    ''' <param name="tablename">tên bảng</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetSchemaTable(tablename As String) As DataSet
        Dim ds As DataSet
        If Not clcSchema_.Contains("Table_" & tablename) Then
            Dim sqlGetInfo As String = <SQL>
select * from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME=N'<%= tablename %>'
select * from INFORMATION_SCHEMA.KEY_COLUMN_USAGE where TABLE_NAME=N'<%= tablename %>'
select * from INFORMATION_SCHEMA.TABLE_CONSTRAINTS where TABLE_NAME=N'<%= tablename %>'
                                           </SQL>.Value
            ds = QueryToDataset(sqlGetInfo)
            clcSchema_.Add(ds, "Table_" & tablename)
        Else
            ds = clcSchema_("Table_" & tablename)
        End If
        Return ds
    End Function
    ''' <summary>
    ''' Trả về dataset Schema của stored
    ''' </summary>
    ''' <param name="storedName">tên stored</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetSchemaStore(storedName As String) As DataSet
        Dim ds As DataSet
        If Not clcSchema_.Contains("Stored_" & storedName) Then
            ds = QueryToDataset("select b1.*,b2.name kieu from sys.parameters b1 join sys.types b2 on b1.user_type_id=b2.user_type_id where object_id=object_id(N'" & storedName & "')")
            clcSchema_.Add(ds, "Stored_" & storedName)
        Else
            ds = clcSchema_("Stored_" & storedName)
        End If
        Return ds
    End Function
#End Region
#End Region
#Region "Sub"
    Public Function CheckConnect() As Boolean
        Try
            sConn_ = New SqlConnection(GetSqlConn())
            If sConn_.State <> ConnectionState.Open Then
                sConn_.Open()
            End If
            Return True
        Catch ex As Exception
            If MsgBox("Có lỗi khi kết nối dữ liệu, bạn có muốn xem lại kết nối không?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question) = MsgBoxResult.Yes Then

            End If
            Return False
        End Try
    End Function
#End Region
#Region "TableProperty"
    Private Class TabCache
        Public DateModified As String = ""
        Public DieuKien As String = ""
        Public Data As DataTable = Nothing
    End Class
#End Region
End Class
Module SysLT
    Public mIni As New clsIniFile
    Public mData As New ConnectData()
    Public bConnected As Boolean = False
    Public key As String = "Me-di-tech.Quan-Ly-Benh-Vien"
#Region "Mã hoá và giải mã dữ liệu"

    ''' <summary>
    ''' Mã hóa một chiều (không có giải mã)
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function MaHoa(ByVal toEncrypt As String) As String
        Dim useHashing As Boolean = True
        Dim keyArray As Byte()
        Dim toEncryptArray As Byte() = UTF8Encoding.UTF8.GetBytes(toEncrypt)

        If useHashing Then
            Dim hashmd5 As MD5CryptoServiceProvider = New MD5CryptoServiceProvider()
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key))
        Else
            keyArray = UTF8Encoding.UTF8.GetBytes(key)
        End If

        Dim tdes As TripleDESCryptoServiceProvider = New TripleDESCryptoServiceProvider()
        tdes.Key = keyArray
        tdes.Mode = CipherMode.ECB
        tdes.Padding = PaddingMode.PKCS7
        Dim cTransform As ICryptoTransform = tdes.CreateEncryptor()
        Dim resultArray As Byte() = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length)
        Return Convert.ToBase64String(resultArray, 0, resultArray.Length)
    End Function
    Public Function GiaiMa(ByVal toDecrypt As String) As String
        Try
            Dim useHashing As Boolean = True
            Dim keyArray As Byte()
            Dim toEncryptArray As Byte() = Convert.FromBase64String(toDecrypt)

            If useHashing Then
                Dim hashmd5 As MD5CryptoServiceProvider = New MD5CryptoServiceProvider()
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key))
            Else
                keyArray = UTF8Encoding.UTF8.GetBytes(key)
            End If

            Dim tdes As TripleDESCryptoServiceProvider = New TripleDESCryptoServiceProvider()
            tdes.Key = keyArray
            tdes.Mode = CipherMode.ECB
            tdes.Padding = PaddingMode.PKCS7
            Dim cTransform As ICryptoTransform = tdes.CreateDecryptor()
            Dim resultArray As Byte() = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length)
            Return UTF8Encoding.UTF8.GetString(resultArray)
        Catch __unusedException1__ As Exception
            Return ""
        End Try
    End Function
#End Region
#Region "Di chuyển con trỏ đến các đối tượng trên Form"
    ''' <summary>
    ''' Di chuyển con trỏ đến các đối tượng trên Form
    ''' </summary>
    ''' <param name="K">Chuyền vào là KeyData</param>
    ''' <param name="C">Chuyền vào là Me.ActiveControl</param>
    ''' <param name="ChiDiChuyenTrenLuoi">True: Chi di chuyển trên lưới: False: Di chuyển tất cả các đối tượng khác trên Lưới trừ Button</param>
    ''' <param name="CotBatDau">Cột xẽ nhận khi con trỏ xuống ròng</param>
    ''' <param name="CotKetThuc">Cột xác định con trỏ phải xuốn ròng</param>
    ''' <param name="LuoiTienIch">Lưới sử dụng làm tiện ích</param>
    ''' <param name="TimThay">Trả về là True khi con trỏ di chuyển lên, xuống trên lưới tiện ích. Ngược lại không xác định.</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function DiChuyenConTro(ByVal K As System.Windows.Forms.Keys, ByVal C As Object, Optional ByVal ChiDiChuyenTrenLuoi As Boolean = True, Optional ByVal CotBatDau As String = Nothing, Optional ByVal CotKetThuc As String = Nothing, Optional ByVal LuoiTienIch As DataGridView = Nothing, Optional ByRef TimThay As Boolean = False, Optional ByVal UpDown As Boolean = True) As Boolean
        Dim Obj As Object = C, Obj1 As DataGridViewTextBoxEditingControl = Nothing
        If IsNothing(Obj) Then Return True
        If Not Obj.Parent Is Nothing AndAlso Not Obj.Parent.Parent Is Nothing AndAlso TypeOf Obj.Parent.Parent Is DataGridView Then Obj = C.Parent.Parent
        If TypeOf C Is DataGridViewTextBoxEditingControl Then Obj1 = C
        If Not IsNothing(LuoiTienIch) AndAlso LuoiTienIch.Visible Then
            If LuoiTienIch.RowCount = 0 OrElse LuoiTienIch.ColumnCount = 0 Then LuoiTienIch.Visible = False : Return True
            Call sender_GotFocus(LuoiTienIch, Nothing)
            Dim RowsNext As Integer = LuoiTienIch.Rows.GetFirstRow(DataGridViewElementStates.Visible)
            Dim ColumnsNext As Integer = LuoiTienIch.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index
            Dim ColumnsViewMax As Integer = LuoiTienIch.Columns.GetLastColumn(DataGridViewElementStates.Visible, Nothing).Index
            If IsNothing(LuoiTienIch.CurrentCell) Then LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsNext, RowsNext)
            Select Case K
                Case Keys.Up
                    TimThay = True : ColumnsNext = LuoiTienIch.CurrentCell.ColumnIndex
                    If Not LuoiTienIch.Columns(ColumnsNext).ReadOnly AndAlso TypeOf LuoiTienIch.Columns(ColumnsNext) Is DataGridViewComboBoxColumn AndAlso UpDown Then Return True
                    RowsNext = LuoiTienIch.Rows.GetPreviousRow(LuoiTienIch.CurrentCell.RowIndex, DataGridViewElementStates.Visible)
                    If RowsNext < 0 Then RowsNext = LuoiTienIch.RowCount - 1
                    If RowsNext < 0 Then RowsNext = 0
                    LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsNext, RowsNext)
                    'LuoiTienIch.DefaultCellStyle.SelectionBackColor = Color.PaleGreen
                    Return True
                Case Keys.Down
                    TimThay = True : ColumnsNext = LuoiTienIch.CurrentCell.ColumnIndex
                    If Not LuoiTienIch.Columns(ColumnsNext).ReadOnly AndAlso TypeOf LuoiTienIch.Columns(ColumnsNext) Is DataGridViewComboBoxColumn AndAlso UpDown Then Return True
                    RowsNext = LuoiTienIch.Rows.GetNextRow(LuoiTienIch.CurrentCell.RowIndex, DataGridViewElementStates.Visible)
                    If RowsNext < 0 Then RowsNext = 0
                    LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsNext, RowsNext)
                    'LuoiTienIch.DefaultCellStyle.SelectionBackColor = Color.PaleGreen
                    Return True
                Case Keys.Left, Keys.Right
                    TimThay = True
                    Select Case K
                        Case Keys.Right
                            Select Case LuoiTienIch.CurrentCell.ColumnIndex
                                Case ColumnsViewMax
                                    If LuoiTienIch.CurrentCell.RowIndex < (LuoiTienIch.RowCount - 1) Then
                                        RowsNext = LuoiTienIch.Rows.GetNextRow(LuoiTienIch.CurrentCell.RowIndex, DataGridViewElementStates.Visible)
                                        LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsNext, RowsNext)
                                        LuoiTienIch.FirstDisplayedScrollingColumnIndex = ColumnsNext
                                    Else
                                        LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsNext, LuoiTienIch.CurrentCell.RowIndex)
                                        LuoiTienIch.FirstDisplayedScrollingColumnIndex = ColumnsNext
                                    End If
                                Case Else
                                    ColumnsNext = LuoiTienIch.Columns.GetNextColumn(LuoiTienIch.Columns(LuoiTienIch.CurrentCell.ColumnIndex), DataGridViewElementStates.Visible, Nothing).Index
                                    LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsNext, LuoiTienIch.CurrentCell.RowIndex)
                                    LuoiTienIch.FirstDisplayedScrollingColumnIndex = ColumnsNext
                            End Select
                        Case Keys.Left
                            Select Case LuoiTienIch.CurrentCell.ColumnIndex
                                Case ColumnsNext
                                    If LuoiTienIch.CurrentCell.RowIndex > 0 Then
                                        RowsNext = LuoiTienIch.Rows.GetPreviousRow(LuoiTienIch.CurrentCell.RowIndex, DataGridViewElementStates.Visible)
                                        LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsViewMax, RowsNext)
                                        LuoiTienIch.FirstDisplayedScrollingColumnIndex = ColumnsViewMax
                                    Else
                                        LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsViewMax, LuoiTienIch.CurrentCell.RowIndex)
                                        LuoiTienIch.FirstDisplayedScrollingColumnIndex = ColumnsViewMax
                                    End If
                                Case Else
                                    ColumnsNext = LuoiTienIch.Columns.GetPreviousColumn(LuoiTienIch.Columns(LuoiTienIch.CurrentCell.ColumnIndex), DataGridViewElementStates.Visible, Nothing).Index
                                    LuoiTienIch.CurrentCell = LuoiTienIch.Item(ColumnsNext, LuoiTienIch.CurrentCell.RowIndex)
                                    LuoiTienIch.FirstDisplayedScrollingColumnIndex = ColumnsNext
                            End Select
                    End Select
                    Return True
                Case Keys.Enter
                    Return True
            End Select
            TimThay = False
        End If
        Select Case K
            Case Keys.Enter, Keys.Left, Keys.Right, Keys.Up, Keys.Down, (Keys.Shift + Keys.Enter)
                If TypeOf Obj Is DataGridView Then
                    On Error GoTo nhan
                    Dim RowsNext As Integer = Obj.Rows.GetFirstRow(DataGridViewElementStates.Visible)
                    Dim ColumnsNext As Integer = Obj.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index
                    If Not IsNothing(CotBatDau) AndAlso Obj.Columns(CotBatDau).Index <= Obj.CurrentCell.ColumnIndex Then ColumnsNext = Obj.Columns(CotBatDau).Index
                    Dim ColumnsViewMax As Integer = Obj.Columns.GetLastColumn(DataGridViewElementStates.Visible, Nothing).Index
                    If Not IsNothing(CotKetThuc) AndAlso Obj.Columns(CotKetThuc).Index >= Obj.CurrentCell.ColumnIndex Then ColumnsViewMax = Obj.Columns(CotKetThuc).Index
                    Select Case K
                        Case Keys.Up, Keys.Down : Return False
                        Case Keys.Left
                            If (Not Obj1 Is Nothing AndAlso (Obj1.SelectedText = Obj1.Text OrElse Obj1.SelectionStart = 0)) Then
                                K = (Keys.Shift + Keys.Enter)
                            Else
                                If Obj.CurrentCell.ColumnIndex <> ColumnsNext Then Return False
                                If Not (Not Obj1 Is Nothing AndAlso (Obj1.SelectedText = Obj1.Text OrElse Obj1.SelectionStart = 0)) Then Return False
                                K = (Keys.Shift + Keys.Enter)
                            End If
                        Case Keys.Right
                            If (Not Obj1 Is Nothing AndAlso (Obj1.SelectedText = Obj1.Text OrElse Obj1.SelectionStart = Obj1.TextLength)) Then
                                K = Keys.Enter
                            Else
                                If Obj.CurrentCell.ColumnIndex < ColumnsViewMax Then Return False
                                If Not (Not Obj1 Is Nothing AndAlso (Obj1.SelectedText = Obj1.Text OrElse Obj1.SelectionStart = Obj1.TextLength)) Then Return False
                                K = Keys.Enter
                            End If
                    End Select
                    Select Case K
                        Case Keys.Enter
                            Select Case Obj.CurrentCell.ColumnIndex
                                Case ColumnsViewMax
                                    If Obj.CurrentCell.RowIndex < (Obj.RowCount - 1) Then
                                        RowsNext = Obj.Rows.GetNextRow(Obj.CurrentCell.RowIndex, DataGridViewElementStates.Visible)
                                        Obj.CurrentCell = Obj.Item(ColumnsNext, RowsNext)
                                        Obj.FirstDisplayedScrollingColumnIndex = ColumnsNext
                                    Else
                                        Obj.CurrentCell = Obj.Item(ColumnsNext, Obj.CurrentCell.RowIndex)
                                        Obj.FirstDisplayedScrollingColumnIndex = ColumnsNext
                                    End If
                                Case Else
                                    ColumnsNext = Obj.Columns.GetNextColumn(Obj.Columns(Obj.CurrentCell.ColumnIndex), DataGridViewElementStates.Visible, Nothing).Index
                                    Obj.CurrentCell = Obj.Item(ColumnsNext, Obj.CurrentCell.RowIndex)
                                    Obj.FirstDisplayedScrollingColumnIndex = ColumnsNext
                            End Select
                        Case (Keys.Shift + Keys.Enter)
                            Select Case Obj.CurrentCell.ColumnIndex
                                Case ColumnsNext
                                    If Obj.CurrentCell.RowIndex > 0 Then
                                        RowsNext = Obj.Rows.GetPreviousRow(Obj.CurrentCell.RowIndex, DataGridViewElementStates.Visible)
                                        Obj.CurrentCell = Obj.Item(ColumnsViewMax, RowsNext)
                                        Obj.FirstDisplayedScrollingColumnIndex = ColumnsViewMax
                                    Else
                                        Obj.CurrentCell = Obj.Item(ColumnsViewMax, Obj.CurrentCell.RowIndex)
                                        Obj.FirstDisplayedScrollingColumnIndex = ColumnsViewMax
                                    End If
                                Case Else
                                    ColumnsNext = Obj.Columns.GetPreviousColumn(Obj.Columns(Obj.CurrentCell.ColumnIndex), DataGridViewElementStates.Visible, Nothing).Index
                                    Obj.CurrentCell = Obj.Item(ColumnsNext, Obj.CurrentCell.RowIndex)
                                    Obj.FirstDisplayedScrollingColumnIndex = ColumnsNext
                            End Select
                    End Select
nhan:
                    Return True
                ElseIf Not ChiDiChuyenTrenLuoi AndAlso Not TypeOf Obj Is Button Then
                    Select Case K
                        Case Keys.Left, Keys.Up
                            If (TypeOf Obj Is TextBox OrElse TypeOf Obj Is ComboBox OrElse TypeOf Obj Is RichTextBox) Then If Not (Obj.SelectedText = Obj.Text OrElse Obj.SelectionStart = 0) OrElse (K = Keys.Up AndAlso TypeOf Obj Is ComboBox) Then Return False
                            K = (Keys.Shift + Keys.Enter)
                        Case Keys.Right, Keys.Down
                            If (TypeOf Obj Is TextBox OrElse TypeOf Obj Is ComboBox OrElse TypeOf Obj Is RichTextBox) Then If Not ((TypeOf Obj Is ComboBox AndAlso Obj.DropDownStyle = ComboBoxStyle.DropDownList) OrElse Obj.SelectedText = Obj.Text OrElse Obj.SelectionStart = Obj.Text.Length) OrElse (K = Keys.Down AndAlso TypeOf Obj Is ComboBox) Then Return False
                            K = Keys.Enter
                    End Select
                    Call Obj.FindForm.SelectNextControl(C, K = Keys.Enter, True, True, True)
                    If Not IsNothing(LuoiTienIch) Then LuoiTienIch.Visible = False
                    Return True
                End If
        End Select
    End Function
    ''' <summary>
    ''' Định vị tiện tích theo điều khiển khác
    ''' </summary>
    ''' <param name="Dong">Điều khiển cần di chuyển</param>
    ''' <param name="CoDinh">Điều khiển làm mốc để định vị</param>
    '''  <param name="Column">Chỉ số cột </param>
    ''' <remarks></remarks>
    Public Sub DinhViTienIch(ByVal Dong As Object, ByVal CoDinh As Object, Optional ByVal Column As Integer = -1, Optional ByVal Row As Integer = -1, Optional ByVal giasoTOP As Integer = 0, Optional ByVal giasoLEFT As Integer = 0)
        If (Not IsNothing(CoDinh.Parent.Parent) AndAlso TypeOf CoDinh.Parent.Parent Is DataGridView) Then CoDinh = CoDinh.Parent.Parent
        Dim p1 As Point = CoDinh.FindForm.PointToScreen(New Point)
        Dim p2 As Point = CoDinh.PointToScreen(New Point)
        If Not CoDinh.FindForm.Controls.Contains(Dong) Then Dong.Parent = CoDinh.FindForm
        If TypeOf CoDinh Is DataGridView Then
            If Column = -1 Then Column = CoDinh.CurrentCell.ColumnIndex
            If Row = -1 Then Row = CoDinh.CurrentCell.rowIndex
            Dim mColumn As Rectangle = CoDinh.GetColumnDisplayRectangle(Column, True)
            Dim mRow As Rectangle = CoDinh.GetRowDisplayRectangle(Row, True)
            If p2.Y - p1.Y + mRow.Bottom + Dong.Height < CoDinh.FindForm.Height Then
                Dong.Top = p2.Y - p1.Y + mRow.Bottom + giasoTOP
            Else
                Dong.Top = p2.Y - p1.Y + mRow.Top - Dong.Height + giasoTOP
            End If
            If p2.X - p1.X + mColumn.Left + Dong.Width < (p1.X + CoDinh.FindForm.Width) Then
                Dong.Left = p2.X - p1.X + mColumn.Left + giasoLEFT
            Else
                Dong.Left = (p2.X - p1.X + mColumn.Right) - Dong.Width + giasoLEFT
            End If
        Else
            If p2.Y - p1.Y + CoDinh.Height + Dong.Height < CoDinh.FindForm.Height Then
                Dong.Top = p2.Y - p1.Y + CoDinh.Height + giasoTOP
            Else
                Dong.Top = p2.Y - p1.Y - Dong.Height + giasoTOP
            End If
            If p2.X - p1.X + Dong.Width < CoDinh.FindForm.Width Then
                Dong.Left = p2.X - p1.X + giasoLEFT
            Else
                Dong.Left = (p2.X - p1.X + CoDinh.Width) - Dong.Width + giasoLEFT
            End If
        End If
        Dong.BringToFront()
    End Sub
    ''' <summary>
    ''' Trả về Form đang chứa điề khiển
    ''' </summary>
    ''' <param name="Obj">Điều khiể muốn xác định Form</param>
    ''' <param name="mLeft">Trả về vị trí bên trái điều khiển</param>
    ''' <param name="mTop">Trả về vị trí bên trên điều khiển</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function DinhViTienIch(ByVal Obj As Object, ByRef mLeft As Integer, ByRef mTop As Integer) As Object
        If Not TypeOf Obj Is Form Then
            mLeft = mLeft + Obj.Left
            mTop = mTop + Obj.Top
            Return DinhViTienIch(Obj.Parent, mLeft, mTop)
        Else
            Return Obj
        End If
    End Function
    ''' <summary>
    ''' Di chuyển đối tượng trên Form
    ''' </summary>
    ''' <param name="Obj1">Sử dụng làm đối tượng xác định vị trí cần di chuyển</param>
    ''' <param name="Obj2">Đối tượng sẽ di chuyển</param>
    ''' <param name="AllowResize">Cho phép hàm tự động thay đổi kích thước của
    ''' đối tượng Obj2 cho phù hợp với dữ liệu trên lưới</param>
    ''' <param name="mR">Vị trí dòng được sử dụng làm đối tượng xác định vị trí cần di chuyển</param>
    ''' <param name="mC">Vị trí cột được sử dụng làm đối tượng xác định vị trí cần di chuyển</param>
    ''' <remarks></remarks>
    Public Sub DinhViTienIch(ByVal Obj1 As Object, ByVal Obj2 As Object, ByVal AllowResize As Boolean, ByVal RowShow As Byte, ByVal ColumnHeadersVisible As Boolean, ByVal mC As Integer, ByVal mR As Integer)
        If IsNothing(Obj1) OrElse IsNothing(Obj1) Then Exit Sub
        Dim mVisible As Boolean = Obj2.Visible : Obj2.Visible = True
        Dim T As Integer, L As Integer, F As Object = DinhViTienIch(Obj1, L, T)
        If TypeOf Obj2 Is DataGridView Then 'Trường hợp đối tượng (Obj2) là kiểu lưới
            If AllowResize Then
                If CType(Obj2, DataGridView).RowHeadersVisible Then CType(Obj2, DataGridView).RowHeadersWidth = CType(Obj2, DataGridView).ColumnHeadersHeight
                CType(Obj2, DataGridView).ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
                CType(Obj2, DataGridView).AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
                Obj2.Width = 700
                If Obj2.RowCount > 0 Then
                    Dim ColumnsViewMax As Integer = Obj2.Columns.GetLastColumn(DataGridViewElementStates.Visible, Nothing).Index
                    Dim GetCurrentRow As Integer = Obj2.Rows.GetFirstRow(DataGridViewElementStates.Visible)
                    If Not IsNothing(Obj2.CurrentCell) Then GetCurrentRow = Obj2.CurrentCell.RowIndex
                    Obj2.Width = Obj2.GetCellDisplayRectangle(ColumnsViewMax, GetCurrentRow, True).Left + Obj2.GetCellDisplayRectangle(ColumnsViewMax, GetCurrentRow, True).Width + (CType(Obj2, DataGridView).Width - CType(Obj2, DataGridView).DisplayRectangle.Width) + 1 + (CType(Obj2, DataGridView).RowHeadersWidth * -CType(Obj2, DataGridView).RowHeadersVisible)
                    If Obj2.Width < 100 Then Obj2.Width = 100
                    If Obj2.Width > 700 Then Obj2.Width = 700
                End If
                Obj2.Height = (Obj2.RowTemplate.Height * RowShow) + Obj2.ColumnHeadersHeight + 2
            End If
        End If
        If TypeOf Obj1 Is DataGridView Then 'Trường hợp đối tượng chính (Obj1) là kiểu lưới
            Dim b() As Boolean = {(mC = -10), (mR = -10)}
            If mC = -10 Then mC = Obj1.CurrentCell.ColumnIndex
            If mR = -10 Then mR = Obj1.CurrentCell.RowIndex
            If b(0) AndAlso ((L + Obj1.GetCellDisplayRectangle(mC, mR, True).Left + Obj1.GetCellDisplayRectangle(mC, mR, True).Width + Obj2.Width + 100) >= F.DisplayRectangle.Width) Then
                Obj2.Left = (L + Obj1.GetCellDisplayRectangle(mC, mR, True).Left + Obj1.GetCellDisplayRectangle(mC, mR, True).Width) - Obj2.Width
            Else
                Obj2.Left = (L + Obj1.GetColumnDisplayRectangle(mC, True).Left)
            End If
            If Obj2.Left < 0 Then Obj2.Left = L
            If b(1) AndAlso ((T + Obj1.GetCellDisplayRectangle(mC, mR, True).Top + Obj1.GetCellDisplayRectangle(mC, mR, True).Height + Obj2.Height + (Obj2.RowTemplate.Height * 5)) >= F.DisplayRectangle.Height) Then
                Obj2.Top = (T + Obj1.GetCellDisplayRectangle(mC, mR, True).Top) - Obj2.Height
            ElseIf Obj1.GetCellDisplayRectangle(mC, mR, True).Top = 0 Then
                Obj2.Top = T + (2 + Obj1.GetCellDisplayRectangle(mC, mR, True).Height)
            Else
                Obj2.Top = T + (Obj1.GetCellDisplayRectangle(mC, mR, True).Top + Obj1.GetCellDisplayRectangle(mC, mR, True).Height)
            End If
        Else 'Trường hợp đối tượng chính (Obj1) là kiểu bất kỳ khác lưới
            Dim mCT As Integer = 10
            If TypeOf Obj2 Is DataGridView Then mCT = Obj2.RowTemplate.Height
            If (T + Obj2.Height + Obj1.Height + mCT) > F.DisplayRectangle.Height Then
                If (T - Obj2.Height) < 0 Then
                    Dim e As Graphics = Obj1.CreateGraphics
                    Dim TextSize As System.Drawing.SizeF = e.MeasureString(Obj1.Text.SubString(0, Obj1.SelectionStart), Obj1.Font)
                    Obj2.Top = (T + TextSize.Height \ 1) + Obj1.Height \ 100
                Else
                    Obj2.Top = T - Obj2.Height
                End If
            Else
                Obj2.Top = T + Obj1.Height + 2
            End If
            If L + Obj2.Width > F.DisplayRectangle.Width Then
                Obj2.Left = (L + Obj1.Width) - Obj2.Width + 2
            Else
                Obj2.Left = L + 2
            End If
        End If
        If TypeOf Obj2 Is DataGridView Then Obj2.ColumnHeadersVisible = ColumnHeadersVisible
        Obj2.Visible = mVisible
        Obj2.BringToFront()
    End Sub
    Private Sub sender_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        If sender.Controls("lbl" & sender.Name) Is Nothing Then
            For Each Ctrl As Object In sender.Controls
                If TypeOf Ctrl Is Label Then
                    Ctrl.Name = "lbl" & sender.Name
                    Exit Sub
                End If
            Next Ctrl
            Dim lblGrid As New Label
            lblGrid.Parent = sender
            lblGrid.Height = 1
            lblGrid.Text = "              "
            lblGrid.Name = "lbl" & sender.Name
            lblGrid.BackColor = Color.Red
        End If
    End Sub
#End Region
End Module
