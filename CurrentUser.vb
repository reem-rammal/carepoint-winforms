Public Module CurrentUser

    Public Property UserID As Integer
    Public Property Username As String
    Public Property FullName As String
    Public Property RoleName As String

    Public ReadOnly Property IsLoggedIn As Boolean
        Get
            Return UserID > 0
        End Get
    End Property

    Public Sub ClearSession()
        UserID = 0
        Username = String.Empty
        FullName = String.Empty
        RoleName = String.Empty
    End Sub

End Module
