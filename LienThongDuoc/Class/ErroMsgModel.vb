Imports Newtonsoft.Json

Public Class ErroMsgModel
    <JsonProperty("error")>
    Public Property [Error] As Object
End Class
Class AuthenticationModel
    <JsonProperty("token")>
    Public Property Token As String
End Class