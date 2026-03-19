<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HospitalBillingForm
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
        lblPatientName = New Label()
        txtPatientName = New TextBox()
        lblWardType = New Label()
        cmbWardType = New ComboBox()
        grpServices = New GroupBox()
        chkSurgery = New CheckBox()
        chkXRay = New CheckBox()
        chkLab = New CheckBox()
        btnCalculate = New Button()
        dgvBills = New DataGridView()
        lblTotalResult = New Label()
        lblSubTotal = New Label()
        lblVAT = New Label()
        lblPremium = New Label()
        pnlHeader.SuspendLayout()
        grpServices.SuspendLayout()
        CType(dgvBills, System.ComponentModel.ISupportInitialize).BeginInit()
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
        lblTitle.ForeColor = Color.FromArgb(0, 190, 242)
        lblTitle.Location = New Point(20, 15)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(286, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Hospital Billing Module"
        '
        'lblPatientName
        '
        lblPatientName.AutoSize = True
        lblPatientName.ForeColor = Color.White
        lblPatientName.Location = New Point(30, 80)
        lblPatientName.Name = "lblPatientName"
        lblPatientName.Size = New Size(79, 15)
        lblPatientName.TabIndex = 1
        lblPatientName.Text = "Patient Name"
        '
        'txtPatientName
        '
        txtPatientName.BackColor = Color.FromArgb(45, 45, 48)
        txtPatientName.BorderStyle = BorderStyle.FixedSingle
        txtPatientName.ForeColor = Color.White
        txtPatientName.Location = New Point(30, 100)
        txtPatientName.Name = "txtPatientName"
        txtPatientName.Size = New Size(200, 23)
        txtPatientName.TabIndex = 2
        '
        'lblWardType
        '
        lblWardType.AutoSize = True
        lblWardType.ForeColor = Color.White
        lblWardType.Location = New Point(30, 140)
        lblWardType.Name = "lblWardType"
        lblWardType.Size = New Size(62, 15)
        lblWardType.TabIndex = 3
        lblWardType.Text = "Ward Type"
        '
        'cmbWardType
        '
        cmbWardType.BackColor = Color.FromArgb(45, 45, 48)
        cmbWardType.DropDownStyle = ComboBoxStyle.DropDownList
        cmbWardType.FlatStyle = FlatStyle.Flat
        cmbWardType.ForeColor = Color.White
        cmbWardType.FormattingEnabled = True
        cmbWardType.Items.AddRange(New Object() {"General", "Semi-Private", "Private"})
        cmbWardType.Location = New Point(30, 160)
        cmbWardType.Name = "cmbWardType"
        cmbWardType.Size = New Size(200, 23)
        cmbWardType.TabIndex = 4
        '
        'grpServices
        '
        grpServices.Controls.Add(chkSurgery)
        grpServices.Controls.Add(chkXRay)
        grpServices.Controls.Add(chkLab)
        grpServices.ForeColor = Color.White
        grpServices.Location = New Point(30, 200)
        grpServices.Name = "grpServices"
        grpServices.Size = New Size(200, 120)
        grpServices.TabIndex = 5
        grpServices.TabStop = False
        grpServices.Text = "Optional Services"
        '
        'chkSurgery
        '
        chkSurgery.AutoSize = True
        chkSurgery.Location = New Point(20, 85)
        chkSurgery.Name = "chkSurgery"
        chkSurgery.Size = New Size(109, 19)
        chkSurgery.TabIndex = 2
        chkSurgery.Text = "Surgery ($1000)"
        chkSurgery.UseVisualStyleBackColor = True
        '
        'chkXRay
        '
        chkXRay.AutoSize = True
        chkXRay.Location = New Point(20, 55)
        chkXRay.Name = "chkXRay"
        chkXRay.Size = New Size(99, 19)
        chkXRay.TabIndex = 1
        chkXRay.Text = "X-Ray ($100)"
        chkXRay.UseVisualStyleBackColor = True
        '
        'chkLab
        '
        chkLab.AutoSize = True
        chkLab.Location = New Point(20, 25)
        chkLab.Name = "chkLab"
        chkLab.Size = New Size(88, 19)
        chkLab.TabIndex = 0
        chkLab.Text = "Lab ($150)"
        chkLab.UseVisualStyleBackColor = True
        '
        'btnCalculate
        '
        btnCalculate.BackColor = Color.FromArgb(0, 122, 204)
        btnCalculate.FlatAppearance.BorderSize = 0
        btnCalculate.FlatStyle = FlatStyle.Flat
        btnCalculate.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnCalculate.ForeColor = Color.White
        btnCalculate.Location = New Point(30, 340)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(200, 40)
        btnCalculate.TabIndex = 9
        btnCalculate.Text = "Process Bill"
        btnCalculate.UseVisualStyleBackColor = False
        '
        'dgvBills
        '
        dgvBills.AllowUserToAddRows = False
        dgvBills.BackgroundColor = Color.FromArgb(45, 45, 48)
        dgvBills.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBills.Location = New Point(260, 80)
        dgvBills.Name = "dgvBills"
        dgvBills.ReadOnly = True
        dgvBills.RowTemplate.Height = 25
        dgvBills.Size = New Size(560, 240)
        dgvBills.TabIndex = 10
        '
        'lblTotalResult
        '
        lblTotalResult.AutoSize = True
        lblTotalResult.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblTotalResult.ForeColor = Color.FromArgb(0, 190, 242)
        lblTotalResult.Location = New Point(260, 385)
        lblTotalResult.Name = "lblTotalResult"
        lblTotalResult.Size = New Size(130, 25)
        lblTotalResult.TabIndex = 11
        lblTotalResult.Text = "Total Bill: $0"
        '
        'lblSubTotal
        '
        lblSubTotal.AutoSize = True
        lblSubTotal.ForeColor = Color.White
        lblSubTotal.Location = New Point(260, 335)
        lblSubTotal.Name = "lblSubTotal"
        lblSubTotal.Size = New Size(72, 15)
        lblSubTotal.TabIndex = 12
        lblSubTotal.Text = "Subtotal: $0"
        '
        'lblVAT
        '
        lblVAT.AutoSize = True
        lblVAT.ForeColor = Color.White
        lblVAT.Location = New Point(260, 360)
        lblVAT.Name = "lblVAT"
        lblVAT.Size = New Size(67, 15)
        lblVAT.TabIndex = 13
        lblVAT.Text = "VAT (12%): $0"
        '
        'lblPremium
        '
        lblPremium.AutoSize = True
        lblPremium.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblPremium.ForeColor = Color.FromArgb(231, 76, 60)
        lblPremium.Location = New Point(600, 340)
        lblPremium.Name = "lblPremium"
        lblPremium.Size = New Size(125, 19)
        lblPremium.TabIndex = 14
        lblPremium.Text = "PREMIUM BILLING"
        lblPremium.Visible = False
        '
        'HospitalBillingForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(30, 30, 30)
        ClientSize = New Size(850, 450)
        Controls.Add(lblPremium)
        Controls.Add(lblVAT)
        Controls.Add(lblSubTotal)
        Controls.Add(lblTotalResult)
        Controls.Add(dgvBills)
        Controls.Add(btnCalculate)
        Controls.Add(grpServices)
        Controls.Add(cmbWardType)
        Controls.Add(lblWardType)
        Controls.Add(txtPatientName)
        Controls.Add(lblPatientName)
        Controls.Add(pnlHeader)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "HospitalBillingForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Hospital Billing"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        grpServices.ResumeLayout(False)
        grpServices.PerformLayout()
        CType(dgvBills, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblPatientName As Label
    Friend WithEvents txtPatientName As TextBox
    Friend WithEvents lblWardType As Label
    Friend WithEvents cmbWardType As ComboBox
    Friend WithEvents grpServices As GroupBox
    Friend WithEvents chkLab As CheckBox
    Friend WithEvents chkXRay As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents dgvBills As DataGridView
    Friend WithEvents lblTotalResult As Label
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents lblVAT As Label
    Friend WithEvents lblPremium As Label
End Class
