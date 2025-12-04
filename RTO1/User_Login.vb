Imports Microsoft.Data.SqlClient
Imports Microsoft.VisualBasic.FileIO
Imports System.ComponentModel
Imports System.Security.Cryptography
Imports System.Text

Public Class User_Login
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' Function to securely hash the password
    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

    ' Login Button Click Event
    Private Sub Login_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        ' Ensure fields are not empty
        If username = "" Or password = "" Then
            MessageBox.Show("Please enter both Username and Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' Query to fetch Username and PasswordHash from Users table
                Dim userQuery As String = "SELECT Username, PhoneNumber, Gmail, PasswordHash FROM Users WHERE Username = @username"
                Dim profileQuery As String = "SELECT Username, FullName, DOB, Address, City, State, ZipCode, Gender FROM Profile WHERE Username = @username"
                Dim vehicleQuery As String = "SELECT registration_number, registration_date, chassis_number, engine_number, manufacturing_year, registration_state, make, model, fastag_number, fuel_type, color, fastag_issuing_bank, ownership_status, seating_capacity, insurance_name, insurance_policy_no, rc_status FROM vehicle_details WHERE Username = @username"                ' Execute user credentials query
                Using cmd As New SqlCommand(userQuery, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    Dim reader As SqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then
                        Dim storedHash As String = reader("PasswordHash").ToString()
                        Dim loggedInUsername As String = reader("Username").ToString()
                        Dim loggedPhoneNumber As String = reader("PhoneNumber").ToString()
                        Dim loggedGmail As String = reader("Gmail").ToString()

                        reader.Close() ' Close the first reader before executing another command

                        ' Check if password matches the stored hash
                        If storedHash = HashPassword(password) Then
                            ' Fetch profile details
                            Using profileCmd As New SqlCommand(profileQuery, conn)
                                profileCmd.Parameters.AddWithValue("@username", username)
                                Dim profileReader As SqlDataReader = profileCmd.ExecuteReader()

                                Dim fullName As String = ""
                                Dim dob As String = ""
                                Dim address As String = ""
                                Dim city As String = ""
                                Dim state As String = ""
                                Dim zipCode As String = ""
                                Dim gender As String = ""

                                If profileReader.Read() Then
                                    fullName = If(IsDBNull(profileReader("FullName")), "", profileReader("FullName").ToString())
                                    address = If(IsDBNull(profileReader("Address")), "", profileReader("Address").ToString())
                                    city = If(IsDBNull(profileReader("City")), "", profileReader("City").ToString())

                                    state = If(IsDBNull(profileReader("State")), "", profileReader("State").ToString())
                                    zipCode = If(IsDBNull(profileReader("ZipCode")), "", profileReader("ZipCode").ToString())
                                    gender = If(IsDBNull(profileReader("Gender")), "", profileReader("Gender").ToString())
                                End If

                                profileReader.Close()

                                Using vehicleCmd As New SqlCommand(vehicleQuery, conn)
                                    vehicleCmd.Parameters.AddWithValue("@username", username)
                                    Dim vehicleReader As SqlDataReader = vehicleCmd.ExecuteReader()

                                    Dim registration_number As String = ""
                                    Dim chassis_number As String = ""
                                    Dim engine_number As String = ""
                                    Dim registration_date As String = ""
                                    Dim manufacturing_year As String = ""
                                    Dim registration_state As String = ""
                                    Dim make As String = ""
                                    Dim model As String = ""
                                    Dim fastag_number As String = ""
                                    Dim fuel_type As String = ""
                                    Dim color As String = ""
                                    Dim fastag_issuing_bank As String = ""
                                    Dim ownership_status As String = ""
                                    Dim seating_capacity As String = ""
                                    Dim insurance_name As String = ""
                                    Dim insurance_policy_no As String = ""
                                    Dim rc_status As String = ""

                                    If vehicleReader.Read() Then
                                        registration_number = If(IsDBNull(vehicleReader("registration_number")), "", vehicleReader("registration_number").ToString())
                                        chassis_number = If(IsDBNull(vehicleReader("chassis_number")), "", vehicleReader("chassis_number").ToString())
                                        engine_number = If(IsDBNull(vehicleReader("engine_number")), "", vehicleReader("engine_number").ToString())
                                        registration_date = If(IsDBNull(vehicleReader("registration_date")), "", vehicleReader("registration_date").ToString())
                                        manufacturing_year = If(IsDBNull(vehicleReader("manufacturing_year")), "", vehicleReader("manufacturing_year").ToString())
                                        registration_state = If(IsDBNull(vehicleReader("registration_state")), "", vehicleReader("registration_state").ToString())
                                        make = If(IsDBNull(vehicleReader("make")), "", vehicleReader("make").ToString())
                                        model = If(IsDBNull(vehicleReader("model")), "", vehicleReader("model").ToString())
                                        fastag_number = If(IsDBNull(vehicleReader("fastag_number")), "", vehicleReader("fastag_number").ToString())
                                        fuel_type = If(IsDBNull(vehicleReader("fuel_type")), "", vehicleReader("fuel_type").ToString())
                                        color = If(IsDBNull(vehicleReader("color")), "", vehicleReader("color").ToString())
                                        fastag_issuing_bank = If(IsDBNull(vehicleReader("fastag_issuing_bank")), "", vehicleReader("fastag_issuing_bank").ToString())
                                        ownership_status = If(IsDBNull(vehicleReader("ownership_status")), "", vehicleReader("ownership_status").ToString())
                                        seating_capacity = If(IsDBNull(vehicleReader("seating_capacity")), "", vehicleReader("seating_capacity").ToString())
                                        insurance_name = If(IsDBNull(vehicleReader("insurance_name")), "", vehicleReader("insurance_name").ToString())
                                        insurance_policy_no = If(IsDBNull(vehicleReader("insurance_policy_no")), "", vehicleReader("insurance_policy_no").ToString())
                                        rc_status = If(IsDBNull(vehicleReader("rc_status")), "", vehicleReader("rc_status").ToString())
                                    End If

                                    vehicleReader.Close()


                                    ' ✅ Login successful, open dashboard
                                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                                    ' Pass user & profile data to Dash_User
                                    Dash_User.LoggedInUsername = loggedInUsername
                                    Dash_User.LoggedPhonenumber = loggedPhoneNumber
                                    Dash_User.LoggedGmail = loggedGmail
                                    Profile_Dash.LoggedInUsername = loggedInUsername
                                    Vehicle_Dash.LoggedInUsername = loggedInUsername
                                    Dash_User.Fullname = fullName

                                    Dash_User.Address = address
                                    Dash_User.City = city
                                    Dash_User.State = state
                                    Dash_User.ZipCode = zipCode
                                    Dash_User.Gender = gender

                                    Dash_User.registration_number = registration_number
                                    Dash_User.chassis_number = chassis_number
                                    Dash_User.engine_number = engine_number
                                    Dash_User.Registration_date = registration_date
                                    Dash_User.manufacturing_year = manufacturing_year
                                    Dash_User.registration_state = registration_state
                                    Dash_User.make = make
                                    Dash_User.model = model
                                    Dash_User.fastag_number = fastag_number
                                    Dash_User.fuel_type = fuel_type
                                    Dash_User.color = color
                                    Dash_User.fastag_issuing_bank = fastag_issuing_bank
                                    Dash_User.ownership_status = ownership_status
                                    Dash_User.seating_capacity = seating_capacity
                                    Dash_User.insurance_name = insurance_name
                                    Dash_User.insurance_policy_no = insurance_policy_no
                                    Dash_User.rc_status = rc_status

                                    Dash_User.Show()
                                End Using
                            End Using
                        Else
                            ' ❌ Incorrect password
                            MessageBox.Show("Invalid Username or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            txtPassword.Clear()
                            txtPassword.Focus()
                        End If
                    Else
                        ' ❌ User does not exist
                        MessageBox.Show("Invalid Username or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtPassword.Clear()
                        txtPassword.Focus()
                    End If
                End Using
            End Using
        Catch ex As SqlException
            MessageBox.Show("Database Error: " & ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Unexpected Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Placeholder Effects for Password
    Private Sub txtPassword_GotFocus(sender As Object, e As EventArgs) Handles txtPassword.GotFocus
        If txtPassword.Text = "Password" Then
            txtPassword.Text = ""
            txtPassword.PasswordChar = "•"
            txtPassword.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtPassword_LostFocus(sender As Object, e As EventArgs) Handles txtPassword.LostFocus
        If txtPassword.Text = "" Then
            txtPassword.Text = "Password"
            txtPassword.PasswordChar = "•"
            txtPassword.ForeColor = Color.DarkGray
        End If
    End Sub

    ' Forgot Password Button
    Private Sub btnForgotPassword_Click(sender As Object, e As EventArgs) Handles btnforgotpassword.Click
        Forgot_Password.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Sign_Up.Show()
    End Sub

    Private Sub User_Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUsername.Text = "User Name"
        txtUsername.ForeColor = Color.DarkGray

        txtPassword.Text = "Password"
        txtPassword.ForeColor = Color.DarkGray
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
End Class



