Public Class StudentLoanForm
    ''' <summary>
    ''' Manages student loan eligibility and repayment calculations.
    ''' </summary>
    Private Sub StudentLoanForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshGrid()
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If String.IsNullOrWhiteSpace(txtStudentName.Text) Then
            MessageBox.Show("Please enter a student name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim loan As New StudentLoan()
            loan.StudentName = txtStudentName.Text
            loan.GPA = Double.Parse(txtGPA.Text)
            loan.AnnualIncome = Decimal.Parse(txtIncome.Text)
            loan.LoanAmount = Decimal.Parse(txtLoanAmount.Text)

            If loan.IsEligible Then
                lblEligibility.Text = "Eligibility: ELIGIBLE"
                lblEligibility.ForeColor = Color.FromArgb(0, 150, 136)
                
                ' Add to global list
                SharedData.StudentLoanRecords.Add(loan)
                
                ' Update UI
                lblMonthlyResult.Text = $"Monthly Payment: {loan.MonthlyRepayment:C}"
                lblTotalResult.Text = $"Total Repayment: {loan.TotalRepayment:C}"
                
                RefreshGrid()
                ClearFields()
            Else
                lblEligibility.Text = "Eligibility: NOT ELIGIBLE"
                lblEligibility.ForeColor = Color.FromArgb(231, 76, 60)
                lblMonthlyResult.Text = "Monthly Payment: $0"
                lblTotalResult.Text = "Total Repayment: $0"
                MessageBox.Show("Student does not meet eligibility criteria (GPA ≥ 2.5 and Income < $40,000).", "Ineligible", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Please enter valid numeric values for GPA, Income, and Loan Amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RefreshGrid()
        dgvLoans.DataSource = Nothing
        dgvLoans.DataSource = SharedData.StudentLoanRecords
        
        If dgvLoans.Columns.Count > 0 Then
            dgvLoans.Columns("StudentName").HeaderText = "Student"
            dgvLoans.Columns("LoanAmount").DefaultCellStyle.Format = "C"
            dgvLoans.Columns("MonthlyRepayment").DefaultCellStyle.Format = "C"
        End If
    End Sub

    Private Sub ClearFields()
        txtStudentName.Clear()
        txtGPA.Clear()
        txtIncome.Clear()
        txtLoanAmount.Clear()
        txtStudentName.Focus()
    End Sub
End Class
