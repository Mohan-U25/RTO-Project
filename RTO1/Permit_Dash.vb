Imports Microsoft.Data.SqlClient

Public Class Permit_Dash
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"
    Private conn As New SqlConnection(connectionString)
    Private cmd As SqlCommand
    Private reader As SqlDataReader

    Private permitRates As New Dictionary(Of String, Decimal) From {
        {"Quarterly", 750D},
        {"1 Year", 2500D},
        {"2 Years", 4500D},
        {"3 Years", 6500D}
    }

    Private Sub Permit_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpPermitDate.Value = DateTime.Now
        Label4.Text = "A vehicle permit is an official authorization allowing a vehicle to operate legally under specific regulations."
        Label4.Left = Me.ClientSize.Width
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label4.Left -= 2
        If Label4.Right < 0 Then
            Label4.Left = Me.ClientSize.Width
        End If
    End Sub

    Private Sub btnGetDetails_Click(sender As Object, e As EventArgs) Handles btnGetDetails.Click
        If txtRegistrationNumber.Text.Trim() = "" Then
            MessageBox.Show("Enter registration number.")
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "SELECT v.registration_date, v.make, v.chassis_number, v.engine_number,
                                          p.fullname, u.PhoneNumber, u.Gmail, p.address, p.dob, p.gender,
                                          p.state, p.zipcode, v.vehicle_class, v.color, v.model,
                                          v.manufacturing_year, v.seating_capacity, v.rto_code, v.ownership_status
                                   FROM vehicle_details v
                                   JOIN users u ON v.username = u.username
                                   JOIN profile p ON v.username = p.username
                                   WHERE v.registration_number = @regNo"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@regNo", txtRegistrationNumber.Text.Trim())
            reader = cmd.ExecuteReader()

            If reader.Read() Then
                txtVehicleMake.Text = reader("make").ToString()
                txtChassisNumber.Text = reader("chassis_number").ToString()
                txtEngineNumber.Text = reader("engine_number").ToString()
                txtOwnerName.Text = reader("fullname").ToString()
                txtPhoneNumber.Text = reader("PhoneNumber").ToString()
                txtEmail.Text = reader("Gmail").ToString()
                txtAddress.Text = reader("address").ToString()
                txtregistration_date.Text = Convert.ToDateTime(reader("registration_date")).ToString("yyyy-MM-dd")
                txtdob.Text = Convert.ToDateTime(reader("dob")).ToString("yyyy-MM-dd")
                txtgender.Text = reader("gender").ToString()
                txtstate.Text = reader("state").ToString()
                txtZipcode.Text = reader("zipcode").ToString()
                txtvehicle_Class.Text = reader("vehicle_class").ToString()
                Txtcolor.Text = reader("color").ToString()
                txtmodel.Text = reader("model").ToString()
                txtmfd.Text = reader("manufacturing_year").ToString()
                txtseat.Text = reader("seating_capacity").ToString()
                txtrto_Code.Text = reader("rto_code").ToString()
                txtowner_Ship.Text = reader("ownership_status").ToString()
            Else
                MessageBox.Show("No record found.")
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If cmbPermitMode.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Permit Mode.")
            Return
        End If

        Dim mode As String = cmbPermitMode.SelectedItem.ToString()
        Dim baseAmount As Decimal = permitRates(mode)
        Dim gst As Decimal = baseAmount * 0.18D
        Dim welfareTax As Decimal = baseAmount * 0.02D
        Dim total As Decimal = baseAmount + gst + welfareTax

        txtBaseAmount.Text = baseAmount.ToString("0.00")
        txtGST.Text = gst.ToString("0.00")
        txtWelfareTax.Text = welfareTax.ToString("0.00")
        txtTotalAmount.Text = total.ToString("0.00")
        txtPolicyNumber.Text = "PERMIT" & DateTime.Now.ToString("yyyyMMddHHmmss")

        SavePermit(baseAmount, gst, welfareTax, total)
    End Sub

    Private Sub SavePermit(baseAmount As Decimal, gst As Decimal, welfareTax As Decimal, total As Decimal)
        Try
            conn.Open()
            Dim query As String = "INSERT INTO PermitDetails (
                permit_Number, vehicleno, Reg_Date, Chassis_No, Engine_No, ownername, DOB, Gender, Email,
                Phone_Number, State, Address, Postal_Code, Vehicle_Class, Color, Make, Model, MFD,
                Seating_Capacity, RTO_Code, Ownership_Status, Permit_Mode, Permit_Status,
                Permit_Date, Permit_Amount, GST, Welfare_Tax, Total_Amount,Paymethod
            ) VALUES (
                @Permit_No, @VehicleNo, @RegDate, @ChassisNo, @EngineNo, @CustomerName, @DOB, @Gender, @Email,
                @PhoneNumber, @State, @Address, @PostalCode, @VehicleClass, @Color, @Make, @Model, @MFD,
                @SeatingCapacity, @RTOCode, @OwnershipStatus, @PermitMode, @PermitStatus,
                @PermitDate, @PermitAmount, @GST, @WelfareTax, @TotalAmount,@Pay
            )"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@Permit_No", txtPolicyNumber.Text)
            cmd.Parameters.AddWithValue("@VehicleNo", txtRegistrationNumber.Text)
            cmd.Parameters.AddWithValue("@RegDate", txtregistration_date.Text)
            cmd.Parameters.AddWithValue("@ChassisNo", txtChassisNumber.Text)
            cmd.Parameters.AddWithValue("@EngineNo", txtEngineNumber.Text)
            cmd.Parameters.AddWithValue("@CustomerName", txtOwnerName.Text)
            cmd.Parameters.AddWithValue("@DOB", txtdob.Text)
            cmd.Parameters.AddWithValue("@Gender", txtgender.Text)
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text)
            cmd.Parameters.AddWithValue("@State", txtstate.Text)
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text)
            cmd.Parameters.AddWithValue("@PostalCode", txtZipcode.Text)
            cmd.Parameters.AddWithValue("@VehicleClass", txtvehicle_Class.Text)
            cmd.Parameters.AddWithValue("@Color", Txtcolor.Text)
            cmd.Parameters.AddWithValue("@Make", txtVehicleMake.Text)
            cmd.Parameters.AddWithValue("@Model", txtmodel.Text)
            cmd.Parameters.AddWithValue("@MFD", txtmfd.Text)
            cmd.Parameters.AddWithValue("@SeatingCapacity", txtseat.Text)
            cmd.Parameters.AddWithValue("@RTOCode", txtrto_Code.Text)
            cmd.Parameters.AddWithValue("@OwnershipStatus", txtowner_Ship.Text)
            cmd.Parameters.AddWithValue("@PermitMode", cmbPermitMode.Text)
            cmd.Parameters.AddWithValue("@PermitStatus", cmbPermitStatus.Text)
            cmd.Parameters.AddWithValue("@PermitDate", dtpPermitDate.Value)
            cmd.Parameters.AddWithValue("@PermitAmount", baseAmount)
            cmd.Parameters.AddWithValue("@GST", gst)
            cmd.Parameters.AddWithValue("@WelfareTax", welfareTax)
            cmd.Parameters.AddWithValue("@TotalAmount", total)
            cmd.Parameters.AddWithValue("@pay", "Permit")

            cmd.ExecuteNonQuery()
            MessageBox.Show("Permit record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error saving permit: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Dim txnId As String = New Random().Next(100000, 999999).ToString()
        Dim totalAmount As Decimal
        If Not Decimal.TryParse(txtTotalAmount.Text, totalAmount) Then
            MessageBox.Show("Invalid total amount!")
            Return
        End If

        Dim payForm As New Payment_Method() With {
            .TransactionNumber = txnId,
            .RegistrationNumber = txtRegistrationNumber.Text,
            .TotalAmount = totalAmount
        }

        payForm.ShowDialog()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ' Clear all TextBoxes recursively
        ClearControls(Me)

        ' Reset ComboBoxes
        cmbPermitMode.SelectedIndex = -1
        cmbPermitStatus.SelectedIndex = -1

        ' Reset DatePickers
        dtpPermitDate.Value = DateTime.Now

        MessageBox.Show("Form has been completely reset.")
    End Sub

    Private Sub ClearControls(parent As Control)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is TextBox Then
                DirectCast(ctrl, TextBox).Clear()
            ElseIf TypeOf ctrl Is ComboBox Then
                DirectCast(ctrl, ComboBox).SelectedIndex = -1
            ElseIf TypeOf ctrl Is DateTimePicker Then
                DirectCast(ctrl, DateTimePicker).Value = DateTime.Now
            ElseIf ctrl.HasChildren Then
                ClearControls(ctrl)
            End If
        Next
    End Sub


    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub
End Class
