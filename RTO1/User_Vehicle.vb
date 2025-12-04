Imports Microsoft.Data.SqlClient

Public Class User_Vehicle
    ' Properties for the currently displayed vehicle
    Public Property registration_number As String
    Public Property chassis_number As String
    Public Property engine_number As String
    Public Property registration_date As String
    Public Property manufacturing_year As String
    Public Property registration_state As String
    Public Property make As String
    Public Property model As String
    Public Property Fastag_number As String
    Public Property fuel_type As String
    Public Property Color As String
    Public Property Fastag_issuing_bank As String
    Public Property Ownership_status As String
    Public Property Seating_capacity As String
    Public Property Insurance_name As String
    Public Property insurance_policy_no As String
    Public Property rc_status As String

    ' Database connection string
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS;Initial Catalog=ProjectDB;Integrated Security=True;TrustServerCertificate=True"

    ' List to store all vehicles for the logged-in user
    Private vehicleList As New List(Of DataRow)
    Private currentIndex As Integer = 0 ' Track the currently displayed vehicle

    ' Load vehicle details when the form loads
    Private Sub User_Vehicle_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Fetch all vehicles for the user
        FetchUserVehicles()

        ' Display the first vehicle, if available
        If vehicleList.Count > 0 Then
            DisplayVehicleDetails(vehicleList(currentIndex))
        Else
            MessageBox.Show("No vehicles found for the user.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Fetch all vehicles for the logged-in user
    Private Sub FetchUserVehicles()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT * FROM Vehicle_details WHERE Username = @LoggedInUsername"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@LoggedInUsername", Vehicle_Dash.LoggedInUsername) ' Assuming Vehicle_Dash holds the logged-in username
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        vehicleList = dt.AsEnumerable().ToList() ' Store the records in vehicleList
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching vehicle details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Display the vehicle details on the form
    Private Sub DisplayVehicleDetails(vehicle As DataRow)
        registration_number = vehicle("Registration_Number").ToString()
        chassis_number = vehicle("Chassis_Number").ToString()
        engine_number = vehicle("Engine_Number").ToString()
        registration_date = vehicle("Registration_Date").ToString()
        manufacturing_year = vehicle("Manufacturing_Year").ToString()
        registration_state = vehicle("Registration_State").ToString()
        make = vehicle("Make").ToString()
        model = vehicle("Model").ToString()
        Fastag_number = vehicle("Fastag_Number").ToString()
        fuel_type = vehicle("Fuel_Type").ToString()
        Color = vehicle("Color").ToString()
        Fastag_issuing_bank = vehicle("Fastag_Issuing_Bank").ToString()
        Ownership_status = vehicle("Ownership_Status").ToString()
        Seating_capacity = vehicle("Seating_Capacity").ToString()
        Insurance_name = vehicle("Insurance_Name").ToString()
        insurance_policy_no = vehicle("Insurance_Policy_No").ToString()
        rc_status = vehicle("RC_Status").ToString()

        ' Update the UI labels
        reg_no.Text = registration_number
        lblChassis.Text = chassis_number
        lblEngine.Text = engine_number
        lblreg_No.Text = registration_date
        lblMfd_Date.Text = manufacturing_year
        lblReg_State.Text = registration_state
        lblMake.Text = make
        lblModal.Text = model
        lblFast_No.Text = Fastag_number
        lblFuel_Type.Text = fuel_type
        lblColor.Text = Color
        lblfast_Bank.Text = Fastag_issuing_bank
        lblownership_Status.Text = Ownership_status
        lblseat_Capacity.Text = Seating_capacity
        lblIns_Name.Text = Insurance_name
        lblIns_ply_No.Text = insurance_policy_no
        lblrc_Status.Text = rc_status
    End Sub

    ' Handle the "Change" button click to show the next vehicle
    Private Sub btnChange_Click(sender As Object, e As EventArgs) Handles btnChange.Click
        If vehicleList.Count > 0 Then
            ' Move to the next vehicle
            currentIndex += 1
            If currentIndex >= vehicleList.Count Then
                currentIndex = 0 ' Loop back to the first vehicle
            End If

            ' Display the new vehicle details
            DisplayVehicleDetails(vehicleList(currentIndex))
        Else
            MessageBox.Show("No vehicles available to display.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Navigate back to the dashboard
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Vehicle_Dash.Show()
    End Sub
End Class