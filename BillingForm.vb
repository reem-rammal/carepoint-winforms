Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class BillingForm
    Private ReadOnly connectionString As String = ConfigurationManager.ConnectionStrings("HospitalDB").ConnectionString
    Private selectedBillId As Integer
    Private billAdmission, billPatient, paymentMethod As ComboBox
    Private billAmount, billSearch As TextBox
    Private paymentDate As DateTimePicker
    Private billGrid As DataGridView
    Private billStatusLabel As Label
    Private billUpdateButton As Button

    Public Sub New()
        InitializeComponent()
        BuildInterface()
        LoadLookups()
        LoadBills()
    End Sub

    Private Sub BuildInterface()
        SuspendLayout() : Controls.Clear()
        Text = "CarePoint - Billing Management" : StartPosition = FormStartPosition.CenterScreen
        Size = New Size(1220, 760) : MinimumSize = New Size(1050, 690)
        BackColor = Color.FromArgb(242, 245, 248) : Font = New Font("Segoe UI", 9.0F)

        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 92, .BackColor = Color.FromArgb(23, 29, 38)}
        header.Controls.Add(New Label With {.Text = "BILLING MANAGEMENT", .Location = New Point(38, 22), .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold), .ForeColor = Color.White})
        header.Controls.Add(New Label With {.Text = "Create, link and maintain patient billing records", .Location = New Point(41, 58),
            .AutoSize = True, .ForeColor = Color.FromArgb(170, 180, 192)})
        Dim backButton As New Button With {.Text = "BACK TO DASHBOARD", .Size = New Size(172, 40), .Location = New Point(900, 26),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right, .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(23, 29, 38),
            .ForeColor = Color.White, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .Cursor = Cursors.Hand}
        backButton.FlatAppearance.BorderColor = Color.FromArgb(80, 91, 105)
        AddHandler backButton.Click, AddressOf BackToDashboard : header.Controls.Add(backButton) : Controls.Add(header)
        AddHandler header.Resize, Sub(s As Object, e As EventArgs) backButton.Left = header.ClientSize.Width - backButton.Width - 35
        backButton.Left = header.ClientSize.Width - backButton.Width - 35

        Dim details As New Panel With {.Location = New Point(30, 117), .Size = New Size(410, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left, .BackColor = Color.White, .BorderStyle = BorderStyle.FixedSingle}
        details.Controls.Add(New Label With {.Text = "Bill Details", .Location = New Point(24, 20), .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(31, 41, 55)})
        billAdmission = CreateCombo(details, "Admission (optional)", 24, 64, 358)
        billAdmission.DropDownStyle = ComboBoxStyle.DropDown : billAdmission.AutoCompleteMode = AutoCompleteMode.SuggestAppend : billAdmission.AutoCompleteSource = AutoCompleteSource.ListItems
        AddHandler billAdmission.SelectedIndexChanged, AddressOf AdmissionChanged
        billPatient = CreateCombo(details, "Patient *", 24, 124, 358)
        billPatient.DropDownStyle = ComboBoxStyle.DropDown : billPatient.AutoCompleteMode = AutoCompleteMode.SuggestAppend : billPatient.AutoCompleteSource = AutoCompleteSource.ListItems
        billAmount = CreateText(details, "Amount *", 24, 184, 358)
        paymentMethod = CreateCombo(details, "Payment method", 24, 244, 358)
        paymentMethod.Items.AddRange(New Object() {"-- Not paid --", "Cash", "Card", "Insurance", "Bank Transfer", "Other"}) : paymentMethod.SelectedIndex = 0
        AddLabel(details, "Payment date", 24, 304)
        paymentDate = New DateTimePicker With {.Location = New Point(24, 325), .Size = New Size(358, 27),
            .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd MMM yyyy", .ShowCheckBox = True, .Checked = False, .MaxDate = Date.Today}
        details.Controls.Add(paymentDate)
        Dim addButton As Button = MakeActionButton("CREATE BILL", 24, 390, 172, Color.FromArgb(0, 120, 212))
        billUpdateButton = MakeActionButton("UPDATE", 210, 390, 172, Color.FromArgb(15, 143, 126))
        Dim clearButton As Button = MakeActionButton("CLEAR", 24, 440, 358, Color.FromArgb(75, 94, 117))
        AddHandler addButton.Click, AddressOf CreateBill : AddHandler billUpdateButton.Click, AddressOf UpdateBill : AddHandler clearButton.Click, AddressOf ClearBillForm
        details.Controls.Add(addButton) : details.Controls.Add(billUpdateButton) : details.Controls.Add(clearButton)
        billStatusLabel = New Label With {.Text = "Ready to create a new bill.", .Location = New Point(24, 498), .Size = New Size(358, 24), .ForeColor = Color.FromArgb(90, 101, 116)}
        details.Controls.Add(billStatusLabel) : Controls.Add(details)

        Dim list As New Panel With {.Location = New Point(462, 117), .Size = New Size(718, 570),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right, .BackColor = Color.White, .BorderStyle = BorderStyle.FixedSingle}
        list.Controls.Add(New Label With {.Text = "Billing Records", .Location = New Point(22, 20), .AutoSize = True,
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(31, 41, 55)})
        billSearch = New TextBox With {.Location = New Point(22, 63), .Size = New Size(520, 28), .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right}
        AddHandler billSearch.TextChanged, AddressOf SearchChanged : list.Controls.Add(billSearch)
        Dim refresh As Button = MakeActionButton("REFRESH", 560, 60, 132, Color.FromArgb(0, 120, 212))
        refresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right : AddHandler refresh.Click, AddressOf RefreshBills : list.Controls.Add(refresh)
        list.Controls.Add(New Label With {.Text = "Search by patient, payment method, admission ID or bill ID", .Location = New Point(22, 94), .AutoSize = True, .ForeColor = Color.Gray})
        billGrid = New DataGridView With {.Location = New Point(22, 124), .Size = New Size(670, 397),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right, .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None, .ReadOnly = True, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False,
            .MultiSelect = False, .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .RowHeadersVisible = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, .EnableHeadersVisualStyles = False}
        StyleGrid(billGrid) : AddHandler billGrid.CellClick, AddressOf BillSelected : list.Controls.Add(billGrid)
        list.Controls.Add(New Label With {.Text = "Select a row to view or update a billing record.", .Location = New Point(22, 535), .AutoSize = True, .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left, .ForeColor = Color.Gray})
        Controls.Add(list) : ResumeLayout(False)
    End Sub

    Private Sub AddLabel(parent As Control, textValue As String, x As Integer, y As Integer)
        parent.Controls.Add(New Label With {.Text = textValue, .Location = New Point(x, y), .AutoSize = True, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Color.FromArgb(55, 65, 81)})
    End Sub
    Private Function CreateCombo(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As ComboBox
        AddLabel(parent, labelText, x, y) : Dim c As New ComboBox With {.Location = New Point(x, y + 21), .Size = New Size(width, 28), .DropDownStyle = ComboBoxStyle.DropDownList} : parent.Controls.Add(c) : Return c
    End Function
    Private Function CreateText(parent As Control, labelText As String, x As Integer, y As Integer, width As Integer) As TextBox
        AddLabel(parent, labelText, x, y) : Dim t As New TextBox With {.Location = New Point(x, y + 21), .Size = New Size(width, 27)} : parent.Controls.Add(t) : Return t
    End Function
    Private Function MakeActionButton(textValue As String, x As Integer, y As Integer, width As Integer, colorValue As Color) As Button
        Dim b As New Button With {.Text = textValue, .Location = New Point(x, y), .Size = New Size(width, 38), .BackColor = colorValue,
            .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .Cursor = Cursors.Hand}
        b.FlatAppearance.BorderSize = 0 : Return b
    End Function
    Private Sub StyleGrid(g As DataGridView)
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55) : g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        g.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold) : g.ColumnHeadersHeight = 38 : g.RowTemplate.Height = 34
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 234, 250) : g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 55)
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251) : g.GridColor = Color.FromArgb(224, 229, 235)
    End Sub

    Private Sub LoadLookups()
        LoadLookup(billPatient, "SELECT PATIENTID Id,RTRIM(FIRSTNAME)+' '+RTRIM(LASTNAME)+' (ID: '+CONVERT(varchar(12),PATIENTID)+')' DisplayName FROM dbo.PATIENT ORDER BY FIRSTNAME,LASTNAME", "-- Select patient --")
        LoadLookup(billAdmission, "SELECT a.ADMISSIONID Id,'Admission '+CONVERT(varchar(12),a.ADMISSIONID)+' - '+RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME)+' ('+RTRIM(ISNULL(a.STATUS,''))+')' DisplayName FROM dbo.ADMISSION a INNER JOIN dbo.PATIENT p ON a.PATIENTID=p.PATIENTID ORDER BY a.ADMISSIONID DESC", "-- No admission --")
    End Sub
    Private Sub LoadLookup(combo As ComboBox, sql As String, blankText As String)
        Using cn As New SqlConnection(connectionString) : Using da As New SqlDataAdapter(sql, cn)
                Dim dt As New DataTable() : da.Fill(dt) : Dim r As DataRow = dt.NewRow() : r("Id") = 0 : r("DisplayName") = blankText : dt.Rows.InsertAt(r, 0)
                combo.DataSource = dt : combo.DisplayMember = "DisplayName" : combo.ValueMember = "Id" : combo.SelectedIndex = 0
            End Using : End Using
    End Sub
    Private Function SelectedId(combo As ComboBox) As Integer
        If combo.SelectedValue Is Nothing OrElse TypeOf combo.SelectedValue Is DataRowView Then Return 0
        Dim id As Integer
        If Integer.TryParse(combo.SelectedValue.ToString(), id) Then
            Return id
        Else
            Return 0
        End If
    End Function
    Private Sub AdmissionChanged(sender As Object, e As EventArgs)
        Dim id As Integer = SelectedId(billAdmission) : If id = 0 Then Return
        Using cn As New SqlConnection(connectionString) : Using cmd As New SqlCommand("SELECT PATIENTID FROM dbo.ADMISSION WHERE ADMISSIONID=@Id", cn)
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id : cn.Open() : Dim value As Object = cmd.ExecuteScalar()
                If value IsNot Nothing Then billPatient.SelectedValue = CInt(value)
            End Using : End Using
    End Sub
    Private Function ValidateBill() As Boolean
        If SelectedId(billPatient) = 0 Then MessageBox.Show("Please select a patient.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        Dim amount As Decimal
        If Not Decimal.TryParse(billAmount.Text.Trim(), amount) OrElse amount <= 0 Then MessageBox.Show("Enter a valid amount greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        If paymentMethod.SelectedIndex > 0 AndAlso Not paymentDate.Checked Then MessageBox.Show("Select a payment date for a paid bill.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        If paymentMethod.SelectedIndex = 0 AndAlso paymentDate.Checked Then MessageBox.Show("Select a payment method or clear the payment date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return False
        Return True
    End Function

    Private Sub CreateBill(sender As Object, e As EventArgs)
        If Not ValidateBill() Then Return
        Try
            Using cn As New SqlConnection(connectionString) : cn.Open() : Using tr = cn.BeginTransaction()
                    Dim cmd As New SqlCommand("INSERT INTO dbo.BILLS(ADMISSIONID,PATIENTID,BILLAMOUNT,MODEOFPAYMENT,DATEOFPAYMENT) VALUES(@AdmissionId,@PatientId,@Amount,@Method,@PaymentDate); SELECT CAST(SCOPE_IDENTITY() AS int);", cn, tr)
                    AddParameters(cmd) : Dim newId As Integer = CInt(cmd.ExecuteScalar())
                    If SelectedId(billAdmission) > 0 Then LinkAdmission(cn, tr, SelectedId(billAdmission), newId)
                    tr.Commit() : MessageBox.Show("Bill created successfully." & Environment.NewLine & "Bill ID: " & newId, "Bill Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using : End Using
            ClearFields() : LoadBills(billSearch.Text.Trim())
        Catch ex As Exception : MessageBox.Show("Unable to create the bill." & Environment.NewLine & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error) : End Try
    End Sub
    Private Sub UpdateBill(sender As Object, e As EventArgs)
        If selectedBillId = 0 Then MessageBox.Show("Select a bill before updating.", "No Bill Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning) : Return
        If Not ValidateBill() Then Return
        Try
            Using cn As New SqlConnection(connectionString) : cn.Open() : Using tr = cn.BeginTransaction()
                    Dim clearOld As New SqlCommand("UPDATE dbo.ADMISSION SET BILLID=NULL WHERE BILLID=@BillId", cn, tr) : clearOld.Parameters.Add("@BillId", SqlDbType.Int).Value = selectedBillId : clearOld.ExecuteNonQuery()
                    Dim cmd As New SqlCommand("UPDATE dbo.BILLS SET ADMISSIONID=@AdmissionId,PATIENTID=@PatientId,BILLAMOUNT=@Amount,MODEOFPAYMENT=@Method,DATEOFPAYMENT=@PaymentDate WHERE BILLID=@BillId", cn, tr)
                    AddParameters(cmd) : cmd.Parameters.Add("@BillId", SqlDbType.Int).Value = selectedBillId : cmd.ExecuteNonQuery()
                    If SelectedId(billAdmission) > 0 Then LinkAdmission(cn, tr, SelectedId(billAdmission), selectedBillId)
                    tr.Commit()
                End Using : End Using
            MessageBox.Show("Bill updated successfully.", "Bill Updated", MessageBoxButtons.OK, MessageBoxIcon.Information) : ClearFields() : LoadBills(billSearch.Text.Trim())
        Catch ex As Exception : MessageBox.Show("Unable to update the bill." & Environment.NewLine & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error) : End Try
    End Sub
    Private Sub LinkAdmission(cn As SqlConnection, tr As SqlTransaction, admissionId As Integer, billId As Integer)
        Dim cmd As New SqlCommand("UPDATE dbo.ADMISSION SET BILLID=@BillId WHERE ADMISSIONID=@AdmissionId", cn, tr)
        cmd.Parameters.Add("@BillId", SqlDbType.Int).Value = billId : cmd.Parameters.Add("@AdmissionId", SqlDbType.Int).Value = admissionId : cmd.ExecuteNonQuery()
    End Sub
    Private Sub AddParameters(cmd As SqlCommand)
        cmd.Parameters.Add("@AdmissionId", SqlDbType.Int).Value = If(SelectedId(billAdmission) = 0, CType(DBNull.Value, Object), SelectedId(billAdmission))
        cmd.Parameters.Add("@PatientId", SqlDbType.Int).Value = SelectedId(billPatient) : cmd.Parameters.Add("@Amount", SqlDbType.Float).Value = Decimal.Parse(billAmount.Text.Trim())
        cmd.Parameters.Add("@Method", SqlDbType.Char, 30).Value = If(paymentMethod.SelectedIndex = 0, CType(DBNull.Value, Object), paymentMethod.Text)
        cmd.Parameters.Add("@PaymentDate", SqlDbType.DateTime).Value = If(paymentDate.Checked, CType(paymentDate.Value.Date, Object), DBNull.Value)
    End Sub

    Private Sub LoadBills(Optional searchText As String = "")
        Const sql As String = "SELECT b.BILLID [Bill ID],b.ADMISSIONID [Admission ID],b.PATIENTID [Patient ID],RTRIM(p.FIRSTNAME)+' '+RTRIM(p.LASTNAME) Patient,b.BILLAMOUNT Amount,COALESCE(RTRIM(b.MODEOFPAYMENT),'Not paid') [Payment Method],b.DATEOFPAYMENT [Payment Date] FROM dbo.BILLS b LEFT JOIN dbo.PATIENT p ON b.PATIENTID=p.PATIENTID WHERE @Search='' OR CONVERT(varchar(20),b.BILLID) LIKE @Pattern OR CONVERT(varchar(20),b.ADMISSIONID) LIKE @Pattern OR RTRIM(p.FIRSTNAME) LIKE @Pattern OR RTRIM(p.LASTNAME) LIKE @Pattern OR RTRIM(b.MODEOFPAYMENT) LIKE @Pattern ORDER BY b.BILLID DESC"
        Using cn As New SqlConnection(connectionString) : Using da As New SqlDataAdapter(sql, cn)
                da.SelectCommand.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value = searchText
                da.SelectCommand.Parameters.Add("@Pattern", SqlDbType.VarChar, 104).Value = "%" & searchText & "%"
                Dim dt As New DataTable() : da.Fill(dt) : billGrid.DataSource = dt
            End Using : End Using
        If billGrid.Columns.Contains("Patient ID") Then billGrid.Columns("Patient ID").Visible = False
        If billGrid.Columns.Contains("Payment Date") Then billGrid.Columns("Payment Date").DefaultCellStyle.Format = "dd MMM yyyy"
        If billGrid.Columns.Contains("Amount") Then billGrid.Columns("Amount").DefaultCellStyle.Format = "N2"
        billGrid.ClearSelection()
    End Sub
    Private Sub BillSelected(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim r = billGrid.Rows(e.RowIndex) : selectedBillId = CInt(r.Cells("Bill ID").Value)
        SetCombo(billAdmission, r.Cells("Admission ID").Value) : SetCombo(billPatient, r.Cells("Patient ID").Value) : billAmount.Text = r.Cells("Amount").Value.ToString()
        Dim methodText As String = If(
            r.Cells("Payment Method").Value Is DBNull.Value,
            "Not paid",
            r.Cells("Payment Method").Value.ToString().Trim()
        )

        If methodText = "Not paid" Then
            paymentMethod.SelectedIndex = 0
        ElseIf paymentMethod.Items.Contains(methodText) Then
            paymentMethod.SelectedItem = methodText
        End If
        If r.Cells("Payment Date").Value IsNot DBNull.Value Then
            paymentDate.Value = CDate(r.Cells("Payment Date").Value)
            paymentDate.Checked = True
        Else
            paymentDate.Checked = False
        End If
        billStatusLabel.Text = "Selected bill ID: " & selectedBillId : billUpdateButton.Focus()
    End Sub
    Private Sub SetCombo(c As ComboBox, v As Object)
        If v IsNot Nothing AndAlso v IsNot DBNull.Value Then
            c.SelectedValue = CInt(v)
        Else
            c.SelectedIndex = 0
        End If
    End Sub
    Private Sub SearchChanged(sender As Object, e As EventArgs)
        LoadBills(billSearch.Text.Trim())
    End Sub

    Private Sub RefreshBills(sender As Object, e As EventArgs)
        billSearch.Clear()
        LoadLookups()
        LoadBills()
        billStatusLabel.Text = "Billing records refreshed."
    End Sub

    Private Sub ClearBillForm(sender As Object, e As EventArgs)
        ClearFields()
    End Sub
    Private Sub ClearFields()
        selectedBillId = 0 : billAdmission.SelectedIndex = 0 : billPatient.SelectedIndex = 0 : billAmount.Clear() : paymentMethod.SelectedIndex = 0 : paymentDate.Checked = False : billGrid.ClearSelection() : billStatusLabel.Text = "Ready to create a new bill."
    End Sub
    Private Sub BackToDashboard(sender As Object, e As EventArgs)
        Dim d As New MainMenuForm()
        d.Show()
        Close()
    End Sub
End Class
