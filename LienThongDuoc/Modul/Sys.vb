Imports System.Reflection

Module Sys
    Public Function NhapNgay(ByVal K As Keys, ByVal C As Object, ByVal ParamArray L() As Object) As Boolean
        If L.Length = 0 Then L = New Object() {C}
        If L.Length = 0 OrElse K >= Keys.Shift OrElse (K >= Keys.F1 AndAlso K <= Keys.F12) Then Return False
        If (K >= Keys.F13 AndAlso K <= Keys.F24) Then
            MsgBox("Phím không xác định", MsgBoxStyle.Critical, "Thông báo")
            Return False
        End If
        NhapNgay = False
        If (TypeOf C Is DataGridViewTextBoxEditingControl) OrElse (TypeOf C Is DataGridView) Then
            Dim dgv As DataGridView = Nothing
            If TypeOf C Is DataGridView Then dgv = C
            If TypeOf C Is DataGridViewTextBoxEditingControl Then dgv = C.Parent.Parent
            If IsNothing(dgv.CurrentCell) Then Return True
            For i As Byte = 0 To UBound(L)
                If IsNothing(L(i)) Then Continue For
                Select Case L(i).GetType.Name
                    Case "String"
                        If L(i).ToUpper = dgv.Columns(dgv.CurrentCell.ColumnIndex).Name.ToUpper Then NhapNgay = True : Exit For
                    Case "Int32", "Integer"
                        If L(i) = dgv.CurrentCell.ColumnIndex Then NhapNgay = True : Exit For
                    Case "DataGridViewTextBoxColumn"
                        If L(i) Is dgv.Columns(dgv.CurrentCell.ColumnIndex) Then NhapNgay = True : Exit For
                    Case "DataGridViewTextBoxEditingControl"
                        If L(i) Is C Then NhapNgay = True : Exit For
                End Select
            Next i
            If NhapNgay AndAlso TypeOf C Is DataGridView Then
                Select Case K
                    Case Keys.Enter, Keys.Escape, Keys.Tab, Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.Home, Keys.End, (Keys.Shift + Keys.Home), (Keys.Shift + Keys.End), (Keys.Shift + Keys.Left), (Keys.Shift + Keys.Right) : Return False
                    Case Keys.Back, Keys.Delete, Keys.D0, Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9 : Return False
                    Case Keys.Subtract, Keys.OemMinus, Keys.NumPad0, Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4, Keys.NumPad5, Keys.NumPad6, Keys.NumPad7, Keys.NumPad8, Keys.NumPad9 : Return False
                    Case Else : Return True
                End Select
            End If
        Else
            For i As Byte = 0 To UBound(L)
                If IsNothing(L(i)) Then Continue For
                Select Case L(i).GetType.Name
                    Case "String"
                        If L(i).ToUpper = C.Name.ToUpper Then NhapNgay = True : Exit For
                    Case Else
                        If L(i) Is C Then NhapNgay = True : Exit For
                End Select
            Next i
        End If
        If Not NhapNgay Then Return False
        If (Not TypeOf C Is ComboBox AndAlso C.ReadOnly) OrElse (TypeOf C Is ComboBox AndAlso C.DropDownStyle = ComboBoxStyle.DropDownList) Then Return False
        Select Case K
            Case Keys.Enter, Keys.Escape, Keys.Tab, Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.Home, Keys.End, (Keys.Shift + Keys.Home), (Keys.Shift + Keys.End), (Keys.Shift + Keys.Left), (Keys.Shift + Keys.Right) : Return False
            Case Keys.Back, Keys.Delete, Keys.Divide, Keys.OemQuestion, Keys.D0, Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9, Keys.NumPad0, Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4, Keys.NumPad5, Keys.NumPad6, Keys.NumPad7, Keys.NumPad8, Keys.NumPad9
                If (K = Keys.Back OrElse K = Keys.Delete) Then Return False
                C.MaxLength = 10
                If (K = Keys.Divide OrElse K = Keys.OemQuestion) AndAlso C.Text.Length = 0 Then Return True
                If (K = Keys.Divide OrElse K = Keys.OemQuestion) AndAlso System.Text.RegularExpressions.Regex.Matches(C.Text, "/").Count = 2 AndAlso Not C.SelectedText.Contains("/") Then Return True
                If (K = Keys.Divide OrElse K = Keys.OemQuestion) Then K = AscW("/")
                If K > Keys.D9 Then K = (K - 48)
                Dim mStr As String = ChrW(K), mStart1 As Integer = 1
                mStr = (C.Text.Substring(0, C.SelectionStart) & mStr & C.Text.Substring(C.SelectionStart + C.SelectionLength))
                Dim mStart As Integer = (mStr.Length - C.SelectionStart)
                If C.Text.Length < 10 Then
                    Dim st As Integer = C.SelectionStart, st1 As Integer = 0
                    Dim dmy() As String = mStr.Split("/")
                    Select Case UBound(dmy)
                        Case 0
                            If dmy(0).Length > 2 AndAlso dmy(0).Length < 5 Then
                                mStr = dmy(0).Substring(0, 2) & "/" & dmy(0).Substring(2)
                                st1 = -(st = 2)
                            ElseIf dmy(0).Length > 4 Then
                                mStr = dmy(0).Substring(0, 2) & "/" & dmy(0).Substring(2, 2) & "/" & dmy(0).Substring(4)
                            End If
                        Case 1
                            If dmy(0).Length > 2 Then
                                dmy(1) = dmy(0).Substring(2) & dmy(1)
                                dmy(0) = dmy(0).Substring(0, 2)
                            End If
                            If dmy(1).Length < 3 Then
                                mStr = dmy(0) & "/" & dmy(1)
                            ElseIf dmy(1).Length > 2 AndAlso dmy(1).Length < 7 Then
                                mStr = dmy(0) & "/" & dmy(1).Substring(0, 2) & "/" & dmy(1).Substring(2)
                                st1 = -(st = 5)
                            ElseIf dmy(1).Length > 6 Then
                                mStr = dmy(0) & "/" & dmy(1).Substring(0, 2) & "/" & dmy(1).Substring(2, 4)
                            End If
                        Case 2
                            If dmy(0).Length > 2 Then
                                dmy(1) = dmy(0).Substring(2) & dmy(1)
                                dmy(0) = dmy(0).Substring(0, 2)
                            ElseIf dmy(0).Length < 2 Then
                                dmy(0) = "0" & dmy(0)
                            End If
                            If dmy(1).Length > 2 Then
                                dmy(2) = dmy(1).Substring(2) & dmy(2)
                                dmy(1) = dmy(1).Substring(0, 2)
                            ElseIf dmy(1).Length < 2 Then
                                dmy(1) = "0" & dmy(1)
                            End If
                            If dmy(2).Length > 4 Then dmy(2) = dmy(2).Substring(0, 4)
                            mStr = dmy(0) & "/" & dmy(1) & "/" & dmy(2)
                    End Select
                Else
                    mStr = ChrW(K) : mStart1 = 2
                    If (K = Keys.Back OrElse K = Keys.Delete) Then
                        If C.SelectionLength = 10 Then C.SelectedText = "" : Return True
                        mStr = "0" : mStart = -(C.SelectionStart + (K = Keys.Back)) : mStart1 = -10
                        If K = Keys.Back Then
                            If C.SelectionStart = 0 Then Return True
                            If C.SelectionStart = 3 OrElse C.SelectionStart = 6 Then C.SelectionStart -= 2 Else C.SelectionStart -= 1
                            mStart = 10 : mStart1 = C.SelectionStart
                        Else
                            If C.SelectionStart = 10 Then Return True
                            If C.SelectionStart = 2 OrElse C.SelectionStart = 5 Then C.SelectionStart += 1
                            mStart = 10 : mStart1 = C.SelectionStart + 1
                            If C.SelectionStart = 10 Then C.SelectionStart -= 1
                        End If
                    Else
                        If C.Text.Length = C.SelectionLength Then mStart = C.Text.Length : mStart1 = 1
                        If C.SelectionStart = 2 OrElse C.SelectionStart = 5 Then C.SelectionStart += 1 : mStart1 = 3
                        If C.SelectionStart = 10 Then C.SelectionStart -= 1
                    End If
                    mStr = (C.Text.Substring(0, C.SelectionStart) & mStr & C.Text.Substring(C.SelectionStart + 1))
                End If
                C.SelectionStart = 0 : C.SelectionLength = C.MaxLength
                C.SelectedText = mStr : C.SelectionStart = IIf((C.Text.Length - mStart + mStart1) < 0, 0, C.Text.Length - mStart + mStart1)
        End Select
        If Not IsNothing(C.Modified) Then C.Modified = True
        Return NhapNgay
    End Function

    ''' <summary>
    ''' Bắt phím nhập giờ
    ''' </summary>
    ''' <param name="K">Chuyền vào là KeyData</param>
    ''' <param name="C">Chuyền vào là Me.ActiveControl</param>
    ''' <param name="L">Chuyền vào danh sách các đối tượng muốn bắt lỗi nhập ngày tháng (Nếu là cột có thể chuyền là tên hoặc chỉ số cột)</param>
    ''' <param name="Full">True: Nhập dạng 01/01/1900 12:00:00; False: Nhập dạng 01/01/1900 12:00</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function NhapNgayGio(ByVal K As Keys, ByVal C As Object, ByVal Full As Boolean, ByVal ParamArray L() As Object) As Boolean
        If L.Length = 0 Then L = New Object() {C}
        If (L.Length = 0 OrElse K >= Keys.Shift OrElse (K >= Keys.F1 AndAlso K <= Keys.F12)) AndAlso (K <> (Keys.Shift + Keys.OemSemicolon)) Then Return False
        If (K >= Keys.F13 AndAlso K <= Keys.F24) Then
            MsgBox("Phím không xác định", MsgBoxStyle.Critical, "Thông báo")
            Return False
        End If
        NhapNgayGio = False
        If (TypeOf C Is DataGridViewTextBoxEditingControl) OrElse (TypeOf C Is DataGridView) Then
            Dim dgv As DataGridView = Nothing
            If TypeOf C Is DataGridView Then dgv = C
            If TypeOf C Is DataGridViewTextBoxEditingControl Then dgv = C.Parent.Parent
            If IsNothing(dgv.CurrentCell) Then Return True
            For i As Byte = 0 To UBound(L)
                If IsNothing(L(i)) Then Continue For
                Select Case L(i).GetType.Name
                    Case "String"
                        If L(i).ToUpper = dgv.Columns(dgv.CurrentCell.ColumnIndex).Name.ToUpper Then NhapNgayGio = True : Exit For
                    Case "Int32", "Integer"
                        If L(i) = dgv.CurrentCell.ColumnIndex Then NhapNgayGio = True : Exit For
                    Case "DataGridViewTextBoxColumn"
                        If L(i) Is dgv.Columns(dgv.CurrentCell.ColumnIndex) Then NhapNgayGio = True : Exit For
                    Case "DataGridViewTextBoxEditingControl"
                        If L(i) Is C Then NhapNgayGio = True : Exit For
                End Select
            Next i
            If NhapNgayGio AndAlso TypeOf C Is DataGridView Then
                Select Case K
                    Case Keys.Enter, Keys.Escape, Keys.Tab, Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.Home, Keys.End, (Keys.Shift + Keys.Home), (Keys.Shift + Keys.End), (Keys.Shift + Keys.Left), (Keys.Shift + Keys.Right) : Return False
                    Case Keys.Back, Keys.Delete, Keys.D0, Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9 : Return False
                    Case Keys.Subtract, Keys.OemMinus, Keys.NumPad0, Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4, Keys.NumPad5, Keys.NumPad6, Keys.NumPad7, Keys.NumPad8, Keys.NumPad9 : Return False
                    Case Else : Return True
                End Select
            End If
        Else
            For i As Byte = 0 To UBound(L)
                If IsNothing(L(i)) Then Continue For
                Select Case L(i).GetType.Name
                    Case "String"
                        If L(i).ToUpper = C.Name.ToUpper Then NhapNgayGio = True : Exit For
                    Case Else
                        If L(i) Is C Then NhapNgayGio = True : Exit For
                End Select
            Next i
        End If
        If Not NhapNgayGio Then Return False
        If (Not TypeOf C Is ComboBox AndAlso C.ReadOnly) OrElse (TypeOf C Is ComboBox AndAlso C.DropDownStyle = ComboBoxStyle.DropDownList) Then Return False
        Select Case K
            Case Keys.Enter, Keys.Escape, Keys.Tab, Keys.Left, Keys.Right, Keys.Home, Keys.End, (Keys.Shift + Keys.Home), (Keys.Shift + Keys.End), (Keys.Shift + Keys.Left), (Keys.Shift + Keys.Right) : Return False
            Case Keys.Up, Keys.Down
                If C.SelectionStart <= IIf(Full, 19, 16) Then Return False
                Dim mStart As Integer = C.SelectionStart
                If C.Text.Contains("AM") Then
                    C.Text = C.Text.Replace("AM", "PM")
                ElseIf C.Text.Contains("PM") Then
                    C.Text = C.Text.Replace("PM", "AM")
                ElseIf C.Text.Contains("SA") Then
                    C.Text = C.Text.Replace("SA", "CH")
                ElseIf C.Text.Contains("CH") Then
                    C.Text = C.Text.Replace("CH", "SA")
                End If
                C.SelectionStart = mStart : Return True
            Case Keys.Back, Keys.Delete, Keys.Divide, Keys.OemQuestion, (Keys.Shift + Keys.OemSemicolon), Keys.D0, Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9, Keys.NumPad0, Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4, Keys.NumPad5, Keys.NumPad6, Keys.NumPad7, Keys.NumPad8, Keys.NumPad9, Keys.A, Keys.P, Keys.S, Keys.C, Keys.Space
                If (K = Keys.Back OrElse K = Keys.Delete) Then
                    If C.SelectionStart < IIf(Full, 19, 16) Then Return False
                    If K = Keys.Back AndAlso C.SelectionStart = IIf(Full, 19, 16) Then Return False
                    If K = Keys.Back AndAlso C.SelectionStart > IIf(Full, 19, 16) Then C.Text = C.Text.Replace(" CH", "").Replace(" SA", "").Replace(" AM", "").Replace(" PM", "") : C.SelectionStart = C.Text.Length : Return True
                    If K = Keys.Delete AndAlso C.SelectionStart >= IIf(Full, 19, 16) Then C.Text = C.Text.Replace(" CH", "").Replace(" SA", "").Replace(" AM", "").Replace(" PM", "") : C.SelectionStart = C.Text.Length : Return True
                    Return False
                End If
                C.MaxLength = IIf(Full, 22, 19)
                If ((K = Keys.Divide) OrElse (K = Keys.OemQuestion)) AndAlso ((C.Text.Length = 0) OrElse (C.SelectionStart > 10)) Then Return True
                If ((K = Keys.Divide) OrElse (K = Keys.OemQuestion)) AndAlso (System.Text.RegularExpressions.Regex.Matches(C.Text, "/").Count = 2) AndAlso Not C.SelectedText.Contains("/") Then Return True
                If (K = (Keys.Shift + Keys.OemSemicolon)) AndAlso (C.SelectionStart < 11) Then Return True
                If (K = (Keys.Shift + Keys.OemSemicolon)) AndAlso ((Full AndAlso System.Text.RegularExpressions.Regex.Matches(C.Text, ":").Count = 2) OrElse (Not Full AndAlso System.Text.RegularExpressions.Regex.Matches(C.Text, ":").Count = 1)) AndAlso Not C.SelectedText.Contains(":") Then Return True
                Select Case K
                    Case (Keys.Shift + Keys.OemSemicolon) : K = AscW(":")
                    Case Keys.Divide, Keys.OemQuestion : K = AscW("/")
                    Case Keys.A, Keys.P, Keys.S, Keys.C
                        If C.SelectionStart <= IIf(Full, 19, 16) Then Return True
                        Select Case K
                            Case Keys.A : C.Text = C.Text.Substring(0, IIf(Full, 20, 17)) & "AM" : C.SelectionStart = IIf(Full, 20, 17) : C.SelectionLength = 3 : Return True
                            Case Keys.P : C.Text = C.Text.Substring(0, IIf(Full, 20, 17)) & "PM" : C.SelectionStart = IIf(Full, 20, 17) : C.SelectionLength = 3 : Return True
                            Case Keys.S : C.Text = C.Text.Substring(0, IIf(Full, 20, 17)) & "SA" : C.SelectionStart = IIf(Full, 20, 17) : C.SelectionLength = 3 : Return True
                            Case Keys.C : C.Text = C.Text.Substring(0, IIf(Full, 20, 17)) & "CH" : C.SelectionStart = IIf(Full, 20, 17) : C.SelectionLength = 3 : Return True
                        End Select
                        Stop
                    Case Keys.Space
                        If (C.SelectionStart <> 10) AndAlso (C.SelectionStart <> IIf(Full, 19, 16)) Then Return True
                        If (System.Text.RegularExpressions.Regex.Matches(C.Text, " ").Count = 1) AndAlso (C.SelectionStart = IIf(Full, 19, 16)) Then
                            C.Text &= Now.ToString.Substring(Now.ToString.Length - 3) : C.SelectionStart = IIf(Full, 20, 17) : C.SelectionLength = 3
                        ElseIf Not C.Text.ToString.Contains(" ") AndAlso (C.SelectionStart = 10) Then
                            C.Text &= " " : C.SelectionStart = 11
                        Else
                            C.SelectionStart += 1
                        End If
                        Return True
                    Case Else
                        If C.SelectionStart > IIf(Full, 19, 16) Then Return True
                        If K > Keys.D9 Then K = (K - 48)
                End Select
                Dim mStr As String = ChrW(K), mStart1 As Integer = 1
                mStr = (C.Text.Substring(0, C.SelectionStart) & mStr & C.Text.Substring(C.SelectionStart + C.SelectionLength))
                Dim mStart As Integer = (mStr.Length - C.SelectionStart)
                If C.Text.Length < IIf(Full, 19, 16) Then
                    Dim st As Integer = C.SelectionStart, st1 As Integer = 0
                    Dim dmyhms() As String = mStr.Split(" ")
                    For i1 As Byte = 0 To 1
                        If (i1 > UBound(dmyhms)) Then Exit For
                        If (i1 = 0) Then
                            Dim dmy() As String = dmyhms(i1).Split("/")
                            Select Case UBound(dmy)
                                Case 0
                                    If dmy(0).Length > 2 AndAlso dmy(0).Length < 5 Then
                                        mStr = dmy(0).Substring(0, 2) & "/" & dmy(0).Substring(2)
                                        st1 = -(st = 2)
                                    ElseIf dmy(0).Length > 4 Then
                                        mStr = dmy(0).Substring(0, 2) & "/" & dmy(0).Substring(2, 2) & "/" & dmy(0).Substring(4)
                                    End If
                                Case 1
                                    If dmy(0).Length > 2 Then
                                        dmy(1) = dmy(0).Substring(2) & dmy(1)
                                        dmy(0) = dmy(0).Substring(0, 2)
                                    End If
                                    If dmy(1).Length < 3 Then
                                        mStr = dmy(0) & "/" & dmy(1)
                                    ElseIf dmy(1).Length > 2 AndAlso dmy(1).Length < 7 Then
                                        mStr = dmy(0) & "/" & dmy(1).Substring(0, 2) & "/" & dmy(1).Substring(2)
                                        st1 = -(st = 5)
                                    ElseIf dmy(1).Length > 6 Then
                                        mStr = dmy(0) & "/" & dmy(1).Substring(0, 2) & "/" & dmy(1).Substring(2, 4)
                                    End If
                                Case 2
                                    If dmy(0).Length > 2 Then
                                        dmy(1) = dmy(0).Substring(2) & dmy(1)
                                        dmy(0) = dmy(0).Substring(0, 2)
                                    ElseIf dmy(0).Length < 2 Then
                                        dmy(0) = "0" & dmy(0)
                                    End If
                                    If dmy(1).Length > 2 Then
                                        dmy(2) = dmy(1).Substring(2) & dmy(2)
                                        dmy(1) = dmy(1).Substring(0, 2)
                                    ElseIf dmy(1).Length < 2 Then
                                        dmy(1) = "0" & dmy(1)
                                    End If
                                    If dmy(2).Length > 4 Then
                                        If (dmy(2).Length >= 4) Then
                                            If (i1 >= UBound(dmyhms)) Then ReDim Preserve dmyhms(i1 + 1)
                                            dmyhms(i1 + 1) = dmy(2).Substring(3) & dmyhms(i1 + 1)
                                        End If
                                        dmy(2) = dmy(2).Substring(0, 4)
                                    End If
                                    mStr = dmy(0) & "/" & dmy(1) & "/" & dmy(2)
                            End Select
                            If (mStr.Length = 10) Then mStr &= " "
                        Else
                            Dim hms() As String = dmyhms(i1).Split(":")
                            Select Case UBound(hms)
                                Case 0
                                    If hms(0).Length > 2 AndAlso hms(0).Length < 5 Then
                                        mStr &= hms(0).Substring(0, 2) & ":" & hms(0).Substring(2)
                                        st1 = -(st = 2)
                                    ElseIf hms(0).Length > 4 Then
                                        mStr &= hms(0).Substring(0, 2) & ":" & hms(0).Substring(2, 2) & ":" & hms(0).Substring(4)
                                    Else
                                        mStr &= hms(0)
                                    End If
                                Case 1
                                    If hms(0).Length > 2 Then
                                        hms(1) = hms(0).Substring(2) & hms(1)
                                        hms(0) = hms(0).Substring(0, 2)
                                    End If
                                    If hms(1).Length < 3 Then
                                        mStr &= hms(0) & ":" & hms(1)
                                    ElseIf hms(1).Length > 2 AndAlso hms(1).Length < 7 Then
                                        mStr &= hms(0) & ":" & hms(1).Substring(0, 2) & ":" & hms(1).Substring(2)
                                        st1 = -(st = 5)
                                    ElseIf hms(1).Length > 6 Then
                                        mStr &= hms(0) & ":" & hms(1).Substring(0, 2) & ":" & hms(1).Substring(2, 4)
                                    End If
                                Case 2
                                    If hms(0).Length > 2 Then
                                        hms(1) = hms(0).Substring(2) & hms(1)
                                        hms(0) = hms(0).Substring(0, 2)
                                    ElseIf hms(0).Length < 2 Then
                                        hms(0) = "0" & hms(0)
                                    End If
                                    If hms(1).Length > 2 Then
                                        hms(2) = hms(1).Substring(2) & hms(2)
                                        hms(1) = hms(1).Substring(0, 2)
                                    ElseIf hms(1).Length < 2 Then
                                        hms(1) = "0" & hms(1)
                                    End If
                                    If hms(2).Length > 2 Then hms(2) = hms(2).Substring(0, 2)
                                    If hms(2).Length = 0 Then hms(2) = "00"
                                    mStr &= hms(0) & ":" & hms(1) & ":" & hms(2)
                            End Select
                        End If
                    Next i1
                Else
                    mStr = ChrW(K) : mStart1 = 2
                    If (K = Keys.Back OrElse K = Keys.Delete) Then
                        If C.SelectionLength = IIf(Full, 22, 19) Then C.SelectedText = "" : Return True
                        mStr = "0" : mStart = -(C.SelectionStart + (K = Keys.Back)) : mStart1 = -IIf(Full, 22, 19)
                        If K = Keys.Back Then
                            If C.SelectionStart = 0 Then Return True
                            If C.SelectionStart = 3 OrElse C.SelectionStart = 6 Then C.SelectionStart -= 2 Else C.SelectionStart -= 1
                            mStart = 11 : mStart1 = C.SelectionStart
                        Else
                            If C.SelectionStart = IIf(Full, 19, 16) Then Return True
                            If C.SelectionStart = 2 OrElse C.SelectionStart = 5 Then C.SelectionStart += 1
                            mStart = 11 : mStart1 = C.SelectionStart + 1
                            If C.SelectionStart = IIf(Full, 19, 16) Then C.SelectionStart -= 1
                        End If
                    Else
                        If C.Text.Length = C.SelectionLength Then mStart = C.Text.Length : mStart1 = 1
                        If (C.SelectionStart = 2) OrElse (C.SelectionStart = 5) OrElse (C.SelectionStart = 10) OrElse (C.SelectionStart = 13) OrElse (Full AndAlso C.SelectionStart = 16) Then C.SelectionStart += 1 : mStart1 = 3
                        If C.SelectionStart = IIf(Full, 19, 16) Then C.SelectionStart -= 1
                    End If
                    mStr = (C.Text.Substring(0, C.SelectionStart) & mStr & C.Text.Substring(C.SelectionStart + 1))
                End If
                C.SelectionStart = 0 : C.SelectionLength = C.MaxLength
                C.SelectedText = mStr : C.SelectionStart = IIf((C.Text.Length - mStart + mStart1) < 0, 0, C.Text.Length - mStart + mStart1)
        End Select
        If C.GetType.GetProperty("Modified") IsNot Nothing AndAlso CType(C.GetType.GetProperty("Modified"), System.Reflection.PropertyInfo).CanWrite Then C.Modified = True
        Return NhapNgayGio
    End Function
    Public Sub DataGridViewCustom(ByVal dgv As DataGridView)
        dgv.AutoGenerateColumns = False
        'DoubleBuffered
        Dim dgvType As Type = dgv.[GetType]()
        Dim pi As PropertyInfo = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
        pi.SetValue(dgv, True, Nothing)
    End Sub

    Public Sub FlagCheck(ByRef bChk As Boolean, ByRef bFlag As Boolean)
        If bChk Then
            bChk = False
            bFlag = False
        Else
            bChk = True
            bFlag = True
        End If
    End Sub
    Private Function ColVB2Execl(ByVal ColVB As Integer) As String
        Dim iDividend As Integer = ColVB, iModulo As Integer = 0, sColumnName As String = ""
        Do While iDividend > 0
            iModulo = (iDividend - 1) Mod 26
            sColumnName = Convert.ToChar(65 + iModulo).ToString() & sColumnName
            iDividend = CInt((iDividend - iModulo) / 26)
        Loop
        Return sColumnName
    End Function
    Public Sub ToExcell(ByVal dtgvdata As DataTable)
        If IsNothing(dtgvdata) Then MsgBox("Không có dữ liệu để chuyển", MsgBoxStyle.OkOnly Or MsgBoxStyle.Critical, "Thông báo") : Return
        If MsgBox("Bạn chắc chắn chuyển số liệu ra file Excel không?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Thông báo") = MsgBoxResult.No Then Return
        Dim dlg As New SaveFileDialog
        dlg.Filter = "File xls|*.xls"
        If dlg.ShowDialog = DialogResult.Cancel Then
            Return
        End If
        Dim s As String = dlg.FileName
        If s = "" Then Return
        Dim App As Object = CreateObject("Excel.Application")
        Dim filename As String = s
        If IO.File.Exists(filename) Then IO.File.Delete(filename)
        Dim WorkB As Object = App.Workbooks.Add
        Dim BangTinh As Object = WorkB.Worksheets("Sheet1")
        Dim tbl As DataTable = Nothing
        tbl = dtgvdata
        Dim iInd As Integer
        Dim sCol(-1) As String
        Dim iRow As Integer = dtgvdata.Rows.Count + 1
        Dim iCol As Integer = tbl.Columns.Count
        For i0 As Integer = 0 To (dtgvdata.Columns.Count - 1)
            ReDim Preserve sCol(i0)
            sCol(i0) = dtgvdata.Columns(i0).ColumnName
        Next i0
        Dim mData((iRow + 1), iCol) As Object
        For i0 As Integer = 0 To dtgvdata.Rows.Count
            For i1 As Integer = 0 To (tbl.Columns.Count - 1)
                If tbl.Columns(i1).DataType.Name = GetType(DateTime).Name Then Stop
                iInd = Array.IndexOf(sCol, tbl.Columns(i1).ColumnName)
                If (i0 = 0) Then
                    mData(i0, i1) = tbl.Columns(i1).ColumnName
                Else
                    mData(i0, i1) = dtgvdata.Rows(i0 - 1)(iInd)
                End If
            Next i1
        Next i0
        BangTinh.Range("A1:" & ColVB2Execl(iCol) & iRow).Value = mData
        WorkB.SaveAs(filename)
        WorkB.Close()
        App.Quit()
        MsgBox("Đã chuyển thành công ra file Excel:  " & filename, MsgBoxStyle.OkOnly Or MsgBoxStyle.Information, "Thông báo")
        Shell("explorer /select," & s, AppWinStyle.NormalFocus)
    End Sub
End Module
