Imports Microsoft.Data.SqlClient

Public Class Border_Tax_Dash
    Dim conn As New SqlConnection("Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Initial Catalog=ProjectDB; Integrated Security=True; TrustServerCertificate=True")
    Dim cmd As SqlCommand

    ' Fetch user & vehicle details
    Private Sub btnGetDetail_Click(sender As Object, e As EventArgs) Handles btnGetDetail.Click
        If String.IsNullOrWhiteSpace(txtVehicleNo.Text) Then
            MessageBox.Show("Enter Vehicle No", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "SELECT v.chassis_number, u.PhoneNumber, p.fullname, p.state, v.registration_date, v.vehicle_class
                                   FROM vehicle_details v
                                   JOIN users u ON v.username = u.username
                                   JOIN profile p ON v.username = p.username
                                   WHERE v.registration_number = @reg"
            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@reg", txtVehicleNo.Text.Trim())
            Dim reader = cmd.ExecuteReader()

            If reader.Read() Then
                txtchassisno.Text = reader("chassis_number").ToString()
                txtMobileNo.Text = reader("PhoneNumber").ToString()
                txtOwnerName.Text = reader("fullname").ToString()
                txtFromState.Text = reader("state").ToString()
                txtregnodate.Text = Convert.ToDateTime(reader("registration_date")).ToShortDateString()
                txtVehicleClass.Text = reader("vehicle_class").ToString()
            Else
                MessageBox.Show("Vehicle not found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Tax Calculation + Auto Save
    Private Sub btnCalculateTax_Click(sender As Object, e As EventArgs) Handles btnCalculateTax.Click
        If cmbTaxMode.SelectedIndex = -1 Then
            MessageBox.Show("Select a Tax Mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbDistrict.SelectedIndex = -1 Or cmbcheck.SelectedIndex = -1 Then
            MessageBox.Show("Please select both District and Checkpost", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim baseAmount As Decimal = GetBaseAmount(cmbTaxMode.SelectedItem.ToString())
        Dim gstAmount As Decimal = baseAmount * 0.18D
        Dim totalAmount As Decimal = baseAmount + gstAmount

        txtTotalAmount.Text = baseAmount.ToString("0.00")
        txtGST.Text = gstAmount.ToString("0.00")
        txtTaxAmount.Text = totalAmount.ToString("0.00")

        SaveBorderTax(baseAmount, gstAmount, totalAmount)
    End Sub

    Private Function GetBaseAmount(mode As String) As Decimal
        Select Case mode.ToUpper()
            Case "WEEKLY" : Return 500
            Case "MONTHLY" : Return 1800
            Case "QUARTERLY" : Return 4800
            Case Else : Return 0
        End Select
    End Function

    ' Save Tax Record
    Private Sub SaveBorderTax(baseAmount As Decimal, gstAmount As Decimal, totalAmount As Decimal)
        Try
            conn.Open()
            Dim query As String = "
                INSERT INTO bordertax (
                    VehicleNo, ChassisNo, MobileNo, OwnerName, FromState,
                    VehicleType, VehicleClass, PermitType, IssuingAuthority,
                    SeatingCapacity, SleeperCapacity, AdditionalSeatingCapacity, AdditionalSleeperCapacity,
                    InsuranceValidity, FitnessValidity, RegistrationDate,
                    PermitAuthorizationNo, PermitAuthorizationValidity,
                    TaxMode, TaxFrom, TaxUpto,
                    PermitNo, PermitValidity,
                    DistrictOrRTOName, CheckpostName,
                    BaseAmount, GST, total_amount,Paymethod
                ) VALUES (
                    @VehicleNo, @ChassisNo, @MobileNo, @OwnerName, @FromState,
                    @VehicleType, @VehicleClass, @PermitType, @IssuingAuthority,
                    @SeatingCapacity, @SleeperCapacity, @AdditionalSeatingCapacity, @AdditionalSleeperCapacity,
                    @InsuranceValidity, @FitnessValidity, @RegistrationDate,
                    @PermitAuthorizationNo, @PermitAuthorizationValidity,
                    @TaxMode, @TaxFrom, @TaxUpto,
                    @PermitNo, @PermitValidity,
                    @DistrictOrRTOName, @CheckpostName,
                    @BaseAmount, @GST, @total_amount,@pay
                )"

            cmd = New SqlCommand(query, conn)

            ' Add all parameters
            cmd.Parameters.AddWithValue("@VehicleNo", txtVehicleNo.Text)
            cmd.Parameters.AddWithValue("@ChassisNo", txtchassisno.Text)
            cmd.Parameters.AddWithValue("@MobileNo", txtMobileNo.Text)
            cmd.Parameters.AddWithValue("@OwnerName", txtOwnerName.Text)
            cmd.Parameters.AddWithValue("@FromState", txtFromState.Text)

            cmd.Parameters.AddWithValue("@VehicleType", txtVehicleType.Text)
            cmd.Parameters.AddWithValue("@VehicleClass", txtVehicleClass.Text)
            cmd.Parameters.AddWithValue("@PermitType", txtPermitType.Text)
            cmd.Parameters.AddWithValue("@IssuingAuthority", txtIssuingAuthority.Text)

            cmd.Parameters.AddWithValue("@SeatingCapacity", Integer.Parse(txtSeatingCapacity.Text))
            cmd.Parameters.AddWithValue("@SleeperCapacity", Integer.Parse(txtSleeperCapacity.Text))
            cmd.Parameters.AddWithValue("@AdditionalSeatingCapacity", Integer.Parse(txtAdditionalSeat.Text))
            cmd.Parameters.AddWithValue("@AdditionalSleeperCapacity", Integer.Parse(txtAdditionalSleep.Text))

            cmd.Parameters.AddWithValue("@InsuranceValidity", dtpInsurance.Value)
            cmd.Parameters.AddWithValue("@FitnessValidity", dtpFitness.Value)
            cmd.Parameters.AddWithValue("@RegistrationDate", Date.Parse(txtregnodate.Text))

            cmd.Parameters.AddWithValue("@PermitAuthorizationNo", txtPermitAuthNo.Text)
            cmd.Parameters.AddWithValue("@PermitAuthorizationValidity", dtpPermitAuthValid.Value)

            cmd.Parameters.AddWithValue("@TaxMode", cmbTaxMode.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@TaxFrom", dtpTaxFrom.Value)
            cmd.Parameters.AddWithValue("@TaxUpto", dtpTaxUpto.Value)

            cmd.Parameters.AddWithValue("@PermitNo", txtPermitNo.Text)
            cmd.Parameters.AddWithValue("@PermitValidity", dtpPermitValid.Value)

            ' Fixing NULL Reference Error
            cmd.Parameters.AddWithValue("@DistrictOrRTOName", cmbDistrict.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@CheckpostName", cmbcheck.SelectedItem?.ToString())

            cmd.Parameters.AddWithValue("@BaseAmount", baseAmount)
            cmd.Parameters.AddWithValue("@GST", gstAmount)
            cmd.Parameters.AddWithValue("@total_amount", totalAmount)
            cmd.Parameters.AddWithValue("@pay", "Border Tax")

            cmd.ExecuteNonQuery()
            MessageBox.Show("Border tax saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Save Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Payment Redirection
    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Try
            Dim txnId As String = New Random().Next(100000, 999999).ToString()
            Dim payForm As New Payment_Method() With {
                .TransactionNumber = txnId,
                .RegistrationNumber = txtVehicleNo.Text,
                .TotalAmount = Decimal.Parse(txtTaxAmount.Text)
            }
            payForm.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Payment Error: " & ex.Message)
        End Try
    End Sub

    ' Reset Form
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        For Each ctrl In Me.Controls
            If TypeOf ctrl Is TextBox Then CType(ctrl, TextBox).Clear()
            If TypeOf ctrl Is ComboBox Then CType(ctrl, ComboBox).SelectedIndex = -1
        Next
        dtpInsurance.Value = Date.Today
        dtpFitness.Value = Date.Today
        dtpTaxFrom.Value = Date.Today
        dtpTaxUpto.Value = Date.Today
        dtpPermitValid.Value = Date.Today
        dtpPermitAuthValid.Value = Date.Today
        MessageBox.Show("Form reset successfully.")
    End Sub

    ' Auto-update Tax Upto
    Private Sub dtpTaxFrom_ValueChanged(sender As Object, e As EventArgs) Handles dtpTaxFrom.ValueChanged
        UpdateTaxUptoDate()
    End Sub

    Private Sub cmbTaxMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTaxMode.SelectedIndexChanged
        UpdateTaxUptoDate()
    End Sub

    Private Sub UpdateTaxUptoDate()
        If cmbTaxMode.SelectedIndex = -1 Then Exit Sub

        Dim fromDate As Date = dtpTaxFrom.Value
        Dim uptoDate As Date

        Select Case cmbTaxMode.SelectedItem.ToString()
            Case "WEEKLY" : uptoDate = fromDate.AddDays(6)
            Case "MONTHLY" : uptoDate = fromDate.AddMonths(1).AddDays(-1)
            Case "QUARTERLY" : uptoDate = fromDate.AddMonths(3).AddDays(-1)
        End Select

        dtpTaxUpto.Value = uptoDate
    End Sub

    ' Marquee on load
    Private Sub Border_Tax_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "List of Documents can be viewed that can be uploaded on the Services Page"
        Label1.Left = Me.ClientSize.Width
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label1.Left -= 6
        If Label1.Right < 0 Then Label1.Left = Me.ClientSize.Width
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub
End Class
