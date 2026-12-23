<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DoctorForm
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
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.lblSpecialty = New System.Windows.Forms.Label()
        Me.lblDepartmentID = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.txtSpecialty = New System.Windows.Forms.TextBox()
        Me.txtDepartmentID = New System.Windows.Forms.TextBox()
        Me.btnAddDoctor = New System.Windows.Forms.Button()
        Me.btnViewDoctors = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvDoctors = New System.Windows.Forms.DataGridView()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        CType(Me.dgvDoctors, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.Location = New System.Drawing.Point(40, 45)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(69, 16)
        Me.lblFirstName.TabIndex = 1
        Me.lblFirstName.Text = "FirstName"
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Location = New System.Drawing.Point(40, 77)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(69, 16)
        Me.lblLastName.TabIndex = 2
        Me.lblLastName.Text = "LastName"
        '
        'lblSpecialty
        '
        Me.lblSpecialty.AutoSize = True
        Me.lblSpecialty.Location = New System.Drawing.Point(40, 112)
        Me.lblSpecialty.Name = "lblSpecialty"
        Me.lblSpecialty.Size = New System.Drawing.Size(63, 16)
        Me.lblSpecialty.TabIndex = 3
        Me.lblSpecialty.Text = "Specialty"
        '
        'lblDepartmentID
        '
        Me.lblDepartmentID.AutoSize = True
        Me.lblDepartmentID.Location = New System.Drawing.Point(40, 146)
        Me.lblDepartmentID.Name = "lblDepartmentID"
        Me.lblDepartmentID.Size = New System.Drawing.Size(90, 16)
        Me.lblDepartmentID.TabIndex = 4
        Me.lblDepartmentID.Text = "DepartmentID"
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(133, 45)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(100, 22)
        Me.txtFirstName.TabIndex = 6
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(133, 77)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(100, 22)
        Me.txtLastName.TabIndex = 7
        '
        'txtSpecialty
        '
        Me.txtSpecialty.Location = New System.Drawing.Point(133, 112)
        Me.txtSpecialty.Name = "txtSpecialty"
        Me.txtSpecialty.Size = New System.Drawing.Size(100, 22)
        Me.txtSpecialty.TabIndex = 8
        '
        'txtDepartmentID
        '
        Me.txtDepartmentID.Location = New System.Drawing.Point(133, 146)
        Me.txtDepartmentID.Name = "txtDepartmentID"
        Me.txtDepartmentID.Size = New System.Drawing.Size(100, 22)
        Me.txtDepartmentID.TabIndex = 9
        '
        'btnAddDoctor
        '
        Me.btnAddDoctor.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnAddDoctor.Location = New System.Drawing.Point(37, 200)
        Me.btnAddDoctor.Name = "btnAddDoctor"
        Me.btnAddDoctor.Size = New System.Drawing.Size(93, 23)
        Me.btnAddDoctor.TabIndex = 10
        Me.btnAddDoctor.Text = "Add Doctor"
        Me.btnAddDoctor.UseVisualStyleBackColor = False
        '
        'btnViewDoctors
        '
        Me.btnViewDoctors.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnViewDoctors.Location = New System.Drawing.Point(133, 200)
        Me.btnViewDoctors.Name = "btnViewDoctors"
        Me.btnViewDoctors.Size = New System.Drawing.Size(96, 23)
        Me.btnViewDoctors.TabIndex = 11
        Me.btnViewDoctors.Text = "View Doctors"
        Me.btnViewDoctors.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnClear.Location = New System.Drawing.Point(133, 229)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(96, 23)
        Me.btnClear.TabIndex = 12
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'dgvDoctors
        '
        Me.dgvDoctors.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.dgvDoctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDoctors.Location = New System.Drawing.Point(12, 267)
        Me.dgvDoctors.Name = "dgvDoctors"
        Me.dgvDoctors.RowHeadersWidth = 51
        Me.dgvDoctors.RowTemplate.Height = 24
        Me.dgvDoctors.Size = New System.Drawing.Size(757, 171)
        Me.dgvDoctors.TabIndex = 13
        '
        'btnPrevious
        '
        Me.btnPrevious.BackColor = System.Drawing.SystemColors.ControlDark
        Me.btnPrevious.Location = New System.Drawing.Point(34, 229)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(96, 23)
        Me.btnPrevious.TabIndex = 14
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = False
        '
        'btnClearGrid
        '
        Me.btnClearGrid.BackColor = System.Drawing.Color.DimGray
        Me.btnClearGrid.Location = New System.Drawing.Point(12, 444)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(97, 34)
        Me.btnClearGrid.TabIndex = 15
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = False
        '
        'DoctorForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(800, 490)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.dgvDoctors)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnViewDoctors)
        Me.Controls.Add(Me.btnAddDoctor)
        Me.Controls.Add(Me.txtDepartmentID)
        Me.Controls.Add(Me.txtSpecialty)
        Me.Controls.Add(Me.txtLastName)
        Me.Controls.Add(Me.txtFirstName)
        Me.Controls.Add(Me.lblDepartmentID)
        Me.Controls.Add(Me.lblSpecialty)
        Me.Controls.Add(Me.lblLastName)
        Me.Controls.Add(Me.lblFirstName)
        Me.Name = "DoctorForm"
        Me.Text = "DoctorForm"
        CType(Me.dgvDoctors, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblFirstName As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblSpecialty As Label
    Friend WithEvents lblDepartmentID As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtSpecialty As TextBox
    Friend WithEvents txtDepartmentID As TextBox
    Friend WithEvents btnAddDoctor As Button
    Friend WithEvents btnViewDoctors As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvDoctors As DataGridView
    Friend WithEvents btnPrevious As Button
    Friend WithEvents btnClearGrid As Button
End Class
