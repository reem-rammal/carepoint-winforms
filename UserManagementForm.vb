Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient

Public Class UserManagementForm

    Private ReadOnly connectionString As String =
        ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString

    Private txtFullName As TextBox
    Private txtUsername As TextBox
    Private txtPassword As TextBox
    Private txtSearch As TextBox
    Private cboRole As ComboBox
    Private chkActive As CheckBox
    Private dgvUsers As DataGridView
    Private lblStatus As Label
    Private selectedUserID As Integer

    Private Sub UserManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not CurrentUser.IsLoggedIn OrElse CurrentUser.RoleName <> "Admin" Then
            MessageBox.Show("Only administrators can manage user accounts.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Dim dashboard As New MainMenuForm()
            dashboard.Show()
            Me.Close()
            Return
        End If

        BuildInterface()
        LoadRoles()
        LoadUsers()
    End Sub

    Private Sub BuildInterface()
        Me.Text = "CarePoint - User Management"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(1180, 720)
        Me.MinimumSize = New Size(1180, 720)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10.0F)

        Dim header As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 95,
            .BackColor = Color.FromArgb(15, 23, 42)
        }

        header.Controls.Add(New Label With {
            .AutoSize = True,
            .Text = "USER MANAGEMENT",
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(35, 18)
        })

        header.Controls.Add(New Label With {
            .AutoSize = True,
            .Text = "Create and manage CarePoint system accounts",
            .Font = New Font("Segoe UI", 10.0F),
            .ForeColor = Color.FromArgb(203, 213, 225),
            .Location = New Point(38, 57)
        })

        Dim btnBack As New Button With {
            .Text = "BACK TO DASHBOARD",
            .Size = New Size(190, 42),
            .Location = New Point(950, 27),
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .BackColor = Color.FromArgb(51, 65, 85),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnBack.FlatAppearance.BorderSize = 0
        AddHandler btnBack.Click, AddressOf BackToDashboard
        header.Controls.Add(btnBack)
        Me.Controls.Add(header)

        Dim editorPanel As New Panel With {
            .Location = New Point(30, 125),
            .Size = New Size(350, 550),
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }

        editorPanel.Controls.Add(New Label With {
            .AutoSize = True,
            .Text = "Account Details",
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(25, 22)
        })

        AddFieldLabel(editorPanel, "Full name", 25, 78)
        txtFullName = CreateTextBox(25, 105, 298)
        editorPanel.Controls.Add(txtFullName)

        AddFieldLabel(editorPanel, "Username", 25, 157)
        txtUsername = CreateTextBox(25, 184, 298)
        editorPanel.Controls.Add(txtUsername)

        AddFieldLabel(editorPanel, "Password", 25, 236)
        txtPassword = CreateTextBox(25, 263, 298)
        txtPassword.UseSystemPasswordChar = True
        editorPanel.Controls.Add(txtPassword)

        AddFieldLabel(editorPanel, "Role", 25, 315)
        cboRole = New ComboBox With {
            .Location = New Point(25, 342),
            .Size = New Size(298, 35),
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 10.0F)
        }
        editorPanel.Controls.Add(cboRole)

        chkActive = New CheckBox With {
            .Text = "Active account",
            .AutoSize = True,
            .Checked = True,
            .Location = New Point(25, 395),
            .ForeColor = Color.FromArgb(51, 65, 85)
        }
        editorPanel.Controls.Add(chkActive)

        Dim btnCreate As Button = CreateActionButton("CREATE USER", 25, 435, Color.FromArgb(37, 99, 235))
        Dim btnUpdate As Button = CreateActionButton("UPDATE", 179, 435, Color.FromArgb(5, 150, 105))
        Dim btnReset As Button = CreateActionButton("RESET PASSWORD", 25, 486, Color.FromArgb(71, 85, 105))
        Dim btnClear As Button = CreateActionButton("CLEAR", 179, 486, Color.FromArgb(100, 116, 139))

        AddHandler btnCreate.Click, AddressOf CreateUser
        AddHandler btnUpdate.Click, AddressOf UpdateUser
        AddHandler btnReset.Click, AddressOf ResetPassword
        AddHandler btnClear.Click, AddressOf ClearForm

        editorPanel.Controls.Add(btnCreate)
        editorPanel.Controls.Add(btnUpdate)
        editorPanel.Controls.Add(btnReset)
        editorPanel.Controls.Add(btnClear)
        Me.Controls.Add(editorPanel)

        Dim listPanel As New Panel With {
            .Location = New Point(405, 125),
            .Size = New Size(745, 550),
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }

        listPanel.Controls.Add(New Label With {
            .AutoSize = True,
            .Text = "System Users",
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(25, 22)
        })

        txtSearch = CreateTextBox(25, 65, 530)
        listPanel.Controls.Add(txtSearch)
        AddHandler txtSearch.TextChanged, AddressOf SearchChanged

        Dim btnRefresh As New Button With {
            .Text = "REFRESH",
            .Location = New Point(575, 64),
            .Size = New Size(140, 37),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .BackColor = Color.FromArgb(37, 99, 235),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnRefresh.FlatAppearance.BorderSize = 0
        AddHandler btnRefresh.Click, AddressOf RefreshUsers
        listPanel.Controls.Add(btnRefresh)

        dgvUsers = New DataGridView With {
            .Location = New Point(25, 120),
            .Size = New Size(690, 360),
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .RowHeadersVisible = False,
            .EnableHeadersVisualStyles = False
        }
        dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59)
        dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvUsers.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        dgvUsers.ColumnHeadersHeight = 38
        dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254)
        dgvUsers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42)
        dgvUsers.RowTemplate.Height = 34
        AddHandler dgvUsers.SelectionChanged, AddressOf UserSelectionChanged
        listPanel.Controls.Add(dgvUsers)

        lblStatus = New Label With {
            .AutoSize = True,
            .Text = "Select a user to update the account.",
            .ForeColor = Color.FromArgb(100, 116, 139),
            .Location = New Point(25, 505)
        }
        listPanel.Controls.Add(lblStatus)
        Me.Controls.Add(listPanel)
    End Sub

    Private Sub AddFieldLabel(parent As Control, text As String, x As Integer, y As Integer)
        parent.Controls.Add(New Label With {
            .AutoSize = True,
            .Text = text,
            .Location = New Point(x, y),
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(51, 65, 85)
        })
    End Sub

    Private Function CreateTextBox(x As Integer, y As Integer, width As Integer) As TextBox
        Return New TextBox With {
            .Location = New Point(x, y),
            .Size = New Size(width, 35),
            .Font = New Font("Segoe UI", 10.0F),
            .BorderStyle = BorderStyle.FixedSingle
        }
    End Function

    Private Function CreateActionButton(text As String, x As Integer, y As Integer, color As Color) As Button
        Dim button As New Button With {
            .Text = text,
            .Location = New Point(x, y),
            .Size = New Size(144, 40),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .BackColor = color,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        button.FlatAppearance.BorderSize = 0
        Return button
    End Function

    Private Sub LoadRoles()
        Using connection As New SqlConnection(connectionString)
            Dim adapter As New SqlDataAdapter("SELECT RoleID, RoleName FROM dbo.APP_ROLES WHERE IsActive = 1 ORDER BY RoleName;", connection)
            Dim table As New DataTable()
            adapter.Fill(table)
            cboRole.DataSource = table
            cboRole.DisplayMember = "RoleName"
            cboRole.ValueMember = "RoleID"
            cboRole.SelectedIndex = -1
        End Using
    End Sub

    Private Sub LoadUsers(Optional search As String = "")
        Try
            Using connection As New SqlConnection(connectionString)
                Dim adapter As New SqlDataAdapter(
                    "SELECT U.UserID, U.Username, U.FullName, R.RoleName, U.RoleID, U.IsActive, U.CreatedAt, U.LastLoginAt
                     FROM dbo.APP_USERS U
                     INNER JOIN dbo.APP_ROLES R ON U.RoleID = R.RoleID
                     WHERE U.Username LIKE @Search OR U.FullName LIKE @Search
                     ORDER BY U.FullName;", connection)

                adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.NVarChar, 110).Value = "%" & search.Trim() & "%"
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvUsers.DataSource = table
                dgvUsers.Columns("UserID").Visible = False
                dgvUsers.Columns("RoleID").Visible = False
                dgvUsers.Columns("IsActive").HeaderText = "Active"
                dgvUsers.Columns("CreatedAt").HeaderText = "Created"
                dgvUsers.Columns("LastLoginAt").HeaderText = "Last Login"
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load users: " & ex.Message, "User Management", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateAccount(requirePassword As Boolean) As Boolean
        If txtFullName.Text.Trim() = "" OrElse txtUsername.Text.Trim() = "" OrElse cboRole.SelectedIndex = -1 Then
            MessageBox.Show("Full name, username and role are required.", "Required Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If requirePassword AndAlso txtPassword.Text.Length < 8 Then
            MessageBox.Show("The password must contain at least 8 characters.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub CreateUser(sender As Object, e As EventArgs)
        If Not ValidateAccount(True) Then Return

        Try
            Dim salt As String = ""
            Dim hash As String = PasswordSecurity.CreatePasswordHash(txtPassword.Text, salt)

            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim command As New SqlCommand(
                    "INSERT INTO dbo.APP_USERS (Username, PasswordHash, PasswordSalt, FullName, RoleID, IsActive)
                     VALUES (@Username, @Hash, @Salt, @FullName, @RoleID, @IsActive);", connection)

                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim()
                command.Parameters.Add("@Hash", SqlDbType.NVarChar, 256).Value = hash
                command.Parameters.Add("@Salt", SqlDbType.NVarChar, 128).Value = salt
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = txtFullName.Text.Trim()
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = Convert.ToInt32(cboRole.SelectedValue)
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = chkActive.Checked
                command.ExecuteNonQuery()
            End Using

            MessageBox.Show("The user account was created successfully.", "Account Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearForm(Nothing, EventArgs.Empty)
            LoadUsers(txtSearch.Text)

        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MessageBox.Show("This username already exists.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Unable to create user: " & ex.Message, "User Management", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateUser(sender As Object, e As EventArgs)
        If selectedUserID = 0 Then
            MessageBox.Show("Select a user from the table first.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidateAccount(False) Then Return

        If selectedUserID = CurrentUser.UserID AndAlso Not chkActive.Checked Then
            MessageBox.Show("You cannot deactivate your current account.", "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim command As New SqlCommand(
                    "UPDATE dbo.APP_USERS SET Username=@Username, FullName=@FullName, RoleID=@RoleID, IsActive=@IsActive WHERE UserID=@UserID;", connection)
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim()
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = txtFullName.Text.Trim()
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = Convert.ToInt32(cboRole.SelectedValue)
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = chkActive.Checked
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = selectedUserID
                command.ExecuteNonQuery()
            End Using
            MessageBox.Show("The user account was updated successfully.", "Account Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUsers(txtSearch.Text)
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MessageBox.Show("This username already exists.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Unable to update user: " & ex.Message, "User Management", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ResetPassword(sender As Object, e As EventArgs)
        If selectedUserID = 0 Then
            MessageBox.Show("Select a user from the table first.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If txtPassword.Text.Length < 8 Then
            MessageBox.Show("Enter a new password containing at least 8 characters.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirmation = MessageBox.Show("Reset the selected user's password?", "Confirm Password Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirmation <> DialogResult.Yes Then Return

        Try
            Dim salt As String = ""
            Dim hash As String = PasswordSecurity.CreatePasswordHash(txtPassword.Text, salt)
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim command As New SqlCommand("UPDATE dbo.APP_USERS SET PasswordHash=@Hash, PasswordSalt=@Salt WHERE UserID=@UserID;", connection)
                command.Parameters.Add("@Hash", SqlDbType.NVarChar, 256).Value = hash
                command.Parameters.Add("@Salt", SqlDbType.NVarChar, 128).Value = salt
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = selectedUserID
                command.ExecuteNonQuery()
            End Using
            txtPassword.Clear()
            MessageBox.Show("The password was reset successfully.", "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Unable to reset password: " & ex.Message, "User Management", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UserSelectionChanged(sender As Object, e As EventArgs)
        If dgvUsers.CurrentRow Is Nothing OrElse dgvUsers.CurrentRow.Cells("UserID").Value Is Nothing Then Return
        selectedUserID = Convert.ToInt32(dgvUsers.CurrentRow.Cells("UserID").Value)
        txtUsername.Text = dgvUsers.CurrentRow.Cells("Username").Value.ToString()
        txtFullName.Text = dgvUsers.CurrentRow.Cells("FullName").Value.ToString()
        cboRole.SelectedValue = Convert.ToInt32(dgvUsers.CurrentRow.Cells("RoleID").Value)
        chkActive.Checked = Convert.ToBoolean(dgvUsers.CurrentRow.Cells("IsActive").Value)
        txtPassword.Clear()
        lblStatus.Text = "Selected user: " & txtUsername.Text
    End Sub

    Private Sub ClearForm(sender As Object, e As EventArgs)
        selectedUserID = 0
        txtFullName.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        cboRole.SelectedIndex = -1
        chkActive.Checked = True
        dgvUsers.ClearSelection()
        lblStatus.Text = "Ready to create a new user account."
        txtFullName.Focus()
    End Sub

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadUsers(txtSearch.Text)
    End Sub

    Private Sub RefreshUsers(sender As Object, e As EventArgs)
        txtSearch.Clear()
        LoadRoles()
        LoadUsers()
        ClearForm(Nothing, EventArgs.Empty)
        lblStatus.Text = "User list refreshed."
    End Sub

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Me.Close()
    End Sub

End Class
