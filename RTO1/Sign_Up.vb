Imports Microsoft.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Sign_Up
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' Function to Hash Password Securely
    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

    ' Sign-Up Button Click Event
    Private Sub btnSignUp_Click(sender As Object, e As EventArgs) Handles btnSignUp.Click
        Dim username As String = txtusername.Text.Trim()
        Dim Gmail As String = txtgmail.Text.Trim()
        Dim phone As String = txtphone.Text.Trim()
        Dim password As String = txtpassword.Text.Trim()

        ' Check if all fields are filled
        If username = "" Or Gmail = "" Or phone = "" Or password = "" Then
            MessageBox.Show("All fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' SQL Query
        Dim query As String = "INSERT INTO Users (Username, Gmail, PhoneNumber, PasswordHash) VALUES (@username, @gmail, @phone, @password)"

        ' Database Connection
        Try
            Using conn As New Microsoft.Data.SqlClient.SqlConnection(connectionString)
                conn.Open()
                Using cmd As New Microsoft.Data.SqlClient.SqlCommand(query, conn)
                    cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username
                    cmd.Parameters.Add("@Gmail", SqlDbType.NVarChar, 100).Value = Gmail
                    cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value = phone
                    cmd.Parameters.Add("@password", SqlDbType.NVarChar, 256).Value = HashPassword(password)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.Close()
                End Using
            End Using
        Catch ex As SqlException
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Login_Dash.Show()
        Me.Close()
    End Sub
    Private Sub txtusername_GotFocus(sender As Object, e As EventArgs) Handles txtusername.GotFocus
        If txtusername.Text = "UserID" Then
            txtusername.Text = ""
            txtusername.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtusername_LostFocus(sender As Object, e As EventArgs) Handles txtusername.LostFocus
        If txtusername.Text = "" Then
            txtusername.Text = "UserID"
            txtusername.ForeColor = Color.DarkGray
        End If
    End Sub
    Private Sub txtphone_GotFocus(sender As Object, e As EventArgs) Handles txtphone.GotFocus
        If txtphone.Text = "Phone Number" Then
            txtphone.Text = ""
            txtphone.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtphone_LostFocus(sender As Object, e As EventArgs) Handles txtphone.LostFocus
        If txtphone.Text = "" Then
            txtphone.Text = "Phone Number"
            txtphone.ForeColor = Color.DarkGray
        End If
    End Sub
    Private Sub txtemail_GotFocus(sender As Object, e As EventArgs) Handles txtgmail.GotFocus
        If txtgmail.Text = "RTO001@gmail.com" Then
            txtgmail.Text = ""
            txtgmail.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtemail_LostFocus(sender As Object, e As EventArgs) Handles txtgmail.LostFocus
        If txtgmail.Text = "" Then
            txtgmail.Text = "RTO001@gmail.com"
            txtgmail.ForeColor = Color.DarkGray
        End If
    End Sub
    Private Sub txtpassword_GotFocus(sender As Object, e As EventArgs) Handles txtpassword.GotFocus
        If txtpassword.Text = "Password" Then
            txtpassword.Text = ""
            txtpassword.ForeColor = Color.Black
        End If
    End Sub
    Private Sub txtpassword_LostFocus(sender As Object, e As EventArgs) Handles txtpassword.LostFocus
        If txtpassword.Text = "" Then
            txtpassword.Text = "Password"
            txtpassword.ForeColor = Color.DarkGray
        End If
    End Sub

    Private Sub Sign_Up_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtusername.Text = "UserID"
        txtusername.ForeColor = Color.DarkGray

        txtphone.Text = "Phone Number"
        txtphone.ForeColor = Color.DarkGray

        txtgmail.Text = "RTO001@gmail.com"
        txtgmail.ForeColor = Color.DarkGray

        txtpassword.Text = "Password"
        txtpassword.ForeColor = Color.DarkGray
    End Sub
End Class


