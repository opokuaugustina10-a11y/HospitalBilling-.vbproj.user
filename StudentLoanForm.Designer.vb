<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class StudentLoanForm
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
        lblTitle = New Label()
        lblStudentName = New Label()
        txtStudentName = New TextBox()
        lblGPA = New Label()
        txtGPA = New TextBox()
        lblIncome = New Label()
        txtIncome = New TextBox()
        lblLoanAmount = New Label()
        txtLoanAmount = New TextBox()
        btnCalculate = New Button()
        dgvLoans = New DataGridView()
        lblMonthlyResult = New Label()
        lblTotalResult = New Label()
        lblEligibility = New Label()
        pnlHeader.SuspendLayout()
        CType(dgvLoans, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        '
        'pnlHeader
        '
        pnlHeader.BackColor = Color.FromArgb(45, 45, 48)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(850, 60)
        pnlHeader.TabIndex = 0
        '
        'lblTitle
        '
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(0, 150, 136)
        lblTitle.Location = New Point(20, 15)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(256, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Student Loan Module"
        '
        'lblStudentName
        '
        lblStudentName.AutoSize = True
        lblStudentName.ForeColor = Color.White
        lblStudentName.Location = New Point(30, 80)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(83, 15)
        lblStudentName.TabIndex = 1
        lblStudentName.Text = "Student Name"
        '
        'txtStudentName
        '
        txtStudentName.BackColor = Color.FromArgb(45, 45, 48)
        txtStudentName.BorderStyle = BorderStyle.FixedSingle
        txtStudentName.ForeColor = Color.White
        txtStudentName.Location = New Point(30, 100)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(200, 23)
        txtStudentName.TabIndex = 2
        '
        'lblGPA
        '
        lblGPA.AutoSize = True
        lblGPA.ForeColor = Color.White
        lblGPA.Location = New Point(30, 140)
        lblGPA.Name = "lblGPA"
        lblGPA.Size = New Size(62, 15)
        lblGPA.TabIndex = 3
        lblGPA.Text = "GPA (0-4.0)"
        '
        'txtGPA
        '
        txtGPA.BackColor = Color.FromArgb(45, 45, 48)
        txtGPA.BorderStyle = BorderStyle.FixedSingle
        txtGPA.ForeColor = Color.White
        txtGPA.Location = New Point(30, 160)
        txtGPA.Name = "txtGPA"
        txtGPA.Size = New Size(200, 23)
        txtGPA.TabIndex = 4
        '
        'lblIncome
        '
        lblIncome.AutoSize = True
        lblIncome.ForeColor = Color.White
        lblIncome.Location = New Point(30, 200)
        lblIncome.Name = "lblIncome"
        lblIncome.Size = New Size(87, 15)
        lblIncome.TabIndex = 5
        lblIncome.Text = "Annual Income"
        '
        'txtIncome
        '
        txtIncome.BackColor = Color.FromArgb(45, 45, 48)
        txtIncome.BorderStyle = BorderStyle.FixedSingle
        txtIncome.ForeColor = Color.White
        txtIncome.Location = New Point(30, 220)
        txtIncome.Name = "txtIncome"
        txtIncome.Size = New Size(200, 23)
        txtIncome.TabIndex = 6
        '
        'lblLoanAmount
        '
        lblLoanAmount.AutoSize = True
        lblLoanAmount.ForeColor = Color.White
        lblLoanAmount.Location = New Point(30, 260)
        lblLoanAmount.Name = "lblLoanAmount"
        lblLoanAmount.Size = New Size(80, 15)
        lblLoanAmount.TabIndex = 7
        lblLoanAmount.Text = "Loan Amount"
        '
        'txtLoanAmount
        '
        txtLoanAmount.BackColor = Color.FromArgb(45, 45, 48)
        txtLoanAmount.BorderStyle = BorderStyle.FixedSingle
        txtLoanAmount.ForeColor = Color.White
        txtLoanAmount.Location = New Point(30, 280)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.Size = New Size(200, 23)
        txtLoanAmount.TabIndex = 8
        '
        'btnCalculate
        '
        btnCalculate.BackColor = Color.FromArgb(0, 150, 136)
        btnCalculate.FlatAppearance.BorderSize = 0
        btnCalculate.FlatStyle = FlatStyle.Flat
        btnCalculate.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnCalculate.ForeColor = Color.White
        btnCalculate.Location = New Point(30, 330)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(200, 40)
        btnCalculate.TabIndex = 9
        btnCalculate.Text = "Check Eligibility"
        btnCalculate.UseVisualStyleBackColor = False
        '
        'dgvLoans
        '
        dgvLoans.AllowUserToAddRows = False
        dgvLoans.BackgroundColor = Color.FromArgb(45, 45, 48)
        dgvLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvLoans.Location = New Point(260, 80)
        dgvLoans.Name = "dgvLoans"
        dgvLoans.ReadOnly = True
        dgvLoans.RowTemplate.Height = 25
        dgvLoans.Size = New Size(560, 240)
        dgvLoans.TabIndex = 10
        '
        'lblMonthlyResult
        '
        lblMonthlyResult.AutoSize = True
        lblMonthlyResult.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblMonthlyResult.ForeColor = Color.FromArgb(0, 150, 136)
        lblMonthlyResult.Location = New Point(260, 370)
        lblMonthlyResult.Name = "lblMonthlyResult"
        lblMonthlyResult.Size = New Size(198, 25)
        lblMonthlyResult.TabIndex = 11
        lblMonthlyResult.Text = "Monthly Payment: $0"
        '
        'lblTotalResult
        '
        lblTotalResult.AutoSize = True
        lblTotalResult.ForeColor = Color.White
        lblTotalResult.Location = New Point(260, 405)
        lblTotalResult.Name = "lblTotalResult"
        lblTotalResult.Size = New Size(101, 15)
        lblTotalResult.TabIndex = 12
        lblTotalResult.Text = "Total Repayment: $0"
        '
        'lblEligibility
        '
        lblEligibility.AutoSize = True
        lblEligibility.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        lblEligibility.ForeColor = Color.White
        lblEligibility.Location = New Point(260, 335)
        lblEligibility.Name = "lblEligibility"
        lblEligibility.Size = New Size(88, 21)
        lblEligibility.TabIndex = 13
        lblEligibility.Text = "Eligibility:"
        '
        'StudentLoanForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(30, 30, 30)
        ClientSize = New Size(850, 450)
        Controls.Add(lblEligibility)
        Controls.Add(lblTotalResult)
        Controls.Add(lblMonthlyResult)
        Controls.Add(dgvLoans)
        Controls.Add(btnCalculate)
        Controls.Add(txtLoanAmount)
        Controls.Add(lblLoanAmount)
        Controls.Add(txtIncome)
        Controls.Add(lblIncome)
        Controls.Add(txtGPA)
        Controls.Add(lblGPA)
        Controls.Add(txtStudentName)
        Controls.Add(lblStudentName)
        Controls.Add(pnlHeader)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "StudentLoanForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Loan"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        CType(dgvLoans, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents lblGPA As Label
    Friend WithEvents txtGPA As TextBox
    Friend WithEvents lblIncome As Label
    Friend WithEvents txtIncome As TextBox
    Friend WithEvents lblLoanAmount As Label
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents dgvLoans As DataGridView
    Friend WithEvents lblMonthlyResult As Label
    Friend WithEvents lblTotalResult As Label
    Friend WithEvents lblEligibility As Label
End Class
