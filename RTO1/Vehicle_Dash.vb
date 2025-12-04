Imports Microsoft.Data.SqlClient
Imports System.Text
Imports System.Net.NetworkInformation
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Public Class Vehicle_Dash
    Public Property LoggedInUsername As String
    Public Property RegistrationNumberToEdit As String



    ' Connection string (update YOUR_SERVER_NAME and YOUR_DATABASE_NAME)
    Dim connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"
    ' Button to save profile data
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Collecting input values from form controls (replace these with your actual form controls)
        Dim username As String = lblName.Text
        Dim registrationNumber As String = txtRegistrationNumber.Text
        Dim registrationDate As Date = dtpRegistrationDate.Value
        Dim chassisNumber As String = txtChassisNumber.Text
        Dim engineNumber As String = txtEngineNumber.Text
        Dim vehicleType As String = cmbVehicleType.SelectedItem
        Dim manufacturingYear As Date = Dtpmfdyear.Value
        Dim insurancePolicyNo As String = txtInsurancePolicyNo.Text
        Dim insurancename As String = Cmbins_Name.SelectedItem
        Dim rcStatus As String = Cmbrc_status.SelectedItem
        Dim registrationState As String = cmbreg_state.SelectedItem
        Dim rtoCode As String = txtRTOCode.Text
        Dim ownershipStatus As String = CmbOwnership_Status.SelectedItem
        Dim vehicleClass As String = Cmbvehicle_Class.SelectedItem
        Dim color As String = Cmbcolor.SelectedItem
        Dim fuelType As String = cmbfuel_type.SelectedItem
        Dim make As String = CmbMake.SelectedItem
        Dim model As String = txtModel.Text
        Dim seatingCapacity As String = Cmbseat_Cap.SelectedItem
        Dim fastagIssuingBank As String = Cmbfast_Bank.SelectedItem
        Dim fastagNumber As String = txtFastagNumber.Text

        ' SQL Insert Query
        Dim query As String = "INSERT INTO vehicle_details (username, registration_number, registration_date, chassis_number, engine_number, vehicle_type, manufacturing_year, insurance_policy_no, insurance_name, rc_status, registration_state, rto_code, ownership_status, vehicle_class, color, fuel_type, make, model, seating_capacity, fastag_issuing_bank, fastag_number) " &
                      "VALUES (@username, @registration_number, @registration_date, @chassis_number, @engine_number, @vehicle_type, @manufacturing_year, @insurance_policy_no, @insurance_name, @rc_status, @registration_state, @rto_code, @ownership_status, @vehicle_class, @color, @fuel_type, @make, @model, @seating_capacity, @fastag_issuing_bank, @fastag_number)"
        ' Insert data into database
        Using sqlConnection As New SqlConnection(connectionString)
            Using command As New SqlCommand(query, sqlConnection)
                ' Add parameters with their values
                command.Parameters.AddWithValue("@username", username)
                command.Parameters.AddWithValue("@registration_number", registrationNumber)
                command.Parameters.AddWithValue("@registration_date", registrationDate)
                command.Parameters.AddWithValue("@chassis_number", chassisNumber)
                command.Parameters.AddWithValue("@engine_number", engineNumber)
                command.Parameters.AddWithValue("@vehicle_type", vehicleType)
                command.Parameters.AddWithValue("@manufacturing_year", manufacturingYear)
                command.Parameters.AddWithValue("@insurance_policy_no", insurancePolicyNo)
                command.Parameters.AddWithValue("@insurance_name", insurancename)
                command.Parameters.AddWithValue("@rc_status", rcStatus)
                command.Parameters.AddWithValue("@registration_state", registrationState)
                command.Parameters.AddWithValue("@rto_code", rtoCode)
                command.Parameters.AddWithValue("@ownership_status", ownershipStatus)
                command.Parameters.AddWithValue("@vehicle_class", vehicleClass)
                command.Parameters.AddWithValue("@color", color)
                command.Parameters.AddWithValue("@fuel_type", fuelType)
                command.Parameters.AddWithValue("@make", make)
                command.Parameters.AddWithValue("@model", model)
                command.Parameters.AddWithValue("@seating_capacity", seatingCapacity)
                command.Parameters.AddWithValue("@fastag_issuing_bank", fastagIssuingBank)
                command.Parameters.AddWithValue("@fastag_number", fastagNumber)


                Try
                    ' Open connection and execute query
                    sqlConnection.Open()
                    command.ExecuteNonQuery()
                    MessageBox.Show("Vehicle details saved successfully!")
                    Me.Close()
                Catch ex As Exception
                    ' Handle errors
                    MessageBox.Show("Error: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub Vehicle_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblName.Text = LoggedInUsername
    End Sub
End Class