Public Class HospitalBillingForm
    ''' <summary>
    ''' Manages the hospital billing calculations and records.
    ''' </summary>
    Private Sub HospitalBillingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbWardType.SelectedIndex = 0
        RefreshGrid()
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If String.IsNullOrWhiteSpace(txtPatientName.Text) Then
            MessageBox.Show("Please enter a patient name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim bill As New HospitalBill()
            bill.PatientName = txtPatientName.Text
            bill.WardType = cmbWardType.SelectedItem.ToString()
            bill.IncludesLab = chkLab.Checked
            bill.IncludesXRay = chkXRay.Checked
            bill.IncludesSurgery = chkSurgery.Checked

            ' Add to global list
            SharedData.HospitalRecords.Add(bill)

            ' Update UI
            lblSubTotal.Text = $"Subtotal: {bill.SubTotal:C}"
            lblVAT.Text = $"VAT (12%): {bill.VATAmount:C}"
            lblTotalResult.Text = $"Total Bill: {bill.TotalBill:C}"
            lblPremium.Visible = bill.IsPremiumBilling

            RefreshGrid()
            ClearFields()
        Catch ex As Exception
            MessageBox.Show("An error occurred during calculation: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RefreshGrid()
        dgvBills.DataSource = Nothing
        dgvBills.DataSource = SharedData.HospitalRecords
        
        ' Adjust grid columns if needed
        If dgvBills.Columns.Count > 0 Then
            dgvBills.Columns("PatientName").HeaderText = "Patient"
            dgvBills.Columns("WardType").HeaderText = "Ward"
            dgvBills.Columns("TotalBill").DefaultCellStyle.Format = "C"
        End If
    End Sub

    Private Sub ClearFields()
        txtPatientName.Clear()
        cmbWardType.SelectedIndex = 0
        chkLab.Checked = False
        chkXRay.Checked = False
        chkSurgery.Checked = False
        txtPatientName.Focus()
    End Sub
End Class
