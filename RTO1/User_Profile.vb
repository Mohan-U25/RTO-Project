
Public Class user_Profile
    Public Property LoggedInUsername As String
    Public Property LoggedPhonenumber As String
    Public Property LoggedGmail As String
    Public Property Fullname As String
    Public Property DOB As Date
    Public Property Address As String
    Public Property City As String
    Public Property State As String
    Public Property ZipCode As String
    Public Property Gender As String


    Private Sub user_Profile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUsername.Text = LoggedInUsername
        lblPhone.Text = LoggedPhonenumber
        lblGmail.Text = LoggedGmail
        lblFullName.Text = Fullname               ' Display full name
        lblDOB.Text = DOB                ' Display date of birth
        lblAddress.Text = Address                 ' Display address
        lblCity.Text = City                       ' Display city
        lblState.Text = State                     ' Display state
        lblZipCode.Text = ZipCode                 ' Display ZIP code
        lblGender.Text = Gender                   ' Display gender

    End Sub
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Profile_Dash.Show()
    End Sub
End Class
