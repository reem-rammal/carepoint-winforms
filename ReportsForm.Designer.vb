<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReportsForm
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
        Me.comboBox = New System.Windows.Forms.ComboBox()
        Me.btnLoadReport = New System.Windows.Forms.Button()
        Me.dgvReports = New System.Windows.Forms.DataGridView()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.btnClearGrid = New System.Windows.Forms.Button()
        CType(Me.dgvReports, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'comboBox
        '
        Me.comboBox.BackColor = System.Drawing.SystemColors.HighlightText
        Me.comboBox.FormattingEnabled = True
        Me.comboBox.Location = New System.Drawing.Point(12, 41)
        Me.comboBox.Name = "comboBox"
        Me.comboBox.Size = New System.Drawing.Size(445, 24)
        Me.comboBox.TabIndex = 0
        '
        'btnLoadReport
        '
        Me.btnLoadReport.BackColor = System.Drawing.Color.DarkGray
        Me.btnLoadReport.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnLoadReport.Location = New System.Drawing.Point(12, 83)
        Me.btnLoadReport.Name = "btnLoadReport"
        Me.btnLoadReport.Size = New System.Drawing.Size(119, 30)
        Me.btnLoadReport.TabIndex = 1
        Me.btnLoadReport.Text = "Load Report"
        Me.btnLoadReport.UseVisualStyleBackColor = False
        '
        'dgvReports
        '
        Me.dgvReports.BackgroundColor = System.Drawing.Color.DarkGray
        Me.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReports.Location = New System.Drawing.Point(12, 166)
        Me.dgvReports.Name = "dgvReports"
        Me.dgvReports.RowHeadersWidth = 51
        Me.dgvReports.RowTemplate.Height = 24
        Me.dgvReports.Size = New System.Drawing.Size(973, 248)
        Me.dgvReports.TabIndex = 2
        '
        'btnPrevious
        '
        Me.btnPrevious.BackColor = System.Drawing.Color.DarkGray
        Me.btnPrevious.Location = New System.Drawing.Point(13, 120)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(118, 26)
        Me.btnPrevious.TabIndex = 3
        Me.btnPrevious.Text = "Previous"
        Me.btnPrevious.UseVisualStyleBackColor = False
        '
        'btnClearGrid
        '
        Me.btnClearGrid.BackColor = System.Drawing.Color.LightPink
        Me.btnClearGrid.Location = New System.Drawing.Point(13, 421)
        Me.btnClearGrid.Name = "btnClearGrid"
        Me.btnClearGrid.Size = New System.Drawing.Size(91, 23)
        Me.btnClearGrid.TabIndex = 4
        Me.btnClearGrid.Text = "Clear Grid"
        Me.btnClearGrid.UseVisualStyleBackColor = False
        '
        'ReportsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSalmon
        Me.ClientSize = New System.Drawing.Size(1020, 450)
        Me.Controls.Add(Me.btnClearGrid)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.dgvReports)
        Me.Controls.Add(Me.btnLoadReport)
        Me.Controls.Add(Me.comboBox)
        Me.Name = "ReportsForm"
        Me.Text = "ReportsForm"
        CType(Me.dgvReports, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents comboBox As ComboBox
    Friend WithEvents btnLoadReport As Button
    Friend WithEvents dgvReports As DataGridView
    Friend WithEvents btnPrevious As Button
    Friend WithEvents btnClearGrid As Button
End Class
