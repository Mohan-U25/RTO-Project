Imports Microsoft.Data.SqlClient

Public Class Challan_Dash
    ' Database connection string
    Private ReadOnly connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"
    Private conn As New SqlConnection(connectionString)
    Private cmd As SqlCommand
    Private reader As SqlDataReader

    ' Form Load Event
    Private Sub ChallanPaymentDash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ResetForm() ' Clear the form fields when the form loads
    End Sub

    ' Get Details Button
    Private Sub btnGetDetails_Click(sender As Object, e As EventArgs) Handles btnGetDetails.Click
        Dim challanNumber As String = txtChallanNumber.Text.Trim()

        If challanNumber = "" Then
            MessageBox.Show("Enter a valid Challan number!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "SELECT Vehicleno, OwnerName, ViolationType, LocationOfViolation, total_amount, DateTimeOfViolation ,vehicletype
                                   FROM Challan WHERE ChallanNumber = @ChallanNumber"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@ChallanNumber", challanNumber)
            reader = cmd.ExecuteReader()

            If reader.Read() Then
                ' Populate form fields with challan details
                txtVehicleNumber.Text = reader("Vehicleno").ToString()
                txtOwnerName.Text = reader("OwnerName").ToString()
                txtViolationType.Text = reader("ViolationType").ToString()
                txtLocation.Text = reader("LocationOfViolation").ToString()
                txtFineAmount.Text = reader("total_amount").ToString()
                txtViolationDate.Text = reader("DateTimeOfViolation").ToString()
                txtvehicetype.Text = reader("VehicleType").ToString()
            Else
                MessageBox.Show("No records found for the entered Challan number.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ResetForm()
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error fetching challan details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Pay Button
    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Dim challanNumber As String = txtChallanNumber.Text.Trim()
        Dim fineAmount As Decimal

        ' Validate that fine amount is valid
        If Not Decimal.TryParse(txtFineAmount.Text, fineAmount) OrElse fineAmount <= 0 Then
            MessageBox.Show("Invalid fine amount. Please verify challan details.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Generate a unique transaction number
        Dim transactionNumber As String = GenerateTransactionNumber()

        ' Show the payment form with generated details
        Dim paymentForm As New Payment_Method With {
            .TransactionNumber = transactionNumber,
            .RegistrationNumber = txtVehicleNumber.Text,
            .TotalAmount = fineAmount
        }
        paymentForm.ShowDialog()

        ' Reset the form after payment is processed
        ResetForm()
    End Sub

    ' Generate Transaction Number
    Private Function GenerateTransactionNumber() As String
        Dim rand As New Random()
        Return rand.Next(100000, 999999).ToString() ' Generate a 6-digit random number
    End Function

    ' Reset Form Fields
    Private Sub ResetForm()
        txtChallanNumber.Clear()
        txtVehicleNumber.Clear()
        txtOwnerName.Clear()
        txtViolationType.Clear()
        txtLocation.Clear()
        txtFineAmount.Clear()
        txtViolationDate.Clear()
        txtvehicetype.Clear()
    End Sub

    ' Reset Button
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
        MessageBox.Show("Form reset successfully!", "Reset", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub
End Class