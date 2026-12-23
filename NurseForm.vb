Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class NurseForm

    Private ReadOnly connectionString As String =
        ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString

    Private selectedNurseId As Integer = 0

    Private nurseFirstName As TextBox
    Private nurseLastName As TextBox
    Private nurseDepartment As ComboBox
    Private nursePhone As TextBox
    Private nurseSearch As TextBox
    Private nurseGrid As DataGridView
    Private nurseStatus As Label
    Private nurseUpdateButton As Button

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadDepartments()
        LoadNurses()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()

        Text = "CarePoint - Nurse Management"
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
            .Text = "NURSE MANAGEMENT",
            .Location = New Point(38, 22),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White
        }

        Dim subtitleLabel As New Label With {
            .Text = "Create and maintain nursing staff records",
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
            .Text = "Nurse Details",
            .Location = New Point(24, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        nurseFirstName = CreateTextBox(detailsPanel, "First name *", 24, 78, 172)
        nurseLastName = CreateTextBox(detailsPanel, "Last name *", 210, 78, 172)
        nurseDepartment = CreateComboBox(detailsPanel, "Department *", 24, 158, 358)
        nursePhone = CreateTextBox(detailsPanel, "Phone", 24, 238, 358)

        Dim createButton As Button = CreateActionButton("CREATE NURSE", 24, 332, 172, Color.FromArgb(0, 120, 212))
        nurseUpdateButton = CreateActionButton("UPDATE", 210, 332, 172, Color.FromArgb(15, 143, 126))
        Dim clearButton As Button = CreateActionButton("CLEAR", 24, 382, 358, Color.FromArgb(75, 94, 117))
        AddHandler createButton.Click, AddressOf CreateNurse
        AddHandler nurseUpdateButton.Click, AddressOf UpdateNurse
        AddHandler clearButton.Click, AddressOf ClearNurseForm
        detailsPanel.Controls.Add(createButton)
        detailsPanel.Controls.Add(nurseUpdateButton)
        detailsPanel.Controls.Add(clearButton)

        nurseStatus = New Label With {
            .Text = "Ready to create a new nurse record.",
            .Location = New Point(24, 438),
            .Size = New Size(358, 24),
            .ForeColor = Color.FromArgb(90, 101, 116),
            .Font = New Font("Segoe UI", 8.5F)
        }
        detailsPanel.Controls.Add(nurseStatus)
        Controls.Add(detailsPanel)

        Dim listPanel As New Panel With {
            .Location = New Point(462, 117),
            .Size = New Size(718, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }

        listPanel.Controls.Add(New Label With {
            .Text = "Nursing Staff",
            .Location = New Point(22, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        nurseSearch = New TextBox With {
            .Location = New Point(22, 63),
            .Size = New Size(520, 28),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .BorderStyle = BorderStyle.FixedSingle
        }
        AddHandler nurseSearch.TextChanged, AddressOf SearchChanged
        listPanel.Controls.Add(nurseSearch)

        Dim refreshButton As Button = CreateActionButton("REFRESH", 560, 60, 132, Color.FromArgb(0, 120, 212))
        refreshButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler refreshButton.Click, AddressOf RefreshNurses
        listPanel.Controls.Add(refreshButton)

        listPanel.Controls.Add(New Label With {
            .Text = "Search by name, department, phone or nurse ID",
            .Location = New Point(22, 94),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(110, 120, 132),
            .Font = New Font("Segoe UI", 8.5F)
        })

        nurseGrid = New DataGridView With {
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
        nurseGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55)
        nurseGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        nurseGrid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        nurseGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 41, 55)
        nurseGrid.ColumnHeadersHeight = 38
        nurseGrid.DefaultCellStyle.BackColor = Color.White
        nurseGrid.DefaultCellStyle.ForeColor = Color.FromArgb(35, 43, 54)
        nurseGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        nurseGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        nurseGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        nurseGrid.GridColor = Color.FromArgb(224, 229, 235)
        AddHandler nurseGrid.CellClick, AddressOf NurseSelected
        listPanel.Controls.Add(nurseGrid)

        listPanel.Controls.Add(New Label With {
            .Text = "Select a row to view or update a nurse record.",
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

    Private Function CreateComboBox(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As ComboBox
        AddFieldLabel(parent, labelText, x, y)
        Dim combo As New ComboBox With {
            .Location = New Point(x, y + 21),
            .Size = New Size(width, 28),
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        parent.Controls.Add(combo)
        Return combo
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

    Private Sub LoadDepartments()
        Const sql As String =
            "SELECT DEPARTMENTID, RTRIM(DEPARTMENTNAME) AS DepartmentName " &
            "FROM dbo.DEPARTMENT ORDER BY DEPARTMENTNAME;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    Dim table As New DataTable()
                    adapter.Fill(table)

                    Dim blankRow As DataRow = table.NewRow()
                    blankRow("DEPARTMENTID") = 0
                    blankRow("DepartmentName") = "-- Select department --"
                    table.Rows.InsertAt(blankRow, 0)

                    nurseDepartment.DataSource = table
                    nurseDepartment.DisplayMember = "DepartmentName"
                    nurseDepartment.ValueMember = "DEPARTMENTID"
                    nurseDepartment.SelectedIndex = 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load departments." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateNurseInput() As Boolean
        If String.IsNullOrWhiteSpace(nurseFirstName.Text) Then
            MessageBox.Show("First name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nurseFirstName.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(nurseLastName.Text) Then
            MessageBox.Show("Last name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nurseLastName.Focus()
            Return False
        End If

        If nurseDepartment.SelectedValue Is Nothing OrElse Convert.ToInt32(nurseDepartment.SelectedValue) = 0 Then
            MessageBox.Show("Please select a department.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nurseDepartment.Focus()
            Return False
        End If

        If nurseFirstName.Text.Trim().Length > 30 OrElse nurseLastName.Text.Trim().Length > 30 Then
            MessageBox.Show("First and last names cannot exceed 30 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If nursePhone.Text.Trim().Length > 15 Then
            MessageBox.Show("Phone number cannot exceed 15 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nursePhone.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub CreateNurse(sender As Object, e As EventArgs)
        If Not ValidateNurseInput() Then Return

        Const sql As String =
            "INSERT INTO dbo.NURSE (DEPARTMENTID, FIRSTNAME, LASTNAME, PHONE) " &
            "VALUES (@DepartmentId, @FirstName, @LastName, @Phone); " &
            "SELECT CAST(SCOPE_IDENTITY() AS int);"

        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddNurseParameters(command)
                    connection.Open()
                    Dim newId As Integer = CInt(command.ExecuteScalar())
                    MessageBox.Show("Nurse record created successfully." & Environment.NewLine &
                                    "Nurse ID: " & newId.ToString(),
                                    "Nurse Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using

            ClearNurseFields()
            LoadNurses(nurseSearch.Text.Trim())
        Catch ex As SqlException
            MessageBox.Show("Unable to create the nurse record." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateNurse(sender As Object, e As EventArgs)
        If selectedNurseId = 0 Then
            MessageBox.Show("Select a nurse from the table before updating.",
                            "No Nurse Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateNurseInput() Then Return

        Const sql As String =
            "UPDATE dbo.NURSE SET DEPARTMENTID = @DepartmentId, FIRSTNAME = @FirstName, " &
            "LASTNAME = @LastName, PHONE = @Phone WHERE NURSEID = @NurseId;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddNurseParameters(command)
                    command.Parameters.Add("@NurseId", SqlDbType.Int).Value = selectedNurseId
                    connection.Open()

                    If command.ExecuteNonQuery() = 0 Then
                        MessageBox.Show("The selected nurse record no longer exists.",
                                        "Record Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        LoadNurses(nurseSearch.Text.Trim())
                        Return
                    End If
                End Using
            End Using

            MessageBox.Show("Nurse record updated successfully.",
                            "Nurse Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearNurseFields()
            LoadNurses(nurseSearch.Text.Trim())
        Catch ex As SqlException
            MessageBox.Show("Unable to update the nurse record." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddNurseParameters(command As SqlCommand)
        command.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = Convert.ToInt32(nurseDepartment.SelectedValue)
        command.Parameters.Add("@FirstName", SqlDbType.Char, 30).Value = nurseFirstName.Text.Trim()
        command.Parameters.Add("@LastName", SqlDbType.Char, 30).Value = nurseLastName.Text.Trim()
        command.Parameters.Add("@Phone", SqlDbType.Char, 15).Value =
            If(String.IsNullOrWhiteSpace(nursePhone.Text), CType(DBNull.Value, Object), nursePhone.Text.Trim())
    End Sub

    Private Sub LoadNurses(Optional searchText As String = "")
        Const sql As String =
            "SELECT n.NURSEID AS [Nurse ID], RTRIM(n.FIRSTNAME) AS [First Name], " &
            "RTRIM(n.LASTNAME) AS [Last Name], n.DEPARTMENTID AS [Department ID], " &
            "RTRIM(dep.DEPARTMENTNAME) AS [Department], RTRIM(n.PHONE) AS [Phone] " &
            "FROM dbo.NURSE n LEFT JOIN dbo.DEPARTMENT dep ON n.DEPARTMENTID = dep.DEPARTMENTID " &
            "WHERE @Search = '' OR CONVERT(varchar(20), n.NURSEID) LIKE @Pattern " &
            "OR RTRIM(n.FIRSTNAME) LIKE @Pattern OR RTRIM(n.LASTNAME) LIKE @Pattern " &
            "OR (RTRIM(n.FIRSTNAME) + ' ' + RTRIM(n.LASTNAME)) LIKE @Pattern " &
            "OR RTRIM(dep.DEPARTMENTNAME) LIKE @Pattern OR RTRIM(n.PHONE) LIKE @Pattern " &
            "ORDER BY n.NURSEID DESC;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                    adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    nurseGrid.DataSource = table
                End Using
            End Using

            If nurseGrid.Columns.Contains("Department ID") Then
                nurseGrid.Columns("Department ID").Visible = False
            End If
            nurseGrid.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Unable to load nurse records." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub NurseSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = nurseGrid.Rows(e.RowIndex)
        selectedNurseId = Convert.ToInt32(row.Cells("Nurse ID").Value)
        nurseFirstName.Text = CellText(row, "First Name")
        nurseLastName.Text = CellText(row, "Last Name")
        nursePhone.Text = CellText(row, "Phone")

        If row.Cells("Department ID").Value IsNot DBNull.Value AndAlso row.Cells("Department ID").Value IsNot Nothing Then
            nurseDepartment.SelectedValue = Convert.ToInt32(row.Cells("Department ID").Value)
        Else
            nurseDepartment.SelectedIndex = 0
        End If

        nurseStatus.Text = "Selected nurse ID: " & selectedNurseId.ToString()
        nurseUpdateButton.Focus()
    End Sub

    Private Function CellText(row As DataGridViewRow, columnName As String) As String
        Dim value As Object = row.Cells(columnName).Value
        If value Is Nothing OrElse value Is DBNull.Value Then Return ""
        Return value.ToString().Trim()
    End Function

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadNurses(nurseSearch.Text.Trim())
    End Sub

    Private Sub RefreshNurses(sender As Object, e As EventArgs)
        nurseSearch.Clear()
        LoadDepartments()
        LoadNurses()
        nurseStatus.Text = "Nurse records refreshed."
    End Sub

    Private Sub ClearNurseForm(sender As Object, e As EventArgs)
        ClearNurseFields()
    End Sub

    Private Sub ClearNurseFields()
        selectedNurseId = 0
        nurseFirstName.Clear()
        nurseLastName.Clear()
        nurseDepartment.SelectedIndex = 0
        nursePhone.Clear()
        If nurseGrid IsNot Nothing Then nurseGrid.ClearSelection()
        nurseStatus.Text = "Ready to create a new nurse record."
        nurseFirstName.Focus()
    End Sub

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Close()
    End Sub

End Class
