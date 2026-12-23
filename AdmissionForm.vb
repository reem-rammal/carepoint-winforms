Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class AdmissionForm
    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString
    Private selectedAdmissionId As Integer
    Private admissionPatient, admissionDoctor, admissionRoom, admissionStatus As ComboBox
    Private admissionDate, dischargeDate As DateTimePicker
    Private admissionSearch As TextBox
    Private admissionGrid As DataGridView
    Private admissionStatusLabel As Label
    Private admissionUpdateButton As Button

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadLookups()
        LoadAdmissions()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()
        Text = "CarePoint - Admission Management"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1220, 760)
        MinimumSize = New Size(1050, 690)
        BackColor = Color.FromArgb(242, 245, 248)
        Font = New Font("Segoe UI", 9.0F)

        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 92, .BackColor = Color.FromArgb(23, 29, 38)}
        header.Controls.Add(New Label With {.Text = "ADMISSION MANAGEMENT", .Location = New Point(38, 22), .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold), .ForeColor = Color.White})
        header.Controls.Add(New Label With {.Text = "Manage inpatient admissions and discharge information", .Location = New Point(41, 58),
            .AutoSize = True, .Font = New Font("Segoe UI", 9.5F), .ForeColor = Color.FromArgb(170, 180, 192)})
        Dim backButton As New Button With {.Text = "BACK TO DASHBOARD", .Size = New Size(172, 40), .Location = New Point(900, 26),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right, .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(23, 29, 38),
            .ForeColor = Color.White, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Cursor = Cursors.Hand}
        backButton.FlatAppearance.BorderColor = Color.FromArgb(80, 91, 105)
        AddHandler backButton.Click, AddressOf BackToDashboard
        header.Controls.Add(backButton)
        Controls.Add(header)
        AddHandler header.Resize, Sub(s As Object, e As EventArgs) backButton.Left = header.ClientSize.Width - backButton.Width - 35
        backButton.Left = header.ClientSize.Width - backButton.Width - 35

        Dim details As New Panel With {.Location = New Point(30, 117), .Size = New Size(410, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left, .BackColor = Color.White, .BorderStyle = BorderStyle.FixedSingle}
        details.Controls.Add(New Label With {.Text = "Admission Details", .Location = New Point(24, 20), .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(31, 41, 55)})

        admissionPatient = CreateCombo(details, "Patient *", 24, 64, 238)
        admissionPatient.DropDownStyle = ComboBoxStyle.DropDown
        admissionPatient.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        admissionPatient.AutoCompleteSource = AutoCompleteSource.ListItems
        Dim newPatient As Button = MakeActionButton("NEW PATIENT", 274, 85, 108, Color.FromArgb(75, 94, 117))
        newPatient.Height = 28
        AddHandler newPatient.Click, AddressOf OpenNewPatient
        details.Controls.Add(newPatient)

        admissionDoctor = CreateCombo(details, "Attending doctor *", 24, 124, 358)
        admissionDoctor.DropDownStyle = ComboBoxStyle.DropDown
        admissionDoctor.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        admissionDoctor.AutoCompleteSource = AutoCompleteSource.ListItems
        admissionRoom = CreateCombo(details, "Room (optional)", 24, 184, 358)

        AddLabel(details, "Admission date *", 24, 244)
        admissionDate = New DateTimePicker With {.Location = New Point(24, 265), .Size = New Size(172, 27),
            .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy"}
        details.Controls.Add(admissionDate)
        AddLabel(details, "Discharge date", 210, 244)
        dischargeDate = New DateTimePicker With {.Location = New Point(210, 265), .Size = New Size(172, 27),
            .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .ShowCheckBox = True, .Checked = False}
        details.Controls.Add(dischargeDate)
        admissionStatus = CreateCombo(details, "Status *", 24, 304, 358)
        admissionStatus.Items.AddRange(New Object() {"-- Select status --", "Admitted", "Under Treatment", "Discharged", "Cancelled"})
        admissionStatus.SelectedIndex = 0

        Dim createButton As Button = MakeActionButton("CREATE ADMISSION", 24, 390, 172, Color.FromArgb(0, 120, 212))
        admissionUpdateButton = MakeActionButton("UPDATE", 210, 390, 172, Color.FromArgb(15, 143, 126))
        Dim clearButton As Button = MakeActionButton("CLEAR", 24, 440, 358, Color.FromArgb(75, 94, 117))
        AddHandler createButton.Click, AddressOf CreateAdmission
        AddHandler admissionUpdateButton.Click, AddressOf UpdateAdmission
        AddHandler clearButton.Click, AddressOf ClearAdmissionForm
        details.Controls.Add(createButton) : details.Controls.Add(admissionUpdateButton) : details.Controls.Add(clearButton)
        admissionStatusLabel = New Label With {.Text = "Ready to create a new admission.", .Location = New Point(24, 498),
            .Size = New Size(358, 24), .ForeColor = Color.FromArgb(90, 101, 116), .Font = New Font("Segoe UI", 8.5F)}
        details.Controls.Add(admissionStatusLabel)
        Controls.Add(details)

        Dim list As New Panel With {.Location = New Point(462, 117), .Size = New Size(718, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White, .BorderStyle = BorderStyle.FixedSingle}
        list.Controls.Add(New Label With {.Text = "Admission Records", .Location = New Point(22, 20), .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(31, 41, 55)})
        admissionSearch = New TextBox With {.Location = New Point(22, 63), .Size = New Size(520, 28),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right, .BorderStyle = BorderStyle.FixedSingle}
        AddHandler admissionSearch.TextChanged, AddressOf SearchChanged
        list.Controls.Add(admissionSearch)
        Dim refresh As Button = MakeActionButton("REFRESH", 560, 60, 132, Color.FromArgb(0, 120, 212))
        refresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler refresh.Click, AddressOf RefreshAdmissions
        list.Controls.Add(refresh)
        list.Controls.Add(New Label With {.Text = "Search by patient, doctor, room, status or admission ID", .Location = New Point(22, 94),
            .AutoSize = True, .ForeColor = Color.FromArgb(110, 120, 132), .Font = New Font("Segoe UI", 8.5F)})

        admissionGrid = New DataGridView With {.Location = New Point(22, 124), .Size = New Size(670, 397),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackgroundColor = Color.White, .BorderStyle = BorderStyle.None, .ReadOnly = True,
            .AllowUserToAddRows = False, .AllowUserToDeleteRows = False, .AllowUserToResizeRows = False,
            .MultiSelect = False, .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .RowHeadersVisible = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, .EnableHeadersVisualStyles = False}
        StyleGrid(admissionGrid)
        AddHandler admissionGrid.CellClick, AddressOf AdmissionSelected
        list.Controls.Add(admissionGrid)
        list.Controls.Add(New Label With {.Text = "Select a row to view or update an admission.", .Location = New Point(22, 535),
            .AutoSize = True, .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left, .ForeColor = Color.FromArgb(90, 101, 116)})
        Controls.Add(list)
        AddHandler Me.VisibleChanged, AddressOf AdmissionVisibilityChanged
        ResumeLayout(False)
    End Sub

    Private Sub AddLabel(parent As Control, textValue As String, x As Integer, y As Integer)
        parent.Controls.Add(New Label With {.Text = textValue, .Location = New Point(x, y), .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Color.FromArgb(55, 65, 81)})
    End Sub

    Private Function CreateCombo(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As ComboBox
        AddLabel(parent, labelText, x, y)
        Dim combo As New ComboBox With {.Location = New Point(x, y + 21), .Size = New Size(width, 28), .DropDownStyle = ComboBoxStyle.DropDownList}
        parent.Controls.Add(combo)
        Return combo
    End Function

    Private Function MakeActionButton(textValue As String, x As Integer, y As Integer, width As Integer, colorValue As Color) As Button
        Dim button As New Button With {.Text = textValue, .Location = New Point(x, y), .Size = New Size(width, 38),
            .BackColor = colorValue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Cursor = Cursors.Hand}
        button.FlatAppearance.BorderSize = 0
        Return button
    End Function

    Private Sub StyleGrid(grid As DataGridView)
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55)
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 41, 55)
        grid.ColumnHeadersHeight = 38
        grid.RowTemplate.Height = 34
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        grid.GridColor = Color.FromArgb(224, 229, 235)
    End Sub

    Private Sub LoadLookups()
        LoadLookup(admissionPatient, "SELECT PATIENTID Id, RTRIM(FIRSTNAME)+' '+RTRIM(LASTNAME)+' (ID: '+CONVERT(varchar(12),PATIENTID)+')' DisplayName FROM dbo.PATIENT ORDER BY FIRSTNAME,LASTNAME", "-- Select patient --")
        LoadLookup(admissionDoctor, "SELECT DOCTORID Id, RTRIM(FIRSTNAME)+' '+RTRIM(LASTNAME)+' (Doctor ID: '+CONVERT(varchar(12),DOCTORID)+')' DisplayName FROM dbo.DOCTOR ORDER BY FIRSTNAME,LASTNAME", "-- Select doctor --")
        LoadLookup(admissionRoom, "SELECT ROOMID Id, RTRIM(ROOMNUMBER)+' - '+RTRIM(ISNULL(ROOMTYPE,''))+' ('+RTRIM(ISNULL(STATUS,'Unknown'))+')' DisplayName FROM dbo.ROOM ORDER BY ROOMNUMBER", "-- Not assigned --")
    End Sub

    Private Sub LoadLookup(combo As ComboBox, sql As String, blankText As String)
        Using connection As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(sql, connection)
                Dim table As New DataTable() : adapter.Fill(table)
                Dim row As DataRow = table.NewRow() : row("Id") = 0 : row("DisplayName") = blankText : table.Rows.InsertAt(row, 0)
                combo.DataSource = table : combo.DisplayMember = "DisplayName" : combo.ValueMember = "Id" : combo.SelectedIndex = 0
            End Using
        End Using
    End Sub

    Private Function SelectedId(combo As ComboBox) As Integer
        If combo.SelectedValue Is Nothing OrElse TypeOf combo.SelectedValue Is DataRowView Then Return 0
        Dim id As Integer : If Integer.TryParse(combo.SelectedValue.ToString(), id) Then Return id
        Return 0
    End Function

    Private Function ValidateAdmission() As Boolean
        If SelectedId(admissionPatient) = 0 Then MessageBox.Show("Please select a patient.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        If SelectedId(admissionDoctor) = 0 Then MessageBox.Show("Please select an attending doctor.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        If admissionStatus.SelectedIndex <= 0 Then MessageBox.Show("Please select an admission status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        If dischargeDate.Checked AndAlso dischargeDate.Value.Date < admissionDate.Value.Date Then
            MessageBox.Show("Discharge date cannot be before admission date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        End If
        If admissionStatus.Text = "Discharged" AndAlso Not dischargeDate.Checked Then
            MessageBox.Show("A discharge date is required when status is Discharged.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        End If
        Return True
    End Function

    Private Sub CreateAdmission(sender As Object, e As EventArgs)
        If Not ValidateAdmission() Then Return
        Const sql As String = "INSERT INTO dbo.ADMISSION(ROOMID,DOCTORID,PATIENTID,BILLID,ADMISSIONDATE,DISCHARGEDATE,STATUS) VALUES(@RoomId,@DoctorId,@PatientId,NULL,@AdmissionDate,@DischargeDate,@Status); SELECT CAST(SCOPE_IDENTITY() AS int);"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command) : connection.Open()
                    Dim id As Integer = CInt(command.ExecuteScalar())
                    MessageBox.Show("Admission created successfully." & Environment.NewLine & "Admission ID: " & id, "Admission Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using
            ClearFields() : LoadAdmissions(admissionSearch.Text.Trim())
        Catch ex As Exception
            MessageBox.Show("Unable to create the admission." & Environment.NewLine & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateAdmission(sender As Object, e As EventArgs)
        If selectedAdmissionId = 0 Then MessageBox.Show("Select an admission before updating.", "No Admission Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        If Not ValidateAdmission() Then Return
        Const sql As String = "UPDATE dbo.ADMISSION SET ROOMID=@RoomId,DOCTORID=@DoctorId,PATIENTID=@PatientId,ADMISSIONDATE=@AdmissionDate,DISCHARGEDATE=@DischargeDate,STATUS=@Status WHERE ADMISSIONID=@AdmissionId;"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command) : command.Parameters.Add("@AdmissionId", SqlDbType.Int).Value = selectedAdmissionId : connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Admission updated successfully.", "Admission Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearFields() : LoadAdmissions(admissionSearch.Text.Trim())
        Catch ex As Exception
            MessageBox.Show("Unable to update the admission." & Environment.NewLine & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddParameters(command As SqlCommand)
        command.Parameters.Add("@RoomId", SqlDbType.Int).Value = If(SelectedId(admissionRoom) = 0, CType(DBNull.Value, Object), SelectedId(admissionRoom))
        command.Parameters.Add("@DoctorId", SqlDbType.Int).Value = SelectedId(admissionDoctor)
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = SelectedId(admissionPatient)
        command.Parameters.Add("@AdmissionDate", SqlDbType.DateTime).Value = admissionDate.Value.Date
        command.Parameters.Add("@DischargeDate", SqlDbType.DateTime).Value = If(dischargeDate.Checked, CType(dischargeDate.Value.Date, Object), DBNull.Value)
        command.Parameters.Add("@Status", SqlDbType.Char, 15).Value = admissionStatus.Text
    End Sub

    Private Sub LoadAdmissions(Optional searchText As String = "")
        Const sql As String = "SELECT a.ADMISSIONID [Admission ID],a.PATIENTID [Patient ID],RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME) Patient,a.DOCTORID [Doctor ID],'Dr. '+RTRIM(d.FIRSTNAME)+' '+RTRIM(d.LASTNAME) Doctor,a.ROOMID [Room ID],RTRIM(r.ROOMNUMBER) Room,a.BILLID [Bill ID],a.ADMISSIONDATE [Admission Date],a.DISCHARGEDATE [Discharge Date],RTRIM(a.STATUS) Status FROM dbo.ADMISSION a LEFT JOIN dbo.PATIENT p ON a.PATIENTID=p.PATIENTID LEFT JOIN dbo.DOCTOR d ON a.DOCTORID=d.DOCTORID LEFT JOIN dbo.ROOM r ON a.ROOMID=r.ROOMID WHERE @Search='' OR CONVERT(varchar(20),a.ADMISSIONID) LIKE @Pattern OR RTRIM(p.FIRSTNAME) LIKE @Pattern OR RTRIM(p.LASTNAME) LIKE @Pattern OR RTRIM(d.FIRSTNAME) LIKE @Pattern OR RTRIM(d.LASTNAME) LIKE @Pattern OR RTRIM(r.ROOMNUMBER) LIKE @Pattern OR RTRIM(a.STATUS) LIKE @Pattern ORDER BY a.ADMISSIONID DESC;"
        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                    adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                    Dim table As New DataTable() : adapter.Fill(table) : admissionGrid.DataSource = table
                End Using
            End Using
            For Each columnName As String In New String() {"Patient ID", "Doctor ID", "Room ID"}
                If admissionGrid.Columns.Contains(columnName) Then admissionGrid.Columns(columnName).Visible = False
            Next
            If admissionGrid.Columns.Contains("Admission Date") Then admissionGrid.Columns("Admission Date").DefaultCellStyle.Format = "dd MMM yyyy"
            If admissionGrid.Columns.Contains("Discharge Date") Then admissionGrid.Columns("Discharge Date").DefaultCellStyle.Format = "dd MMM yyyy"
            admissionGrid.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Unable to load admissions." & Environment.NewLine & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AdmissionSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = admissionGrid.Rows(e.RowIndex)
        selectedAdmissionId = CInt(row.Cells("Admission ID").Value)
        SetCombo(admissionPatient, row.Cells("Patient ID").Value) : SetCombo(admissionDoctor, row.Cells("Doctor ID").Value) : SetCombo(admissionRoom, row.Cells("Room ID").Value)
        If HasValue(row.Cells("Admission Date").Value) Then admissionDate.Value = CDate(row.Cells("Admission Date").Value)
        If HasValue(row.Cells("Discharge Date").Value) Then dischargeDate.Value = CDate(row.Cells("Discharge Date").Value) : dischargeDate.Checked = True Else dischargeDate.Checked = False
        Dim statusText As String = CellText(row, "Status")
        If admissionStatus.Items.Contains(statusText) Then admissionStatus.SelectedItem = statusText Else admissionStatus.SelectedIndex = 0
        admissionStatusLabel.Text = "Selected admission ID: " & selectedAdmissionId : admissionUpdateButton.Focus()
    End Sub

    Private Sub SetCombo(combo As ComboBox, value As Object)
        If HasValue(value) Then combo.SelectedValue = CInt(value) Else combo.SelectedIndex = 0
    End Sub
    Private Function HasValue(value As Object) As Boolean
        Return value IsNot Nothing AndAlso value IsNot DBNull.Value
    End Function
    Private Function CellText(row As DataGridViewRow, columnName As String) As String
        If Not HasValue(row.Cells(columnName).Value) Then Return ""
        Return row.Cells(columnName).Value.ToString().Trim()
    End Function

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadAdmissions(admissionSearch.Text.Trim())
    End Sub
    Private Sub RefreshAdmissions(sender As Object, e As EventArgs)
        admissionSearch.Clear() : LoadLookups() : LoadAdmissions() : admissionStatusLabel.Text = "Admission records refreshed."
    End Sub
    Private Sub ClearAdmissionForm(sender As Object, e As EventArgs)
        ClearFields()
    End Sub
    Private Sub ClearFields()
        selectedAdmissionId = 0 : admissionPatient.SelectedIndex = 0 : admissionDoctor.SelectedIndex = 0 : admissionRoom.SelectedIndex = 0
        admissionDate.Value = Date.Today : dischargeDate.Checked = False : admissionStatus.SelectedIndex = 0
        admissionGrid.ClearSelection() : admissionStatusLabel.Text = "Ready to create a new admission." : admissionPatient.Focus()
    End Sub
    Private Sub OpenNewPatient(sender As Object, e As EventArgs)
        Dim page As New PatientForm() : page.ReturnForm = Me : page.Show() : Hide()
    End Sub
    Private Sub AdmissionVisibilityChanged(sender As Object, e As EventArgs)
        If Visible AndAlso admissionPatient IsNot Nothing Then LoadLookups() : LoadAdmissions(admissionSearch.Text.Trim())
    End Sub
    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm() : dashboard.Show() : Close()
    End Sub
End Class
