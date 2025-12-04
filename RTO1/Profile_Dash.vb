Imports Microsoft.Data.SqlClient
Imports System.Text
Imports System.Net.NetworkInformation
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Public Class profile_Dash
    Public Property LoggedInUsername As String


    ' Connection string (update YOUR_SERVER_NAME and YOUR_DATABASE_NAME)
    Dim connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' Button to save profile data
    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        ' Capture user input from form controls
        Dim username As String = lblusername.Text          ' TextBox for Username
        Dim fullname As String = txtfullname.Text          ' TextBox for Full Name
        Dim dob As Date = dtpDOB.Text                     ' DateTimePicker for Date of Birth
        Dim address As String = txtAddress.Text            ' TextBox for Address
        Dim city As String = txtcity.Text                  ' TextBox for City
        Dim state As String = cmbstate.SelectedItem        ' ComboBox for State
        Dim zipcode As String = txtzipcode.Text            ' TextBox for ZIP Code
        Dim gender As String = Cmbgender.SelectedItem      ' ComboBox for Gender

        Using connection As New SqlConnection(connectionString)
            Try
                ' Open the connection
                connection.Open()

                ' SQL query to insert data (exclude profileid because it's auto-generated)
                Dim query As String = "INSERT INTO profile ( username, fullname, dob, address, city, state, zipcode, gender) 
                                       VALUES (@username, @fullname, @dob, @address, @city, @state, @zipcode, @gender)"
                Dim command As New SqlCommand(query, connection)

                ' Add parameters to avoid SQL injection
                command.Parameters.AddWithValue("@username", username)
                command.Parameters.AddWithValue("@fullname", fullname)
                command.Parameters.AddWithValue("@dob", dob)
                command.Parameters.AddWithValue("@address", address)
                command.Parameters.AddWithValue("@city", city)
                command.Parameters.AddWithValue("@state", state)
                command.Parameters.AddWithValue("@zipcode", zipcode)
                command.Parameters.AddWithValue("@gender", gender)

                ' Execute the query
                Dim rowsAffected As Integer = command.ExecuteNonQuery()
                MessageBox.Show(rowsAffected & " record(s) saved successfully!")

            Catch ex As Exception
                ' Handle any errors
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Using
    End Sub


    Private Sub Profile_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblusername.Text = LoggedInUsername
    End Sub
End Class