Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class PrescriptionForm
    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString

    Private selectedPrescriptionId As Integer = 0
    Private selectedMedicationId As Integer = 0

    Private prescriptionPatient As ComboBox
    Private prescriptionDoctor As ComboBox
    Private prescriptionDate As DateTimePicker
    Private prescriptionNotes As TextBox
    Private prescriptionSearch As TextBox
    Private prescriptionGrid As DataGridView
    Private prescriptionStatus As Label

    Private medicationCombo As ComboBox
    Private dosageInput As TextBox
    Private frequencyInput As TextBox
    Private durationInput As TextBox
    Private instructionsInput As TextBox
    Private medicationGrid As DataGridView
    Private selectedPrescriptionLabel As Label

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadLookups()
        LoadPrescriptions()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()

        Text = "CarePoint - Prescription Management"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1400, 840)
        MinimumSize = New Size(1250, 760)
        BackColor = Color.FromArgb(242, 245, 248)
        Font = New Font("Segoe UI", 9.0F)

        Dim header As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 92,
            .BackColor = Color.FromArgb(23, 29, 38)
        }
        header.Controls.Add(New Label With {
            .Text = "PRESCRIPTION MANAGEMENT",
            .Location = New Point(38, 22),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White
        })
        header.Controls.Add(New Label With {
            .Text = "Create prescriptions and maintain prescribed medications",
            .Location = New Point(41, 58),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(170, 180, 192)
        })

        Dim backButton As Button = MakeButton("BACK TO DASHBOARD", 1165, 26, 180, Color.FromArgb(23, 29, 38))
        backButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        backButton.FlatAppearance.BorderSize = 1
        backButton.FlatAppearance.BorderColor = Color.FromArgb(80, 91, 105)
        AddHandler backButton.Click, AddressOf BackToDashboard
        header.Controls.Add(backButton)
        Controls.Add(header)
        AddHandler header.Resize, Sub(sender As Object, e As EventArgs)
                                      backButton.Left = header.ClientSize.Width - backButton.Width - 35
                                  End Sub

        Dim detailsPanel As New Panel With {
            .Location = New Point(25, 112),
            .Size = New Size(370, 675),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        detailsPanel.Controls.Add(SectionTitle("Prescription Details", 22, 18))

        prescriptionPatient = CreateCombo(detailsPanel, "Patient *", 22, 64, 326)
        ConfigureSearchableCombo(prescriptionPatient)
        prescriptionDoctor = CreateCombo(detailsPanel, "Doctor *", 22, 126, 326)
        ConfigureSearchableCombo(prescriptionDoctor)

        AddFieldLabel(detailsPanel, "Prescription date *", 22, 188)
        prescriptionDate = New DateTimePicker With {
            .Location = New Point(22, 209),
            .Size = New Size(326, 27),
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd MMM yyyy",
            .MaxDate = Date.Today
        }
        detailsPanel.Controls.Add(prescriptionDate)

        AddFieldLabel(detailsPanel, "Notes", 22, 253)
        prescriptionNotes = New TextBox With {
            .Location = New Point(22, 274),
            .Size = New Size(326, 92),
            .Multiline = True,
            .MaxLength = 100,
            .ScrollBars = ScrollBars.Vertical
        }
        detailsPanel.Controls.Add(prescriptionNotes)

        Dim newPatientButton As Button = MakeButton("NEW PATIENT", 22, 384, 326, Color.FromArgb(75, 94, 117))
        Dim createButton As Button = MakeButton("CREATE PRESCRIPTION", 22, 432, 156, Color.FromArgb(0, 120, 212))
        Dim updateButton As Button = MakeButton("UPDATE", 192, 432, 156, Color.FromArgb(15, 143, 126))
        Dim clearButton As Button = MakeButton("CLEAR", 22, 480, 326, Color.FromArgb(35, 55, 86))
        AddHandler newPatientButton.Click, AddressOf OpenNewPatient
        AddHandler createButton.Click, AddressOf CreatePrescription
        AddHandler updateButton.Click, AddressOf UpdatePrescription
        AddHandler clearButton.Click, AddressOf ClearPrescriptionForm
        detailsPanel.Controls.Add(newPatientButton)
        detailsPanel.Controls.Add(createButton)
        detailsPanel.Controls.Add(updateButton)
        detailsPanel.Controls.Add(clearButton)

        prescriptionStatus = New Label With {
            .Text = "Ready to create a new prescription.",
            .Location = New Point(22, 536),
            .Size = New Size(326, 58),
            .ForeColor = Color.FromArgb(90, 101, 116)
        }
        detailsPanel.Controls.Add(prescriptionStatus)
        Controls.Add(detailsPanel)

        Dim recordsPanel As New Panel With {
            .Location = New Point(415, 112),
            .Size = New Size(940, 315),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        recordsPanel.Controls.Add(SectionTitle("Prescription Records", 20, 16))
        prescriptionSearch = New TextBox With {
            .Location = New Point(20, 54),
            .Size = New Size(720, 27),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        AddHandler prescriptionSearch.TextChanged, AddressOf SearchChanged
        recordsPanel.Controls.Add(prescriptionSearch)
        Dim refreshButton As Button = MakeButton("REFRESH", 760, 51, 150, Color.FromArgb(0, 120, 212))
        refreshButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler refreshButton.Click, AddressOf RefreshPrescriptions
        recordsPanel.Controls.Add(refreshButton)
        recordsPanel.Controls.Add(New Label With {
            .Text = "Search by prescription ID, patient, doctor or notes",
            .Location = New Point(20, 84),
            .AutoSize = True,
            .ForeColor = Color.Gray
        })

        prescriptionGrid = CreateGrid(20, 108, 890, 178)
        prescriptionGrid.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        AddHandler prescriptionGrid.CellClick, AddressOf PrescriptionSelected
        recordsPanel.Controls.Add(prescriptionGrid)
        Controls.Add(recordsPanel)

        Dim medicationPanel As New Panel With {
            .Location = New Point(415, 445),
            .Size = New Size(940, 342),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        medicationPanel.Controls.Add(SectionTitle("Prescribed Medications", 20, 15))
        selectedPrescriptionLabel = New Label With {
            .Text = "Select a prescription above before adding medication.",
            .Location = New Point(20, 48),
            .Size = New Size(890, 22),
            .ForeColor = Color.FromArgb(90, 101, 116)
        }
        medicationPanel.Controls.Add(selectedPrescriptionLabel)

        medicationCombo = CreateCombo(medicationPanel, "Medication *", 20, 76, 300)
        ConfigureSearchableCombo(medicationCombo)
        dosageInput = CreateText(medicationPanel, "Dosage", 20, 138, 142)
        frequencyInput = CreateText(medicationPanel, "Frequency", 178, 138, 142)
        durationInput = CreateText(medicationPanel, "Duration", 20, 200, 142)
        instructionsInput = CreateText(medicationPanel, "Instructions", 178, 200, 142)

        Dim addMedicationButton As Button = MakeButton("ADD", 20, 269, 92, Color.FromArgb(0, 120, 212))
        Dim updateMedicationButton As Button = MakeButton("UPDATE", 119, 269, 96, Color.FromArgb(15, 143, 126))
        Dim removeMedicationButton As Button = MakeButton("REMOVE", 222, 269, 98, Color.FromArgb(190, 45, 45))
        AddHandler addMedicationButton.Click, AddressOf AddMedication
        AddHandler updateMedicationButton.Click, AddressOf UpdateMedication
        AddHandler removeMedicationButton.Click, AddressOf RemoveMedication
        medicationPanel.Controls.Add(addMedicationButton)
        medicationPanel.Controls.Add(updateMedicationButton)
        medicationPanel.Controls.Add(removeMedicationButton)

        medicationGrid = CreateGrid(344, 76, 566, 231)
        medicationGrid.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        AddHandler medicationGrid.CellClick, AddressOf MedicationSelected
        medicationPanel.Controls.Add(medicationGrid)
        Controls.Add(medicationPanel)

        AddHandler VisibleChanged, AddressOf PrescriptionVisibilityChanged
        ResumeLayout(False)
    End Sub

    Private Function SectionTitle(textValue As String, x As Integer, y As Integer) As Label
        Return New Label With {
            .Text = textValue,
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        }
    End Function

    Private Sub AddFieldLabel(parent As Control, textValue As String, x As Integer, y As Integer)
        parent.Controls.Add(New Label With {
            .Text = textValue,
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(55, 65, 81)
        })
    End Sub

    Private Function CreateCombo(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As ComboBox
        AddFieldLabel(parent, labelText, x, y)
        Dim combo As New ComboBox With {
            .Location = New Point(x, y + 21),
            .Size = New Size(width, 28),
            .DropDownStyle = ComboBoxStyle.DropDown
        }
        parent.Controls.Add(combo)
        Return combo
    End Function

    Private Function CreateText(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As TextBox
        AddFieldLabel(parent, labelText, x, y)
        Dim input As New TextBox With {
            .Location = New Point(x, y + 21),
            .Size = New Size(width, 27)
        }
        parent.Controls.Add(input)
        Return input
    End Function

    Private Sub ConfigureSearchableCombo(combo As ComboBox)
        combo.DropDownStyle = ComboBoxStyle.DropDown
        combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        combo.AutoCompleteSource = AutoCompleteSource.ListItems
    End Sub

    Private Function MakeButton(textValue As String, x As Integer, y As Integer, width As Integer, colorValue As Color) As Button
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

    Private Function CreateGrid(x As Integer, y As Integer, width As Integer, height As Integer) As DataGridView
        Dim grid As New DataGridView With {
            .Location = New Point(x, y),
            .Size = New Size(width, height),
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .RowHeadersVisible = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            .EnableHeadersVisualStyles = False
        }
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55)
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grid.ColumnHeadersHeight = 36
        grid.RowTemplate.Height = 31
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        grid.GridColor = Color.FromArgb(224, 229, 235)
        Return grid
    End Function

    Private Sub LoadLookups()
        LoadLookup(prescriptionPatient,
                   "SELECT PATIENTID Id, RTRIM(FIRSTNAME)+' '+RTRIM(LASTNAME)+' (ID: '+CONVERT(varchar(12),PATIENTID)+')' DisplayName FROM dbo.PATIENT ORDER BY FIRSTNAME,LASTNAME",
                   "-- Select patient --")
        LoadLookup(prescriptionDoctor,
                   "SELECT DOCTORID Id, 'Dr. '+RTRIM(FIRSTNAME)+' '+RTRIM(LASTNAME)+' (ID: '+CONVERT(varchar(12),DOCTORID)+')' DisplayName FROM dbo.DOCTOR ORDER BY FIRSTNAME,LASTNAME",
                   "-- Select doctor --")
        LoadLookup(medicationCombo,
                   "SELECT MEDICATIONID Id, RTRIM(MEDICATIONNAME)+CASE WHEN STRENGTH IS NULL THEN '' ELSE ' - '+RTRIM(STRENGTH) END+' (ID: '+CONVERT(varchar(12),MEDICATIONID)+')' DisplayName FROM dbo.MEDICATION ORDER BY MEDICATIONNAME",
                   "-- Select medication --")
    End Sub

    Private Sub LoadLookup(combo As ComboBox, sql As String, blankText As String)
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
    End Sub

    Private Function SelectedId(combo As ComboBox) As Integer
        If combo.SelectedValue Is Nothing OrElse TypeOf combo.SelectedValue Is DataRowView Then Return 0
        Dim id As Integer
        If Integer.TryParse(combo.SelectedValue.ToString(), id) Then Return id
        Return 0
    End Function

    Private Sub LoadPrescriptions(Optional searchText As String = "")
        Const sql As String = "SELECT pr.PRESCRIPTIONID [Prescription ID],pr.PATIENTID [Patient ID],pr.DOCTORID [Doctor ID]," &
                              "RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME) Patient,'Dr. '+RTRIM(d.FIRSTNAME)+' '+RTRIM(d.LASTNAME) Doctor," &
                              "pr.PRESCRIPTIONDATE [Prescription Date],RTRIM(ISNULL(pr.NOTES,'')) Notes " &
                              "FROM dbo.PRESCRIPTION pr LEFT JOIN dbo.PATIENT p ON pr.PATIENTID=p.PATIENTID " &
                              "LEFT JOIN dbo.DOCTOR d ON pr.DOCTORID=d.DOCTORID " &
                              "WHERE @Search='' OR CONVERT(varchar(20),pr.PRESCRIPTIONID) LIKE @Pattern " &
                              "OR RTRIM(p.FIRSTNAME) LIKE @Pattern OR RTRIM(p.LASTNAME) LIKE @Pattern " &
                              "OR RTRIM(d.FIRSTNAME) LIKE @Pattern OR RTRIM(d.LASTNAME) LIKE @Pattern OR RTRIM(ISNULL(pr.NOTES,'')) LIKE @Pattern " &
                              "ORDER BY pr.PRESCRIPTIONID DESC"
        Using connection As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(sql, connection)
                adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                Dim table As New DataTable()
                adapter.Fill(table)
                prescriptionGrid.DataSource = table
            End Using
        End Using
        If prescriptionGrid.Columns.Contains("Patient ID") Then prescriptionGrid.Columns("Patient ID").Visible = False
        If prescriptionGrid.Columns.Contains("Doctor ID") Then prescriptionGrid.Columns("Doctor ID").Visible = False
        If prescriptionGrid.Columns.Contains("Prescription Date") Then prescriptionGrid.Columns("Prescription Date").DefaultCellStyle.Format = "dd MMM yyyy"
        prescriptionGrid.ClearSelection()
    End Sub

    Private Sub LoadPrescriptionMedications()
        If selectedPrescriptionId = 0 Then
            medicationGrid.DataSource = Nothing
            Return
        End If
        Const sql As String = "SELECT pm.MEDICATIONID [Medication ID],RTRIM(m.MEDICATIONNAME) Medication,RTRIM(ISNULL(m.STRENGTH,'')) Strength," &
                              "RTRIM(ISNULL(pm.DOSAGE,'')) Dosage,RTRIM(ISNULL(pm.FREQUENCY,'')) Frequency," &
                              "RTRIM(ISNULL(pm.DURATION,'')) Duration,RTRIM(ISNULL(pm.INSTRUCTIONS,'')) Instructions " &
                              "FROM dbo.PRESCRIPTION_MEDICATION pm INNER JOIN dbo.MEDICATION m ON pm.MEDICATIONID=m.MEDICATIONID " &
                              "WHERE pm.PRESCRIPTIONID=@PrescriptionId ORDER BY m.MEDICATIONNAME"
        Using connection As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(sql, connection)
                adapter.SelectCommand.Parameters.Add("@PrescriptionId", SqlDbType.Int).Value = selectedPrescriptionId
                Dim table As New DataTable()
                adapter.Fill(table)
                medicationGrid.DataSource = table
            End Using
        End Using
        If medicationGrid.Columns.Contains("Medication ID") Then medicationGrid.Columns("Medication ID").Visible = False
        medicationGrid.ClearSelection()
    End Sub

    Private Function ValidatePrescription() As Boolean
        If SelectedId(prescriptionPatient) = 0 Then
            MessageBox.Show("Please select a patient.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            prescriptionPatient.Focus()
            Return False
        End If
        If SelectedId(prescriptionDoctor) = 0 Then
            MessageBox.Show("Please select a doctor.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            prescriptionDoctor.Focus()
            Return False
        End If
        If prescriptionNotes.Text.Trim().Length > 100 Then
            MessageBox.Show("Notes cannot exceed 100 characters.", "Invalid Notes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub CreatePrescription(sender As Object, e As EventArgs)
        If Not ValidatePrescription() Then Return
        Const sql As String = "INSERT INTO dbo.PRESCRIPTION (DOCTORID,PATIENTID,PRESCRIPTIONDATE,NOTES) " &
                              "VALUES (@DoctorId,@PatientId,@Date,@Notes); SELECT CAST(SCOPE_IDENTITY() AS int);"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddPrescriptionParameters(command)
                    connection.Open()
                    selectedPrescriptionId = CInt(command.ExecuteScalar())
                End Using
            End Using
            MessageBox.Show("Prescription created successfully. You can now add medications below.", "Prescription Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPrescriptions()
            selectedPrescriptionLabel.Text = "Selected prescription ID: " & selectedPrescriptionId & " — add its medications below."
            LoadPrescriptionMedications()
            prescriptionStatus.Text = "Prescription created successfully."
        Catch ex As Exception
            MessageBox.Show("Unable to create the prescription." & Environment.NewLine & ex.Message, "Create Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdatePrescription(sender As Object, e As EventArgs)
        If selectedPrescriptionId = 0 Then
            MessageBox.Show("Please select a prescription from the table first.", "No Prescription Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidatePrescription() Then Return
        Const sql As String = "UPDATE dbo.PRESCRIPTION SET DOCTORID=@DoctorId,PATIENTID=@PatientId,PRESCRIPTIONDATE=@Date,NOTES=@Notes WHERE PRESCRIPTIONID=@Id"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddPrescriptionParameters(command)
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = selectedPrescriptionId
                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Prescription updated successfully.", "Prescription Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPrescriptions(prescriptionSearch.Text.Trim())
        Catch ex As Exception
            MessageBox.Show("Unable to update the prescription." & Environment.NewLine & ex.Message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddPrescriptionParameters(command As SqlCommand)
        command.Parameters.Add("@DoctorId", SqlDbType.Int).Value = SelectedId(prescriptionDoctor)
        command.Parameters.Add("@PatientId", SqlDbType.Int).Value = SelectedId(prescriptionPatient)
        command.Parameters.Add("@Date", SqlDbType.DateTime).Value = prescriptionDate.Value.Date
        If prescriptionNotes.Text.Trim() = "" Then
            command.Parameters.Add("@Notes", SqlDbType.Char, 100).Value = DBNull.Value
        Else
            command.Parameters.Add("@Notes", SqlDbType.Char, 100).Value = prescriptionNotes.Text.Trim()
        End If
    End Sub

    Private Function ValidateMedicationEntry() As Boolean
        If selectedPrescriptionId = 0 Then
            MessageBox.Show("Please select or create a prescription first.", "No Prescription Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If SelectedId(medicationCombo) = 0 Then
            MessageBox.Show("Please select a medication.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            medicationCombo.Focus()
            Return False
        End If
        If dosageInput.Text.Trim().Length > 15 OrElse frequencyInput.Text.Trim().Length > 15 OrElse durationInput.Text.Trim().Length > 15 Then
            MessageBox.Show("Dosage, frequency and duration cannot exceed 15 characters each.", "Invalid Value", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If instructionsInput.Text.Trim().Length > 100 Then
            MessageBox.Show("Instructions cannot exceed 100 characters.", "Invalid Instructions", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub AddMedication(sender As Object, e As EventArgs)
        If Not ValidateMedicationEntry() Then Return
        Const sql As String = "INSERT INTO dbo.PRESCRIPTION_MEDICATION (MEDICATIONID,PRESCRIPTIONID,INSTRUCTIONS,DOSAGE,FREQUENCY,DURATION) " &
                              "VALUES (@MedicationId,@PrescriptionId,@Instructions,@Dosage,@Frequency,@Duration)"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddMedicationParameters(command, SelectedId(medicationCombo))
                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Medication added to the prescription.", "Medication Added", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPrescriptionMedications()
            ClearMedicationFields()
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MessageBox.Show("This medication is already included in the selected prescription.", "Duplicate Medication", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Unable to add the medication." & Environment.NewLine & ex.Message, "Add Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateMedication(sender As Object, e As EventArgs)
        If selectedMedicationId = 0 Then
            MessageBox.Show("Please select a medication row first.", "No Medication Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidateMedicationEntry() Then Return
        Const sql As String = "UPDATE dbo.PRESCRIPTION_MEDICATION SET MEDICATIONID=@NewMedicationId,INSTRUCTIONS=@Instructions," &
                              "DOSAGE=@Dosage,FREQUENCY=@Frequency,DURATION=@Duration " &
                              "WHERE PRESCRIPTIONID=@PrescriptionId AND MEDICATIONID=@OriginalMedicationId"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddMedicationParameters(command, SelectedId(medicationCombo))
                    command.Parameters.Add("@OriginalMedicationId", SqlDbType.Int).Value = selectedMedicationId
                    command.Parameters("@MedicationId").ParameterName = "@NewMedicationId"
                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Prescription medication updated successfully.", "Medication Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPrescriptionMedications()
            ClearMedicationFields()
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MessageBox.Show("The selected medication already exists in this prescription.", "Duplicate Medication", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Unable to update the medication." & Environment.NewLine & ex.Message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddMedicationParameters(command As SqlCommand, medicationId As Integer)
        command.Parameters.Add("@MedicationId", SqlDbType.Int).Value = medicationId
        command.Parameters.Add("@PrescriptionId", SqlDbType.Int).Value = selectedPrescriptionId
        AddNullableText(command, "@Instructions", SqlDbType.VarChar, 100, instructionsInput.Text.Trim())
        AddNullableText(command, "@Dosage", SqlDbType.Char, 15, dosageInput.Text.Trim())
        AddNullableText(command, "@Frequency", SqlDbType.Char, 15, frequencyInput.Text.Trim())
        AddNullableText(command, "@Duration", SqlDbType.Char, 15, durationInput.Text.Trim())
    End Sub

    Private Sub AddNullableText(command As SqlCommand, parameterName As String, dataType As SqlDbType, length As Integer, value As String)
        If value = "" Then
            command.Parameters.Add(parameterName, dataType, length).Value = DBNull.Value
        Else
            command.Parameters.Add(parameterName, dataType, length).Value = value
        End If
    End Sub

    Private Sub RemoveMedication(sender As Object, e As EventArgs)
        If selectedPrescriptionId = 0 OrElse selectedMedicationId = 0 Then
            MessageBox.Show("Please select a prescribed medication first.", "No Medication Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("Remove this medication from the prescription?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Const sql As String = "DELETE FROM dbo.PRESCRIPTION_MEDICATION WHERE PRESCRIPTIONID=@PrescriptionId AND MEDICATIONID=@MedicationId"
        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(sql, connection)
                command.Parameters.Add("@PrescriptionId", SqlDbType.Int).Value = selectedPrescriptionId
                command.Parameters.Add("@MedicationId", SqlDbType.Int).Value = selectedMedicationId
                connection.Open()
                command.ExecuteNonQuery()
            End Using
        End Using
        LoadPrescriptionMedications()
        ClearMedicationFields()
    End Sub

    Private Sub PrescriptionSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = prescriptionGrid.Rows(e.RowIndex)
        selectedPrescriptionId = CInt(row.Cells("Prescription ID").Value)
        SetCombo(prescriptionPatient, row.Cells("Patient ID").Value)
        SetCombo(prescriptionDoctor, row.Cells("Doctor ID").Value)
        If row.Cells("Prescription Date").Value IsNot DBNull.Value Then prescriptionDate.Value = CDate(row.Cells("Prescription Date").Value)
        prescriptionNotes.Text = row.Cells("Notes").Value.ToString().Trim()
        prescriptionStatus.Text = "Selected prescription ID: " & selectedPrescriptionId
        selectedPrescriptionLabel.Text = "Medications for prescription ID: " & selectedPrescriptionId
        LoadPrescriptionMedications()
        ClearMedicationFields()
    End Sub

    Private Sub MedicationSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = medicationGrid.Rows(e.RowIndex)
        selectedMedicationId = CInt(row.Cells("Medication ID").Value)
        SetCombo(medicationCombo, selectedMedicationId)
        dosageInput.Text = row.Cells("Dosage").Value.ToString().Trim()
        frequencyInput.Text = row.Cells("Frequency").Value.ToString().Trim()
        durationInput.Text = row.Cells("Duration").Value.ToString().Trim()
        instructionsInput.Text = row.Cells("Instructions").Value.ToString().Trim()
    End Sub

    Private Sub SetCombo(combo As ComboBox, value As Object)
        If value IsNot Nothing AndAlso value IsNot DBNull.Value Then
            combo.SelectedValue = CInt(value)
        Else
            combo.SelectedIndex = 0
        End If
    End Sub

    Private Sub ClearPrescriptionForm(sender As Object, e As EventArgs)
        selectedPrescriptionId = 0
        prescriptionPatient.SelectedIndex = 0
        prescriptionDoctor.SelectedIndex = 0
        prescriptionDate.Value = Date.Today
        prescriptionNotes.Clear()
        prescriptionGrid.ClearSelection()
        medicationGrid.DataSource = Nothing
        selectedPrescriptionLabel.Text = "Select a prescription above before adding medication."
        prescriptionStatus.Text = "Ready to create a new prescription."
        ClearMedicationFields()
    End Sub

    Private Sub ClearMedicationFields()
        selectedMedicationId = 0
        If medicationCombo IsNot Nothing AndAlso medicationCombo.Items.Count > 0 Then medicationCombo.SelectedIndex = 0
        If dosageInput IsNot Nothing Then dosageInput.Clear()
        If frequencyInput IsNot Nothing Then frequencyInput.Clear()
        If durationInput IsNot Nothing Then durationInput.Clear()
        If instructionsInput IsNot Nothing Then instructionsInput.Clear()
        If medicationGrid IsNot Nothing Then medicationGrid.ClearSelection()
    End Sub

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadPrescriptions(prescriptionSearch.Text.Trim())
    End Sub

    Private Sub RefreshPrescriptions(sender As Object, e As EventArgs)
        prescriptionSearch.Clear()
        LoadLookups()
        LoadPrescriptions()
        If selectedPrescriptionId <> 0 Then LoadPrescriptionMedications()
        prescriptionStatus.Text = "Prescription records refreshed."
    End Sub

    Private Sub OpenNewPatient(sender As Object, e As EventArgs)
        Dim page As New PatientForm()
        page.ReturnForm = Me
        page.Show()
        Hide()
    End Sub

    Private Sub PrescriptionVisibilityChanged(sender As Object, e As EventArgs)
        If Visible AndAlso prescriptionPatient IsNot Nothing Then
            LoadLookups()
            LoadPrescriptions(prescriptionSearch.Text.Trim())
        End If
    End Sub

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Close()
    End Sub
End Class
