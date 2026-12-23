Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Net.Mail
Imports System.Windows.Forms

Public Class DoctorForm

    Private ReadOnly connectionString As String =
        ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString

    Private selectedDoctorId As Integer = 0

    Private doctorFirstName As TextBox
    Private doctorLastName As TextBox
    Private doctorSpecialty As TextBox
    Private doctorDepartment As ComboBox
    Private doctorPhone As TextBox
    Private doctorEmail As TextBox
    Private doctorHireDate As DateTimePicker
    Private doctorSearch As TextBox
    Private doctorGrid As DataGridView
    Private doctorStatus As Label
    Private doctorUpdateButton As Button

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadDepartments()
        LoadDoctors()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()

        Text = "CarePoint - Doctor Management"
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
            .Text = "DOCTOR MANAGEMENT",
            .Location = New Point(38, 22),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White
        }

        Dim subtitleLabel As New Label With {
            .Text = "Create and maintain medical staff records",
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
            .Text = "Doctor Details",
            .Location = New Point(24, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        doctorFirstName = CreateTextBox(detailsPanel, "First name *", 24, 66, 172)
        doctorLastName = CreateTextBox(detailsPanel, "Last name *", 210, 66, 172)
        doctorSpecialty = CreateTextBox(detailsPanel, "Specialty *", 24, 132, 358)

        doctorDepartment = CreateComboBox(detailsPanel, "Department *", 24, 198, 358)
        doctorPhone = CreateTextBox(detailsPanel, "Phone", 24, 264, 172)
        doctorEmail = CreateTextBox(detailsPanel, "Email", 210, 264, 172)

        AddFieldLabel(detailsPanel, "Hire date", 24, 330)
        doctorHireDate = New DateTimePicker With {
            .Location = New Point(24, 351),
            .Size = New Size(358, 27),
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd MMM yyyy",
            .ShowCheckBox = True,
            .Checked = False,
            .MaxDate = Date.Today
        }
        detailsPanel.Controls.Add(doctorHireDate)

        Dim createButton As Button = CreateActionButton("CREATE DOCTOR", 24, 414, 172, Color.FromArgb(0, 120, 212))
        doctorUpdateButton = CreateActionButton("UPDATE", 210, 414, 172, Color.FromArgb(15, 143, 126))
        Dim clearButton As Button = CreateActionButton("CLEAR", 24, 464, 358, Color.FromArgb(75, 94, 117))
        AddHandler createButton.Click, AddressOf CreateDoctor
        AddHandler doctorUpdateButton.Click, AddressOf UpdateDoctor
        AddHandler clearButton.Click, AddressOf ClearDoctorForm
        detailsPanel.Controls.Add(createButton)
        detailsPanel.Controls.Add(doctorUpdateButton)
        detailsPanel.Controls.Add(clearButton)

        doctorStatus = New Label With {
            .Text = "Ready to create a new doctor record.",
            .Location = New Point(24, 516),
            .Size = New Size(358, 24),
            .ForeColor = Color.FromArgb(90, 101, 116),
            .Font = New Font("Segoe UI", 8.5F)
        }
        detailsPanel.Controls.Add(doctorStatus)
        Controls.Add(detailsPanel)

        Dim listPanel As New Panel With {
            .Location = New Point(462, 117),
            .Size = New Size(718, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }

        listPanel.Controls.Add(New Label With {
            .Text = "Medical Staff",
            .Location = New Point(22, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        doctorSearch = New TextBox With {
            .Location = New Point(22, 63),
            .Size = New Size(520, 28),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .BorderStyle = BorderStyle.FixedSingle
        }
        AddHandler doctorSearch.TextChanged, AddressOf SearchChanged
        listPanel.Controls.Add(doctorSearch)

        Dim refreshButton As Button = CreateActionButton("REFRESH", 560, 60, 132, Color.FromArgb(0, 120, 212))
        refreshButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler refreshButton.Click, AddressOf RefreshDoctors
        listPanel.Controls.Add(refreshButton)

        listPanel.Controls.Add(New Label With {
            .Text = "Search by name, specialty, department, phone, email or doctor ID",
            .Location = New Point(22, 94),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(110, 120, 132),
            .Font = New Font("Segoe UI", 8.5F)
        })

        doctorGrid = New DataGridView With {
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
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            .RowTemplate = New DataGridViewRow With {.Height = 32},
            .EnableHeadersVisualStyles = False
        }
        doctorGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55)
        doctorGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        doctorGrid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        doctorGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 41, 55)
        doctorGrid.ColumnHeadersHeight = 38
        doctorGrid.DefaultCellStyle.BackColor = Color.White
        doctorGrid.DefaultCellStyle.ForeColor = Color.FromArgb(35, 43, 54)
        doctorGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        doctorGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        doctorGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        doctorGrid.GridColor = Color.FromArgb(224, 229, 235)
        AddHandler doctorGrid.CellClick, AddressOf DoctorSelected
        listPanel.Controls.Add(doctorGrid)

        listPanel.Controls.Add(New Label With {
            .Text = "Select a row to view or update a doctor record.",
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

                    doctorDepartment.DataSource = table
                    doctorDepartment.DisplayMember = "DepartmentName"
                    doctorDepartment.ValueMember = "DEPARTMENTID"
                    doctorDepartment.SelectedIndex = 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load departments." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateDoctorInput() As Boolean
        If String.IsNullOrWhiteSpace(doctorFirstName.Text) Then
            MessageBox.Show("First name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            doctorFirstName.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(doctorLastName.Text) Then
            MessageBox.Show("Last name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            doctorLastName.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(doctorSpecialty.Text) Then
            MessageBox.Show("Specialty is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            doctorSpecialty.Focus()
            Return False
        End If

        If doctorDepartment.SelectedValue Is Nothing OrElse Convert.ToInt32(doctorDepartment.SelectedValue) = 0 Then
            MessageBox.Show("Please select a department.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            doctorDepartment.Focus()
            Return False
        End If

        If doctorFirstName.Text.Trim().Length > 30 OrElse doctorLastName.Text.Trim().Length > 30 Then
            MessageBox.Show("First and last names cannot exceed 30 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If doctorSpecialty.Text.Trim().Length > 50 Then
            MessageBox.Show("Specialty cannot exceed 50 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            doctorSpecialty.Focus()
            Return False
        End If

        If doctorPhone.Text.Trim().Length > 15 Then
            MessageBox.Show("Phone number cannot exceed 15 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            doctorPhone.Focus()
            Return False
        End If

        If doctorEmail.Text.Trim().Length > 50 Then
            MessageBox.Show("Email cannot exceed 50 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            doctorEmail.Focus()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(doctorEmail.Text) AndAlso Not IsValidEmail(doctorEmail.Text.Trim()) Then
            MessageBox.Show("Enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            doctorEmail.Focus()
            Return False
        End If

        If doctorHireDate.Checked AndAlso doctorHireDate.Value.Date > Date.Today Then
            MessageBox.Show("Hire date cannot be in the future.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    Private Function IsValidEmail(emailAddress As String) As Boolean
        Try
            Dim address As New MailAddress(emailAddress)
            Return address.Address = emailAddress
        Catch
            Return False
        End Try
    End Function

    Private Sub CreateDoctor(sender As Object, e As EventArgs)
        If Not ValidateDoctorInput() Then Return

        Const sql As String =
            "INSERT INTO dbo.DOCTOR " &
            "(DEPARTMENTID, FIRSTNAME, LASTNAME, SPECIALTY, PHONE, EMAIL, HIREDATE) " &
            "VALUES (@DepartmentId, @FirstName, @LastName, @Specialty, @Phone, @Email, @HireDate); " &
            "SELECT CAST(SCOPE_IDENTITY() AS int);"

        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddDoctorParameters(command)
                    connection.Open()
                    Dim newId As Integer = CInt(command.ExecuteScalar())
                    MessageBox.Show("Doctor record created successfully." & Environment.NewLine &
                                    "Doctor ID: " & newId.ToString(),
                                    "Doctor Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using

            ClearDoctorFields()
            LoadDoctors(doctorSearch.Text.Trim())
        Catch ex As SqlException
            MessageBox.Show("Unable to create the doctor record." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateDoctor(sender As Object, e As EventArgs)
        If selectedDoctorId = 0 Then
            MessageBox.Show("Select a doctor from the table before updating.",
                            "No Doctor Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateDoctorInput() Then Return

        Const sql As String =
            "UPDATE dbo.DOCTOR SET DEPARTMENTID = @DepartmentId, FIRSTNAME = @FirstName, " &
            "LASTNAME = @LastName, SPECIALTY = @Specialty, PHONE = @Phone, " &
            "EMAIL = @Email, HIREDATE = @HireDate WHERE DOCTORID = @DoctorId;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddDoctorParameters(command)
                    command.Parameters.Add("@DoctorId", SqlDbType.Int).Value = selectedDoctorId
                    connection.Open()

                    If command.ExecuteNonQuery() = 0 Then
                        MessageBox.Show("The selected doctor record no longer exists.",
                                        "Record Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        LoadDoctors(doctorSearch.Text.Trim())
                        Return
                    End If
                End Using
            End Using

            MessageBox.Show("Doctor record updated successfully.",
                            "Doctor Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearDoctorFields()
            LoadDoctors(doctorSearch.Text.Trim())
        Catch ex As SqlException
            MessageBox.Show("Unable to update the doctor record." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddDoctorParameters(command As SqlCommand)
        command.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = Convert.ToInt32(doctorDepartment.SelectedValue)
        command.Parameters.Add("@FirstName", SqlDbType.Char, 30).Value = doctorFirstName.Text.Trim()
        command.Parameters.Add("@LastName", SqlDbType.Char, 30).Value = doctorLastName.Text.Trim()
        command.Parameters.Add("@Specialty", SqlDbType.Char, 50).Value = doctorSpecialty.Text.Trim()
        command.Parameters.Add("@Phone", SqlDbType.Char, 15).Value = DbValue(doctorPhone.Text)
        command.Parameters.Add("@Email", SqlDbType.Char, 50).Value = DbValue(doctorEmail.Text)
        command.Parameters.Add("@HireDate", SqlDbType.DateTime).Value =
            If(doctorHireDate.Checked, CType(doctorHireDate.Value.Date, Object), DBNull.Value)
    End Sub

    Private Function DbValue(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then Return DBNull.Value
        Return value.Trim()
    End Function

    Private Sub LoadDoctors(Optional searchText As String = "")
        Const sql As String =
            "SELECT d.DOCTORID AS [Doctor ID], RTRIM(d.FIRSTNAME) AS [First Name], " &
            "RTRIM(d.LASTNAME) AS [Last Name], RTRIM(d.SPECIALTY) AS [Specialty], " &
            "d.DEPARTMENTID AS [Department ID], RTRIM(dep.DEPARTMENTNAME) AS [Department], " &
            "RTRIM(d.PHONE) AS [Phone], RTRIM(d.EMAIL) AS [Email], d.HIREDATE AS [Hire Date] " &
            "FROM dbo.DOCTOR d LEFT JOIN dbo.DEPARTMENT dep ON d.DEPARTMENTID = dep.DEPARTMENTID " &
            "WHERE @Search = '' OR CONVERT(varchar(20), d.DOCTORID) LIKE @Pattern " &
            "OR RTRIM(d.FIRSTNAME) LIKE @Pattern OR RTRIM(d.LASTNAME) LIKE @Pattern " &
            "OR (RTRIM(d.FIRSTNAME) + ' ' + RTRIM(d.LASTNAME)) LIKE @Pattern " &
            "OR RTRIM(d.SPECIALTY) LIKE @Pattern OR RTRIM(dep.DEPARTMENTNAME) LIKE @Pattern " &
            "OR RTRIM(d.PHONE) LIKE @Pattern OR RTRIM(d.EMAIL) LIKE @Pattern " &
            "ORDER BY d.DOCTORID DESC;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                    adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    doctorGrid.DataSource = table
                End Using
            End Using

            If doctorGrid.Columns.Contains("Department ID") Then
                doctorGrid.Columns("Department ID").Visible = False
            End If
            If doctorGrid.Columns.Contains("Hire Date") Then
                doctorGrid.Columns("Hire Date").DefaultCellStyle.Format = "dd MMM yyyy"
            End If
            doctorGrid.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Unable to load doctor records." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DoctorSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = doctorGrid.Rows(e.RowIndex)
        selectedDoctorId = Convert.ToInt32(row.Cells("Doctor ID").Value)
        doctorFirstName.Text = CellText(row, "First Name")
        doctorLastName.Text = CellText(row, "Last Name")
        doctorSpecialty.Text = CellText(row, "Specialty")
        doctorPhone.Text = CellText(row, "Phone")
        doctorEmail.Text = CellText(row, "Email")

        If row.Cells("Department ID").Value IsNot DBNull.Value AndAlso row.Cells("Department ID").Value IsNot Nothing Then
            doctorDepartment.SelectedValue = Convert.ToInt32(row.Cells("Department ID").Value)
        Else
            doctorDepartment.SelectedIndex = 0
        End If

        If row.Cells("Hire Date").Value IsNot DBNull.Value AndAlso row.Cells("Hire Date").Value IsNot Nothing Then
            doctorHireDate.Value = Convert.ToDateTime(row.Cells("Hire Date").Value)
            doctorHireDate.Checked = True
        Else
            doctorHireDate.Checked = False
        End If

        doctorStatus.Text = "Selected doctor ID: " & selectedDoctorId.ToString()
        doctorUpdateButton.Focus()
    End Sub

    Private Function CellText(row As DataGridViewRow, columnName As String) As String
        Dim value As Object = row.Cells(columnName).Value
        If value Is Nothing OrElse value Is DBNull.Value Then Return ""
        Return value.ToString().Trim()
    End Function

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadDoctors(doctorSearch.Text.Trim())
    End Sub

    Private Sub RefreshDoctors(sender As Object, e As EventArgs)
        doctorSearch.Clear()
        LoadDepartments()
        LoadDoctors()
        doctorStatus.Text = "Doctor records refreshed."
    End Sub

    Private Sub ClearDoctorForm(sender As Object, e As EventArgs)
        ClearDoctorFields()
    End Sub

    Private Sub ClearDoctorFields()
        selectedDoctorId = 0
        doctorFirstName.Clear()
        doctorLastName.Clear()
        doctorSpecialty.Clear()
        doctorDepartment.SelectedIndex = 0
        doctorPhone.Clear()
        doctorEmail.Clear()
        doctorHireDate.Checked = False
        If doctorGrid IsNot Nothing Then doctorGrid.ClearSelection()
        doctorStatus.Text = "Ready to create a new doctor record."
        doctorFirstName.Focus()
    End Sub

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Close()
    End Sub

End Class
