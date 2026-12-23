<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BillingForm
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
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.lblDateOfPayment = New System.Windows.Forms.Label()
        Me.dateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvBills = New System.Windows.Forms.DataGridView()
        Me.btnView = New System.Windows.Forms.Button()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.cmbPatient = New System.Windows.Forms.ComboBox()
        CType(Me.dgvBills, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblPatientID
        '
        Me.lblPatientID.AutoSize = True
        Me.lblPatientID.Location = New System.Drawing.Point(60, 85)
        Me.lblPatientID.Name = "lblPatientID"
        Me.lblPatientID.Size = New System.Drawing.Size(61, 16)
        Me.lblPatientID.TabIndex = 1
        Me.lblPatientID.Text = "PatientID"
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Location = New System.Drawing.Point(60, 49)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(52, 16)
        Me.lblAmount.TabIndex = 2
        Me.lblAmount.Text = "Amount"
        '
        'txtAmount
        '
        Me.txtAmount.Location = New System.Drawing.Point(119, 43)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(100, 22)
        Me.txtAmount.TabIndex = 4
        '
        'lblDateOfPayment
        '
        Me.lblDateOfPayment.AutoSize = True
        Me.lblDateOfPayment.Location = New System.Drawing.Point(60, 121)
        Me.lblDateOfPayment.Name = "lblDateOfPayment"
        Me.lblDateOfPayment.Size = New System.Drawing.Size(108, 16)
        Me.lblDateOfPayment.TabIndex = 6
        Me.lblDateOfPayment.Text = "Date Of Payment"
        '
        'dateTimePicker
        '
        Me.dateTimePicker.Location = New System.Drawing.Point(174, 121)
        Me.dateTimePicker.Name = "dateTimePicker"
        Me.dateTimePicker.Size = New System.Drawing.Size(245, 22)
        Me.dateTimePicker.TabIndex = 7
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(63, 155)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 23)
        Me.btnAdd.TabIndex = 8
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(144, 184)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 9
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'dgvBills
        '
        Me.dgvBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBills.Location = New System.Drawing.Point(63, 224)
        Me.dgvBills.Name = "dgvBills"
        Me.dgvBills.RowHeadersWidth = 51
        Me.dgvBills.RowTemplate.Height = 24
        Me.dgvBills.Size = New System.Drawing.Size(689, 150)
        Me.dgvBills.TabIndex = 10
        '
        'btnView
        '
        Me.btnView.Location = New System.Drawing.Point(144, 155)
        Me.btnView.Name = "btnView"
        Me.btnView.Size = New System.Drawing.Size(75, 23)
        Me.btnView.TabIndex = 11
        Me.btnView.Text = "View"
        Me.btnView.UseVisualStyleBackColor = True
        '
        'btnClearGrid
        '
        Me.btnClearGrid.BackColor = System.Drawing.Color.Thistle
        Me.btnClearGrid.Location = New System.Drawing.Point(63, 390)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(105, 23)
        Me.btnClearGrid.TabIndex = 12
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = False
        '
        'btnPrevious
        '
        Me.btnPrevious.Location = New System.Drawing.Point(63, 184)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(75, 23)
        Me.btnPrevious.TabIndex = 13
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = True
        '
        'cmbPatient
        '
        Me.cmbPatient.FormattingEnabled = True
        Me.cmbPatient.Location = New System.Drawing.Point(127, 77)
        Me.cmbPatient.Name = "cmbPatient"
        Me.cmbPatient.Size = New System.Drawing.Size(121, 24)
        Me.cmbPatient.TabIndex = 14
        '
        'BillingForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.BlueViolet
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmbPatient)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.btnView)
        Me.Controls.Add(Me.dgvBills)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.dateTimePicker)
        Me.Controls.Add(Me.lblDateOfPayment)
        Me.Controls.Add(Me.txtAmount)
        Me.Controls.Add(Me.lblAmount)
        Me.Controls.Add(Me.lblPatientID)
        Me.Name = "BillingForm"
        Me.Text = "BillingForm"
        CType(Me.dgvBills, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblPatientID As Label
    Friend WithEvents lblAmount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents lblDateOfPayment As Label
    Friend WithEvents dateTimePicker As DateTimePicker
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvBills As DataGridView
    Friend WithEvents btnView As Button
    Friend WithEvents btnClearGrid As Button
    Friend WithEvents btnPrevious As Button
    Friend WithEvents cmbPatient As ComboBox
End Class
