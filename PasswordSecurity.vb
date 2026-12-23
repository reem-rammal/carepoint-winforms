Imports System.Security.Cryptography

Public Module PasswordSecurity

    Private Const SaltSize As Integer = 16
    Private Const HashSize As Integer = 32
    Private Const Iterations As Integer = 100000

    Public Function CreatePasswordHash(
        password As String,
        ByRef saltText As String
    ) As String

        Dim salt(SaltSize - 1) As Byte

        Using randomGenerator As RandomNumberGenerator =
            RandomNumberGenerator.Create()

            randomGenerator.GetBytes(salt)
        End Using

        saltText = Convert.ToBase64String(salt)

        Using deriveBytes As New Rfc2898DeriveBytes(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256
        )
            Return Convert.ToBase64String(
                deriveBytes.GetBytes(HashSize)
            )
        End Using
    End Function

    Public Function VerifyPassword(
        password As String,
        savedHash As String,
        savedSalt As String
    ) As Boolean

        Try
            Dim salt As Byte() =
                Convert.FromBase64String(savedSalt)

            Dim expectedHash As Byte() =
                Convert.FromBase64String(savedHash)

            Dim actualHash As Byte()

            Using deriveBytes As New Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256
            )
                actualHash = deriveBytes.GetBytes(HashSize)
            End Using

            Return ConstantTimeEquals(
                actualHash,
                expectedHash
            )

        Catch
            Return False
        End Try
    End Function

    Private Function ConstantTimeEquals(
        first As Byte(),
        second As Byte()
    ) As Boolean

        If first Is Nothing OrElse
           second Is Nothing OrElse
           first.Length <> second.Length Then

            Return False
        End If

        Dim difference As Integer = 0

        For index As Integer = 0 To first.Length - 1
            difference =
                difference Or (first(index) Xor second(index))
        Next

        Return difference = 0
    End Function

End Module
