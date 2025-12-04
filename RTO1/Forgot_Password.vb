Imports Microsoft.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Forgot_Password
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

    Private Sub btnResetPassword_Click(sender As Object, e As EventArgs) Handles btnResetPassword.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim oldPassword As String = txtOldPassword.Text.Trim()
        Dim newPassword As String = txtNewPassword.Text.Trim()
        Dim confirmNewPassword As String = txtConfirmNewPassword.Text.Trim()

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(oldPassword) OrElse String.IsNullOrEmpty(newPassword) OrElse String.IsNullOrEmpty(confirmNewPassword) Then
            MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If newPassword <> confirmNewPassword Then
            MessageBox.Show("New passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            Dim query As String = "SELECT PasswordHash FROM Users WHERE Username = @username"
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    Dim storedHash As Object = cmd.ExecuteScalar()

                    If storedHash IsNot Nothing AndAlso storedHash.ToString() = HashPassword(oldPassword) Then
                        ' Update the password
                        Dim updateQuery As String = "UPDATE Users SET PasswordHash = @newPassword WHERE Username = @username"
                        Using updateCmd As New SqlCommand(updateQuery, conn)
                            updateCmd.Parameters.AddWithValue("@username", username)
                            updateCmd.Parameters.AddWithValue("@newPassword", HashPassword(newPassword))
                            updateCmd.ExecuteNonQuery()
                        End Using

                        MessageBox.Show("Password updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    Else
                        MessageBox.Show("Old password is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()
    End Sub

    Private Sub txtUsername_GotFocus(sender As Object, e As EventArgs) Handles txtUsername.GotFocus
        If txtUsername.Text = "User Name" Then
            txtUsername.Text = ""
            txtUsername.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtUsername_LostFocus(sender As Object, e As EventArgs) Handles txtUsername.LostFocus
        If txtUsername.Text = "" Then
            txtUsername.Text = "User Name"
            txtUsername.ForeColor = Color.DarkGray
        End If
    End Sub

    Private Sub txtOldPassword_GotFocus(sender As Object, e As EventArgs) Handles txtOldPassword.GotFocus
        If txtOldPassword.Text = "Old Password" Then
            txtOldPassword.Text = ""
            txtOldPassword.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtOldPassword_LostFocus(sender As Object, e As EventArgs) Handles txtOldPassword.LostFocus
        If txtOldPassword.Text = "" Then
            txtOldPassword.Text = "Old Password"
            txtOldPassword.ForeColor = Color.DarkGray
        End If
    End Sub

    Private Sub txtNewPassword_GotFocus(sender As Object, e As EventArgs) Handles txtNewPassword.GotFocus
        If txtNewPassword.Text = "New Password" Then
            txtNewPassword.Text = ""
            txtNewPassword.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtNewPassword_LostFocus(sender As Object, e As EventArgs) Handles txtNewPassword.LostFocus
        If txtNewPassword.Text = "" Then
            txtNewPassword.Text = "New Password"
            txtNewPassword.ForeColor = Color.DarkGray
        End If
    End Sub

    Private Sub txtConfirmNewPassword_GotFocus(sender As Object, e As EventArgs) Handles txtConfirmNewPassword.GotFocus
        If txtConfirmNewPassword.Text = "Re-Enter Password" Then
            txtConfirmNewPassword.Text = ""
            txtConfirmNewPassword.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtConfirmNewPassword_LostFocus(sender As Object, e As EventArgs) Handles txtConfirmNewPassword.LostFocus
        If txtConfirmNewPassword.Text = "" Then
            txtConfirmNewPassword.Text = "Re-Enter Password"
            txtConfirmNewPassword.ForeColor = Color.DarkGray
        End If
    End Sub

    Private Sub Forgot_Password_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUsername.Text = "User Name"
        txtUsername.ForeColor = Color.DarkGray

        txtOldPassword.Text = "Old Password"
        txtOldPassword.ForeColor = Color.DarkGray

        txtNewPassword.Text = "New Password"
        txtNewPassword.ForeColor = Color.DarkGray

        txtConfirmNewPassword.Text = "Re-Enter Password"
        txtConfirmNewPassword.ForeColor = Color.DarkGray
    End Sub
End Class

