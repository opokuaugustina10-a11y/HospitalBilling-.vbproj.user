Public Class LoginForm
    ''' <summary>
    ''' Handles the login logic with hardcoded credentials as per requirements.
    ''' </summary>
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Hardcoded credentials: admin / level300
        Dim validUser As String = "admin"
        Dim validPass As String = "level300"

        If txtUsername.Text = validUser AndAlso txtPassword.Text = validPass Then
            lblError.Text = ""
            Dim dashboard As New DashboardForm()
            dashboard.Show()
            Me.Hide()
        Else
            lblError.Text = "Invalid username or password."
        End If
    End Sub
End Class
