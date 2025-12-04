
Public Class Dash_User
    ' Public Property to Store Logged-in Username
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
    Public Property Registration_number As String
    Public Property Chassis_number As String
    Public Property Engine_number As String
    Public Property Registration_date As String
    Public Property Manufacturing_year As String
    Public Property Registration_state As String
    Public Property Make As String
    Public Property Model As String
    Public Property Fastag_number As String
    Public Property Fuel_type As String
    Public Property Color As String
    Public Property Fastag_issuing_bank As String
    Public Property Ownership_status As String
    Public Property Seating_capacity As String
    Public Property Insurance_name As String
    Public Property Insurance_policy_no As String
    Public Property Rc_status As String
    Public Property challan_number As String
    Public Property vehicle_number As String
    Public Property owner_name As String
    Public Property date_time_of_violation As String
    Public Property location_of_violation As String
    Public Property fine_amount As Decimal
    Public Property violation_type As String


    ' Load event - Display only the logged-in Username
    Private Sub Dash_User_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUsername.Text = "Welcome, " & LoggedInUsername
    End Sub

    Private Sub But_Home_Click(sender As Object, e As EventArgs) Handles But_Home.Click
        While PanelDetails.Controls.Count > 0
            PanelDetails.Controls(0).Dispose()
        End While
        Dim nf As New User_Home With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        PanelDetails.Controls.Add(nf)
        nf.Show()

    End Sub

    Private Sub But_EPay_Click(sender As Object, e As EventArgs) Handles But_EPay.Click
        While PanelDetails.Controls.Count > 0
            PanelDetails.Controls(0).Dispose()
        End While
        Dim nf As New User_EPay With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        PanelDetails.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub But_vehicle_Click(sender As Object, e As EventArgs) Handles But_Vehicle.Click
        Try
            ' Clear previous controls in PanelDetails to ensure fresh content
            PanelDetails.Controls.Clear()

            ' Create a new instance of the User_Vehicle form
            Dim nf As New User_Vehicle With {
            .TopLevel = False,   ' The form is not a top-level form
            .Dock = DockStyle.Fill,  ' Fill the entire PanelDetails
            .TopMost = False,    ' The form will not be topmost
            .AutoSize = False    ' Ensure the form does not auto resize
        }

            ' ✅ Pass vehicle details from Dash_User
            nf.registration_number = registration_number
            nf.chassis_number = chassis_number
            nf.engine_number = Engine_number
            nf.registration_date = Registration_date
            nf.manufacturing_year = manufacturing_year
            nf.registration_state = registration_state
            nf.make = make
            nf.model = model
            nf.fastag_number = fastag_number
            nf.fuel_type = fuel_type
            nf.color = color
            nf.fastag_issuing_bank = fastag_issuing_bank
            nf.ownership_status = ownership_status
            nf.seating_capacity = seating_capacity
            nf.Insurance_name = insurance_name
            nf.insurance_policy_no = insurance_policy_no
            nf.rc_status = rc_status

            ' Add the User_Vehicle form instance to the PanelDetails container
            PanelDetails.Controls.Add(nf)

            ' Show the User_Vehicle form inside the PanelDetails container
            nf.Show()

        Catch ex As Exception
            ' Handle errors gracefully, ensuring the error message is displayed to the user
            MessageBox.Show($"Error loading User Vehicle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub But_Profile_Click(sender As Object, e As EventArgs) Handles But_Profile.Click
        Try
            ' Clear previous controls in PanelDetails to ensure fresh content
            PanelDetails.Controls.Clear()

            ' Create a new instance of the User_Profile form
            Dim nf As New user_Profile With {
            .TopLevel = False,                ' The form is not a top-level form
            .Dock = DockStyle.Fill,           ' Fill the entire PanelDetails
            .TopMost = False,                 ' The form will not be topmost
            .AutoSize = False                  ' Ensure the form does not auto resize
        }

            ' Pass the required data to the User_Profile form instance
            nf.LoggedInUsername = LoggedInUsername
            nf.LoggedPhonenumber = LoggedPhonenumber
            nf.LoggedGmail = LoggedGmail
            nf.Fullname = Fullname
            nf.State = State
            nf.Gender = Gender
            nf.ZipCode = ZipCode
            nf.Address = Address
            nf.DOB = DOB
            nf.City = City

            ' Add the User_Profile form instance to the PanelDetails container
            PanelDetails.Controls.Add(nf)

            ' Show the User_Profile form inside the PanelDetails container
            nf.Show()

        Catch ex As Exception
            ' Handle errors gracefully, ensuring the error message is displayed to the user
            MessageBox.Show($"Error loading User Profile: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub But_History_Click(sender As Object, e As EventArgs) Handles But_History.Click
        While PanelDetails.Controls.Count > 0
            PanelDetails.Controls(0).Dispose()
        End While
        Dim nf As New User_History With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        PanelDetails.Controls.Add(nf)
        nf.Show()

    End Sub

    Private Sub ButAbout_Click(sender As Object, e As EventArgs) Handles ButAbout.Click
        While PanelDetails.Controls.Count > 0
            PanelDetails.Controls(0).Dispose()
        End While
        Dim nf As New User_About With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        PanelDetails.Controls.Add(nf)
        nf.Show()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles But_Notification.Click
        Try
            ' Clear previous controls in PanelDetails
            PanelDetails.Controls.Clear()

            ' Create and configure a new User_Notification instance
            Dim nf As New User_Notification With {
                .TopLevel = False,
                .Dock = DockStyle.Fill,
                .TopMost = False,
                .AutoSize = False
            }

            ' Pass dynamic data to the User_Notification instance
            nf.vehicle_no = vehicle_number
            nf.challan_number = challan_number
            nf.owner_name = owner_name
            nf.date_time_of_violation = date_time_of_violation
            nf.location_of_violation = location_of_violation
            nf.total_amount = fine_amount
            nf.violation_type = violation_type

            ' Add the User_Notification form to the PanelDetails container
            PanelDetails.Controls.Add(nf)

            ' Display the User_Notification form
            nf.Show()
        Catch ex As Exception
            MessageBox.Show($"Error loading User Notification: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class