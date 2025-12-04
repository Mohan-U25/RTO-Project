Imports Microsoft.Data.SqlClient

Public Class EV_Charging_Dash
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"
    Private conn As New SqlConnection(connectionString)
    Private cmd As SqlCommand
    Private reader As SqlDataReader

    ' Charger prices per kWh
    Dim chargerRates As New Dictionary(Of String, Decimal) From {
        {"AC Charging (Slow)", 12D},
        {"AC Charging (Faster AC Charging)", 22D},
        {"DC Charging (DC Fast Charging)", 25D},
        {"Extreme DC Fast Charging", 30D}
    }

    ' Get Details Button
    Private Sub btnGetDetails_Click(sender As Object, e As EventArgs) Handles btnGetDetails.Click
        If txtRegistrationNumber.Text = "" Then
            MessageBox.Show("Enter registration number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "SELECT v.chassis_number, p.fullname, u.PhoneNumber
                                   FROM vehicle_details v
                                   JOIN users u ON v.username = u.username
                                   JOIN profile p ON v.username = p.username
                                   WHERE v.registration_number = @regNo"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@regNo", txtRegistrationNumber.Text)
            reader = cmd.ExecuteReader()

            If reader.Read() Then
                txtChassisNumber.Text = reader("chassis_number").ToString()
                txtCustomerName.Text = reader("fullname").ToString()
                txtPhoneNumber.Text = reader("PhoneNumber").ToString()
            Else
                MessageBox.Show("No vehicle record found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error fetching details: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Calculate Button
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim chargerType As String = cmbChargerType.SelectedItem?.ToString()
        Dim totalHours As Decimal

        If Not Decimal.TryParse(txtTotalHours.Text, totalHours) OrElse totalHours <= 0 Then
            MessageBox.Show("Enter valid total hours!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not chargerRates.ContainsKey(chargerType) Then
            MessageBox.Show("Select a valid charger type!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim pricingPerKWh As Decimal = chargerRates(chargerType)
        Dim totalAmount As Decimal = pricingPerKWh * totalHours

        txtPricingPerKWh.Text = pricingPerKWh.ToString("0.00")
        txtChargingAmount.Text = totalAmount.ToString("0.00")
        txtTotalAmount.Text = totalAmount.ToString("0.00")

        SaveEVChargingRecord(pricingPerKWh, totalAmount)
    End Sub

    ' Auto Save to Database
    Private Sub SaveEVChargingRecord(pricePerKWh As Decimal, totalAmount As Decimal)
        Try
            conn.Open()
            Dim query As String = "INSERT INTO EVCharging (vehicleno, StationName, ChassisNumber, ChargerType, ownername, 
                                   ConnectorType, PhoneNumber, TotalHours, ChargingStationID, PricingPerKWh, ChargingAmount, Total_Amount,PayMethod)
                                   VALUES (@regNo, @station, @chassis, @chargerType, @name, @connector, @phone, @hours, @stationId, @price, @amount, @total, @Method)"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@regNo", txtRegistrationNumber.Text)
            cmd.Parameters.AddWithValue("@station", txtStationName.Text)
            cmd.Parameters.AddWithValue("@chassis", txtChassisNumber.Text)
            cmd.Parameters.AddWithValue("@chargerType", cmbChargerType.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@name", txtCustomerName.Text)
            cmd.Parameters.AddWithValue("@connector", cmbConnectorType.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@phone", txtPhoneNumber.Text)
            cmd.Parameters.AddWithValue("@hours", Decimal.Parse(txtTotalHours.Text))
            cmd.Parameters.AddWithValue("@stationId", txtChargingStationID.Text)
            cmd.Parameters.AddWithValue("@price", pricePerKWh)
            cmd.Parameters.AddWithValue("@amount", totalAmount)
            cmd.Parameters.AddWithValue("@total", totalAmount)
            cmd.Parameters.AddWithValue("@method", "EV Charging")

            cmd.ExecuteNonQuery()
            MessageBox.Show("EV Charging record saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Save failed: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Pay Button
    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Dim transactionNumber As String = GenerateTransactionNumber()

        Dim totalAmount As Decimal
        If Not Decimal.TryParse(txtTotalAmount.Text, totalAmount) Then
            MessageBox.Show("Invalid total amount!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim payForm As New Payment_Method With {
            .TransactionNumber = transactionNumber,
            .RegistrationNumber = txtRegistrationNumber.Text,
            .TotalAmount = totalAmount
        }

        payForm.ShowDialog()
    End Sub

    ' Generate Transaction Number
    Private Function GenerateTransactionNumber() As String
        Dim rand As New Random()
        Return rand.Next(100000, 999999).ToString()
    End Function

    ' Reset Button
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtRegistrationNumber.Clear()
        txtStationName.Clear()
        txtChassisNumber.Clear()
        txtCustomerName.Clear()
        txtPhoneNumber.Clear()
        txtTotalHours.Clear()
        txtChargingStationID.Clear()
        txtPricingPerKWh.Clear()
        txtChargingAmount.Clear()
        txtTotalAmount.Clear()

        cmbChargerType.SelectedIndex = -1
        cmbConnectorType.SelectedIndex = -1

        MessageBox.Show("Form reset!", "Reset", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label14.Left -= 6
        If Label14.Right < 0 Then
            Label14.Left = Me.ClientSize.Width
        End If
    End Sub

    Private Sub EV_Charging_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label14.Text = "Electric vehicle charging supplies power to recharge EV batteries, available via home, public, or fast-charging stations."
        Label14.Left = Me.ClientSize.Width
        Timer1.Start()
    End Sub
End Class