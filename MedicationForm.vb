Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class MedicationForm
    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString
    Private selectedMedicationId As Integer = 0

    Private medicationNameInput As TextBox
    Private medicationPriceInput As TextBox
    Private medicationStrengthInput As TextBox
    Private medicationSearchInput As TextBox
    Private medicationGrid As DataGridView
    Private medicationStatusLabel As Label
    Private medicationUpdateButton As Button

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadMedications()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()

        Text = "CarePoint - Medication Management"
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
        header.Controls.Add(New Label With {
            .Text = "MEDICATION MANAGEMENT",
            .Location = New Point(38, 22),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White
        })
        header.Controls.Add(New Label With {
            .Text = "Create and maintain the hospital medication catalog",
            .Location = New Point(41, 58),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(170, 180, 192)
        })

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
        header.Controls.Add(backButton)
        Controls.Add(header)
        AddHandler header.Resize, Sub(sender As Object, e As EventArgs)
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
            .Text = "Medication Details",
            .Location = New Point(24, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        medicationNameInput = CreateTextBox(detailsPanel, "Medication name *", 24, 75, 358)
        medicationStrengthInput = CreateTextBox(detailsPanel, "Strength", 24, 145, 358)
        medicationPriceInput = CreateTextBox(detailsPanel, "Price", 24, 215, 358)

        Dim createButton As Button = MakeButton("CREATE MEDICATION", 24, 310, 172, Color.FromArgb(0, 120, 212))
        medicationUpdateButton = MakeButton("UPDATE", 210, 310, 172, Color.FromArgb(15, 143, 126))
        Dim clearButton As Button = MakeButton("CLEAR", 24, 360, 358, Color.FromArgb(75, 94, 117))
        AddHandler createButton.Click, AddressOf CreateMedication
        AddHandler medicationUpdateButton.Click, AddressOf UpdateMedication
        AddHandler clearButton.Click, AddressOf ClearMedicationForm
        detailsPanel.Controls.Add(createButton)
        detailsPanel.Controls.Add(medicationUpdateButton)
        detailsPanel.Controls.Add(clearButton)

        medicationStatusLabel = New Label With {
            .Text = "Ready to create a new medication.",
            .Location = New Point(24, 420),
            .Size = New Size(358, 45),
            .ForeColor = Color.FromArgb(90, 101, 116)
        }
        detailsPanel.Controls.Add(medicationStatusLabel)
        Controls.Add(detailsPanel)

        Dim recordsPanel As New Panel With {
            .Location = New Point(462, 117),
            .Size = New Size(718, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        recordsPanel.Controls.Add(New Label With {
            .Text = "Medication Records",
            .Location = New Point(22, 20),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        medicationSearchInput = New TextBox With {
            .Location = New Point(22, 63),
            .Size = New Size(520, 28),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        AddHandler medicationSearchInput.TextChanged, AddressOf SearchChanged
        recordsPanel.Controls.Add(medicationSearchInput)

        Dim refreshButton As Button = MakeButton("REFRESH", 560, 60, 132, Color.FromArgb(0, 120, 212))
        refreshButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler refreshButton.Click, AddressOf RefreshMedications
        recordsPanel.Controls.Add(refreshButton)
        recordsPanel.Controls.Add(New Label With {
            .Text = "Search by medication ID, name or strength",
            .Location = New Point(22, 94),
            .AutoSize = True,
            .ForeColor = Color.Gray
        })

        medicationGrid = New DataGridView With {
            .Location = New Point(22, 124),
            .Size = New Size(670, 397),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .RowHeadersVisible = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .EnableHeadersVisualStyles = False
        }
        StyleGrid(medicationGrid)
        AddHandler medicationGrid.CellClick, AddressOf MedicationSelected
        recordsPanel.Controls.Add(medicationGrid)
        recordsPanel.Controls.Add(New Label With {
            .Text = "Select a row to view or update a medication.",
            .Location = New Point(22, 535),
            .AutoSize = True,
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left,
            .ForeColor = Color.Gray
        })
        Controls.Add(recordsPanel)
        ResumeLayout(False)
    End Sub

    Private Function CreateTextBox(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As TextBox
        parent.Controls.Add(New Label With {
            .Text = labelText,
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(55, 65, 81)
        })
        Dim textBox As New TextBox With {
            .Location = New Point(x, y + 22),
            .Size = New Size(width, 27)
        }
        parent.Controls.Add(textBox)
        Return textBox
    End Function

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

    Private Sub StyleGrid(grid As DataGridView)
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55)
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        grid.ColumnHeadersHeight = 38
        grid.RowTemplate.Height = 34
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        grid.GridColor = Color.FromArgb(224, 229, 235)
    End Sub

    Private Sub LoadMedications(Optional searchText As String = "")
        Const sql As String = "SELECT MEDICATIONID [Medication ID], RTRIM(MEDICATIONNAME) [Medication Name], " &
                              "RTRIM(STRENGTH) Strength, PRICE Price FROM dbo.MEDICATION " &
                              "WHERE @Search = '' OR CONVERT(varchar(20), MEDICATIONID) LIKE @Pattern " &
                              "OR RTRIM(MEDICATIONNAME) LIKE @Pattern OR RTRIM(ISNULL(STRENGTH, '')) LIKE @Pattern " &
                              "ORDER BY MEDICATIONNAME"
        Using connection As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(sql, connection)
                adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                Dim table As New DataTable()
                adapter.Fill(table)
                medicationGrid.DataSource = table
            End Using
        End Using
        If medicationGrid.Columns.Contains("Price") Then
            medicationGrid.Columns("Price").DefaultCellStyle.Format = "N2"
        End If
        medicationGrid.ClearSelection()
    End Sub

    Private Function ValidateMedication() As Boolean
        If String.IsNullOrWhiteSpace(medicationNameInput.Text) Then
            MessageBox.Show("Please enter the medication name.", "Required Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            medicationNameInput.Focus()
            Return False
        End If
        If medicationNameInput.Text.Trim().Length > 50 Then
            MessageBox.Show("Medication name cannot exceed 50 characters.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If medicationStrengthInput.Text.Trim().Length > 10 Then
            MessageBox.Show("Strength cannot exceed 10 characters.", "Invalid Strength", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            medicationStrengthInput.Focus()
            Return False
        End If
        If medicationPriceInput.Text.Trim() <> "" Then
            Dim price As Decimal
            If Not Decimal.TryParse(medicationPriceInput.Text.Trim(), price) OrElse price < 0D Then
                MessageBox.Show("Please enter a valid non-negative price.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                medicationPriceInput.Focus()
                Return False
            End If
        End If
        Return True
    End Function

    Private Function MedicationNameExists(nameValue As String, excludedId As Integer) As Boolean
        Const sql As String = "SELECT COUNT(*) FROM dbo.MEDICATION WHERE UPPER(RTRIM(MEDICATIONNAME)) = UPPER(@Name) AND MEDICATIONID <> @Id"
        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(sql, connection)
                command.Parameters.Add("@Name", SqlDbType.Char, 50).Value = nameValue
                command.Parameters.Add("@Id", SqlDbType.Int).Value = excludedId
                connection.Open()
                Return CInt(command.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Private Sub CreateMedication(sender As Object, e As EventArgs)
        If Not ValidateMedication() Then Return
        If MedicationNameExists(medicationNameInput.Text.Trim(), 0) Then
            MessageBox.Show("A medication with this name already exists.", "Duplicate Medication", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            medicationNameInput.Focus()
            Return
        End If

        Const sql As String = "INSERT INTO dbo.MEDICATION (MEDICATIONID, MEDICATIONNAME, PRICE, STRENGTH) " &
                              "SELECT ISNULL(MAX(MEDICATIONID), 500) + 1, @Name, @Price, @Strength " &
                              "FROM dbo.MEDICATION WITH (UPDLOCK, HOLDLOCK)"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command)
                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Medication created successfully.", "Medication Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadMedications()
            ClearFields()
        Catch ex As Exception
            MessageBox.Show("Unable to create the medication." & Environment.NewLine & ex.Message, "Create Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub UpdateMedication(sender As Object, e As EventArgs)
        If selectedMedicationId = 0 Then
            MessageBox.Show("Please select a medication from the table first.", "No Medication Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidateMedication() Then Return
        If MedicationNameExists(medicationNameInput.Text.Trim(), selectedMedicationId) Then
            MessageBox.Show("A medication with this name already exists.", "Duplicate Medication", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Const sql As String = "UPDATE dbo.MEDICATION SET MEDICATIONNAME = @Name, PRICE = @Price, STRENGTH = @Strength WHERE MEDICATIONID = @Id"
        Try
            Using connection As New SqlConnection(connectionString)
                Using command As New SqlCommand(sql, connection)
                    AddParameters(command)
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = selectedMedicationId
                    connection.Open()
                    command.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Medication updated successfully.", "Medication Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadMedications(medicationSearchInput.Text.Trim())
            ClearFields()
        Catch ex As Exception
            MessageBox.Show("Unable to update the medication." & Environment.NewLine & ex.Message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AddParameters(command As SqlCommand)
        command.Parameters.Add("@Name", SqlDbType.Char, 50).Value = medicationNameInput.Text.Trim()
        If medicationPriceInput.Text.Trim() = "" Then
            command.Parameters.Add("@Price", SqlDbType.Decimal).Value = DBNull.Value
        Else
            Dim priceParameter As SqlParameter = command.Parameters.Add("@Price", SqlDbType.Decimal)
            priceParameter.Precision = 8
            priceParameter.Scale = 2
            priceParameter.Value = Decimal.Parse(medicationPriceInput.Text.Trim())
        End If
        If medicationStrengthInput.Text.Trim() = "" Then
            command.Parameters.Add("@Strength", SqlDbType.Char, 10).Value = DBNull.Value
        Else
            command.Parameters.Add("@Strength", SqlDbType.Char, 10).Value = medicationStrengthInput.Text.Trim()
        End If
    End Sub

    Private Sub MedicationSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = medicationGrid.Rows(e.RowIndex)
        selectedMedicationId = CInt(row.Cells("Medication ID").Value)
        medicationNameInput.Text = row.Cells("Medication Name").Value.ToString().Trim()
        If row.Cells("Strength").Value Is DBNull.Value Then
            medicationStrengthInput.Clear()
        Else
            medicationStrengthInput.Text = row.Cells("Strength").Value.ToString().Trim()
        End If
        If row.Cells("Price").Value Is DBNull.Value Then
            medicationPriceInput.Clear()
        Else
            medicationPriceInput.Text = CDec(row.Cells("Price").Value).ToString("0.00")
        End If
        medicationStatusLabel.Text = "Selected medication ID: " & selectedMedicationId
        medicationUpdateButton.Focus()
    End Sub

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadMedications(medicationSearchInput.Text.Trim())
    End Sub

    Private Sub RefreshMedications(sender As Object, e As EventArgs)
        medicationSearchInput.Clear()
        LoadMedications()
        medicationStatusLabel.Text = "Medication records refreshed."
    End Sub

    Private Sub ClearMedicationForm(sender As Object, e As EventArgs)
        ClearFields()
    End Sub

    Private Sub ClearFields()
        selectedMedicationId = 0
        medicationNameInput.Clear()
        medicationStrengthInput.Clear()
        medicationPriceInput.Clear()
        medicationGrid.ClearSelection()
        medicationStatusLabel.Text = "Ready to create a new medication."
        medicationNameInput.Focus()
    End Sub

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Close()
    End Sub
End Class
