Imports Microsoft.Data.SqlClient

Public Class Fitness_Dash

    ' SQL connection setup
    Private conn As New SqlConnection("Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True")
    Private cmd As SqlCommand
    Private reader As SqlDataReader

    ' Auto generate fitness certificate number
    Private Function GenerateFitnessCertificateCode() As String
        Dim rnd As New Random()
        Dim code As String = "FIT" & DateTime.Now.ToString("yyMMdd") & rnd.Next(1000, 9999).ToString()
        Return code
    End Function

    ' Fetch details on "Get Details" click
    Private Sub btnGetDetails_Click(sender As Object, e As EventArgs) Handles btnGetDetails.Click
        If txtRegistrationNumber.Text = "" Then
            MessageBox.Show("Please enter a registration number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' 🔐 Generate and display the certificate number
        Dim fitnessCode As String = GenerateFitnessCertificateCode()
        txtFitnessCertificateNumber.Text = fitnessCode

        Try
            conn.Open()
            Dim query As String = "
                SELECT v.make, v.chassis_number, v.engine_number, 
                       i.New_Policy_Number, i.New_Insurance_Provider,
                       v.ownership_status, v.color, v.vehicle_type, v.registration_date, v.manufacturing_year,
                       v.fuel_type, v.model,V.seating_capacity
                FROM vehicle_details v
                JOIN users u ON v.username = u.username
                JOIN profile p ON v.username = p.username
                JOIN insuranceDetails i ON v.registration_number = i.VehicleNo
                WHERE v.registration_number = @regNo"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@regNo", txtRegistrationNumber.Text.Trim())
            reader = cmd.ExecuteReader()

            If reader.Read() Then
                txtVehicleMake.Text = reader("make").ToString()
                txtChassisNumber.Text = reader("chassis_number").ToString()
                txtEngineNumber.Text = reader("engine_number").ToString()
                txtPolicyNumber.Text = reader("New_Policy_Number").ToString()
                txtInsuranceName.Text = reader("New_Insurance_Provider").ToString()
                txtownership.Text = reader("ownership_status").ToString()
                txtcolor.Text = reader("color").ToString()
                txtvehicletype.Text = reader("vehicle_type").ToString()
                txtregdate.Text = reader("registration_date").ToString()
                txtmfdDate.Text = reader("manufacturing_year").ToString()
                txtFuel.Text = reader("fuel_type").ToString()
                txtmodel.Text = reader("model").ToString()
                txtseat.Text = reader("seating_capacity").ToString()


            Else
                MessageBox.Show("No record found for the entered registration number.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Generate fitness certificate and save to database
    Private Sub btnGenerateCertificate_Click(sender As Object, e As EventArgs) Handles btnGenerateCertificate.Click
        If txtRegistrationNumber.Text = "" Then
            MessageBox.Show("Please fill all mandatory fields before generating certificate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            conn.Open()
            Dim query As String = "
    INSERT INTO FitnessRenewal 
    (vehicleno, RegistrationDate, ChassisNumber, EngineNumber, VehicleType, 
     ManufacturingYear, InsurancePolicyNo, InsuranceName, InsuranceUpto, InsuranceExpiryDate, 
     OwnershipStatus, Color, FuelType, Make, Modal, SeatingCapacity, FitnessStatus, 
     OldFitnessCertificateNo, LastInspectionDate, InspectionCenterName, TireCondition, 
     EmissionTestResult, OdometerReadingKM, RoadTaxPaidStatus, PUCExpiryDate,fitnesscertificatenumber,Paymethod)
    VALUES 
    (@RegNo, @RegDate, @Chassis, @Engine, @VehicleType, 
     @MfgYear, @PolicyNo, @InsName, @InsUpto, @InsExpiry, 
     @OwnerStatus, @Color, @FuelType, @Make, @Model, @Seats, @FitStatus, 
     @OldCertNo, @LastInspDate, @CenterName, @TireCondition, 
     @EmissionResult, @OdoKM, @TaxStatus, @PucExpiry, @fitnesscertificatenumber,@pay)"

            cmd = New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@RegNo", txtRegistrationNumber.Text)
            cmd.Parameters.AddWithValue("@RegDate", txtregdate.Text)
            cmd.Parameters.AddWithValue("@Chassis", txtChassisNumber.Text)
            cmd.Parameters.AddWithValue("@Engine", txtEngineNumber.Text)
            cmd.Parameters.AddWithValue("@VehicleType", txtvehicletype.Text)
            cmd.Parameters.AddWithValue("@MfgYear", txtmfdDate.Text)
            cmd.Parameters.AddWithValue("@PolicyNo", txtPolicyNumber.Text)
            cmd.Parameters.AddWithValue("@InsName", txtInsuranceName.Text)
            cmd.Parameters.AddWithValue("@InsUpto", dtpInsuranceUpto.Value)
            cmd.Parameters.AddWithValue("@InsExpiry", dtpInsuranceExpiry.Value)
            cmd.Parameters.AddWithValue("@OwnerStatus", txtownership.Text)
            cmd.Parameters.AddWithValue("@Color", txtcolor.Text)
            cmd.Parameters.AddWithValue("@FuelType", txtFuel.Text)
            cmd.Parameters.AddWithValue("@Make", txtVehicleMake.Text)
            cmd.Parameters.AddWithValue("@Model", txtmodel.Text)
            cmd.Parameters.AddWithValue("@Seats", txtseat.Text)
            cmd.Parameters.AddWithValue("@FitStatus", cmbfitstatus.Text)
            cmd.Parameters.AddWithValue("@OldCertNo", txtOldFitnessCertNo.Text)
            cmd.Parameters.AddWithValue("@LastInspDate", dtpLastInspection.Value)
            cmd.Parameters.AddWithValue("@CenterName", txtInspectionCenter.Text)
            cmd.Parameters.AddWithValue("@TireCondition", txtTireCondition.Text)
            cmd.Parameters.AddWithValue("@EmissionResult", txtEmissionResult.Text)
            cmd.Parameters.AddWithValue("@OdoKM", Convert.ToInt32(txtOdometerKM.Text))
            cmd.Parameters.AddWithValue("@TaxStatus", txtTaxPaidStatus.Text)
            cmd.Parameters.AddWithValue("@PucExpiry", dtpPUCExpiry.Value)
            cmd.Parameters.AddWithValue("@fitnesscertificatenumber", txtFitnessCertificateNumber.Text)
            cmd.Parameters.AddWithValue("@pay", "Fitness")


            cmd.ExecuteNonQuery()
            MessageBox.Show("Fitness Certificate generated and saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Close button
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub

    ' Marquee label animation
    Private Sub Fitness_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "A Vehicle Fitness Certificate is an official document issued by the RTO certifying that a vehicle is roadworthy and meets safety, emission, and operational standards."
        Label1.Left = Me.ClientSize.Width
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label1.Left -= 6
        If Label1.Right < 0 Then
            Label1.Left = Me.ClientSize.Width
        End If
    End Sub

End Class
