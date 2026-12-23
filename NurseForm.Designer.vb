<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NurseForm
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
        Me.lblDepartmentID = New System.Windows.Forms.Label()
        Me.txtDepartmentID = New System.Windows.Forms.TextBox()
        Me.dgvNurse = New System.Windows.Forms.DataGridView()
        Me.btnAddNurse = New System.Windows.Forms.Button()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnViewNurse = New System.Windows.Forms.Button()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        CType(Me.dgvNurse, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblFirstName
        '
        Me.lblFirstName.AutoSize = True
        Me.lblFirstName.Location = New System.Drawing.Point(40, 48)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(69, 16)
        Me.lblFirstName.TabIndex = 0
        Me.lblFirstName.Text = "FirstName"
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(122, 42)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(100, 22)
        Me.txtFirstName.TabIndex = 1
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Location = New System.Drawing.Point(40, 79)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(69, 16)
        Me.lblLastName.TabIndex = 2
        Me.lblLastName.Text = "LastName"
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(122, 79)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(100, 22)
        Me.txtLastName.TabIndex = 3
        '
        'lblDepartmentID
        '
        Me.lblDepartmentID.AutoSize = True
        Me.lblDepartmentID.Location = New System.Drawing.Point(40, 116)
        Me.lblDepartmentID.Name = "lblDepartmentID"
        Me.lblDepartmentID.Size = New System.Drawing.Size(90, 16)
        Me.lblDepartmentID.TabIndex = 4
        Me.lblDepartmentID.Text = "DepartmentID"
        '
        'txtDepartmentID
        '
        Me.txtDepartmentID.Location = New System.Drawing.Point(137, 116)
        Me.txtDepartmentID.Name = "txtDepartmentID"
        Me.txtDepartmentID.Size = New System.Drawing.Size(100, 22)
        Me.txtDepartmentID.TabIndex = 5
        '
        'dgvNurse
        '
        Me.dgvNurse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvNurse.Location = New System.Drawing.Point(24, 237)
        Me.dgvNurse.Name = "dgvNurse"
        Me.dgvNurse.RowHeadersWidth = 51
        Me.dgvNurse.RowTemplate.Height = 24
        Me.dgvNurse.Size = New System.Drawing.Size(718, 150)
        Me.dgvNurse.TabIndex = 6
        '
        'btnAddNurse
        '
        Me.btnAddNurse.Location = New System.Drawing.Point(43, 163)
        Me.btnAddNurse.Name = "btnAddNurse"
        Me.btnAddNurse.Size = New System.Drawing.Size(75, 23)
        Me.btnAddNurse.TabIndex = 7
        Me.btnAddNurse.Text = "Add Nurse"
        Me.btnAddNurse.UseVisualStyleBackColor = True
        '
        'btnPrevious
        '
        Me.btnPrevious.Location = New System.Drawing.Point(43, 193)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(75, 23)
        Me.btnPrevious.TabIndex = 8
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(125, 192)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 9
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnViewNurse
        '
        Me.btnViewNurse.Location = New System.Drawing.Point(122, 163)
        Me.btnViewNurse.Name = "btnViewNurse"
        Me.btnViewNurse.Size = New System.Drawing.Size(75, 23)
        Me.btnViewNurse.TabIndex = 10
        Me.btnViewNurse.Text = "View Nurse"
        Me.btnViewNurse.UseVisualStyleBackColor = True
        '
        'btnClearGrid
        '
        Me.btnClearGrid.Location = New System.Drawing.Point(34, 393)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(84, 23)
        Me.btnClearGrid.TabIndex = 11
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = True
        '
        'NurseForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.RosyBrown
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.btnViewNurse)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.btnAddNurse)
        Me.Controls.Add(Me.dgvNurse)
        Me.Controls.Add(Me.txtDepartmentID)
        Me.Controls.Add(Me.lblDepartmentID)
        Me.Controls.Add(Me.txtLastName)
        Me.Controls.Add(Me.lblLastName)
        Me.Controls.Add(Me.txtFirstName)
        Me.Controls.Add(Me.lblFirstName)
        Me.Name = "NurseForm"
        Me.Text = "NurseForm"
        CType(Me.dgvNurse, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblDepartmentID As Label
    Friend WithEvents txtDepartmentID As TextBox
    Friend WithEvents dgvNurse As DataGridView
    Friend WithEvents btnAddNurse As Button
    Friend WithEvents btnPrevious As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnViewNurse As Button
    Friend WithEvents btnClearGrid As Button
End Class
