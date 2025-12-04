Imports Microsoft.Data.SqlClient
Imports System.Text


Public Class HSRP_Dash
    ' SQL Connection String - Change it to match your database credentials
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"
    Private conn As New SqlConnection(connectionString)
    Dim cmd As SqlCommand
    Dim reader As SqlDataReader

    ' Dictionary to store HSRP prices
    Dim hsrpAmounts As New Dictionary(Of String, Decimal) From {
        {"Old Vehicle HSRP Kit", 1500},
        {"Damage Front HSRP Kit", 750},
        {"Damage Rear HSRP Kit", 750},
        {"Damage Both HSRP Kit", 1000}
    }

    ' Fetch vehicle details when "Get Details" is clicked
    Private Sub btnGetDetails_Click(sender As Object, e As EventArgs) Handles btnGetDetails.Click
        If txtRegistrationNumber.Text = "" Then
            MessageBox.Show("Please enter a registration number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            conn.Open()
            Dim query As String = "SELECT v.make, v.chassis_number, v.engine_number, P.fullname, U.PhoneNumber, U.Gmail, P.address
                                   FROM vehicle_details v
                                    JOIN users u ON v.username = u.username
                                    JOIN profile p ON v.username = p.username
                                    WHERE v.registration_number = @regNo"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@regNo", txtRegistrationNumber.Text)
            reader = cmd.ExecuteReader()

            If reader.Read() Then
                txtVehicleMake.Text = reader("make").ToString()
                txtChassisNumber.Text = reader("chassis_number").ToString()
                txtEngineNumber.Text = reader("engine_number").ToString()
                txtOwnerName.Text = reader("fullname").ToString()
                txtPhoneNumber.Text = reader("PhoneNumber").ToString()
                txtEmail.Text = reader("Gmail").ToString()
                txtAddress.Text = reader("address").ToString()
            Else
                MessageBox.Show("No record found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Calculate HSRP Amount when "Calculate" is clicked
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim selectedType As String = cmbHSRPOrderType.SelectedItem?.ToString()

        If selectedType Is Nothing OrElse Not hsrpAmounts.ContainsKey(selectedType) Then
            MessageBox.Show("Please select a valid HSRP Order Type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Get base amount and calculate GST
        Dim baseAmount As Decimal = hsrpAmounts(selectedType)
        Dim gstAmount As Decimal = baseAmount * 0.18D ' 18% GST
        Dim totalAmount As Decimal = baseAmount + gstAmount

        ' Display in textboxes
        txtHSRPBaseAmount.Text = baseAmount.ToString("0.00")
        txtGST.Text = gstAmount.ToString("0.00")
        txtTotalAmount.Text = totalAmount.ToString("0.00")

        ' Auto-save record
        SaveHSRPRecord(baseAmount, gstAmount, totalAmount)
    End Sub

    ' Save HSRP record automatically
    Private Sub SaveHSRPRecord(baseAmount As Decimal, gstAmount As Decimal, totalAmount As Decimal)
        Try
            conn.Open()
            Dim query As String = "INSERT INTO HSRP (vehicleno, make, chassis_number, engine_number, ownername, phone_number, email, 
                                   address, state, hsrp_type, hsrp_order_type, color_code, fitting_location, appointment_date, 
                                   preferred_time_slot, center_address, base_amount, gst_amount, total_Amount,Paymethod) 
                                   VALUES (@regNo, @make, @chassis, @engine, @owner, @phone, @email, @addr, @state, @hsrpType, 
                                   @orderType, @color, @location, @apptDate, @timeSlot, @center, @base, @gst, @total,@Pay)"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@regNo", txtRegistrationNumber.Text)
            cmd.Parameters.AddWithValue("@make", txtVehicleMake.Text)
            cmd.Parameters.AddWithValue("@chassis", txtChassisNumber.Text)
            cmd.Parameters.AddWithValue("@engine", txtEngineNumber.Text)
            cmd.Parameters.AddWithValue("@owner", txtOwnerName.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhoneNumber.Text)
            cmd.Parameters.AddWithValue("@email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@addr", txtAddress.Text)
            cmd.Parameters.AddWithValue("@state", cmbState.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@hsrpType", cmbHSRPType.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@orderType", cmbHSRPOrderType.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@color", cmbColorCode.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@location", cmbFittingLocation.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@apptDate", dtpAppointmentDate.Value)
            cmd.Parameters.AddWithValue("@timeSlot", cmbPreferredTimeSlot.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@center", txtCenterAddress.Text)
            cmd.Parameters.AddWithValue("@base", Decimal.Parse(txtHSRPBaseAmount.Text))
            cmd.Parameters.AddWithValue("@gst", Decimal.Parse(txtGST.Text))
            cmd.Parameters.AddWithValue("@total", Decimal.Parse(txtTotalAmount.Text))
            cmd.Parameters.AddWithValue("@pay", "HSRP")


            cmd.ExecuteNonQuery()
            MessageBox.Show("HSRP record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Generate a 6-digit transaction number and open payment form
    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Dim transactionNumber As String = GenerateTransactionNumber()

        ' Get total amount from the textbox
        Dim totalAmount As Decimal
        If Not Decimal.TryParse(txtTotalAmount.Text, totalAmount) Then
            MessageBox.Show("Invalid total amount!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Open Payment_Method form and pass transaction details
        Dim paymentForm As New Payment_Method() With {
        .transactionNumber = transactionNumber,
        .RegistrationNumber = txtRegistrationNumber.Text,
        .TotalAmount = totalAmount
    }

        paymentForm.ShowDialog()
    End Sub

    ' Generate a random 6-digit transaction number
    Private Function GenerateTransactionNumber() As String
        Dim rand As New Random()
        Return rand.Next(100000, 999999).ToString()
    End Function


    ' Reset all input fields when "Reset" is clicked
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ' Clear all textboxes
        txtRegistrationNumber.Clear()
        txtVehicleMake.Clear()
        txtChassisNumber.Clear()
        txtEngineNumber.Clear()
        txtOwnerName.Clear()
        txtPhoneNumber.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
        txtHSRPBaseAmount.Clear()
        txtGST.Clear()
        txtTotalAmount.Clear()
        txtCenterAddress.Clear()

        ' Reset ComboBoxes
        cmbState.SelectedIndex = -1
        cmbHSRPType.SelectedIndex = -1
        cmbHSRPOrderType.SelectedIndex = -1
        cmbColorCode.SelectedIndex = -1
        cmbFittingLocation.SelectedIndex = -1
        cmbPreferredTimeSlot.SelectedIndex = -1

        ' Reset DatePicker to today's date
        dtpAppointmentDate.Value = DateTime.Now

        MessageBox.Show("Form reset successfully!", "Reset", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label1.Left -= 6
        If Label1.Right < 0 Then
            Label1.Left = Me.ClientSize.Width
        End If
    End Sub

    Private Sub HSRP_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "All Motorised Vehicles Required High-Security Registration Plate. In Case Of A Vehicle Wind Screen, A Color-Coded Sticker Is Also Needed "
        Label1.Left = Me.ClientSize.Width
        Timer1.Start()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub
End Class