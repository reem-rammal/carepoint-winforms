<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PrescriptionForm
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
        Me.dateOfPrescription = New System.Windows.Forms.Label()
        Me.dateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnView = New System.Windows.Forms.Button()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.dgvPrescriptions = New System.Windows.Forms.DataGridView()
        Me.lblNotes = New System.Windows.Forms.Label()
        Me.txtNotes = New System.Windows.Forms.TextBox()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        Me.cmbPatient = New System.Windows.Forms.ComboBox()
        Me.cmbDoctor = New System.Windows.Forms.ComboBox()
        CType(Me.dgvPrescriptions, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblPatientID
        '
        Me.lblPatientID.AutoSize = True
        Me.lblPatientID.Location = New System.Drawing.Point(67, 30)
        Me.lblPatientID.Name = "lblPatientID"
        Me.lblPatientID.Size = New System.Drawing.Size(61, 16)
        Me.lblPatientID.TabIndex = 1
        Me.lblPatientID.Text = "PatientID"
        '
        'lblDoctorID
        '
        Me.lblDoctorID.AutoSize = True
        Me.lblDoctorID.Location = New System.Drawing.Point(68, 60)
        Me.lblDoctorID.Name = "lblDoctorID"
        Me.lblDoctorID.Size = New System.Drawing.Size(60, 16)
        Me.lblDoctorID.TabIndex = 2
        Me.lblDoctorID.Text = "DoctorID"
        '
        'dateOfPrescription
        '
        Me.dateOfPrescription.AutoSize = True
        Me.dateOfPrescription.Location = New System.Drawing.Point(67, 129)
        Me.dateOfPrescription.Name = "dateOfPrescription"
        Me.dateOfPrescription.Size = New System.Drawing.Size(110, 16)
        Me.dateOfPrescription.TabIndex = 3
        Me.dateOfPrescription.Text = "Prescription Date"
        '
        'dateTimePicker
        '
        Me.dateTimePicker.Location = New System.Drawing.Point(183, 129)
        Me.dateTimePicker.Name = "dateTimePicker"
        Me.dateTimePicker.Size = New System.Drawing.Size(243, 22)
        Me.dateTimePicker.TabIndex = 7
        Me.dateTimePicker.Value = New Date(2025, 12, 26, 18, 41, 35, 0)
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.LightGray
        Me.btnAdd.Location = New System.Drawing.Point(50, 159)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(107, 23)
        Me.btnAdd.TabIndex = 8
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.LightGray
        Me.btnClear.Location = New System.Drawing.Point(163, 188)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(107, 23)
        Me.btnClear.TabIndex = 9
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnView
        '
        Me.btnView.BackColor = System.Drawing.Color.LightGray
        Me.btnView.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnView.Location = New System.Drawing.Point(163, 159)
        Me.btnView.Name = "btnView"
        Me.btnView.Size = New System.Drawing.Size(107, 23)
        Me.btnView.TabIndex = 10
        Me.btnView.Text = "View"
        Me.btnView.UseVisualStyleBackColor = False
        '
        'btnPrevious
        '
        Me.btnPrevious.BackColor = System.Drawing.Color.LightGray
        Me.btnPrevious.Location = New System.Drawing.Point(50, 188)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(106, 23)
        Me.btnPrevious.TabIndex = 11
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = False
        '
        'dgvPrescriptions
        '
        Me.dgvPrescriptions.BackgroundColor = System.Drawing.SystemColors.ActiveCaption
        Me.dgvPrescriptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPrescriptions.Location = New System.Drawing.Point(21, 217)
        Me.dgvPrescriptions.Name = "dgvPrescriptions"
        Me.dgvPrescriptions.RowHeadersWidth = 51
        Me.dgvPrescriptions.RowTemplate.Height = 24
        Me.dgvPrescriptions.Size = New System.Drawing.Size(721, 160)
        Me.dgvPrescriptions.TabIndex = 12
        '
        'lblNotes
        '
        Me.lblNotes.AutoSize = True
        Me.lblNotes.Location = New System.Drawing.Point(68, 92)
        Me.lblNotes.Name = "lblNotes"
        Me.lblNotes.Size = New System.Drawing.Size(43, 16)
        Me.lblNotes.TabIndex = 13
        Me.lblNotes.Text = "Notes"
        '
        'txtNotes
        '
        Me.txtNotes.Location = New System.Drawing.Point(134, 92)
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Size = New System.Drawing.Size(121, 22)
        Me.txtNotes.TabIndex = 14
        '
        'btnClearGrid
        '
        Me.btnClearGrid.BackColor = System.Drawing.Color.BlueViolet
        Me.btnClearGrid.Location = New System.Drawing.Point(22, 383)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(89, 33)
        Me.btnClearGrid.TabIndex = 15
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = False
        '
        'cmbPatient
        '
        Me.cmbPatient.FormattingEnabled = True
        Me.cmbPatient.Location = New System.Drawing.Point(134, 27)
        Me.cmbPatient.Name = "cmbPatient"
        Me.cmbPatient.Size = New System.Drawing.Size(121, 24)
        Me.cmbPatient.TabIndex = 16
        '
        'cmbDoctor
        '
        Me.cmbDoctor.FormattingEnabled = True
        Me.cmbDoctor.Location = New System.Drawing.Point(134, 60)
        Me.cmbDoctor.Name = "cmbDoctor"
        Me.cmbDoctor.Size = New System.Drawing.Size(121, 24)
        Me.cmbDoctor.TabIndex = 17
        '
        'PrescriptionForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Magenta
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmbDoctor)
        Me.Controls.Add(Me.cmbPatient)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.txtNotes)
        Me.Controls.Add(Me.lblNotes)
        Me.Controls.Add(Me.dgvPrescriptions)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.btnView)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.dateTimePicker)
        Me.Controls.Add(Me.dateOfPrescription)
        Me.Controls.Add(Me.lblDoctorID)
        Me.Controls.Add(Me.lblPatientID)
        Me.Name = "PrescriptionForm"
        Me.Text = "PrescriptionForm"
        CType(Me.dgvPrescriptions, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblPatientID As Label
    Friend WithEvents lblDoctorID As Label
    Friend WithEvents dateOfPrescription As Label
    Friend WithEvents dateTimePicker As DateTimePicker
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnView As Button
    Friend WithEvents btnPrevious As Button
    Friend WithEvents dgvPrescriptions As DataGridView
    Friend WithEvents lblNotes As Label
    Friend WithEvents txtNotes As TextBox
    Friend WithEvents btnClearGrid As Button
    Friend WithEvents cmbPatient As ComboBox
    Friend WithEvents cmbDoctor As ComboBox
End Class
