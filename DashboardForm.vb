Imports System.Linq

Public Class DashboardForm
    ''' <summary>
    ''' Dashboard acts as the navigation hub and displays key metrics.
    ''' </summary>
    Private Sub DashboardForm_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        UpdateStats()
    End Sub

    Private Sub btnHospitalModule_Click(sender As Object, e As EventArgs) Handles btnHospitalModule.Click
        Dim hospitalForm As New HospitalBillingForm()
        hospitalForm.Show()
    End Sub

    Private Sub btnStudentLoanModule_Click(sender As Object, e As EventArgs) Handles btnStudentLoanModule.Click
        Dim studentLoanForm As New StudentLoanForm()
        studentLoanForm.Show()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LoginForm.Show()
        Me.Close()
    End Sub

    Private Sub UpdateStats()
        Dim totalHospitalRevenue As Decimal = SharedData.HospitalRecords.Sum(Function(r) r.TotalBill)
        Dim totalLoanAmount As Decimal = SharedData.StudentLoanRecords.Sum(Function(r) r.LoanAmount)

        lblCard1Value.Text = totalHospitalRevenue.ToString("C0")
        lblCard2Value.Text = totalLoanAmount.ToString("C0")

        ' Calculate percentages for the title
        Dim totalActivity As Decimal = totalHospitalRevenue + totalLoanAmount
        If totalActivity > 0 Then
            Dim hospitalPct As Integer = CInt((totalHospitalRevenue / totalActivity) * 100)
            Dim loanPct As Integer = 100 - hospitalPct
            lblStatsTitle.Text = $"Overview: {hospitalPct}% Hospital | {loanPct}% Loans"
        Else
            lblStatsTitle.Text = "Overview: No Data Available"
        End If

        ' Redraw chart
        pnlChartContainer.Invalidate()
    End Sub

    Private Sub pnlChartContainer_Paint(sender As Object, e As PaintEventArgs) Handles pnlChartContainer.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim totalHospitalRevenue As Decimal = SharedData.HospitalRecords.Sum(Function(r) r.TotalBill)
        Dim totalLoanAmount As Decimal = SharedData.StudentLoanRecords.Sum(Function(r) r.LoanAmount)
        Dim totalActivity As Decimal = totalHospitalRevenue + totalLoanAmount

        If totalActivity = 0 Then
            g.DrawString("Add data in modules to see chart", Me.Font, Brushes.Gray, 50, 100)
            Return
        End If

        Dim margin As Integer = 40
        Dim chartWidth As Integer = pnlChartContainer.Width - (margin * 2)
        Dim chartHeight As Integer = pnlChartContainer.Height - (margin * 2)

        ' Simple Bar Chart
        Dim barWidth As Integer = 100
        Dim spacing As Integer = 100

        ' Calculate bar heights relative to max value
        Dim maxValue As Decimal = Math.Max(totalHospitalRevenue, totalLoanAmount)
        If maxValue = 0 Then maxValue = 1

        Dim h1 As Integer = CInt((totalHospitalRevenue / maxValue) * chartHeight)
        Dim h2 As Integer = CInt((totalLoanAmount / maxValue) * chartHeight)

        ' Draw Bars
        Dim rect1 As New Rectangle(margin + 50, margin + (chartHeight - h1), barWidth, h1)
        Dim rect2 As New Rectangle(margin + 50 + barWidth + spacing, margin + (chartHeight - h2), barWidth, h2)

        g.FillRectangle(New SolidBrush(Color.FromArgb(0, 122, 204)), rect1)
        g.FillRectangle(New SolidBrush(Color.FromArgb(0, 150, 136)), rect2)

        ' Labels
        Dim fontBold As New Font("Segoe UI", 10, FontStyle.Bold)
        g.DrawString("Hospital", fontBold, Brushes.White, margin + 50, margin + chartHeight + 5)
        g.DrawString("Student Loans", fontBold, Brushes.White, margin + 50 + barWidth + spacing - 20, margin + chartHeight + 5)

        ' Values on top of bars
        g.DrawString(totalHospitalRevenue.ToString("C0"), Me.Font, Brushes.White, margin + 50, margin + (chartHeight - h1) - 20)
        g.DrawString(totalLoanAmount.ToString("C0"), Me.Font, Brushes.White, margin + 50 + barWidth + spacing, margin + (chartHeight - h2) - 20)
    End Sub
End Class
