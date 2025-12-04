Imports Microsoft.Data.SqlClient
Imports System.Net.NetworkInformation
Imports System.Text

Public Class Driving_License_Dash
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"
    Private conn As New SqlConnection(connectionString)
    Dim cmd As SqlCommand
    Dim reader As SqlDataReader

    ' Base Amount by Vehicle Class
    Dim dlAmounts As New Dictionary(Of String, Decimal) From {
        {"MCWG", 1000},
        {"LMV", 1200},
        {"HMV", 1500},
        {"Commercial", 1800}
    }

    ' Get details from users + profile using Full_Name
    Private Sub btnGetDetails_Click(sender As Object, e As EventArgs) Handles btnGetDetails.Click
        If txtFullName.Text.Trim() = "" Then
            MessageBox.Show("Please enter Full Name.")
            Exit Sub
        End If

        Try
            conn.Open()
            Dim query As String = "SELECT  U.PhoneNumber, U.Gmail, P.address, P.state, P.city, P.zipcode, p.dob
                                   FROM users U
                                   INNER JOIN profile P ON U.username = P.username
                                   WHERE P.fullname = @fullname"
            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text.Trim())

            reader = cmd.ExecuteReader()
            If reader.Read() Then
                txtContactNumber.Text = reader("PhoneNumber").ToString()
                txtEmail.Text = reader("Gmail").ToString()
                txtAddress.Text = reader("address").ToString()
                txtState.Text = reader("state").ToString()
                txtCity.Text = reader("city").ToString()
                txtPinCode.Text = reader("zipcode").ToString()
                txtDOB.Text = reader("dob").ToString()
            Else
                MessageBox.Show("No details found.")
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Calculate Amount
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim vehicleClass As String = cmbVehicleClass.SelectedItem?.ToString()
        If vehicleClass = "" OrElse Not dlAmounts.ContainsKey(vehicleClass) Then
            MessageBox.Show("Please select a valid vehicle class.")
            Exit Sub
        End If

        Dim baseAmount As Decimal = dlAmounts(vehicleClass)
        Dim gstAmount As Decimal = baseAmount * 0.18D
        Dim totalAmount As Decimal = baseAmount + gstAmount

        txtDLAmount.Text = baseAmount.ToString("0.00")
        txtGST.Text = gstAmount.ToString("0.00")
        txtTotal.Text = totalAmount.ToString("0.00")

        ' Generate DL Number
        txtNewDLNumber.Text = GenerateDLNumber()

        ' Save data
        SaveDLRecord(baseAmount, gstAmount, totalAmount)
    End Sub

    ' Generate Unique DL Number
    Private Function GenerateDLNumber() As String
        Dim rand As New Random()
        Return "DL-" & rand.Next(100000, 999999).ToString()
    End Function

    ' Save to database
    Private Sub SaveDLRecord(baseAmount As Decimal, gstAmount As Decimal, totalAmount As Decimal)
        Try
            conn.Open()
            Dim query As String = "INSERT INTO DL_Renewal (OwnerName, dob, address, phone, email, state, city, pincode, 
                                  old_license_id, issued_date, expiry_date, blood_group, rto, vehicle_class, appointment_date, time_slot, 
                                  new_dl_number, base_amount, gst_amount, total_amount,Paymethod)
                                  VALUES (@OwnerName, @dob, @addr, @phone, @mail, @state, @city, @pin, @oldid, @issued, @expiry, 
                                  @blood, @rto, @vclass, @appt, @slot, @newdl, @base, @gst, @total,@Pay)"
            cmd = New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@OwnerName", txtFullName.Text)
            cmd.Parameters.AddWithValue("@dob", txtDOB.Text)
            cmd.Parameters.AddWithValue("@addr", txtAddress.Text)
            cmd.Parameters.AddWithValue("@phone", txtContactNumber.Text)
            cmd.Parameters.AddWithValue("@mail", txtEmail.Text)
            cmd.Parameters.AddWithValue("@state", txtState.Text)
            cmd.Parameters.AddWithValue("@city", txtCity.Text)
            cmd.Parameters.AddWithValue("@pin", txtPinCode.Text)
            cmd.Parameters.AddWithValue("@oldid", txtOldLicenseID.Text)
            cmd.Parameters.AddWithValue("@issued", dtpissuedate.Value)
            cmd.Parameters.AddWithValue("@expiry", dtpExpiryDate.Value)
            cmd.Parameters.AddWithValue("@blood", txtBloodGroup.Text)
            cmd.Parameters.AddWithValue("@rto", txtRTOName.Text)
            cmd.Parameters.AddWithValue("@vclass", cmbVehicleClass.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@appt", dtpAppointmentDate.Value)
            cmd.Parameters.AddWithValue("@slot", cmbTimeSlot.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@newdl", txtNewDLNumber.Text)
            cmd.Parameters.AddWithValue("@base", baseAmount)
            cmd.Parameters.AddWithValue("@gst", gstAmount)
            cmd.Parameters.AddWithValue("@total", totalAmount)
            cmd.Parameters.AddWithValue("@PAy", "Driving License")

            cmd.ExecuteNonQuery()
            MessageBox.Show("DL Renewal record saved successfully!")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Generate Payment Transaction
    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        If txtTotal.Text.Trim() = "" Then
            MessageBox.Show("Please calculate the amount first.")
            Exit Sub
        End If

        Dim transactionNumber As String = New Random().Next(100000, 999999).ToString()
        Dim totalAmt As Decimal = Decimal.Parse(txtTotal.Text)

        ' Open Payment Form
        Dim paymentForm As New Payment_Method With {
            .TransactionNumber = transactionNumber,
            .RegistrationNumber = txtNewDLNumber.Text,
            .TotalAmount = totalAmt
        }
        paymentForm.ShowDialog()
    End Sub

    ' Reset Fields
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        For Each ctrl In Me.Controls
            If TypeOf ctrl Is TextBox Then CType(ctrl, TextBox).Clear()
        Next

        cmbVehicleClass.SelectedIndex = -1
        cmbTimeSlot.SelectedIndex = -1
        dtpAppointmentDate.Value = DateTime.Now

        MessageBox.Show("Form reset successfully.")
    End Sub




    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub

    Private Sub Driving_License_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "Driving license renewal extends its validity and must be done before expiry through the RTO or online portals."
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