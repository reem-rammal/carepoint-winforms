<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdmissionForm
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
        Me.lblDoctorID = New System.Windows.Forms.Label()
        Me.lblAdmissionDate = New System.Windows.Forms.Label()
        Me.datetTmePicker = New System.Windows.Forms.DateTimePicker()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvAdmission = New System.Windows.Forms.DataGridView()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.btnViewAdmission = New System.Windows.Forms.Button()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        Me.cmbPatient = New System.Windows.Forms.ComboBox()
        Me.cmbDoctor = New System.Windows.Forms.ComboBox()
        CType(Me.dgvAdmission, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblPatientID
        '
        Me.lblPatientID.AutoSize = True
        Me.lblPatientID.Location = New System.Drawing.Point(79, 101)
        Me.lblPatientID.Name = "lblPatientID"
        Me.lblPatientID.Size = New System.Drawing.Size(61, 16)
        Me.lblPatientID.TabIndex = 1
        Me.lblPatientID.Text = "PatientID"
        '
        'lblDoctorID
        '
        Me.lblDoctorID.AutoSize = True
        Me.lblDoctorID.Location = New System.Drawing.Point(80, 129)
        Me.lblDoctorID.Name = "lblDoctorID"
        Me.lblDoctorID.Size = New System.Drawing.Size(60, 16)
        Me.lblDoctorID.TabIndex = 2
        Me.lblDoctorID.Text = "DoctorID"
        '
        'lblAdmissionDate
        '
        Me.lblAdmissionDate.AutoSize = True
        Me.lblAdmissionDate.Location = New System.Drawing.Point(80, 157)
        Me.lblAdmissionDate.Name = "lblAdmissionDate"
        Me.lblAdmissionDate.Size = New System.Drawing.Size(102, 16)
        Me.lblAdmissionDate.TabIndex = 3
        Me.lblAdmissionDate.Text = "Admission Date"
        '
        'datetTmePicker
        '
        Me.datetTmePicker.CalendarMonthBackground = System.Drawing.Color.Silver
        Me.datetTmePicker.Location = New System.Drawing.Point(195, 152)
        Me.datetTmePicker.Name = "datetTmePicker"
        Me.datetTmePicker.Size = New System.Drawing.Size(245, 22)
        Me.datetTmePicker.TabIndex = 7
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.Silver
        Me.btnAdd.Location = New System.Drawing.Point(83, 194)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(116, 23)
        Me.btnAdd.TabIndex = 8
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Silver
        Me.btnClear.Location = New System.Drawing.Point(206, 224)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(116, 23)
        Me.btnClear.TabIndex = 9
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'dgvAdmission
        '
        Me.dgvAdmission.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAdmission.Location = New System.Drawing.Point(32, 270)
        Me.dgvAdmission.Name = "dgvAdmission"
        Me.dgvAdmission.RowHeadersWidth = 51
        Me.dgvAdmission.RowTemplate.Height = 24
        Me.dgvAdmission.Size = New System.Drawing.Size(665, 150)
        Me.dgvAdmission.TabIndex = 10
        '
        'btnPrevious
        '
        Me.btnPrevious.BackColor = System.Drawing.Color.Silver
        Me.btnPrevious.Location = New System.Drawing.Point(84, 224)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(116, 23)
        Me.btnPrevious.TabIndex = 11
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = False
        '
        'btnViewAdmission
        '
        Me.btnViewAdmission.BackColor = System.Drawing.Color.Silver
        Me.btnViewAdmission.Location = New System.Drawing.Point(206, 194)
        Me.btnViewAdmission.Name = "btnViewAdmission"
        Me.btnViewAdmission.Size = New System.Drawing.Size(116, 23)
        Me.btnViewAdmission.TabIndex = 12
        Me.btnViewAdmission.Text = "View Admission"
        Me.btnViewAdmission.UseVisualStyleBackColor = False
        '
        'btnClearGrid
        '
        Me.btnClearGrid.BackColor = System.Drawing.Color.LightBlue
        Me.btnClearGrid.Location = New System.Drawing.Point(32, 427)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(94, 23)
        Me.btnClearGrid.TabIndex = 13
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = False
        '
        'cmbPatient
        '
        Me.cmbPatient.FormattingEnabled = True
        Me.cmbPatient.Location = New System.Drawing.Point(195, 94)
        Me.cmbPatient.Name = "cmbPatient"
        Me.cmbPatient.Size = New System.Drawing.Size(121, 24)
        Me.cmbPatient.TabIndex = 15
        '
        'cmbDoctor
        '
        Me.cmbDoctor.FormattingEnabled = True
        Me.cmbDoctor.Location = New System.Drawing.Point(195, 121)
        Me.cmbDoctor.Name = "cmbDoctor"
        Me.cmbDoctor.Size = New System.Drawing.Size(121, 24)
        Me.cmbDoctor.TabIndex = 16
        '
        'AdmissionForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkSalmon
        Me.ClientSize = New System.Drawing.Size(800, 460)
        Me.Controls.Add(Me.cmbDoctor)
        Me.Controls.Add(Me.cmbPatient)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.btnViewAdmission)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.dgvAdmission)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.datetTmePicker)
        Me.Controls.Add(Me.lblAdmissionDate)
        Me.Controls.Add(Me.lblDoctorID)
        Me.Controls.Add(Me.lblPatientID)
        Me.Name = "AdmissionForm"
        Me.Text = "AdmissionForm"
        CType(Me.dgvAdmission, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblPatientID As Label
    Friend WithEvents lblDoctorID As Label
    Friend WithEvents lblAdmissionDate As Label
    Friend WithEvents datetTmePicker As DateTimePicker
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvAdmission As DataGridView
    Friend WithEvents btnPrevious As Button
    Friend WithEvents btnViewAdmission As Button
    Friend WithEvents btnClearGrid As Button
    Friend WithEvents cmbPatient As ComboBox
    Friend WithEvents cmbDoctor As ComboBox
End Class
