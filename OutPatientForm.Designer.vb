<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OutPatientForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblPatientID = New System.Windows.Forms.Label()
        Me.lblVisitDate = New System.Windows.Forms.Label()
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.dateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.btnAddVisit = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvOutPatient = New System.Windows.Forms.DataGridView()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.btnViewVisit = New System.Windows.Forms.Button()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        Me.cmbPatient = New System.Windows.Forms.ComboBox()
        CType(Me.dgvOutPatient, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblPatientID
        '
        Me.lblPatientID.AutoSize = True
        Me.lblPatientID.Location = New System.Drawing.Point(67, 39)
        Me.lblPatientID.Name = "lblPatientID"
        Me.lblPatientID.Size = New System.Drawing.Size(61, 16)
        Me.lblPatientID.TabIndex = 1
        Me.lblPatientID.Text = "PatientID"
        '
        'lblVisitDate
        '
        Me.lblVisitDate.AutoSize = True
        Me.lblVisitDate.Location = New System.Drawing.Point(67, 105)
        Me.lblVisitDate.Name = "lblVisitDate"
        Me.lblVisitDate.Size = New System.Drawing.Size(64, 16)
        Me.lblVisitDate.TabIndex = 2
        Me.lblVisitDate.Text = "Visit Date"
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.Location = New System.Drawing.Point(67, 72)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(75, 16)
        Me.lblDescription.TabIndex = 3
        Me.lblDescription.Text = "Description"
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(151, 69)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(100, 22)
        Me.txtDescription.TabIndex = 6
        '
        'dateTimePicker
        '
        Me.dateTimePicker.Location = New System.Drawing.Point(137, 100)
        Me.dateTimePicker.Name = "dateTimePicker"
        Me.dateTimePicker.Size = New System.Drawing.Size(245, 22)
        Me.dateTimePicker.TabIndex = 7
        '
        'btnAddVisit
        '
        Me.btnAddVisit.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnAddVisit.Location = New System.Drawing.Point(67, 147)
        Me.btnAddVisit.Name = "btnAddVisit"
        Me.btnAddVisit.Size = New System.Drawing.Size(122, 30)
        Me.btnAddVisit.TabIndex = 8
        Me.btnAddVisit.Text = "Add Visit"
        Me.btnAddVisit.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnClear.Location = New System.Drawing.Point(195, 183)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(122, 29)
        Me.btnClear.TabIndex = 9
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'dgvOutPatient
        '
        Me.dgvOutPatient.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.dgvOutPatient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOutPatient.Location = New System.Drawing.Point(36, 218)
        Me.dgvOutPatient.Name = "dgvOutPatient"
        Me.dgvOutPatient.RowHeadersWidth = 51
        Me.dgvOutPatient.RowTemplate.Height = 24
        Me.dgvOutPatient.Size = New System.Drawing.Size(720, 150)
        Me.dgvOutPatient.TabIndex = 10
        '
        'btnPrevious
        '
        Me.btnPrevious.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnPrevious.Location = New System.Drawing.Point(67, 183)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(122, 29)
        Me.btnPrevious.TabIndex = 11
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = False
        '
        'btnViewVisit
        '
        Me.btnViewVisit.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnViewVisit.Location = New System.Drawing.Point(195, 147)
        Me.btnViewVisit.Name = "btnViewVisit"
        Me.btnViewVisit.Size = New System.Drawing.Size(122, 30)
        Me.btnViewVisit.TabIndex = 12
        Me.btnViewVisit.Text = "View Visit"
        Me.btnViewVisit.UseVisualStyleBackColor = False
        '
        'btnClearGrid
        '
        Me.btnClearGrid.BackColor = System.Drawing.Color.DimGray
        Me.btnClearGrid.Location = New System.Drawing.Point(39, 374)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(103, 29)
        Me.btnClearGrid.TabIndex = 13
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = False
        '
        'cmbPatient
        '
        Me.cmbPatient.FormattingEnabled = True
        Me.cmbPatient.Location = New System.Drawing.Point(134, 31)
        Me.cmbPatient.Name = "cmbPatient"
        Me.cmbPatient.Size = New System.Drawing.Size(121, 24)
        Me.cmbPatient.TabIndex = 14
        '
        'OutPatientForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LimeGreen
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmbPatient)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.btnViewVisit)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.dgvOutPatient)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnAddVisit)
        Me.Controls.Add(Me.dateTimePicker)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.lblDescription)
        Me.Controls.Add(Me.lblVisitDate)
        Me.Controls.Add(Me.lblPatientID)
        Me.Name = "OutPatientForm"
        Me.Text = "OutPatientForm"
        CType(Me.dgvOutPatient, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblPatientID As Label
    Friend WithEvents lblVisitDate As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents dateTimePicker As DateTimePicker
    Friend WithEvents btnAddVisit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvOutPatient As DataGridView
    Friend WithEvents btnPrevious As Button
    Friend WithEvents btnViewVisit As Button
    Friend WithEvents btnClearGrid As Button
    Friend WithEvents cmbPatient As ComboBox
End Class
