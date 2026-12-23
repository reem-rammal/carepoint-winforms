<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DepartmentForm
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
        Me.btnDepartmentID = New System.Windows.Forms.Label()
        Me.btnDepartmentName = New System.Windows.Forms.Label()
        Me.txtDepartmentID = New System.Windows.Forms.TextBox()
        Me.txtDepartmentName = New System.Windows.Forms.TextBox()
        Me.btnAddDepartment = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.dgvDepartment = New System.Windows.Forms.DataGridView()
        Me.btnViewDepartment = New System.Windows.Forms.Button()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        CType(Me.dgvDepartment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnDepartmentID
        '
        Me.btnDepartmentID.AutoSize = True
        Me.btnDepartmentID.Location = New System.Drawing.Point(61, 62)
        Me.btnDepartmentID.Name = "btnDepartmentID"
        Me.btnDepartmentID.Size = New System.Drawing.Size(90, 16)
        Me.btnDepartmentID.TabIndex = 0
        Me.btnDepartmentID.Text = "DepartmentID"
        '
        'btnDepartmentName
        '
        Me.btnDepartmentName.AutoSize = True
        Me.btnDepartmentName.Location = New System.Drawing.Point(61, 96)
        Me.btnDepartmentName.Name = "btnDepartmentName"
        Me.btnDepartmentName.Size = New System.Drawing.Size(117, 16)
        Me.btnDepartmentName.TabIndex = 1
        Me.btnDepartmentName.Text = "Department Name"
        '
        'txtDepartmentID
        '
        Me.txtDepartmentID.Location = New System.Drawing.Point(189, 55)
        Me.txtDepartmentID.Name = "txtDepartmentID"
        Me.txtDepartmentID.Size = New System.Drawing.Size(100, 22)
        Me.txtDepartmentID.TabIndex = 2
        '
        'txtDepartmentName
        '
        Me.txtDepartmentName.Location = New System.Drawing.Point(189, 96)
        Me.txtDepartmentName.Name = "txtDepartmentName"
        Me.txtDepartmentName.Size = New System.Drawing.Size(100, 22)
        Me.txtDepartmentName.TabIndex = 3
        '
        'btnAddDepartment
        '
        Me.btnAddDepartment.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.btnAddDepartment.Location = New System.Drawing.Point(54, 144)
        Me.btnAddDepartment.Name = "btnAddDepartment"
        Me.btnAddDepartment.Size = New System.Drawing.Size(129, 28)
        Me.btnAddDepartment.TabIndex = 4
        Me.btnAddDepartment.Text = "Add Department"
        Me.btnAddDepartment.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.btnClear.Location = New System.Drawing.Point(189, 181)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(138, 27)
        Me.btnClear.TabIndex = 5
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnPrevious
        '
        Me.btnPrevious.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.btnPrevious.Location = New System.Drawing.Point(54, 182)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(129, 26)
        Me.btnPrevious.TabIndex = 6
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = False
        '
        'dgvDepartment
        '
        Me.dgvDepartment.BackgroundColor = System.Drawing.SystemColors.ButtonFace
        Me.dgvDepartment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDepartment.Location = New System.Drawing.Point(32, 235)
        Me.dgvDepartment.Name = "dgvDepartment"
        Me.dgvDepartment.RowHeadersWidth = 51
        Me.dgvDepartment.RowTemplate.Height = 24
        Me.dgvDepartment.Size = New System.Drawing.Size(463, 160)
        Me.dgvDepartment.TabIndex = 7
        '
        'btnViewDepartment
        '
        Me.btnViewDepartment.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.btnViewDepartment.Location = New System.Drawing.Point(189, 144)
        Me.btnViewDepartment.Name = "btnViewDepartment"
        Me.btnViewDepartment.Size = New System.Drawing.Size(138, 28)
        Me.btnViewDepartment.TabIndex = 8
        Me.btnViewDepartment.Text = "View Department"
        Me.btnViewDepartment.UseVisualStyleBackColor = False
        '
        'btnClearGrid
        '
        Me.btnClearGrid.BackColor = System.Drawing.Color.DimGray
        Me.btnClearGrid.Location = New System.Drawing.Point(32, 401)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(90, 37)
        Me.btnClearGrid.TabIndex = 9
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = False
        '
        'DepartmentForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkKhaki
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.btnViewDepartment)
        Me.Controls.Add(Me.dgvDepartment)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnAddDepartment)
        Me.Controls.Add(Me.txtDepartmentName)
        Me.Controls.Add(Me.txtDepartmentID)
        Me.Controls.Add(Me.btnDepartmentName)
        Me.Controls.Add(Me.btnDepartmentID)
        Me.Name = "DepartmentForm"
        Me.Text = "DepartmentForm"
        CType(Me.dgvDepartment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnDepartmentID As Label
    Friend WithEvents btnDepartmentName As Label
    Friend WithEvents txtDepartmentID As TextBox
    Friend WithEvents txtDepartmentName As TextBox
    Friend WithEvents btnAddDepartment As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnPrevious As Button
    Friend WithEvents dgvDepartment As DataGridView
    Friend WithEvents btnViewDepartment As Button
    Friend WithEvents btnClearGrid As Button
End Class
