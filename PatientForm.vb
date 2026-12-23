Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class PatientForm

    Public Property ReturnForm As Form

    Private ReadOnly connectionString As String =
        ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString

    Private selectedPatientId As Integer = 0

    Private inputFirstName As TextBox
    Private inputLastName As TextBox
    Private inputGender As ComboBox
    Private inputDateOfBirth As DateTimePicker
    Private inputPhone As TextBox
    Private inputAddress As TextBox
    Private inputBloodType As ComboBox
    Private inputEmergencyContact As TextBox
    Private inputSearch As TextBox
    Private gridPatients As DataGridView
    Private statusLabel As Label
    Private updateButton As Button

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadPatients()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()

        Text = "CarePoint - Patient Management"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1220, 760)
        MinimumSize = New Size(1100, 700)
        BackColor = Color.FromArgb(242, 245, 248)
        Font = New Font("Segoe UI", 9.0F)

        Dim header As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 92,
            .BackColor = Color.FromArgb(23, 29, 38)
        }

        Dim lblTitle As New Label With {
            .Text = "PATIENT MANAGEMENT",
            .Location = New Point(38, 22),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White
        }

        Dim lblSubtitle As New Label With {
            .Text = "Create and maintain patient records",
            .Location = New Point(41, 58),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = Color.FromArgb(170, 180, 192)
        }

        Dim btnBack As New Button With {
            .Text = "BACK TO DASHBOARD",
            .Size = New Size(172, 40),
            .Location = New Point(995, 26),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.FromArgb(23, 29, 38),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        btnBack.FlatAppearance.BorderColor = Color.FromArgb(80, 91, 105)
        AddHandler btnBack.Click, AddressOf BackToDashboard

        header.Controls.Add(lblTitle)
        header.Controls.Add(lblSubtitle)
        header.Controls.Add(btnBack)
        Controls.Add(header)

        AddHandler header.Resize,
            Sub(resizeSender As Object, resizeEvent As EventArgs)
                btnBack.Left = header.ClientSize.Width - btnBack.Width - 35
            End Sub
        btnBack.Left = header.ClientSize.Width - btnBack.Width - 35

        Dim detailsPanel As New Panel With {
            .Location = New Point(30, 117),
            .Size = New Size(410, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }

        Dim lblDetails As New Label With {
            .Text = "Patient Details",
            .Location = New Point(24, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        }
        detailsPanel.Controls.Add(lblDetails)

        inputFirstName = CreateTextBox(detailsPanel, "First name *", 24, 66, 172)
        inputLastName = CreateTextBox(detailsPanel, "Last name *", 210, 66, 172)

        inputGender = CreateComboBox(detailsPanel, "Gender", 24, 132, 172)
        inputGender.Items.AddRange(New Object() {"", "Male", "Female"})

        inputDateOfBirth = New DateTimePicker With {
            .Location = New Point(210, 153),
            .Size = New Size(172, 27),
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd MMM yyyy",
            .ShowCheckBox = True,
            .Checked = False,
            .MaxDate = Date.Today
        }
        AddFieldLabel(detailsPanel, "Date of birth", 210, 132)
        detailsPanel.Controls.Add(inputDateOfBirth)

        inputPhone = CreateTextBox(detailsPanel, "Phone", 24, 198, 172)
        inputEmergencyContact = CreateTextBox(detailsPanel, "Emergency contact", 210, 198, 172)

        inputBloodType = CreateComboBox(detailsPanel, "Blood type", 24, 264, 172)
        inputBloodType.Items.AddRange(New Object() {"", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"})

        AddFieldLabel(detailsPanel, "Address", 24, 330)
        inputAddress = New TextBox With {
            .Location = New Point(24, 351),
            .Size = New Size(358, 62),
            .Multiline = True,
            .MaxLength = 100,
            .ScrollBars = ScrollBars.Vertical,
            .BorderStyle = BorderStyle.FixedSingle
        }
        detailsPanel.Controls.Add(inputAddress)

        Dim btnAdd As Button = CreateActionButton("CREATE PATIENT", 24, 438, 172, Color.FromArgb(0, 120, 212))
        updateButton = CreateActionButton("UPDATE", 210, 438, 172, Color.FromArgb(15, 143, 126))
        Dim btnClear As Button = CreateActionButton("CLEAR", 24, 488, 358, Color.FromArgb(75, 94, 117))
        AddHandler btnAdd.Click, AddressOf CreatePatient
        AddHandler updateButton.Click, AddressOf UpdatePatient
        AddHandler btnClear.Click, AddressOf ClearForm
        detailsPanel.Controls.Add(btnAdd)
        detailsPanel.Controls.Add(updateButton)
        detailsPanel.Controls.Add(btnClear)

        statusLabel = New Label With {
            .Text = "Ready to create a new patient record.",
            .Location = New Point(24, 536),
            .Size = New Size(358, 22),
            .ForeColor = Color.FromArgb(90, 101, 116),
            .Font = New Font("Segoe UI", 8.5F)
        }
        detailsPanel.Controls.Add(statusLabel)
        Controls.Add(detailsPanel)

        Dim listPanel As New Panel With {
            .Location = New Point(462, 117),
            .Size = New Size(718, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }

        Dim lblList As New Label With {
            .Text = "Patient Records",
            .Location = New Point(22, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        }
        listPanel.Controls.Add(lblList)

        inputSearch = New TextBox With {
            .Location = New Point(22, 63),
            .Size = New Size(520, 28),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .BorderStyle = BorderStyle.FixedSingle
        }
        AddHandler inputSearch.TextChanged, AddressOf SearchChanged
        listPanel.Controls.Add(inputSearch)

        Dim btnRefresh As Button = CreateActionButton("REFRESH", 560, 60, 132, Color.FromArgb(0, 120, 212))
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler btnRefresh.Click, AddressOf RefreshPatients
        listPanel.Controls.Add(btnRefresh)

        Dim lblSearchHint As New Label With {
            .Text = "Search by name, phone, blood type or patient ID",
            .Location = New Point(22, 94),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(110, 120, 132),
            .Font = New Font("Segoe UI", 8.5F)
        }
        listPanel.Controls.Add(lblSearchHint)

        gridPatients = New DataGridView With {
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
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
            .RowTemplate = New DataGridViewRow With {.Height = 32},
            .EnableHeadersVisualStyles = False
        }
        gridPatients.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55)
        gridPatients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        gridPatients.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        gridPatients.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 41, 55)
        gridPatients.ColumnHeadersHeight = 38
        gridPatients.DefaultCellStyle.BackColor = Color.White
        gridPatients.DefaultCellStyle.ForeColor = Color.FromArgb(35, 43, 54)
        gridPatients.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        gridPatients.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        gridPatients.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        gridPatients.GridColor = Color.FromArgb(224, 229, 235)
        AddHandler gridPatients.CellClick, AddressOf PatientSelected
        listPanel.Controls.Add(gridPatients)

        Dim lblInstruction As New Label With {
            .Text = "Select a row to view or update a patient record.",
            .Location = New Point(22, 535),
            .AutoSize = True,
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left,
            .ForeColor = Color.FromArgb(90, 101, 116),
            .Font = New Font("Segoe UI", 8.5F)
        }
        listPanel.Controls.Add(lblInstruction)
        Controls.Add(listPanel)

        AcceptButton = Nothing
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

    Private Function ValidatePatientInput() As Boolean
        If String.IsNullOrWhiteSpace(inputFirstName.Text) Then
            MessageBox.Show("First name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            inputFirstName.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(inputLastName.Text) Then
            MessageBox.Show("Last name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            inputLastName.Focus()
            Return False
        End If

        If inputFirstName.Text.Trim().Length > 30 OrElse inputLastName.Text.Trim().Length > 30 Then
            MessageBox.Show("First and last names cannot exceed 30 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If inputPhone.Text.Trim().Length > 15 Then
            MessageBox.Show("Phone number cannot exceed 15 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            inputPhone.Focus()
            Return False
        End If

        If inputEmergencyContact.Text.Trim().Length > 15 Then
            MessageBox.Show("Emergency contact cannot exceed 15 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            inputEmergencyContact.Focus()
            Return False
        End If

        If inputDateOfBirth.Checked AndAlso inputDateOfBirth.Value.Date > Date.Today Then
            MessageBox.Show("Date of birth cannot be in the future.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    Private Sub CreatePatient(sender As Object, e As EventArgs)
        If Not ValidatePatientInput() Then Return

        Const sql As String =
            "INSERT INTO dbo.PATIENT " &
            "(FIRSTNAME, LASTNAME, GENDER, DATEOFBIRTH, PHONE, ADDRESS, BLOODTYPE, EMERGENCYCONTACT) " &
            "VALUES (@FirstName, @LastName, @Gender, @DateOfBirth, @Phone, @Address, @BloodType, @EmergencyContact); " &
            "SELECT CAST(SCOPE_IDENTITY() AS int);"

        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddPatientParameters(command)
                    connection.Open()
                    Dim newId As Integer = CInt(command.ExecuteScalar())
                    MessageBox.Show("Patient record created successfully." & Environment.NewLine &
                                    "Patient ID: " & newId.ToString(),
                                    "Patient Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using

            ClearPatientFields()
            LoadPatients(inputSearch.Text.Trim())
        Catch ex As SqlException
            MessageBox.Show("Unable to create the patient record." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdatePatient(sender As Object, e As EventArgs)
        If selectedPatientId = 0 Then
            MessageBox.Show("Select a patient from the table before updating.",
                            "No Patient Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidatePatientInput() Then Return

        Const sql As String =
            "UPDATE dbo.PATIENT SET " &
            "FIRSTNAME = @FirstName, LASTNAME = @LastName, GENDER = @Gender, " &
            "DATEOFBIRTH = @DateOfBirth, PHONE = @Phone, ADDRESS = @Address, " &
            "BLOODTYPE = @BloodType, EMERGENCYCONTACT = @EmergencyContact " &
            "WHERE PATIENTID = @PatientId;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddPatientParameters(command)
                    command.Parameters.Add("@PatientId", SqlDbType.Int).Value = selectedPatientId
                    connection.Open()

                    If command.ExecuteNonQuery() = 0 Then
                        MessageBox.Show("The selected patient record no longer exists.",
                                        "Record Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        LoadPatients(inputSearch.Text.Trim())
                        Return
                    End If
                End Using
            End Using

            MessageBox.Show("Patient record updated successfully.",
                            "Patient Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearPatientFields()
            LoadPatients(inputSearch.Text.Trim())
        Catch ex As SqlException
            MessageBox.Show("Unable to update the patient record." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddPatientParameters(command As SqlCommand)
        command.Parameters.Add("@FirstName", SqlDbType.Char, 30).Value = inputFirstName.Text.Trim()
        command.Parameters.Add("@LastName", SqlDbType.Char, 30).Value = inputLastName.Text.Trim()

        Dim genderCode As Object = DBNull.Value
        If inputGender.Text = "Male" Then genderCode = "M"
        If inputGender.Text = "Female" Then genderCode = "F"
        command.Parameters.Add("@Gender", SqlDbType.Char, 1).Value = genderCode

        command.Parameters.Add("@DateOfBirth", SqlDbType.DateTime).Value =
            If(inputDateOfBirth.Checked, CType(inputDateOfBirth.Value.Date, Object), DBNull.Value)
        command.Parameters.Add("@Phone", SqlDbType.Char, 15).Value = DbValue(inputPhone.Text)
        command.Parameters.Add("@Address", SqlDbType.Char, 100).Value = DbValue(inputAddress.Text)
        command.Parameters.Add("@BloodType", SqlDbType.Char, 5).Value = DbValue(inputBloodType.Text)
        command.Parameters.Add("@EmergencyContact", SqlDbType.Char, 15).Value = DbValue(inputEmergencyContact.Text)
    End Sub

    Private Function DbValue(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then Return DBNull.Value
        Return value.Trim()
    End Function

    Private Sub LoadPatients(Optional searchText As String = "")
        Const sql As String =
            "SELECT PATIENTID AS [Patient ID], RTRIM(FIRSTNAME) AS [First Name], " &
            "RTRIM(LASTNAME) AS [Last Name], " &
            "CASE RTRIM(GENDER) WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE '' END AS [Gender], " &
            "DATEOFBIRTH AS [Date of Birth], RTRIM(PHONE) AS [Phone], " &
            "RTRIM(ADDRESS) AS [Address], RTRIM(BLOODTYPE) AS [Blood Type], " &
            "RTRIM(EMERGENCYCONTACT) AS [Emergency Contact] " &
            "FROM dbo.PATIENT " &
            "WHERE @Search = '' OR CONVERT(varchar(20), PATIENTID) LIKE @Pattern " &
            "OR RTRIM(FIRSTNAME) LIKE @Pattern OR RTRIM(LASTNAME) LIKE @Pattern " &
            "OR (RTRIM(FIRSTNAME) + ' ' + RTRIM(LASTNAME)) LIKE @Pattern " &
            "OR RTRIM(PHONE) LIKE @Pattern OR RTRIM(BLOODTYPE) LIKE @Pattern " &
            "ORDER BY PATIENTID DESC;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                    adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    gridPatients.DataSource = table
                End Using
            End Using

            If gridPatients.Columns.Contains("Date of Birth") Then
                gridPatients.Columns("Date of Birth").DefaultCellStyle.Format = "dd MMM yyyy"
            End If
            gridPatients.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Unable to load patient records." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PatientSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = gridPatients.Rows(e.RowIndex)
        selectedPatientId = Convert.ToInt32(row.Cells("Patient ID").Value)
        inputFirstName.Text = CellText(row, "First Name")
        inputLastName.Text = CellText(row, "Last Name")
        inputGender.SelectedItem = CellText(row, "Gender")
        inputPhone.Text = CellText(row, "Phone")
        inputAddress.Text = CellText(row, "Address")
        inputBloodType.SelectedItem = CellText(row, "Blood Type")
        inputEmergencyContact.Text = CellText(row, "Emergency Contact")

        If row.Cells("Date of Birth").Value IsNot DBNull.Value AndAlso
           row.Cells("Date of Birth").Value IsNot Nothing Then
            inputDateOfBirth.Value = Convert.ToDateTime(row.Cells("Date of Birth").Value)
            inputDateOfBirth.Checked = True
        Else
            inputDateOfBirth.Checked = False
        End If

        statusLabel.Text = "Selected patient ID: " & selectedPatientId.ToString()
        updateButton.Focus()
    End Sub

    Private Function CellText(row As DataGridViewRow, columnName As String) As String
        Dim value As Object = row.Cells(columnName).Value
        If value Is Nothing OrElse value Is DBNull.Value Then Return ""
        Return value.ToString().Trim()
    End Function

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadPatients(inputSearch.Text.Trim())
    End Sub

    Private Sub RefreshPatients(sender As Object, e As EventArgs)
        inputSearch.Clear()
        LoadPatients()
        statusLabel.Text = "Patient records refreshed."
    End Sub

    Private Sub ClearForm(sender As Object, e As EventArgs)
        ClearPatientFields()
    End Sub

    Private Sub ClearPatientFields()
        selectedPatientId = 0
        inputFirstName.Clear()
        inputLastName.Clear()
        inputGender.SelectedIndex = 0
        inputDateOfBirth.Checked = False
        inputPhone.Clear()
        inputAddress.Clear()
        inputBloodType.SelectedIndex = 0
        inputEmergencyContact.Clear()
        If gridPatients IsNot Nothing Then gridPatients.ClearSelection()
        statusLabel.Text = "Ready to create a new patient record."
        inputFirstName.Focus()
    End Sub

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        If ReturnForm IsNot Nothing AndAlso Not ReturnForm.IsDisposed Then
            ReturnForm.Show()
            Close()
            Return
        End If

        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Close()
    End Sub

End Class
