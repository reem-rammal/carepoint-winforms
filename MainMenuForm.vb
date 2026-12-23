Public Class MainMenuForm

    Private btnMedication As New Button()

    Private Sub MainMenuForm_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        If Not CurrentUser.IsLoggedIn Then
            MessageBox.Show(
                "Please sign in to access the system.",
                "Authentication Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Dim loginForm As New LoginForm()
            loginForm.Show()
            Me.Close()
            Return
        End If

        ConfigurePermissions()
        ApplyProfessionalDesign()
    End Sub

    Private Sub ConfigurePermissions()

        btnPatient.Visible = False
        btnDoctor.Visible = False
        btnNurseManagment.Visible = False
        btnDepartmentManagment.Visible = False
        btnOutPatientManagment.Visible = False
        btnAdmission.Visible = False
        btnBilling.Visible = False
        btnPrescriptions.Visible = False
        btnMedication.Visible = False
        btnReports.Visible = False

        Select Case CurrentUser.RoleName

            Case "Admin"
                btnPatient.Visible = True
                btnDoctor.Visible = True
                btnNurseManagment.Visible = True
                btnDepartmentManagment.Visible = True
                btnOutPatientManagment.Visible = True
                btnAdmission.Visible = True
                btnBilling.Visible = True
                btnPrescriptions.Visible = True
                btnMedication.Visible = True
                btnReports.Visible = True

            Case "Receptionist"
                btnPatient.Visible = True
                btnOutPatientManagment.Visible = True
                btnAdmission.Visible = True
                btnBilling.Visible = True

            Case "Doctor"
                btnPatient.Visible = True
                btnOutPatientManagment.Visible = True
                btnPrescriptions.Visible = True
                btnReports.Visible = True

            Case "Nurse"
                btnPatient.Visible = True
                btnOutPatientManagment.Visible = True
                btnAdmission.Visible = True

            Case Else
                MessageBox.Show(
                    "Your account does not have a valid role.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )
        End Select
    End Sub

    Private Sub ApplyProfessionalDesign()

        Me.Text = "CarePoint Hospital Management System"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(1200, 720)
        Me.MinimumSize = New Size(1200, 720)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10.0F)

        Dim headerPanel As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 105,
            .BackColor = Color.FromArgb(15, 23, 42)
        }

        Dim applicationTitle As New Label With {
            .AutoSize = True,
            .Text =
                "CAREPOINT HOSPITAL MANAGEMENT SYSTEM",
            .Font = New Font(
                "Segoe UI",
                20.0F,
                FontStyle.Bold
            ),
            .ForeColor = Color.White,
            .Location = New Point(255, 22)
        }

        Dim welcomeLabel As New Label With {
            .AutoSize = True,
            .Text = "Welcome, " & CurrentUser.FullName,
            .Font = New Font("Segoe UI", 10.0F),
            .ForeColor = Color.FromArgb(203, 213, 225),
            .Location = New Point(258, 65)
        }

        Dim roleLabel As New Label With {
            .AutoSize = False,
            .Size = New Size(150, 34),
            .Text = CurrentUser.RoleName,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font(
                "Segoe UI",
                10.0F,
                FontStyle.Bold
            ),
            .ForeColor = Color.White,
            .BackColor = Color.FromArgb(37, 99, 235),
            .Location = New Point(1015, 35)
        }

        headerPanel.Controls.Add(applicationTitle)
        headerPanel.Controls.Add(welcomeLabel)
        headerPanel.Controls.Add(roleLabel)

        Dim sidePanel As New Panel With {
            .Dock = DockStyle.Left,
            .Width = 220,
            .BackColor = Color.FromArgb(30, 41, 59)
        }

        Dim logoLabel As New Label With {
            .AutoSize = False,
            .Size = New Size(220, 105),
            .Location = New Point(0, 0),
            .Text =
                "C+" &
                Environment.NewLine &
                "CAREPOINT",
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font(
                "Segoe UI",
                15.0F,
                FontStyle.Bold
            ),
            .ForeColor = Color.White
        }

        Dim userLabel As New Label With {
            .AutoSize = False,
            .Size = New Size(190, 80),
            .Location = New Point(15, 145),
            .Text =
                CurrentUser.FullName &
                Environment.NewLine &
                CurrentUser.RoleName,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font(
                "Segoe UI",
                10.0F,
                FontStyle.Bold
            ),
            .ForeColor = Color.FromArgb(226, 232, 240),
            .BackColor = Color.FromArgb(51, 65, 85)
        }

        sidePanel.Controls.Add(logoLabel)
        sidePanel.Controls.Add(userLabel)

        If CurrentUser.RoleName = "Admin" Then

            Dim btnUserManagement As New Button With {
        .Text = "USER MANAGEMENT",
        .Location = New Point(20, 260),
        .Size = New Size(180, 48),
        .Font = New Font(
            "Segoe UI",
            9.5F,
            FontStyle.Bold
        ),
        .ForeColor = Color.White,
        .BackColor = Color.FromArgb(37, 99, 235),
        .FlatStyle = FlatStyle.Flat,
        .Cursor = Cursors.Hand
    }

            btnUserManagement.FlatAppearance.BorderSize = 0

            btnUserManagement.FlatAppearance.MouseOverBackColor =
        Color.FromArgb(29, 78, 216)

            AddHandler btnUserManagement.Click,
        AddressOf OpenUserManagement

            sidePanel.Controls.Add(btnUserManagement)
        End If

        Me.Controls.Add(headerPanel)
        Me.Controls.Add(sidePanel)

        Dim dashboardTitle As New Label With {
            .AutoSize = True,
            .Text = "Dashboard",
            .Font = New Font(
                "Segoe UI",
                22.0F,
                FontStyle.Bold
            ),
            .ForeColor = Color.FromArgb(15, 23, 42),
            .Location = New Point(265, 135)
        }

        Dim dashboardSubtitle As New Label With {
            .AutoSize = True,
            .Text =
                "Manage hospital operations and patient services",
            .Font = New Font("Segoe UI", 10.0F),
            .ForeColor = Color.FromArgb(100, 116, 139),
            .Location = New Point(268, 177)
        }

        Me.Controls.Add(dashboardTitle)
        Me.Controls.Add(dashboardSubtitle)

        StyleDashboardButton(
            btnPatient,
            "PATIENTS",
            "Manage patient records",
            265,
            220
        )

        StyleDashboardButton(
            btnDoctor,
            "DOCTORS",
            "Manage medical staff",
            555,
            220
        )

        StyleDashboardButton(
            btnNurseManagment,
            "NURSES",
            "Manage nursing staff",
            845,
            220
        )

        StyleDashboardButton(
            btnDepartmentManagment,
            "DEPARTMENTS",
            "Hospital departments",
            265,
            350
        )

        StyleDashboardButton(
            btnOutPatientManagment,
            "OUTPATIENTS",
            "Outpatient services",
            555,
            350
        )

        StyleDashboardButton(
            btnAdmission,
            "ADMISSIONS",
            "Patient admissions",
            845,
            350
        )

        StyleDashboardButton(
            btnBilling,
            "BILLING",
            "Bills and payments",
            265,
            480
        )

        StyleDashboardButton(
            btnPrescriptions,
            "PRESCRIPTIONS",
            "Medication records",
            555,
            480
        )

        StyleDashboardButton(
            btnMedication,
            "MEDICATIONS",
            "Manage medication catalog",
            845,
            480
        )

        If Not Me.Controls.Contains(btnMedication) Then
            Me.Controls.Add(btnMedication)
        End If

        RemoveHandler btnMedication.Click, AddressOf OpenMedicationManagement
        AddHandler btnMedication.Click, AddressOf OpenMedicationManagement

        StyleDashboardButton(
            btnReports,
            "REPORTS",
            "View system reports",
            265,
            610
        )
        ArrangeVisibleDashboardButtons()

        btnPrevious.Parent = sidePanel
        btnPrevious.Location = New Point(20, 560)
        btnPrevious.Size = New Size(180, 48)
        btnPrevious.Text = "LOGOUT"
        btnPrevious.Font =
            New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnPrevious.ForeColor = Color.White
        btnPrevious.BackColor =
            Color.FromArgb(51, 65, 85)
        btnPrevious.FlatStyle = FlatStyle.Flat
        btnPrevious.FlatAppearance.BorderSize = 0
        btnPrevious.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(71, 85, 105)
        btnPrevious.Cursor = Cursors.Hand

        btnExit.Parent = sidePanel
        btnExit.Location = New Point(20, 620)
        btnExit.Size = New Size(180, 48)
        btnExit.Text = "EXIT"
        btnExit.Font =
            New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnExit.ForeColor = Color.White
        btnExit.BackColor =
            Color.FromArgb(220, 38, 38)
        btnExit.FlatStyle = FlatStyle.Flat
        btnExit.FlatAppearance.BorderSize = 0
        btnExit.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(185, 28, 28)
        btnExit.Cursor = Cursors.Hand

        headerPanel.BringToFront()
        sidePanel.BringToFront()
    End Sub

    Private Sub StyleDashboardButton(
        button As Button,
        title As String,
        description As String,
        xPosition As Integer,
        yPosition As Integer
    )

        button.Location =
            New Point(xPosition, yPosition)

        button.Size = New Size(235, 135)

        button.Text = ""
        button.Padding = New Padding(0)
        button.Controls.Clear()

        button.ForeColor =
            Color.FromArgb(30, 41, 59)

        button.BackColor = Color.White
        button.Image = Nothing
        button.FlatStyle = FlatStyle.Flat

        button.FlatAppearance.BorderColor =
            Color.FromArgb(226, 232, 240)

        button.FlatAppearance.BorderSize = 1

        button.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(239, 246, 255)

        button.Cursor = Cursors.Hand

        Dim titleLabel As New Label With {
            .Text = title,
            .Location = New Point(10, 32),
            .Size = New Size(button.Width - 20, 27),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(30, 41, 59),
            .BackColor = Color.Transparent,
            .Cursor = Cursors.Hand
        }

        Dim descriptionLabel As New Label With {
            .Text = description,
            .Location = New Point(10, 63),
            .Size = New Size(button.Width - 20, 40),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(71, 85, 105),
            .BackColor = Color.Transparent,
            .Cursor = Cursors.Hand
        }

        AddHandler titleLabel.Click,
            Sub(sender As Object, e As EventArgs)
                button.PerformClick()
            End Sub

        AddHandler descriptionLabel.Click,
            Sub(sender As Object, e As EventArgs)
                button.PerformClick()
            End Sub

        button.Controls.Add(titleLabel)
        button.Controls.Add(descriptionLabel)
    End Sub
    Private Sub ArrangeVisibleDashboardButtons()

        Dim orderedButtons() As Button = {
        btnPatient,
        btnDoctor,
        btnNurseManagment,
        btnDepartmentManagment,
        btnOutPatientManagment,
        btnAdmission,
        btnBilling,
        btnPrescriptions,
        btnMedication,
        btnReports
    }

        Dim visibleButtons As New System.Collections.Generic.List(Of Button)

        For Each button As Button In orderedButtons
            If button.Visible Then
                visibleButtons.Add(button)
            End If
        Next

        If visibleButtons.Count = 4 Then

            Dim positions() As Point = {
            New Point(385, 245),
            New Point(685, 245),
            New Point(385, 395),
            New Point(685, 395)
        }

            For index As Integer = 0 To 3
                visibleButtons(index).Location =
                positions(index)

                visibleButtons(index).Size =
                New Size(270, 115)
            Next

        ElseIf visibleButtons.Count = 3 Then

            Dim positions() As Point = {
            New Point(265, 280),
            New Point(555, 280),
            New Point(845, 280)
        }

            For index As Integer = 0 To 2
                visibleButtons(index).Location =
                positions(index)
            Next

        ElseIf visibleButtons.Count = 2 Then

            visibleButtons(0).Location =
            New Point(410, 290)

            visibleButtons(1).Location =
            New Point(700, 290)

        ElseIf visibleButtons.Count = 1 Then

            visibleButtons(0).Location =
            New Point(555, 290)

        ElseIf visibleButtons.Count = 10 Then

            Dim contentLeft As Integer = 220
            Dim contentWidth As Integer = Me.ClientSize.Width - contentLeft
            Dim cardWidth As Integer = 235
            Dim cardHeight As Integer = 135
            Dim rowGap As Integer = 10
            Dim threeCardGap As Integer = 10
            Dim fourCardGap As Integer = 10

            Dim threeCardRowWidth As Integer =
                (cardWidth * 3) + (threeCardGap * 2)

            Dim fourCardRowWidth As Integer =
                (cardWidth * 4) + (fourCardGap * 3)

            Dim threeCardStartX As Integer =
                contentLeft + ((contentWidth - threeCardRowWidth) \ 2)

            Dim fourCardStartX As Integer =
                contentLeft + ((contentWidth - fourCardRowWidth) \ 2)

            ' Small, balanced space above and below the complete card group.
            Dim startY As Integer = 260

            Dim positions() As Point = {
                New Point(threeCardStartX, startY),
                New Point(threeCardStartX + cardWidth + threeCardGap, startY),
                New Point(threeCardStartX + ((cardWidth + threeCardGap) * 2), startY),
                New Point(fourCardStartX, startY + cardHeight + rowGap),
                New Point(fourCardStartX + cardWidth + fourCardGap, startY + cardHeight + rowGap),
                New Point(fourCardStartX + ((cardWidth + fourCardGap) * 2), startY + cardHeight + rowGap),
                New Point(fourCardStartX + ((cardWidth + fourCardGap) * 3), startY + cardHeight + rowGap),
                New Point(threeCardStartX, startY + ((cardHeight + rowGap) * 2)),
                New Point(threeCardStartX + cardWidth + threeCardGap, startY + ((cardHeight + rowGap) * 2)),
                New Point(threeCardStartX + ((cardWidth + threeCardGap) * 2), startY + ((cardHeight + rowGap) * 2))
            }

            For index As Integer = 0 To 9
                visibleButtons(index).Location = positions(index)
                visibleButtons(index).Size = New Size(cardWidth, cardHeight)
                visibleButtons(index).Padding = New Padding(0)

                If visibleButtons(index).Controls.Count >= 2 Then
                    visibleButtons(index).Controls(0).Location = New Point(10, 32)
                    visibleButtons(index).Controls(0).Size = New Size(cardWidth - 20, 27)
                    visibleButtons(index).Controls(1).Location = New Point(10, 63)
                    visibleButtons(index).Controls(1).Size = New Size(cardWidth - 20, 42)
                End If
            Next

        Else

            Dim xPositions() As Integer = {
            265,
            555,
            845
        }

            For index As Integer =
            0 To visibleButtons.Count - 1

                Dim column As Integer = index Mod 3
                Dim row As Integer = index \ 3

                visibleButtons(index).Location =
                New Point(
                    xPositions(column),
                    220 + (row * 130)
                )
            Next
        End If
    End Sub
    Private Sub btnPatient_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnPatient.Click

        Dim form As New PatientForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnDoctor_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDoctor.Click

        Dim form As New DoctorForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnNurseManagment_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnNurseManagment.Click

        Dim form As New NurseForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnDepartmentManagment_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDepartmentManagment.Click

        Dim form As New DepartmentForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnOutPatientManagment_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnOutPatientManagment.Click

        Dim form As New OutPatientForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnAdmission_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnAdmission.Click

        Dim form As New AdmissionForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnBilling_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnBilling.Click

        Dim form As New BillingForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnPrescriptions_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnPrescriptions.Click

        Dim form As New PrescriptionForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnReports_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReports.Click

        Dim form As New ReportsForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub OpenMedicationManagement(
        sender As Object,
        e As EventArgs
    )
        Dim form As New MedicationForm()
        form.Show()
        Me.Hide()
    End Sub

    Private Sub btnPrevious_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnPrevious.Click

        Dim answer As DialogResult =
            MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If answer = DialogResult.Yes Then
            CurrentUser.ClearSession()

            Dim loginForm As New LoginForm()
            loginForm.Show()
            Me.Close()
        End If
    End Sub

    Private Sub btnExit_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnExit.Click

        Dim answer As DialogResult =
            MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If answer = DialogResult.Yes Then
            CurrentUser.ClearSession()
            Application.Exit()
        End If
    End Sub
    Private Sub OpenUserManagement(
    sender As Object,
    e As EventArgs
)
        Dim form As New UserManagementForm()
        form.Show()
        Me.Hide()
    End Sub
End Class
