Imports System.Net.NetworkInformation
Imports Microsoft.Data.SqlClient

Public Class Insurance_Dash
    Dim connStr As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS;Initial Catalog=ProjectDB;Integrated Security=True;TrustServerCertificate=True"
    Dim conn As New SqlConnection(connStr)
    Dim cmd As SqlCommand
    Dim reader As SqlDataReader

    Dim insuranceRates As New Dictionary(Of String, Decimal) From {
        {"United India Insurance Company Limited", 2000},
        {"National Insurance Company Limited", 2100},
        {"ICICI Lombard General Insurance", 2200},
        {"Bajaj Allianz General Insurance", 1900},
        {"HDFC ERGO General Insurance", 2000},
        {"Tata AIG General Insurance", 2150},
        {"SBI General Insurance", 1950},
        {"Reliance General Insurance", 2050},
        {"Kotak Mahindra General Insurance", 2000},
        {"ACKO General Insurance", 1850},
        {"Shriram General Insurance", 1900},
        {"Digit General Insurance", 1950}
    }

    Private Sub btnGetDetails_Click(sender As Object, e As EventArgs) Handles btnGetDetails.Click
        If txtVehicleNumber.Text = "" Then
            MessageBox.Show("Please enter vehicle number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "SELECT v.registration_date, v.make, v.chassis_number, v.engine_number, P.fullname, U.PhoneNumber, U.Gmail, P.address, p.zipcode, p.dob, p.gender, u.Gmail, p.state, p.address, p.zipcode, v.vehicle_class, v.color, v.model, v.insurance_policy_no, v.insurance_name
                                   FROM vehicle_details v
                                    JOIN users u ON v.username = u.username
                                    JOIN profile p ON v.username = p.username
                                    WHERE v.registration_number = @regNo"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@regNo", txtVehicleNumber.Text)
            reader = cmd.ExecuteReader()

            If reader.Read() Then
                txtRegDate.Text = reader("registration_date").ToString()
                txtChassisNo.Text = reader("chassis_number").ToString()
                txtEngineNo.Text = reader("engine_number").ToString()
                txtName.Text = reader("fullname").ToString()
                txtDOB.Text = reader("dob").ToString()
                txtGender.Text = reader("gender").ToString()
                txtPhoneNumber.Text = reader("PhoneNumber").ToString()
                txtEmail.Text = reader("Gmail").ToString()
                txtState.Text = reader("state").ToString()
                txtAddress.Text = reader("address").ToString()
                txtPostalCode.Text = reader("Zipcode").ToString()
                txtVehicleClass.Text = reader("vehicle_class").ToString()
                txtColor.Text = reader("color").ToString()
                txtMake.Text = reader("make").ToString()
                txtModel.Text = reader("model").ToString()
                txtOldPolicyNumber.Text = reader("insurance_policy_no").ToString()
                txtOldInsuranceName.Text = reader("insurance_name").ToString()
            Else
                MessageBox.Show("No record found!")
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim provider As String = cmbNewInsuranceProvider.SelectedItem?.ToString()
        Dim monthsStr As String = cmbPolicyMonths.SelectedItem?.ToString()
        Dim validDurations As Integer() = {6, 12, 18, 24}

        If String.IsNullOrEmpty(provider) OrElse String.IsNullOrEmpty(monthsStr) Then
            MessageBox.Show("Please select both insurance provider and policy duration!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim months As Integer
        If Not Integer.TryParse(monthsStr, months) OrElse Not validDurations.Contains(months) Then
            MessageBox.Show("Invalid policy duration selected!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not insuranceRates.ContainsKey(provider) Then
            MessageBox.Show("Selected provider is not available in the rate list!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim annualRate As Decimal = insuranceRates(provider)
        Dim monthlyRate As Decimal = annualRate / 12
        Dim basePremium As Decimal = monthlyRate * months

        Dim serviceCharge As Decimal = 100D
        Dim gst As Decimal = (basePremium + serviceCharge) * 0.18D
        Dim totalAmount As Decimal = basePremium + serviceCharge + gst

        txtPremiumAmount.Text = basePremium.ToString("0.00")
        txtServiceCharge.Text = serviceCharge.ToString("0.00")
        txtGST.Text = gst.ToString("0.00")
        txtPremiumTotalAmount.Text = totalAmount.ToString("0.00")

        txtNewPolicyNumber.Text = "POL" & GeneratePolicyNumber()

        SaveInsuranceRecord(basePremium, serviceCharge, gst, totalAmount)
    End Sub

    Private Sub SaveInsuranceRecord(base As Decimal, svc As Decimal, gst As Decimal, total As Decimal)
        Try
            ' Parse and validate date values
            Dim regDate As DateTime
            If Not DateTime.TryParse(txtRegDate.Text, regDate) Then
                MessageBox.Show("Invalid Registration Date format!", "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim dob As DateTime
            If Not DateTime.TryParse(txtDOB.Text, dob) Then
                MessageBox.Show("Invalid Date of Birth format!", "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            conn.Open()
            Dim query As String = "INSERT INTO InsuranceDetails 
            (Vehicleno, phone_number, state, address, postal_code, vehicle_class, color, make, model, old_policy_number, 
             ownername, old_insurance_name, new_insurance_provider, policy_months, new_policy_number, 
             premium_amount, service_charge, gst_amount,Total_Amount, Reg_Date, Chassis_No, Engine_No, DOB, Gender, Email,Paymethod)
            VALUES 
            (@reg, @phone, @state, @addr, @postal, @class, @color, @make, @model, @oldpol, 
             @cust, @oldins, @newins, @months, @newpol, 
             @premium, @svc, @gst, @total, @regis, @chasa, @eng, @dob, @gen, @email,@pay)"

            cmd = New SqlCommand(query, conn)

            ' Add parameters
            cmd.Parameters.AddWithValue("@reg", txtVehicleNumber.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhoneNumber.Text)
            cmd.Parameters.AddWithValue("@state", txtState.Text)
            cmd.Parameters.AddWithValue("@addr", txtAddress.Text)
            cmd.Parameters.AddWithValue("@postal", txtPostalCode.Text)
            cmd.Parameters.AddWithValue("@class", txtVehicleClass.Text)
            cmd.Parameters.AddWithValue("@color", txtColor.Text)
            cmd.Parameters.AddWithValue("@make", txtMake.Text)
            cmd.Parameters.AddWithValue("@model", txtModel.Text)
            cmd.Parameters.AddWithValue("@oldpol", txtOldPolicyNumber.Text)
            cmd.Parameters.AddWithValue("@cust", txtName.Text)
            cmd.Parameters.AddWithValue("@oldins", txtOldInsuranceName.Text)
            cmd.Parameters.AddWithValue("@newins", cmbNewInsuranceProvider.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@months", cmbPolicyMonths.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@newpol", txtNewPolicyNumber.Text)
            cmd.Parameters.AddWithValue("@premium", base)
            cmd.Parameters.AddWithValue("@svc", svc)
            cmd.Parameters.AddWithValue("@gst", gst)
            cmd.Parameters.AddWithValue("@total", total)
            cmd.Parameters.AddWithValue("@regis", regDate)
            cmd.Parameters.AddWithValue("@chasa", txtChassisNo.Text)
            cmd.Parameters.AddWithValue("@eng", txtEngineNo.Text)
            cmd.Parameters.AddWithValue("@dob", dob)
            cmd.Parameters.AddWithValue("@gen", txtGender.Text)
            cmd.Parameters.AddWithValue("@email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@pay", "Insurance")

            cmd.ExecuteNonQuery()
            MessageBox.Show("Insurance record saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Function GeneratePolicyNumber() As String
        Dim rnd As New Random()
        Return rnd.Next(100000, 999999).ToString()
    End Function

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Dim transId As String = GeneratePolicyNumber()

        Dim payForm As New Payment_Method() With {
            .TransactionNumber = transId,
            .RegistrationNumber = txtVehicleNumber.Text,
            .TotalAmount = Decimal.Parse(txtPremiumTotalAmount.Text)
        }

        payForm.ShowDialog()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox Then CType(ctrl, TextBox).Clear()
            If TypeOf ctrl Is ComboBox Then CType(ctrl, ComboBox).SelectedIndex = -1
        Next
        MessageBox.Show("Form reset successfully.")
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub

    Private Sub Insurance_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label26.Text = "Vehicle insurance provides financial protection against accidents, theft, and damages, ensuring legal compliance and coverage for liabilities."
        Label26.Left = Me.ClientSize.Width
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label26.Left -= 6
        If Label26.Right < 0 Then
            Label26.Left = Me.ClientSize.Width
        End If
    End Sub
End Class
