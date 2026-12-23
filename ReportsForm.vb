Imports System.Configuration
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

Public Class ReportsForm
    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString

    Private reportType As ComboBox
    Private dateFilterCheck As CheckBox
    Private dateFrom As DateTimePicker
    Private dateTo As DateTimePicker
    Private reportSearch As TextBox
    Private reportGrid As DataGridView
    Private reportTitle As Label
    Private reportSummary As Label

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadReportTypes()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout()
        Controls.Clear()

        Text = "CarePoint - System Reports"
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1280, 790)
        MinimumSize = New Size(1120, 700)
        BackColor = Color.FromArgb(242, 245, 248)
        Font = New Font("Segoe UI", 9.0F)

        Dim header As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 92,
            .BackColor = Color.FromArgb(23, 29, 38)
        }
        header.Controls.Add(New Label With {
            .Text = "SYSTEM REPORTS",
            .Location = New Point(38, 22),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.White
        })
        header.Controls.Add(New Label With {
            .Text = "View, filter and export hospital operational reports",
            .Location = New Point(41, 58),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(170, 180, 192)
        })
        Dim backButton As Button = MakeButton("BACK TO DASHBOARD", 1050, 26, 180, Color.FromArgb(23, 29, 38))
        backButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        backButton.FlatAppearance.BorderSize = 1
        backButton.FlatAppearance.BorderColor = Color.FromArgb(80, 91, 105)
        AddHandler backButton.Click, AddressOf BackToDashboard
        header.Controls.Add(backButton)
        Controls.Add(header)
        AddHandler header.Resize, Sub(sender As Object, e As EventArgs)
                                      backButton.Left = header.ClientSize.Width - backButton.Width - 35
                                  End Sub

        Dim filterPanel As New Panel With {
            .Location = New Point(25, 112),
            .Size = New Size(1215, 145),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        filterPanel.Controls.Add(New Label With {
            .Text = "Report Filters",
            .Location = New Point(20, 15),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        })

        AddFieldLabel(filterPanel, "Report type *", 20, 52)
        reportType = New ComboBox With {
            .Location = New Point(20, 73),
            .Size = New Size(270, 28),
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        AddHandler reportType.SelectedIndexChanged, AddressOf ReportTypeChanged
        filterPanel.Controls.Add(reportType)

        dateFilterCheck = New CheckBox With {
            .Text = "Filter by date",
            .Location = New Point(315, 51),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        }
        AddHandler dateFilterCheck.CheckedChanged, AddressOf DateFilterChanged
        filterPanel.Controls.Add(dateFilterCheck)

        AddFieldLabel(filterPanel, "From", 315, 76)
        dateFrom = New DateTimePicker With {
            .Location = New Point(360, 72),
            .Size = New Size(145, 27),
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd MMM yyyy",
            .Value = Date.Today.AddMonths(-1),
            .Enabled = False
        }
        filterPanel.Controls.Add(dateFrom)

        AddFieldLabel(filterPanel, "To", 520, 76)
        dateTo = New DateTimePicker With {
            .Location = New Point(550, 72),
            .Size = New Size(145, 27),
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd MMM yyyy",
            .Value = Date.Today,
            .Enabled = False
        }
        filterPanel.Controls.Add(dateTo)

        Dim loadButton As Button = MakeButton("LOAD REPORT", 730, 65, 145, Color.FromArgb(0, 120, 212))
        Dim clearButton As Button = MakeButton("CLEAR", 885, 65, 120, Color.FromArgb(75, 94, 117))
        Dim exportButton As Button = MakeButton("EXPORT CSV", 1015, 65, 165, Color.FromArgb(15, 143, 126))
        exportButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        clearButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        loadButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler loadButton.Click, AddressOf LoadSelectedReport
        AddHandler clearButton.Click, AddressOf ClearReport
        AddHandler exportButton.Click, AddressOf ExportReport
        filterPanel.Controls.Add(loadButton)
        filterPanel.Controls.Add(clearButton)
        filterPanel.Controls.Add(exportButton)
        Controls.Add(filterPanel)

        Dim resultsPanel As New Panel With {
            .Location = New Point(25, 275),
            .Size = New Size(1215, 450),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        reportTitle = New Label With {
            .Text = "Report Results",
            .Location = New Point(20, 16),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 41, 55)
        }
        resultsPanel.Controls.Add(reportTitle)

        reportSearch = New TextBox With {
            .Location = New Point(20, 52),
            .Size = New Size(945, 27),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .Enabled = False
        }
        AddHandler reportSearch.TextChanged, AddressOf SearchChanged
        resultsPanel.Controls.Add(reportSearch)
        Dim refreshButton As Button = MakeButton("REFRESH", 985, 49, 195, Color.FromArgb(0, 120, 212))
        refreshButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler refreshButton.Click, AddressOf RefreshReport
        resultsPanel.Controls.Add(refreshButton)
        resultsPanel.Controls.Add(New Label With {
            .Text = "Search within the selected report",
            .Location = New Point(20, 82),
            .AutoSize = True,
            .ForeColor = Color.Gray
        })

        reportGrid = New DataGridView With {
            .Location = New Point(20, 108),
            .Size = New Size(1160, 285),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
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
        StyleGrid(reportGrid)
        resultsPanel.Controls.Add(reportGrid)

        reportSummary = New Label With {
            .Text = "No report loaded.",
            .Location = New Point(20, 407),
            .Size = New Size(1160, 24),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(75, 94, 117)
        }
        resultsPanel.Controls.Add(reportSummary)
        Controls.Add(resultsPanel)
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
        grid.RowTemplate.Height = 32
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250)
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251)
        grid.GridColor = Color.FromArgb(224, 229, 235)
    End Sub

    Private Sub LoadReportTypes()
        reportType.Items.Clear()
        If CurrentUser.RoleName = "Admin" Then
            reportType.Items.AddRange(New Object() {
                "Patient Directory",
                "Doctor Directory",
                "Outpatient Visits",
                "Admissions",
                "Billing",
                "Prescriptions",
                "Medication Catalog"
            })
        Else
            reportType.Items.AddRange(New Object() {
                "Patient Directory",
                "Outpatient Visits",
                "Prescriptions",
                "Medication Catalog"
            })
        End If
        If reportType.Items.Count > 0 Then reportType.SelectedIndex = 0
    End Sub

    Private Sub ReportTypeChanged(sender As Object, e As EventArgs)
        Dim supportsDate As Boolean = ReportSupportsDate()
        dateFilterCheck.Enabled = supportsDate
        If Not supportsDate Then dateFilterCheck.Checked = False
    End Sub

    Private Function ReportSupportsDate() As Boolean
        If reportType.SelectedItem Is Nothing Then Return False
        Dim selectedReport As String = reportType.SelectedItem.ToString()
        Return selectedReport = "Outpatient Visits" OrElse
               selectedReport = "Admissions" OrElse
               selectedReport = "Billing" OrElse
               selectedReport = "Prescriptions"
    End Function

    Private Sub DateFilterChanged(sender As Object, e As EventArgs)
        dateFrom.Enabled = dateFilterCheck.Checked
        dateTo.Enabled = dateFilterCheck.Checked
    End Sub

    Private Sub LoadSelectedReport(sender As Object, e As EventArgs)
        LoadReportData(reportSearch.Text.Trim())
    End Sub

    Private Sub LoadReportData(Optional searchText As String = "")
        If reportType.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a report type.", "Report Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If dateFilterCheck.Checked AndAlso dateFrom.Value.Date > dateTo.Value.Date Then
            MessageBox.Show("The From date cannot be later than the To date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedReport As String = reportType.SelectedItem.ToString()
        Dim sql As String = GetReportSql(selectedReport)
        If sql = "" Then Return

        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(sql, connection)
                    adapter.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                    adapter.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                    adapter.SelectCommand.Parameters.Add("@UseDates", SqlDbType.Bit).Value = dateFilterCheck.Checked
                    adapter.SelectCommand.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = dateFrom.Value.Date
                    adapter.SelectCommand.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = dateTo.Value.Date
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    reportGrid.DataSource = table
                    reportTitle.Text = selectedReport & " Report"
                    reportSearch.Enabled = True
                    FormatReportColumns()
                    UpdateSummary(selectedReport, table)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load the selected report." & Environment.NewLine & ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetReportSql(selectedReport As String) As String
        Select Case selectedReport
            Case "Patient Directory"
                Return "SELECT PATIENTID [Patient ID],RTRIM(FIRSTNAME)+' '+RTRIM(LASTNAME) [Patient Name]," &
                       "CASE GENDER WHEN 'M' THEN 'Male' WHEN 'F' THEN 'Female' ELSE RTRIM(ISNULL(GENDER,'')) END Gender," &
                       "DATEOFBIRTH [Date of Birth],RTRIM(ISNULL(PHONE,'')) Phone,RTRIM(ISNULL(ADDRESS,'')) Address," &
                       "RTRIM(ISNULL(BLOODTYPE,'')) [Blood Type],RTRIM(ISNULL(EMERGENCYCONTACT,'')) [Emergency Contact] " &
                       "FROM dbo.PATIENT WHERE @Search='' OR CONVERT(varchar(20),PATIENTID) LIKE @Pattern " &
                       "OR RTRIM(FIRSTNAME) LIKE @Pattern OR RTRIM(LASTNAME) LIKE @Pattern OR RTRIM(ISNULL(PHONE,'')) LIKE @Pattern " &
                       "ORDER BY FIRSTNAME,LASTNAME"

            Case "Doctor Directory"
                Return "SELECT d.DOCTORID [Doctor ID],'Dr. '+RTRIM(d.FIRSTNAME)+' '+RTRIM(d.LASTNAME) Doctor," &
                       "RTRIM(ISNULL(d.SPECIALTY,'')) Specialty,RTRIM(ISNULL(dep.DEPARTMENTNAME,'')) Department," &
                       "RTRIM(ISNULL(d.PHONE,'')) Phone,RTRIM(ISNULL(d.EMAIL,'')) Email,d.HIREDATE [Hire Date] " &
                       "FROM dbo.DOCTOR d LEFT JOIN dbo.DEPARTMENT dep ON d.DEPARTMENTID=dep.DEPARTMENTID " &
                       "WHERE @Search='' OR CONVERT(varchar(20),d.DOCTORID) LIKE @Pattern OR RTRIM(d.FIRSTNAME) LIKE @Pattern " &
                       "OR RTRIM(d.LASTNAME) LIKE @Pattern OR RTRIM(ISNULL(d.SPECIALTY,'')) LIKE @Pattern " &
                       "OR RTRIM(ISNULL(dep.DEPARTMENTNAME,'')) LIKE @Pattern ORDER BY d.FIRSTNAME,d.LASTNAME"

            Case "Outpatient Visits"
                Return "SELECT o.OUTPATIENTID [Visit ID],RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME) Patient," &
                       "'Dr. '+RTRIM(ISNULL(d.FIRSTNAME,''))+' '+RTRIM(ISNULL(d.LASTNAME,'')) Doctor," &
                       "RTRIM(ISNULL(dep.DEPARTMENTNAME,'')) Department,o.VISITDATE [Visit Date],o.VISITTIME [Visit Time]," &
                       "RTRIM(ISNULL(o.VISITREASON,'')) Reason,RTRIM(ISNULL(o.VISITSTATUS,'')) Status " &
                       "FROM dbo.OUTPATIENT o INNER JOIN dbo.PATIENT p ON o.PATIENTID=p.PATIENTID " &
                       "LEFT JOIN dbo.DOCTOR d ON o.DOCTORID=d.DOCTORID LEFT JOIN dbo.DEPARTMENT dep ON o.DEPARTMENTID=dep.DEPARTMENTID " &
                       "WHERE (@UseDates=0 OR (o.VISITDATE>=@DateFrom AND o.VISITDATE<DATEADD(day,1,@DateTo))) " &
                       "AND (@Search='' OR CONVERT(varchar(20),o.OUTPATIENTID) LIKE @Pattern OR RTRIM(p.FIRSTNAME) LIKE @Pattern " &
                       "OR RTRIM(p.LASTNAME) LIKE @Pattern OR RTRIM(ISNULL(o.VISITREASON,'')) LIKE @Pattern OR RTRIM(ISNULL(o.VISITSTATUS,'')) LIKE @Pattern) " &
                       "ORDER BY o.VISITDATE DESC,o.OUTPATIENTID DESC"

            Case "Admissions"
                Return "SELECT a.ADMISSIONID [Admission ID],RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME) Patient," &
                       "'Dr. '+RTRIM(ISNULL(d.FIRSTNAME,''))+' '+RTRIM(ISNULL(d.LASTNAME,'')) Doctor,a.ROOMID [Room ID],a.BILLID [Bill ID]," &
                       "a.ADMISSIONDATE [Admission Date],a.DISCHARGEDATE [Discharge Date],RTRIM(ISNULL(a.STATUS,'')) Status " &
                       "FROM dbo.ADMISSION a INNER JOIN dbo.PATIENT p ON a.PATIENTID=p.PATIENTID " &
                       "LEFT JOIN dbo.DOCTOR d ON a.DOCTORID=d.DOCTORID " &
                       "WHERE (@UseDates=0 OR (a.ADMISSIONDATE>=@DateFrom AND a.ADMISSIONDATE<DATEADD(day,1,@DateTo))) " &
                       "AND (@Search='' OR CONVERT(varchar(20),a.ADMISSIONID) LIKE @Pattern OR RTRIM(p.FIRSTNAME) LIKE @Pattern " &
                       "OR RTRIM(p.LASTNAME) LIKE @Pattern OR RTRIM(ISNULL(a.STATUS,'')) LIKE @Pattern) " &
                       "ORDER BY a.ADMISSIONDATE DESC,a.ADMISSIONID DESC"

            Case "Billing"
                Return "SELECT b.BILLID [Bill ID],b.ADMISSIONID [Admission ID],RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME) Patient," &
                       "b.BILLAMOUNT Amount,COALESCE(RTRIM(b.MODEOFPAYMENT),'Not paid') [Payment Method],b.DATEOFPAYMENT [Payment Date] " &
                       "FROM dbo.BILLS b INNER JOIN dbo.PATIENT p ON b.PATIENTID=p.PATIENTID " &
                       "WHERE (@UseDates=0 OR (b.DATEOFPAYMENT>=@DateFrom AND b.DATEOFPAYMENT<DATEADD(day,1,@DateTo))) " &
                       "AND (@Search='' OR CONVERT(varchar(20),b.BILLID) LIKE @Pattern OR RTRIM(p.FIRSTNAME) LIKE @Pattern " &
                       "OR RTRIM(p.LASTNAME) LIKE @Pattern OR RTRIM(ISNULL(b.MODEOFPAYMENT,'')) LIKE @Pattern) " &
                       "ORDER BY b.BILLID DESC"

            Case "Prescriptions"
                Return "SELECT pr.PRESCRIPTIONID [Prescription ID],RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME) Patient," &
                       "'Dr. '+RTRIM(ISNULL(d.FIRSTNAME,''))+' '+RTRIM(ISNULL(d.LASTNAME,'')) Doctor,pr.PRESCRIPTIONDATE [Prescription Date]," &
                       "RTRIM(ISNULL(pr.NOTES,'')) Notes,COUNT(pm.MEDICATIONID) [Medication Count] " &
                       "FROM dbo.PRESCRIPTION pr INNER JOIN dbo.PATIENT p ON pr.PATIENTID=p.PATIENTID " &
                       "LEFT JOIN dbo.DOCTOR d ON pr.DOCTORID=d.DOCTORID LEFT JOIN dbo.PRESCRIPTION_MEDICATION pm ON pr.PRESCRIPTIONID=pm.PRESCRIPTIONID " &
                       "WHERE (@UseDates=0 OR (pr.PRESCRIPTIONDATE>=@DateFrom AND pr.PRESCRIPTIONDATE<DATEADD(day,1,@DateTo))) " &
                       "AND (@Search='' OR CONVERT(varchar(20),pr.PRESCRIPTIONID) LIKE @Pattern OR RTRIM(p.FIRSTNAME) LIKE @Pattern " &
                       "OR RTRIM(p.LASTNAME) LIKE @Pattern OR RTRIM(ISNULL(pr.NOTES,'')) LIKE @Pattern) " &
                       "GROUP BY pr.PRESCRIPTIONID,p.FIRSTNAME,p.LASTNAME,d.FIRSTNAME,d.LASTNAME,pr.PRESCRIPTIONDATE,pr.NOTES " &
                       "ORDER BY pr.PRESCRIPTIONID DESC"

            Case "Medication Catalog"
                Return "SELECT MEDICATIONID [Medication ID],RTRIM(MEDICATIONNAME) [Medication Name]," &
                       "RTRIM(ISNULL(STRENGTH,'')) Strength,PRICE Price FROM dbo.MEDICATION " &
                       "WHERE @Search='' OR CONVERT(varchar(20),MEDICATIONID) LIKE @Pattern OR RTRIM(MEDICATIONNAME) LIKE @Pattern " &
                       "OR RTRIM(ISNULL(STRENGTH,'')) LIKE @Pattern ORDER BY MEDICATIONNAME"
        End Select
        Return ""
    End Function

    Private Sub FormatReportColumns()
        For Each column As DataGridViewColumn In reportGrid.Columns
            If column.Name.Contains("Date") Then column.DefaultCellStyle.Format = "dd MMM yyyy"
            If column.Name = "Amount" OrElse column.Name = "Price" Then column.DefaultCellStyle.Format = "N2"
        Next
        reportGrid.ClearSelection()
    End Sub

    Private Sub UpdateSummary(selectedReport As String, table As DataTable)
        Dim text As String = "Records: " & table.Rows.Count
        If selectedReport = "Billing" AndAlso table.Columns.Contains("Amount") Then
            Dim total As Decimal = 0D
            For Each row As DataRow In table.Rows
                If row("Amount") IsNot DBNull.Value Then total += Convert.ToDecimal(row("Amount"))
            Next
            text &= "    |    Total billed: " & total.ToString("N2")
        End If
        reportSummary.Text = text
    End Sub

    Private Sub SearchChanged(sender As Object, e As EventArgs)
        If reportSearch.Enabled AndAlso reportGrid.DataSource IsNot Nothing Then LoadReportData(reportSearch.Text.Trim())
    End Sub

    Private Sub RefreshReport(sender As Object, e As EventArgs)
        If reportGrid.DataSource Is Nothing Then Return
        reportSearch.Clear()
        LoadReportData()
    End Sub

    Private Sub ClearReport(sender As Object, e As EventArgs)
        reportGrid.DataSource = Nothing
        reportSearch.Clear()
        reportSearch.Enabled = False
        dateFilterCheck.Checked = False
        reportTitle.Text = "Report Results"
        reportSummary.Text = "No report loaded."
    End Sub

    Private Sub ExportReport(sender As Object, e As EventArgs)
        Dim table As DataTable = TryCast(reportGrid.DataSource, DataTable)
        If table Is Nothing OrElse table.Rows.Count = 0 Then
            MessageBox.Show("Please load a report before exporting.", "No Report Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Using dialog As New SaveFileDialog()
            dialog.Filter = "CSV file (*.csv)|*.csv"
            dialog.FileName = reportType.SelectedItem.ToString().Replace(" ", "_") & "_" & Date.Now.ToString("yyyyMMdd") & ".csv"
            If dialog.ShowDialog() <> DialogResult.OK Then Return
            Using writer As New StreamWriter(dialog.FileName, False, New UTF8Encoding(True))
                Dim headers As New List(Of String)()
                For Each column As DataColumn In table.Columns
                    headers.Add(CsvValue(column.ColumnName))
                Next
                writer.WriteLine(String.Join(",", headers))
                For Each row As DataRow In table.Rows
                    Dim values As New List(Of String)()
                    For Each column As DataColumn In table.Columns
                        values.Add(CsvValue(If(row(column) Is DBNull.Value, "", row(column).ToString())))
                    Next
                    writer.WriteLine(String.Join(",", values))
                Next
            End Using
            MessageBox.Show("Report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Using
    End Sub

    Private Function CsvValue(value As String) As String
        Dim quote As String = ChrW(34)
        Return quote & value.Replace(quote, quote & quote) & quote
    End Function

    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim dashboard As New MainMenuForm()
        dashboard.Show()
        Close()
    End Sub
End Class
