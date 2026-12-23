<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PatientForm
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
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.btnAddPatient = New System.Windows.Forms.Button()
        Me.btnViewPatients = New System.Windows.Forms.Button()
        Me.dgvPatients = New System.Windows.Forms.DataGridView()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        CType(Me.dgvPatients, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.Location = New System.Drawing.Point(48, 65)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(69, 16)
        Me.lblFirstName.TabIndex = 2
        Me.lblFirstName.Text = "FirstName"
        '
        'txtFirstName
        '
        Me.txtFirstName.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.txtFirstName.Location = New System.Drawing.Point(123, 65)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(100, 22)
        Me.txtFirstName.TabIndex = 3
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Location = New System.Drawing.Point(48, 96)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(69, 16)
        Me.lblLastName.TabIndex = 4
        Me.lblLastName.Text = "LastName"
        '
        'txtLastName
        '
        Me.txtLastName.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.txtLastName.Location = New System.Drawing.Point(123, 96)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(100, 22)
        Me.txtLastName.TabIndex = 5
        '
        'btnAddPatient
        '
        Me.btnAddPatient.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnAddPatient.Location = New System.Drawing.Point(43, 136)
        Me.btnAddPatient.Name = "btnAddPatient"
        Me.btnAddPatient.Size = New System.Drawing.Size(102, 29)
        Me.btnAddPatient.TabIndex = 6
        Me.btnAddPatient.Text = "Add Patient"
        Me.btnAddPatient.UseVisualStyleBackColor = False
        '
        'btnViewPatients
        '
        Me.btnViewPatients.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnViewPatients.Location = New System.Drawing.Point(151, 136)
        Me.btnViewPatients.Name = "btnViewPatients"
        Me.btnViewPatients.Size = New System.Drawing.Size(102, 29)
        Me.btnViewPatients.TabIndex = 7
        Me.btnViewPatients.Text = "View Patients"
        Me.btnViewPatients.UseVisualStyleBackColor = False
        '
        'dgvPatients
        '
        Me.dgvPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPatients.Location = New System.Drawing.Point(13, 220)
        Me.dgvPatients.Name = "dgvPatients"
        Me.dgvPatients.RowHeadersWidth = 51
        Me.dgvPatients.RowTemplate.Height = 24
        Me.dgvPatients.Size = New System.Drawing.Size(851, 150)
        Me.dgvPatients.TabIndex = 8
        '
        'btnPrevious
        '
        Me.btnPrevious.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnPrevious.Location = New System.Drawing.Point(43, 171)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(102, 28)
        Me.btnPrevious.TabIndex = 9
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnClear.Location = New System.Drawing.Point(151, 171)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(101, 28)
        Me.btnClear.TabIndex = 10
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnClearGrid
        '
        Me.btnClearGrid.BackColor = System.Drawing.SystemColors.GrayText
        Me.btnClearGrid.Location = New System.Drawing.Point(25, 376)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(104, 27)
        Me.btnClearGrid.TabIndex = 11
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = False
        '
        'PatientForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.ClientSize = New System.Drawing.Size(875, 491)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.dgvPatients)
        Me.Controls.Add(Me.btnViewPatients)
        Me.Controls.Add(Me.btnAddPatient)
        Me.Controls.Add(Me.txtLastName)
        Me.Controls.Add(Me.lblLastName)
        Me.Controls.Add(Me.txtFirstName)
        Me.Controls.Add(Me.lblFirstName)
        Me.Name = "PatientForm"
        Me.Text = "PatientForm"
        CType(Me.dgvPatients, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents btnAddPatient As Button
    Friend WithEvents btnViewPatients As Button
    Friend WithEvents dgvPatients As DataGridView
    Friend WithEvents btnPrevious As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnClearGrid As Button
End Class
