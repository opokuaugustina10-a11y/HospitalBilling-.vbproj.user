<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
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
        pnlContainer = New Panel()
        lblError = New Label()
        lblPass = New Label()
        lblUser = New Label()
        btnLogin = New Button()
        txtPassword = New TextBox()
        txtUsername = New TextBox()
        lblTitle = New Label()
        pnlContainer.SuspendLayout()
        SuspendLayout()
        '
        'pnlContainer
        '
        pnlContainer.BackColor = Color.FromArgb(45, 45, 48)
        pnlContainer.Controls.Add(lblError)
        pnlContainer.Controls.Add(lblPass)
        pnlContainer.Controls.Add(lblUser)
        pnlContainer.Controls.Add(btnLogin)
        pnlContainer.Controls.Add(txtPassword)
        pnlContainer.Controls.Add(txtUsername)
        pnlContainer.Controls.Add(lblTitle)
        pnlContainer.Location = New Point(50, 50)
        pnlContainer.Name = "pnlContainer"
        pnlContainer.Padding = New Padding(20)
        pnlContainer.Size = New Size(300, 350)
        pnlContainer.TabIndex = 0
        '
        'lblError
        '
        lblError.AutoSize = True
        lblError.ForeColor = Color.FromArgb(231, 76, 60)
        lblError.Location = New Point(40, 220)
        lblError.Name = "lblError"
        lblError.Size = New Size(0, 15)
        lblError.TabIndex = 6
        '
        'lblPass
        '
        lblPass.AutoSize = True
        lblPass.Font = New Font("Segoe UI", 10F)
        lblPass.ForeColor = Color.White
        lblPass.Location = New Point(40, 158)
        lblPass.Name = "lblPass"
        lblPass.Size = New Size(67, 19)
        lblPass.TabIndex = 5
        lblPass.Text = "Password"
        '
        'lblUser
        '
        lblUser.AutoSize = True
        lblUser.Font = New Font("Segoe UI", 10F)
        lblUser.ForeColor = Color.White
        lblUser.Location = New Point(40, 88)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(71, 19)
        lblUser.TabIndex = 4
        lblUser.Text = "Username"
        '
        'btnLogin
        '
        btnLogin.BackColor = Color.FromArgb(0, 122, 204)
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(40, 250)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(220, 40)
        btnLogin.TabIndex = 3
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        '
        'txtPassword
        '
        txtPassword.BackColor = Color.FromArgb(30, 30, 30)
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Font = New Font("Segoe UI", 12F)
        txtPassword.ForeColor = Color.White
        txtPassword.Location = New Point(40, 180)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(220, 29)
        txtPassword.TabIndex = 2
        '
        'txtUsername
        '
        txtUsername.BackColor = Color.FromArgb(30, 30, 30)
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.Font = New Font("Segoe UI", 12F)
        txtUsername.ForeColor = Color.White
        txtUsername.Location = New Point(40, 110)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(220, 29)
        txtUsername.TabIndex = 1
        '
        'lblTitle
        '
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(0, 190, 242)
        lblTitle.Location = New Point(40, 30)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(220, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "System Access"
        '
        'LoginForm
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(30, 30, 30)
        ClientSize = New Size(400, 450)
        Controls.Add(pnlContainer)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Integrated Management System"
        pnlContainer.ResumeLayout(False)
        pnlContainer.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlContainer As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblUser As Label
    Friend WithEvents lblPass As Label
    Friend WithEvents lblError As Label
End Class
