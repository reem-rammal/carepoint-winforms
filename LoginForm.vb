Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient

Public Class LoginForm

    Private ReadOnly connectionString As String =
        ConfigurationManager.
        ConnectionStrings("HospitalDB").
        ConnectionString

    Private Sub LoginForm_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        txtPassword.UseSystemPasswordChar = True
        Me.AcceptButton = btnLogin
        ApplyProfessionalLoginDesign()

        CreateDefaultAdminIfNeeded()
        txtUsername.Focus()
    End Sub

    Private Sub CreateDefaultAdminIfNeeded()

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                Dim countCommand As New SqlCommand(
                    "SELECT COUNT(*) FROM dbo.APP_USERS;",
                    connection
                )

                Dim userCount As Integer =
                    Convert.ToInt32(countCommand.ExecuteScalar())

                If userCount > 0 Then
                    Return
                End If

                Dim roleCommand As New SqlCommand(
                    "SELECT RoleID
                     FROM dbo.APP_ROLES
                     WHERE RoleName = @RoleName
                       AND IsActive = 1;",
                    connection
                )

                roleCommand.Parameters.Add(
                    "@RoleName",
                    SqlDbType.NVarChar,
                    30
                ).Value = "Admin"

                Dim roleResult As Object =
                    roleCommand.ExecuteScalar()

                If roleResult Is Nothing Then
                    Throw New Exception(
                        "The Admin role does not exist."
                    )
                End If

                Dim salt As String = String.Empty

                Dim passwordHash As String =
                    PasswordSecurity.CreatePasswordHash(
                        "Admin@123",
                        salt
                    )

                Dim insertCommand As New SqlCommand(
                    "INSERT INTO dbo.APP_USERS
                     (
                         Username,
                         PasswordHash,
                         PasswordSalt,
                         FullName,
                         RoleID,
                         IsActive
                     )
                     VALUES
                     (
                         @Username,
                         @PasswordHash,
                         @PasswordSalt,
                         @FullName,
                         @RoleID,
                         1
                     );",
                    connection
                )

                insertCommand.Parameters.Add(
                    "@Username",
                    SqlDbType.NVarChar,
                    50
                ).Value = "admin"

                insertCommand.Parameters.Add(
                    "@PasswordHash",
                    SqlDbType.NVarChar,
                    256
                ).Value = passwordHash

                insertCommand.Parameters.Add(
                    "@PasswordSalt",
                    SqlDbType.NVarChar,
                    128
                ).Value = salt

                insertCommand.Parameters.Add(
                    "@FullName",
                    SqlDbType.NVarChar,
                    100
                ).Value = "System Administrator"

                insertCommand.Parameters.Add(
                    "@RoleID",
                    SqlDbType.Int
                ).Value = Convert.ToInt32(roleResult)

                insertCommand.ExecuteNonQuery()

                MessageBox.Show(
                    "Default administrator account created." &
                    Environment.NewLine &
                    "Username: admin" &
                    Environment.NewLine &
                    "Password: Admin@123",
                    "Account Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )
            End Using

        Catch ex As Exception
            MessageBox.Show(
                "Unable to initialize user accounts: " &
                ex.Message,
                "Initialization Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    Private Sub btnLogin_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogin.Click

        Dim username As String =
            txtUsername.Text.Trim()

        Dim password As String =
            txtPassword.Text

        If username = String.Empty OrElse
           password = String.Empty Then

            MessageBox.Show(
                "Please enter your username and password.",
                "Required Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                Dim command As New SqlCommand(
                    "SELECT
                         U.UserID,
                         U.Username,
                         U.PasswordHash,
                         U.PasswordSalt,
                         U.FullName,
                         R.RoleName
                     FROM dbo.APP_USERS AS U
                     INNER JOIN dbo.APP_ROLES AS R
                         ON U.RoleID = R.RoleID
                     WHERE U.Username = @Username
                       AND U.IsActive = 1
                       AND R.IsActive = 1;",
                    connection
                )

                command.Parameters.Add(
                    "@Username",
                    SqlDbType.NVarChar,
                    50
                ).Value = username

                Dim userID As Integer = 0
                Dim savedUsername As String = String.Empty
                Dim savedHash As String = String.Empty
                Dim savedSalt As String = String.Empty
                Dim fullName As String = String.Empty
                Dim roleName As String = String.Empty

                Using reader As SqlDataReader =
                    command.ExecuteReader()

                    If reader.Read() Then
                        userID =
                            Convert.ToInt32(reader("UserID"))

                        savedUsername =
                            reader("Username").ToString()

                        savedHash =
                            reader("PasswordHash").ToString()

                        savedSalt =
                            reader("PasswordSalt").ToString()

                        fullName =
                            reader("FullName").ToString()

                        roleName =
                            reader("RoleName").ToString()
                    End If
                End Using

                If userID = 0 OrElse
                   Not PasswordSecurity.VerifyPassword(
                       password,
                       savedHash,
                       savedSalt
                   ) Then

                    MessageBox.Show(
                        "Invalid username or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    )

                    txtPassword.Clear()
                    txtPassword.Focus()
                    Return
                End If

                CurrentUser.UserID = userID
                CurrentUser.Username = savedUsername
                CurrentUser.FullName = fullName
                CurrentUser.RoleName = roleName

                Dim updateCommand As New SqlCommand(
                    "UPDATE dbo.APP_USERS
                     SET LastLoginAt = SYSDATETIME()
                     WHERE UserID = @UserID;",
                    connection
                )

                updateCommand.Parameters.Add(
                    "@UserID",
                    SqlDbType.Int
                ).Value = userID

                updateCommand.ExecuteNonQuery()
            End Using

            MessageBox.Show(
                "Welcome, " & CurrentUser.FullName & "!",
                "Login Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            Dim mainForm As New MainMenuForm()
            mainForm.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show(
                "Unable to sign in: " & ex.Message,
                "Login Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub
    Private Sub ApplyProfessionalLoginDesign()

        Me.Text = "Hospital Management System - Sign In"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(1000, 620)
        Me.MinimumSize = New Size(1000, 620)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.Font = New Font("Segoe UI", 10.0F)

        Dim brandPanel As New Panel With {
        .Dock = DockStyle.Left,
        .Width = 420,
        .BackColor = Color.FromArgb(15, 23, 42)
    }

        Dim logoLabel As New Label With {
        .AutoSize = False,
        .Size = New Size(120, 120),
        .Location = New Point(150, 95),
        .Text = "C+",
        .TextAlign = ContentAlignment.MiddleCenter,
        .Font = New Font("Segoe UI", 38.0F, FontStyle.Bold),
        .ForeColor = Color.White,
        .BackColor = Color.FromArgb(37, 99, 235)
    }

        Dim hospitalTitle As New Label With {
        .AutoSize = False,
        .Size = New Size(360, 90),
        .Location = New Point(30, 245),
        .Text = "CAREPOINT HOSPITAL" &
                Environment.NewLine &
                "MANAGEMENT SYSTEM",
        .TextAlign = ContentAlignment.MiddleCenter,
        .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
        .ForeColor = Color.White
    }

        Dim hospitalSubtitle As New Label With {
        .AutoSize = False,
        .Size = New Size(340, 55),
        .Location = New Point(40, 345),
        .Text = "Securely manage patients, staff," &
                Environment.NewLine &
                "admissions and hospital services.",
        .TextAlign = ContentAlignment.MiddleCenter,
        .Font = New Font("Segoe UI", 10.0F),
        .ForeColor = Color.FromArgb(203, 213, 225)
    }

        Dim copyrightLabel As New Label With {
        .AutoSize = False,
        .Size = New Size(380, 30),
        .Location = New Point(20, 565),
       .Text = "CarePoint Hospital  •  Secure Healthcare Platform",
        .TextAlign = ContentAlignment.MiddleCenter,
        .Font = New Font("Segoe UI", 9.0F),
        .ForeColor = Color.FromArgb(100, 116, 139)
    }

        brandPanel.Controls.Add(logoLabel)
        brandPanel.Controls.Add(hospitalTitle)
        brandPanel.Controls.Add(hospitalSubtitle)
        brandPanel.Controls.Add(copyrightLabel)

        Me.Controls.Add(brandPanel)

        Dim signInTitle As New Label With {
        .AutoSize = True,
        .Location = New Point(515, 90),
        .Text = "Welcome back",
        .Font = New Font("Segoe UI", 24.0F, FontStyle.Bold),
        .ForeColor = Color.FromArgb(15, 23, 42)
    }

        Dim signInSubtitle As New Label With {
        .AutoSize = True,
        .Location = New Point(518, 140),
        .Text = "Sign in to access the hospital system",
        .Font = New Font("Segoe UI", 10.0F),
        .ForeColor = Color.FromArgb(100, 116, 139)
    }

        Me.Controls.Add(signInTitle)
        Me.Controls.Add(signInSubtitle)

        lblUsername.Text = "Username"
        lblUsername.Location = New Point(520, 215)
        lblUsername.AutoSize = True
        lblUsername.Font =
        New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblUsername.ForeColor = Color.FromArgb(51, 65, 85)

        txtUsername.Location = New Point(520, 245)
        txtUsername.Size = New Size(360, 38)
        txtUsername.Font = New Font("Segoe UI", 11.0F)
        txtUsername.BorderStyle = BorderStyle.FixedSingle

        lblPassword.Text = "Password"
        lblPassword.Location = New Point(520, 310)
        lblPassword.AutoSize = True
        lblPassword.Font =
        New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85)

        txtPassword.Location = New Point(520, 340)
        txtPassword.Size = New Size(360, 38)
        txtPassword.Font = New Font("Segoe UI", 11.0F)
        txtPassword.BorderStyle = BorderStyle.FixedSingle

        Dim showPassword As New CheckBox With {
        .AutoSize = True,
        .Location = New Point(520, 390),
        .Text = "Show password",
        .Font = New Font("Segoe UI", 9.0F),
        .ForeColor = Color.FromArgb(71, 85, 105)
    }

        AddHandler showPassword.CheckedChanged,
        Sub()
            txtPassword.UseSystemPasswordChar =
                Not showPassword.Checked
        End Sub

        Me.Controls.Add(showPassword)

        btnLogin.Location = New Point(520, 435)
        btnLogin.Size = New Size(360, 48)
        btnLogin.Text = "SIGN IN"
        btnLogin.Font =
        New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.BackColor = Color.FromArgb(37, 99, 235)
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatAppearance.MouseOverBackColor =
        Color.FromArgb(29, 78, 216)
        btnLogin.Cursor = Cursors.Hand

        btnExit.Location = New Point(520, 500)
        btnExit.Size = New Size(360, 44)
        btnExit.Text = "EXIT"
        btnExit.Font =
        New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnExit.ForeColor = Color.FromArgb(71, 85, 105)
        btnExit.BackColor = Color.White
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.FlatAppearance.BorderColor =
        Color.FromArgb(203, 213, 225)
        btnExit.FlatAppearance.BorderSize = 1
        btnExit.FlatAppearance.MouseOverBackColor =
        Color.FromArgb(241, 245, 249)
        btnExit.Cursor = Cursors.Hand

        brandPanel.BringToFront()
    End Sub
    Private Sub btnExit_Click(
     sender As Object,
     e As EventArgs
 ) Handles btnExit.Click

        Dim answer As DialogResult =
            MessageBox.Show(
                "Are you sure you want to exit the application?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If answer = DialogResult.Yes Then
            CurrentUser.ClearSession()
            Application.Exit()
        End If
    End Sub
End Class
