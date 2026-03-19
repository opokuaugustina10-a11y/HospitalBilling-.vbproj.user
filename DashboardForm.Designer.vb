<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DashboardForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlHeader = New Panel()
        lblDashboardTitle = New Label()
        btnHospitalModule = New Button()
        btnStudentLoanModule = New Button()
        btnLogout = New Button()
        pnlStats = New Panel()
        pnlCard2 = New Panel()
        lblCard2Value = New Label()
        lblCard2Title = New Label()
        pnlCard1 = New Panel()
        lblCard1Value = New Label()
        lblCard1Title = New Label()
        pnlChartContainer = New Panel()
        lblStatsTitle = New Label()
        pnlHeader.SuspendLayout()
        pnlStats.SuspendLayout()
        pnlCard2.SuspendLayout()
        pnlCard1.SuspendLayout()
        SuspendLayout()
        '
        'pnlHeader
        '
        pnlHeader.BackColor = Color.FromArgb(45, 45, 48)
        pnlHeader.Controls.Add(lblDashboardTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(900, 80)
        pnlHeader.TabIndex = 0
        '
        'lblDashboardTitle
        '
        lblDashboardTitle.AutoSize = True
        lblDashboardTitle.Font = New Font("Segoe UI", 24F, FontStyle.Bold)
        lblDashboardTitle.ForeColor = Color.FromArgb(0, 190, 242)
        lblDashboardTitle.Location = New Point(20, 15)
        lblDashboardTitle.Name = "lblDashboardTitle"
        lblDashboardTitle.Size = New Size(300, 45)
        lblDashboardTitle.TabIndex = 0
        lblDashboardTitle.Text = "System Dashboard"
        '
        'btnHospitalModule
        '
        btnHospitalModule.BackColor = Color.FromArgb(0, 122, 204)
        btnHospitalModule.FlatAppearance.BorderSize = 0
        btnHospitalModule.FlatStyle = FlatStyle.Flat
        btnHospitalModule.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnHospitalModule.ForeColor = Color.White
        btnHospitalModule.Location = New Point(30, 100)
        btnHospitalModule.Name = "btnHospitalModule"
        btnHospitalModule.Size = New Size(250, 50)
        btnHospitalModule.TabIndex = 1
        btnHospitalModule.Text = "Hospital Billing"
        btnHospitalModule.UseVisualStyleBackColor = False
        '
        'btnStudentLoanModule
        '
        btnStudentLoanModule.BackColor = Color.FromArgb(0, 150, 136)
        btnStudentLoanModule.FlatAppearance.BorderSize = 0
        btnStudentLoanModule.FlatStyle = FlatStyle.Flat
        btnStudentLoanModule.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnStudentLoanModule.ForeColor = Color.White
        btnStudentLoanModule.Location = New Point(30, 160)
        btnStudentLoanModule.Name = "btnStudentLoanModule"
        btnStudentLoanModule.Size = New Size(250, 50)
        btnStudentLoanModule.TabIndex = 2
        btnStudentLoanModule.Text = "Student Loans"
        btnStudentLoanModule.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        btnLogout.BackColor = Color.FromArgb(231, 76, 60)
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(30, 500)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(250, 35)
        btnLogout.TabIndex = 3
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        '
        'pnlStats
        '
        pnlStats.BackColor = Color.FromArgb(45, 45, 48)
        pnlStats.Controls.Add(pnlCard2)
        pnlStats.Controls.Add(pnlCard1)
        pnlStats.Controls.Add(pnlChartContainer)
        pnlStats.Controls.Add(lblStatsTitle)
        pnlStats.Location = New Point(300, 100)
        pnlStats.Name = "pnlStats"
        pnlStats.Size = New Size(570, 435)
        pnlStats.TabIndex = 4
        '
        'pnlCard2
        '
        pnlCard2.BackColor = Color.FromArgb(30, 30, 30)
        pnlCard2.Controls.Add(lblCard2Value)
        pnlCard2.Controls.Add(lblCard2Title)
        pnlCard2.Location = New Point(300, 60)
        pnlCard2.Name = "pnlCard2"
        pnlCard2.Size = New Size(250, 70)
        pnlCard2.TabIndex = 3
        '
        'lblCard2Value
        '
        lblCard2Value.AutoSize = True
        lblCard2Value.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblCard2Value.ForeColor = Color.FromArgb(0, 150, 136)
        lblCard2Value.Location = New Point(10, 30)
        lblCard2Value.Name = "lblCard2Value"
        lblCard2Value.Size = New Size(39, 30)
        lblCard2Value.TabIndex = 1
        lblCard2Value.Text = "$0"
        '
        'lblCard2Title
        '
        lblCard2Title.AutoSize = True
        lblCard2Title.ForeColor = Color.White
        lblCard2Title.Location = New Point(10, 10)
        lblCard2Title.Name = "lblCard2Title"
        lblCard2Title.Size = New Size(111, 15)
        lblCard2Title.TabIndex = 0
        lblCard2Title.Text = "Student Loan Total"
        '
        'pnlCard1
        '
        pnlCard1.BackColor = Color.FromArgb(30, 30, 30)
        pnlCard1.Controls.Add(lblCard1Value)
        pnlCard1.Controls.Add(lblCard1Title)
        pnlCard1.Location = New Point(20, 60)
        pnlCard1.Name = "pnlCard1"
        pnlCard1.Size = New Size(250, 70)
        pnlCard1.TabIndex = 2
        '
        'lblCard1Value
        '
        lblCard1Value.AutoSize = True
        lblCard1Value.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblCard1Value.ForeColor = Color.FromArgb(0, 122, 204)
        lblCard1Value.Location = New Point(10, 30)
        lblCard1Value.Name = "lblCard1Value"
        lblCard1Value.Size = New Size(39, 30)
        lblCard1Value.TabIndex = 1
        lblCard1Value.Text = "$0"
        '
        'lblCard1Title
        '
        lblCard1Title.AutoSize = True
        lblCard1Title.ForeColor = Color.White
        lblCard1Title.Location = New Point(10, 10)
        lblCard1Title.Name = "lblCard1Title"
        lblCard1Title.Size = New Size(99, 15)
        lblCard1Title.TabIndex = 0
        lblCard1Title.Text = "Hospital Revenue"
        '
        'pnlChartContainer
        '
        pnlChartContainer.BackColor = Color.FromArgb(30, 30, 30)
        pnlChartContainer.BorderStyle = BorderStyle.FixedSingle
        pnlChartContainer.Location = New Point(20, 150)
        pnlChartContainer.Name = "pnlChartContainer"
        pnlChartContainer.Size = New Size(530, 260)
        pnlChartContainer.TabIndex = 1
        '
        'lblStatsTitle
        '
        lblStatsTitle.AutoSize = True
        lblStatsTitle.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblStatsTitle.ForeColor = Color.White
        lblStatsTitle.Location = New Point(20, 15)
        lblStatsTitle.Name = "lblStatsTitle"
        lblStatsTitle.Size = New Size(211, 30)
        lblStatsTitle.TabIndex = 0
        lblStatsTitle.Text = "System Overview %"
        '
        'DashboardForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(30, 30, 30)
        ClientSize = New Size(900, 560)
        Controls.Add(pnlStats)
        Controls.Add(btnLogout)
        Controls.Add(btnStudentLoanModule)
        Controls.Add(btnHospitalModule)
        Controls.Add(pnlHeader)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "DashboardForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Main Dashboard"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlStats.ResumeLayout(False)
        pnlStats.PerformLayout()
        pnlCard2.ResumeLayout(False)
        pnlCard2.PerformLayout()
        pnlCard1.ResumeLayout(False)
        pnlCard1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblDashboardTitle As Label
    Friend WithEvents btnHospitalModule As Button
    Friend WithEvents btnStudentLoanModule As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlStats As Panel
    Friend WithEvents lblStatsTitle As Label
    Friend WithEvents pnlChartContainer As Panel
    Friend WithEvents pnlCard1 As Panel
    Friend WithEvents lblCard1Title As Label
    Friend WithEvents lblCard1Value As Label
    Friend WithEvents pnlCard2 As Panel
    Friend WithEvents lblCard2Title As Label
    Friend WithEvents lblCard2Value As Label
End Class
