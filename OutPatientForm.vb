Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class OutPatientForm

    Private ReadOnly connectionString As String =
        ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString

    Private selectedVisitId As Integer = 0
    Private visitPatient As ComboBox
    Private visitDoctor As ComboBox
    Private visitDepartment As ComboBox
    Private visitDate As DateTimePicker
    Private visitTime As DateTimePicker
    Private visitReason As TextBox
    Private visitStatus As ComboBox
    Private visitSearch As TextBox
    Private visitGrid As DataGridView
    Private visitStatusLabel As Label
    Private visitUpdateButton As Button

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadLookups()
        LoadVisits()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()

        Text = "CarePoint - Outpatient Management"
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
            .Text = "OUTPATIENT MANAGEMENT",
            .Location = New Point(38, 22),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White
        }
        Dim subtitleLabel As New Label With {
            .Text = "Schedule and maintain outpatient visits",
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
            .Text = "Visit Details",
            .Location = New Point(24, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        visitPatient = CreateComboBox(detailsPanel, "Patient *", 24, 64, 238)
        visitPatient.DropDownStyle = ComboBoxStyle.DropDown
        visitPatient.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        visitPatient.AutoCompleteSource = AutoCompleteSource.ListItems

        Dim newPatientButton As Button = CreateActionButton("NEW PATIENT", 274, 85, 108, Color.FromArgb(75, 94, 117))
        newPatientButton.Height = 28
        AddHandler newPatientButton.Click, AddressOf OpenNewPatient
        detailsPanel.Controls.Add(newPatientButton)
        visitDoctor = CreateComboBox(detailsPanel, "Doctor *", 24, 124, 172)
        visitDepartment = CreateComboBox(detailsPanel, "Department *", 210, 124, 172)
        AddHandler visitDoctor.SelectedIndexChanged, AddressOf DoctorChanged

        AddFieldLabel(detailsPanel, "Visit date *", 24, 184)
        visitDate = New DateTimePicker With {
            .Location = New Point(24, 205),
            .Size = New Size(172, 27),
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd MMM yyyy"
        }
        detailsPanel.Controls.Add(visitDate)

        AddFieldLabel(detailsPanel, "Visit time *", 210, 184)
        visitTime = New DateTimePicker With {
            .Location = New Point(210, 205),
            .Size = New Size(172, 27),
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "hh:mm tt",
            .ShowUpDown = True
        }
        detailsPanel.Controls.Add(visitTime)

        visitStatus = CreateComboBox(detailsPanel, "Status *", 24, 244, 358)
        visitStatus.Items.AddRange(New Object() {"-- Select status --", "Scheduled", "In Progress", "Completed", "Cancelled"})
        visitStatus.SelectedIndex = 0

        AddFieldLabel(detailsPanel, "Visit reason *", 24, 304)
        visitReason = New TextBox With {
            .Location = New Point(24, 325),
            .Size = New Size(358, 58),
            .Multiline = True,
            .MaxLength = 100,
            .ScrollBars = ScrollBars.Vertical,
            .BorderStyle = BorderStyle.FixedSingle
        }
        detailsPanel.Controls.Add(visitReason)

        Dim createButton As Button = CreateActionButton("CREATE VISIT", 24, 407, 172, Color.FromArgb(0, 120, 212))
        visitUpdateButton = CreateActionButton("UPDATE", 210, 407, 172, Color.FromArgb(15, 143, 126))
        Dim clearButton As Button = CreateActionButton("CLEAR", 24, 457, 358, Color.FromArgb(75, 94, 117))
        AddHandler createButton.Click, AddressOf CreateVisit
        AddHandler visitUpdateButton.Click, AddressOf UpdateVisit
        AddHandler clearButton.Click, AddressOf ClearVisitForm
        detailsPanel.Controls.Add(createButton)
        detailsPanel.Controls.Add(visitUpdateButton)
        detailsPanel.Controls.Add(clearButton)

        visitStatusLabel = New Label With {
            .Text = "Ready to create a new outpatient visit.",
            .Location = New Point(24, 515),
            .Size = New Size(358, 24),
            .ForeColor = Color.FromArgb(90, 101, 116),
            .Font = New Font("Segoe UI", 8.5F)
        }
        detailsPanel.Controls.Add(visitStatusLabel)
        Controls.Add(detailsPanel)

        Dim listPanel As New Panel With {
            .Location = New Point(462, 117),
            .Size = New Size(718, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        listPanel.Controls.Add(New Label With {
            .Text = "Outpatient Visits",
            .Location = New Point(22, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })
        visitSearch = New TextBox With {
            .Location = New Point(22, 63),
            .Size = New Size(520, 28),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .BorderStyle = BorderStyle.FixedSingle
        }
        AddHandler visitSearch.TextChanged, AddressOf SearchChanged
        listPanel.Controls.Add(visitSearch)
        Dim refreshButton As Button = CreateActionButton("REFRESH", 560, 60, 132, Color.FromArgb(0, 120, 212))
        refreshButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler refreshButton.Click, AddressOf RefreshVisits
        listPanel.Controls.Add(refreshButton)
        listPanel.Controls.Add(New Label With {
            .Text = "Search by patient, doctor, department, status, reason or visit ID",
            .Location = New Point(22, 94),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(110, 120, 132),
            .Font = New Font("Segoe UI", 8.5F)
        })

        visitGrid = New DataGridView With {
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
            .RowTemplate = New DataGridViewRow With {.Height = 34},
            .EnableHeadersVisualStyles = False
        }
        visitGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55)
        visitGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        visitGrid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        visitGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(31, 41, 55)
        visitGrid.ColumnHeadersHeight = 38
        visitGrid.DefaultCellStyle.BackColor = Color.White
        visitGrid.DefaultCellStyle.ForeColor = Color.FromArgb(35, 43, 54)
        visitGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        visitGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        visitGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        visitGrid.GridColor = Color.FromArgb(224, 229, 235)
        AddHandler visitGrid.CellClick, AddressOf VisitSelected
        listPanel.Controls.Add(visitGrid)
        listPanel.Controls.Add(New Label With {
            .Text = "Select a row to view or update an outpatient visit.",
            .Location = New Point(22, 535),
            .AutoSize = True,
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left,
            .ForeColor = Color.FromArgb(90, 101, 116),
            .Font = New Font("Segoe UI", 8.5F)
        })
        Controls.Add(listPanel)
        AddHandler Me.VisibleChanged, AddressOf OutpatientVisibilityChanged
        ResumeLayout(False)
    End Sub

    Private Sub AddFieldLabel(parent As Control, textValue As String, x As Integer, y As Integer)
        parent.Controls.Add(New Label With {
            .Text = textValue, .Location = New Point(x, y), .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(55, 65, 81)
        })
    End Sub

    Private Function CreateComboBox(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As ComboBox
        AddFieldLabel(parent, labelText, x, y)
        Dim combo As New ComboBox With {
            .Location = New Point(x, y + 21), .Size = New Size(width, 28),
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        parent.Controls.Add(combo)
        Return combo
    End Function

    Private Function CreateActionButton(textValue As String, x As Integer, y As Integer, width As Integer, colorValue As Color) As Button
        Dim button As New Button With {
            .Text = textValue, .Location = New Point(x, y), .Size = New Size(width, 38),
            .BackColor = colorValue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Cursor = Cursors.Hand
        }
        button.FlatAppearance.BorderSize = 0
        Return button
    End Function

    Private Sub LoadLookups()
        LoadLookup(visitPatient,
                   "SELECT PATIENTID AS Id, RTRIM(FIRSTNAME) + ' ' + RTRIM(LASTNAME) + ' (ID: ' + CONVERT(varchar(12), PATIENTID) + ')' AS DisplayName FROM dbo.PATIENT ORDER BY FIRSTNAME, LASTNAME",
                   "-- Select patient --")
        LoadLookup(visitDoctor,
                   "SELECT DOCTORID AS Id, RTRIM(FIRSTNAME) + ' ' + RTRIM(LASTNAME) + ' (Doctor ID: ' + CONVERT(varchar(12), DOCTORID) + ')' AS DisplayName FROM dbo.DOCTOR ORDER BY FIRSTNAME, LASTNAME",
                   "-- Select doctor --")
        LoadLookup(visitDepartment,
                   "SELECT DEPARTMENTID AS Id, RTRIM(DEPARTMENTNAME) AS DisplayName FROM dbo.DEPARTMENT ORDER BY DEPARTMENTNAME",
                   "-- Select department --")
    End Sub

    Private Sub LoadLookup(combo As ComboBox, sql As String, blankText As String)
        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    Dim blankRow As DataRow = table.NewRow()
                    blankRow("Id") = 0
                    blankRow("DisplayName") = blankText
                    table.Rows.InsertAt(blankRow, 0)
                    combo.DataSource = table
                    combo.DisplayMember = "DisplayName"
                    combo.ValueMember = "Id"
                    combo.SelectedIndex = 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load selection lists." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DoctorChanged(sender As Object, e As EventArgs)
        If visitDoctor.SelectedValue Is Nothing OrElse TypeOf visitDoctor.SelectedValue Is DataRowView Then Return
        Dim doctorId As Integer
        If Not Integer.TryParse(visitDoctor.SelectedValue.ToString(), doctorId) OrElse doctorId = 0 Then Return

        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand("SELECT DEPARTMENTID FROM dbo.DOCTOR WHERE DOCTORID = @DoctorId", connection)
                    command.Parameters.Add("@DoctorId", SqlDbType.Int).Value = doctorId
                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        visitDepartment.SelectedValue = Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch
            'The user can still select a department manually.
        End Try
    End Sub

    Private Function SelectedId(combo As ComboBox) As Integer
        If combo.SelectedValue Is Nothing OrElse TypeOf combo.SelectedValue Is DataRowView Then Return 0
        Dim value As Integer
        If Integer.TryParse(combo.SelectedValue.ToString(), value) Then Return value
        Return 0
    End Function

    Private Function ValidateVisit() As Boolean
        If SelectedId(visitPatient) = 0 Then
            MessageBox.Show("Please select a patient.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            visitPatient.Focus()
            Return False
        End If
        If SelectedId(visitDoctor) = 0 Then
            MessageBox.Show("Please select a doctor.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            visitDoctor.Focus()
            Return False
        End If
        If SelectedId(visitDepartment) = 0 Then
            MessageBox.Show("Please select a department.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            visitDepartment.Focus()
            Return False
        End If
        If visitStatus.SelectedIndex <= 0 Then
            MessageBox.Show("Please select a visit status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            visitStatus.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(visitReason.Text) Then
            MessageBox.Show("Visit reason is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            visitReason.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub CreateVisit(sender As Object, e As EventArgs)
        If Not ValidateVisit() Then Return
        Const sql As String =
            "INSERT INTO dbo.OUTPATIENT (DOCTORID, PATIENTID, DEPARTMENTID, VISITDATE, VISITTIME, VISITREASON, VISITSTATUS) " &
            "VALUES (@DoctorId, @PatientId, @DepartmentId, @VisitDate, @VisitTime, @VisitReason, @VisitStatus); " &
            "SELECT CAST(SCOPE_IDENTITY() AS int);"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddVisitParameters(command)
                    connection.Open()
                    Dim newId As Integer = CInt(command.ExecuteScalar())
                    MessageBox.Show("Outpatient visit created successfully." & Environment.NewLine & "Visit ID: " & newId.ToString(),
                                    "Visit Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using
            ClearVisitFields()
            LoadVisits(visitSearch.Text.Trim())
        Catch ex As Exception
            MessageBox.Show("Unable to create the outpatient visit." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateVisit(sender As Object, e As EventArgs)
        If selectedVisitId = 0 Then
            MessageBox.Show("Select a visit from the table before updating.", "No Visit Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidateVisit() Then Return
        Const sql As String =
            "UPDATE dbo.OUTPATIENT SET DOCTORID=@DoctorId, PATIENTID=@PatientId, DEPARTMENTID=@DepartmentId, " &
            "VISITDATE=@VisitDate, VISITTIME=@VisitTime, VISITREASON=@VisitReason, VISITSTATUS=@VisitStatus " &
            "WHERE OUTPATIENTID=@VisitId;"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddVisitParameters(command)
                    command.Parameters.Add("@VisitId", SqlDbType.Int).Value = selectedVisitId
                    connection.Open()
                    If command.ExecuteNonQuery() = 0 Then
                        MessageBox.Show("The selected visit no longer exists.", "Record Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using
            End Using
            MessageBox.Show("Outpatient visit updated successfully.", "Visit Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearVisitFields()
            LoadVisits(visitSearch.Text.Trim())
        Catch ex As Exception
            MessageBox.Show("Unable to update the outpatient visit." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddVisitParameters(command As SqlCommand)
        command.Parameters.Add("@DoctorId", SqlDbType.Int).Value = SelectedId(visitDoctor)
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = SelectedId(visitPatient)
        command.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = SelectedId(visitDepartment)
        command.Parameters.Add("@VisitDate", SqlDbType.DateTime).Value = visitDate.Value.Date
        command.Parameters.Add("@VisitTime", SqlDbType.DateTime).Value = Date.Today.Add(visitTime.Value.TimeOfDay)
        command.Parameters.Add("@VisitReason", SqlDbType.Char, 100).Value = visitReason.Text.Trim()
        command.Parameters.Add("@VisitStatus", SqlDbType.Char, 20).Value = visitStatus.Text
    End Sub

    Private Sub LoadVisits(Optional searchText As String = "")
        Const sql As String =
            "SELECT o.OUTPATIENTID AS [Visit ID], o.PATIENTID AS [Patient ID], " &
            "RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME) AS [Patient], o.DOCTORID AS [Doctor ID], " &
            "'Dr. '+RTRIM(d.FIRSTNAME)+' '+RTRIM(d.LASTNAME) AS [Doctor], o.DEPARTMENTID AS [Department ID], " &
            "RTRIM(dep.DEPARTMENTNAME) AS [Department], o.VISITDATE AS [Visit Date], o.VISITTIME AS [Visit Time], " &
            "RTRIM(o.VISITREASON) AS [Reason], RTRIM(o.VISITSTATUS) AS [Status] " &
            "FROM dbo.OUTPATIENT o LEFT JOIN dbo.PATIENT p ON o.PATIENTID=p.PATIENTID " &
            "LEFT JOIN dbo.DOCTOR d ON o.DOCTORID=d.DOCTORID LEFT JOIN dbo.DEPARTMENT dep ON o.DEPARTMENTID=dep.DEPARTMENTID " &
            "WHERE @Search='' OR CONVERT(varchar(20),o.OUTPATIENTID) LIKE @Pattern OR RTRIM(p.FIRSTNAME) LIKE @Pattern " &
            "OR RTRIM(p.LASTNAME) LIKE @Pattern OR RTRIM(d.FIRSTNAME) LIKE @Pattern OR RTRIM(d.LASTNAME) LIKE @Pattern " &
            "OR RTRIM(dep.DEPARTMENTNAME) LIKE @Pattern OR RTRIM(o.VISITREASON) LIKE @Pattern OR RTRIM(o.VISITSTATUS) LIKE @Pattern " &
            "ORDER BY o.OUTPATIENTID DESC;"
        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                    adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    visitGrid.DataSource = table
                End Using
            End Using
            For Each hiddenName As String In New String() {"Patient ID", "Doctor ID", "Department ID"}
                If visitGrid.Columns.Contains(hiddenName) Then visitGrid.Columns(hiddenName).Visible = False
            Next
            If visitGrid.Columns.Contains("Visit Date") Then visitGrid.Columns("Visit Date").DefaultCellStyle.Format = "dd MMM yyyy"
            If visitGrid.Columns.Contains("Visit Time") Then visitGrid.Columns("Visit Time").DefaultCellStyle.Format = "hh:mm tt"
            visitGrid.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Unable to load outpatient visits." & Environment.NewLine & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub VisitSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = visitGrid.Rows(e.RowIndex)
        selectedVisitId = Convert.ToInt32(row.Cells("Visit ID").Value)
        SetComboValue(visitPatient, row.Cells("Patient ID").Value)
        SetComboValue(visitDoctor, row.Cells("Doctor ID").Value)
        SetComboValue(visitDepartment, row.Cells("Department ID").Value)
        If HasValue(row.Cells("Visit Date").Value) Then visitDate.Value = Convert.ToDateTime(row.Cells("Visit Date").Value)
        If HasValue(row.Cells("Visit Time").Value) Then visitTime.Value = Convert.ToDateTime(row.Cells("Visit Time").Value)
        visitReason.Text = CellText(row, "Reason")
        Dim statusText As String = CellText(row, "Status")
        If visitStatus.Items.Contains(statusText) Then visitStatus.SelectedItem = statusText Else visitStatus.SelectedIndex = 0
        visitStatusLabel.Text = "Selected visit ID: " & selectedVisitId.ToString()
        visitUpdateButton.Focus()
    End Sub

    Private Sub SetComboValue(combo As ComboBox, value As Object)
        If HasValue(value) Then combo.SelectedValue = Convert.ToInt32(value) Else combo.SelectedIndex = 0
    End Sub

    Private Function HasValue(value As Object) As Boolean
        Return value IsNot Nothing AndAlso value IsNot DBNull.Value
    End Function

    Private Function CellText(row As DataGridViewRow, columnName As String) As String
        Dim value As Object = row.Cells(columnName).Value
        If Not HasValue(value) Then Return ""
        Return value.ToString().Trim()
    End Function

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadVisits(visitSearch.Text.Trim())
    End Sub

    Private Sub RefreshVisits(sender As Object, e As EventArgs)
        visitSearch.Clear()
        LoadLookups()
        LoadVisits()
        visitStatusLabel.Text = "Outpatient visits refreshed."
    End Sub

    Private Sub ClearVisitForm(sender As Object, e As EventArgs)
        ClearVisitFields()
    End Sub

    Private Sub ClearVisitFields()
        selectedVisitId = 0
        visitPatient.SelectedIndex = 0
        visitDoctor.SelectedIndex = 0
        visitDepartment.SelectedIndex = 0
        visitDate.Value = Date.Today
        visitTime.Value = Date.Now
        visitStatus.SelectedIndex = 0
        visitReason.Clear()
        If visitGrid IsNot Nothing Then visitGrid.ClearSelection()
        visitStatusLabel.Text = "Ready to create a new outpatient visit."
        visitPatient.Focus()
    End Sub

    Private Sub OpenNewPatient(sender As Object, e As EventArgs)
        Dim patientPage As New PatientForm()
        patientPage.ReturnForm = Me
        patientPage.Show()
        Hide()
    End Sub

    Private Sub OutpatientVisibilityChanged(sender As Object, e As EventArgs)
        If Visible AndAlso visitPatient IsNot Nothing Then
            LoadLookups()
            LoadVisits(visitSearch.Text.Trim())
        End If
    End Sub

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Close()
    End Sub

End Class
