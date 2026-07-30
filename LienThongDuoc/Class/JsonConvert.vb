Imports System.Reflection
Namespace JsonConvert
    Module JsonConvert
        Public JsonAssembly As Assembly = Nothing
        Public Function GetAssambly() As Assembly
            If IsNothing(JsonAssembly) Then
                Try
                    JsonAssembly = Assembly.Load("Newtonsoft.Json")
                Catch ex As Exception
                    Throw ex
                End Try
            End If
            Return JsonAssembly
        End Function
        Private Function JSonGetType(Name As String) As Type
            Dim aSb As Assembly = GetAssambly()
            If aSb IsNot Nothing Then
                For Each t As Type In aSb.GetTypes
                    If t.Name = Name Then Return t
                Next
            End If
            Return Nothing
        End Function
        Public Function DeserializeXmlNode(comandName As String)
            Dim cls As Type = JSonGetType("JsonConvert")
            If cls IsNot Nothing Then
                Dim ListMethod = (From p In cls.GetMethods(BindingFlags.Static Or BindingFlags.Instance Or BindingFlags.Public) Where p.Name = "DeserializeXmlNode" Select p)
                For Each item In ListMethod
                    If item.GetParameters.Count = 1 AndAlso item.GetParameters()(0).ParameterType.Name.ToLower = "string" Then
                        Return item.Invoke(Nothing, {comandName})
                    End If
                Next
            End If
            Return Nothing
        End Function
        Public Function DeserializeObject(comandName As Object)
            Dim cls As Type = JSonGetType("JsonConvert")
            If cls IsNot Nothing Then
                Dim ListMethod = (From p In cls.GetMethods(BindingFlags.Static Or BindingFlags.Instance Or BindingFlags.Public) Where p.Name = "DeserializeObject" Select p)
                For Each item In ListMethod
                    If item.GetParameters.Count = 1 AndAlso item.GetParameters()(0).ParameterType.Name.ToLower = "string" AndAlso item.ReturnParameter.ParameterType.Name.ToLower = "object" Then
                        Return item.Invoke(Nothing, {comandName})
                    End If
                Next
            End If

            Return Nothing
        End Function
        Public Function SerializeObject(comandName As Object)
            Dim cls As Type = JSonGetType("JsonConvert")
            If cls IsNot Nothing Then
                Dim ListMethod = (From p In cls.GetMethods(BindingFlags.Static Or BindingFlags.Instance Or BindingFlags.Public) Where p.Name = "SerializeObject" Select p)
                For Each item In ListMethod
                    If item.GetParameters.Count = 1 AndAlso item.GetParameters()(0).ParameterType.Name.ToLower = "object" Then
                        Return item.Invoke(Nothing, {comandName})
                    End If
                Next
            End If
            Return Nothing
        End Function
    End Module
End Namespace
