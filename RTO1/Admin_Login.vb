Public Class Admin_Login
    Private Sub txtUsernameAdmin_GotFocus(sender As Object, e As EventArgs) Handles txtUsernameAdmin.GotFocus
        If txtUsernameAdmin.Text = "Admin Name" Then
            txtUsernameAdmin.Text = ""
            txtUsernameAdmin.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtUsernameAdmin_LostFocus(sender As Object, e As EventArgs) Handles txtUsernameAdmin.LostFocus
        If txtUsernameAdmin.Text = "" Then
            txtUsernameAdmin.Text = "Admin Name"
            txtUsernameAdmin.ForeColor = Color.DarkGray
        End If
    End Sub
    Private Sub txtPasswordAdmin_GotFocus(sender As Object, e As EventArgs) Handles txtPasswordAdmin.GotFocus
        If txtPasswordAdmin.Text = "Password" Then
            txtPasswordAdmin.Text = ""
            txtPasswordAdmin.PasswordChar = "•"
            txtPasswordAdmin.ForeColor = Color.Black

        End If
    End Sub

    Private Sub txtPasswordAdmin_LostFocus(sender As Object, e As EventArgs) Handles txtPasswordAdmin.LostFocus
        If txtPasswordAdmin.Text = "" Then
            txtPasswordAdmin.Text = "Password"
            txtPasswordAdmin.PasswordChar = "•"
            txtPasswordAdmin.ForeColor = Color.DarkGray
        End If
    End Sub

    Private Sub btnLoginAdmin_Click(sender As Object, e As EventArgs) Handles btnLoginAdmin.Click
        If txtUsernameAdmin.Text = "" And txtPasswordAdmin.Text = "" Then
            MsgBox("USername And Password Cannot Be Blank")
        ElseIf txtUsernameAdmin.Text = "RTO" And txtPasswordAdmin.Text = "123" Then
            MsgBox("Login SucessFull..")
            Dash_Admin.Show()
            txtUsernameAdmin.Text = ""
            txtPasswordAdmin.Text = ""
        Else
            MsgBox("Login Failed...")
            txtUsernameAdmin.Text = ""
            txtPasswordAdmin.Text = ""
        End If

    End Sub

    Private Sub Admin_Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUsernameAdmin.Text = "Admin Name"
        txtUsernameAdmin.ForeColor = Color.DarkGray

        txtPasswordAdmin.Text = "Password"
        txtPasswordAdmin.ForeColor = Color.DarkGray
    End Sub
End Class

