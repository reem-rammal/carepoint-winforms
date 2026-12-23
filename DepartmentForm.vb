Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class DepartmentForm

    Private ReadOnly connectionString As String =
        ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString

    Private selectedDepartmentId As Integer = 0

    Private departmentNameInput As TextBox
    Private departmentLocationInput As TextBox
    Private departmentPhoneInput As TextBox
    Private departmentSearchInput As TextBox
    Private departmentGridView As DataGridView
    Private departmentStatusLabel As Label
    Private departmentUpdateButton As Button

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadDepartments()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()

        Text = "CarePoint - Department Management"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1220, 760)
        MinimumSize = New Size(1050, 690)
        BackColor = Color.FromArgb(242, 245, 248)
        Font = New Font("Segoe UI", 9.0F)

        Dim header As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 92,
            .BackColor = Color.FromArgb(23, 29, 38)
        }

        Dim titleLabel As New Label With {
            .Text = "DEPARTMENT MANAGEMENT",
            .Location = New Point(38, 22),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White
        }

        Dim subtitleLabel As New Label With {
            .Text = "Create and maintain hospital departments",
            .Location = New Point(41, 58),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = Color.FromArgb(170, 180, 192)
        }

        Dim backButton As New Button With {
            .Text = "BACK TO DASHBOARD",
            .Size = New Size(172, 40),
            .Location = New Point(900, 26),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.FromArgb(23, 29, 38),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        backButton.FlatAppearance.BorderColor = Color.FromArgb(80, 91, 105)
        AddHandler backButton.Click, AddressOf BackToDashboard

        header.Controls.Add(titleLabel)
        header.Controls.Add(subtitleLabel)
        header.Controls.Add(backButton)
        Controls.Add(header)

        AddHandler header.Resize,
            Sub(resizeSender As Object, resizeEvent As EventArgs)
                backButton.Left = header.ClientSize.Width - backButton.Width - 35
            End Sub
        backButton.Left = header.ClientSize.Width - backButton.Width - 35

        Dim detailsPanel As New Panel With {
            .Location = New Point(30, 117),
            .Size = New Size(410, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }

        detailsPanel.Controls.Add(New Label With {
            .Text = "Department Details",
            .Location = New Point(24, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        detailsPanel.Controls.Add(New Label With {
            .Text = "Department ID is generated automatically.",
            .Location = New Point(24, 55),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F),
            .ForeColor = Color.FromArgb(100, 110, 123)
        })

        departmentNameInput = CreateTextBox(detailsPanel, "Department name *", 24, 92, 358)
        departmentLocationInput = CreateTextBox(detailsPanel, "Location", 24, 172, 358)
        departmentPhoneInput = CreateTextBox(detailsPanel, "Phone", 24, 252, 358)

        Dim createButton As Button = CreateActionButton("CREATE DEPARTMENT", 24, 350, 172, Color.FromArgb(0, 120, 212))
        departmentUpdateButton = CreateActionButton("UPDATE", 210, 350, 172, Color.FromArgb(15, 143, 126))
        Dim clearButton As Button = CreateActionButton("CLEAR", 24, 400, 358, Color.FromArgb(75, 94, 117))
        AddHandler createButton.Click, AddressOf CreateDepartment
        AddHandler departmentUpdateButton.Click, AddressOf UpdateDepartment
        AddHandler clearButton.Click, AddressOf ClearDepartmentForm
        detailsPanel.Controls.Add(createButton)
        detailsPanel.Controls.Add(departmentUpdateButton)
        detailsPanel.Controls.Add(clearButton)

        departmentStatusLabel = New Label With {
            .Text = "Ready to create a new department.",
            .Location = New Point(24, 458),
            .Size = New Size(358, 24),
            .ForeColor = Color.FromArgb(90, 101, 116),
            .Font = New Font("Segoe UI", 8.5F)
        }
        detailsPanel.Controls.Add(departmentStatusLabel)
        Controls.Add(detailsPanel)

        Dim listPanel As New Panel With {
            .Location = New Point(462, 117),
            .Size = New Size(718, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }

        listPanel.Controls.Add(New Label With {
            .Text = "Hospital Departments",
            .Location = New Point(22, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        departmentSearchInput = New TextBox With {
            .Location = New Point(22, 63),
            .Size = New Size(520, 28),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .BorderStyle = BorderStyle.FixedSingle
        }
        AddHandler departmentSearchInput.TextChanged, AddressOf SearchChanged
        listPanel.Controls.Add(departmentSearchInput)

        Dim refreshButton As Button = CreateActionButton("REFRESH", 560, 60, 132, Color.FromArgb(0, 120, 212))
        refreshButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler refreshButton.Click, AddressOf RefreshDepartments
        listPanel.Controls.Add(refreshButton)

        listPanel.Controls.Add(New Label With {
            .Text = "Search by department name, location, phone or department ID",
            .Location = New Point(22, 94),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(110, 120, 132),
            .Font = New Font("Segoe UI", 8.5F)
        })

        departmentGridView = New DataGridView With {
            .Location = New Point(22, 124),
            .Size = New Size(670, 397),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .RowHeadersVisible = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .RowTemplate = New DataGridViewRow With {.Height = 34},
            .EnableHeadersVisualStyles = False
        }
        departmentGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55)
        departmentGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        departmentGridView.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        departmentGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 41, 55)
        departmentGridView.ColumnHeadersHeight = 38
        departmentGridView.DefaultCellStyle.BackColor = Color.White
        departmentGridView.DefaultCellStyle.ForeColor = Color.FromArgb(35, 43, 54)
        departmentGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        departmentGridView.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        departmentGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        departmentGridView.GridColor = Color.FromArgb(224, 229, 235)
        AddHandler departmentGridView.CellClick, AddressOf DepartmentSelected
        listPanel.Controls.Add(departmentGridView)

        listPanel.Controls.Add(New Label With {
            .Text = "Select a row to view or update a department.",
            .Location = New Point(22, 535),
            .AutoSize = True,
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left,
            .ForeColor = Color.FromArgb(90, 101, 116),
            .Font = New Font("Segoe UI", 8.5F)
        })
        Controls.Add(listPanel)

        ResumeLayout(False)
    End Sub

    Private Sub AddFieldLabel(parent As Control, textValue As String, x As Integer, y As Integer)
        parent.Controls.Add(New Label With {
            .Text = textValue,
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(55, 65, 81)
        })
    End Sub

    Private Function CreateTextBox(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As TextBox
        AddFieldLabel(parent, labelText, x, y)
        Dim box As New TextBox With {
            .Location = New Point(x, y + 21),
            .Size = New Size(width, 27),
            .BorderStyle = BorderStyle.FixedSingle
        }
        parent.Controls.Add(box)
        Return box
    End Function

    Private Function CreateActionButton(textValue As String, x As Integer, y As Integer, width As Integer, colorValue As Color) As Button
        Dim button As New Button With {
            .Text = textValue,
            .Location = New Point(x, y),
            .Size = New Size(width, 38),
            .BackColor = colorValue,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        button.FlatAppearance.BorderSize = 0
        Return button
    End Function

    Private Function ValidateDepartmentInput() As Boolean
        If String.IsNullOrWhiteSpace(departmentNameInput.Text) Then
            MessageBox.Show("Department name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            departmentNameInput.Focus()
            Return False
        End If

        If departmentNameInput.Text.Trim().Length > 50 Then
            MessageBox.Show("Department name cannot exceed 50 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            departmentNameInput.Focus()
            Return False
        End If

        If departmentLocationInput.Text.Trim().Length > 100 Then
            MessageBox.Show("Location cannot exceed 100 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            departmentLocationInput.Focus()
            Return False
        End If

        If departmentPhoneInput.Text.Trim().Length > 15 Then
            MessageBox.Show("Phone number cannot exceed 15 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            departmentPhoneInput.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function DepartmentNameExists(nameValue As String, excludedId As Integer) As Boolean
        Const sql As String =
            "SELECT COUNT(*) FROM dbo.DEPARTMENT " &
            "WHERE RTRIM(DEPARTMENTNAME) = @DepartmentName AND DEPARTMENTID <> @ExcludedId;"

        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(sql, connection)
                command.Parameters.Add("@DepartmentName", SqlDbType.Char, 50).Value = nameValue.Trim()
                command.Parameters.Add("@ExcludedId", SqlDbType.Int).Value = excludedId
                connection.Open()
                Return Convert.ToInt32(command.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Private Sub CreateDepartment(sender As Object, e As EventArgs)
        If Not ValidateDepartmentInput() Then Return

        Try
            If DepartmentNameExists(departmentNameInput.Text, 0) Then
                MessageBox.Show("A department with this name already exists.",
                                "Duplicate Department", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                departmentNameInput.Focus()
                Return
            End If

            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Using transaction As SqlTransaction = connection.BeginTransaction(IsolationLevel.Serializable)
                    Const nextIdSql As String =
                        "SELECT ISNULL(MAX(DEPARTMENTID), 0) + 1 " &
                        "FROM dbo.DEPARTMENT WITH (UPDLOCK, HOLDLOCK);"
                    Dim nextId As Integer
                    Using idCommand As New SqlCommand(nextIdSql, connection, transaction)
                        nextId = Convert.ToInt32(idCommand.ExecuteScalar())
                    End Using

                    Const insertSql As String =
                        "INSERT INTO dbo.DEPARTMENT " &
                        "(DEPARTMENTID, HOSPITALID, DEPARTMENTNAME, LOCATION, PHONE) " &
                        "VALUES (@DepartmentId, NULL, @DepartmentName, @Location, @Phone);"
                    Using insertCommand As New SqlCommand(insertSql, connection, transaction)
                        insertCommand.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = nextId
                        AddDepartmentParameters(insertCommand)
                        insertCommand.ExecuteNonQuery()
                    End Using

                    transaction.Commit()
                    MessageBox.Show("Department created successfully." & Environment.NewLine &
                                    "Department ID: " & nextId.ToString(),
                                    "Department Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using

            ClearDepartmentFields()
            LoadDepartments(departmentSearchInput.Text.Trim())
        Catch ex As SqlException
            MessageBox.Show("Unable to create the department." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateDepartment(sender As Object, e As EventArgs)
        If selectedDepartmentId = 0 Then
            MessageBox.Show("Select a department from the table before updating.",
                            "No Department Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateDepartmentInput() Then Return

        Try
            If DepartmentNameExists(departmentNameInput.Text, selectedDepartmentId) Then
                MessageBox.Show("A department with this name already exists.",
                                "Duplicate Department", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                departmentNameInput.Focus()
                Return
            End If

            Const sql As String =
                "UPDATE dbo.DEPARTMENT SET DEPARTMENTNAME = @DepartmentName, " &
                "LOCATION = @Location, PHONE = @Phone WHERE DEPARTMENTID = @DepartmentId;"

            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddDepartmentParameters(command)
                    command.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = selectedDepartmentId
                    connection.Open()

                    If command.ExecuteNonQuery() = 0 Then
                        MessageBox.Show("The selected department no longer exists.",
                                        "Record Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        LoadDepartments(departmentSearchInput.Text.Trim())
                        Return
                    End If
                End Using
            End Using

            MessageBox.Show("Department updated successfully.",
                            "Department Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearDepartmentFields()
            LoadDepartments(departmentSearchInput.Text.Trim())
        Catch ex As SqlException
            MessageBox.Show("Unable to update the department." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddDepartmentParameters(command As SqlCommand)
        command.Parameters.Add("@DepartmentName", SqlDbType.Char, 50).Value = departmentNameInput.Text.Trim()
        command.Parameters.Add("@Location", SqlDbType.Char, 100).Value = DbValue(departmentLocationInput.Text)
        command.Parameters.Add("@Phone", SqlDbType.Char, 15).Value = DbValue(departmentPhoneInput.Text)
    End Sub

    Private Function DbValue(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then Return DBNull.Value
        Return value.Trim()
    End Function

    Private Sub LoadDepartments(Optional searchText As String = "")
        Const sql As String =
            "SELECT DEPARTMENTID AS [Department ID], RTRIM(DEPARTMENTNAME) AS [Department Name], " &
            "RTRIM(LOCATION) AS [Location], RTRIM(PHONE) AS [Phone] " &
            "FROM dbo.DEPARTMENT " &
            "WHERE @Search = '' OR CONVERT(varchar(20), DEPARTMENTID) LIKE @Pattern " &
            "OR RTRIM(DEPARTMENTNAME) LIKE @Pattern OR RTRIM(LOCATION) LIKE @Pattern " &
            "OR RTRIM(PHONE) LIKE @Pattern ORDER BY DEPARTMENTID DESC;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                    adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    departmentGridView.DataSource = table
                End Using
            End Using
            departmentGridView.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Unable to load departments." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DepartmentSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = departmentGridView.Rows(e.RowIndex)
        selectedDepartmentId = Convert.ToInt32(row.Cells("Department ID").Value)
        departmentNameInput.Text = CellText(row, "Department Name")
        departmentLocationInput.Text = CellText(row, "Location")
        departmentPhoneInput.Text = CellText(row, "Phone")
        departmentStatusLabel.Text = "Selected department ID: " & selectedDepartmentId.ToString()
        departmentUpdateButton.Focus()
    End Sub

    Private Function CellText(row As DataGridViewRow, columnName As String) As String
        Dim value As Object = row.Cells(columnName).Value
        If value Is Nothing OrElse value Is DBNull.Value Then Return ""
        Return value.ToString().Trim()
    End Function

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadDepartments(departmentSearchInput.Text.Trim())
    End Sub

    Private Sub RefreshDepartments(sender As Object, e As EventArgs)
        departmentSearchInput.Clear()
        LoadDepartments()
        departmentStatusLabel.Text = "Department records refreshed."
    End Sub

    Private Sub ClearDepartmentForm(sender As Object, e As EventArgs)
        ClearDepartmentFields()
    End Sub

    Private Sub ClearDepartmentFields()
        selectedDepartmentId = 0
        departmentNameInput.Clear()
        departmentLocationInput.Clear()
        departmentPhoneInput.Clear()
        If departmentGridView IsNot Nothing Then departmentGridView.ClearSelection()
        departmentStatusLabel.Text = "Ready to create a new department."
        departmentNameInput.Focus()
    End Sub

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Close()
    End Sub

End Class
