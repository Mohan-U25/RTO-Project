Imports Microsoft.Data.SqlClient

Public Class UPI_Dash
    Dim selectedApp As String = ""
    ' SQL Connection String (Modify with your actual connection details)
    Dim connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    Public Property TransactionID As String
    Public Property VehicleNo As String
    Public Property Amount As Decimal


    Private Sub upi_dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pnlUPIForm.Visible = False
    End Sub

    ' UPI App Button Click Handlers
    Private Sub btnGPay_Click(sender As Object, e As EventArgs) Handles btnGPay.Click
        ShowUPIPanel("GPay")
    End Sub

    Private Sub btnPhonePe_Click(sender As Object, e As EventArgs) Handles btnPhonePe.Click
        ShowUPIPanel("PhonePe")
    End Sub

    Private Sub btnBHIM_Click(sender As Object, e As EventArgs) Handles btnBHIM.Click
        ShowUPIPanel("BHIM")
    End Sub

    Private Sub btnAmazonPay_Click(sender As Object, e As EventArgs) Handles btnAmazonPay.Click
        ShowUPIPanel("Amazon Pay")
    End Sub

    Private Sub btnPaytm_Click(sender As Object, e As EventArgs) Handles btnPaytm.Click
        ShowUPIPanel("Paytm")
    End Sub

    ' Show Panel Method
    Private Sub ShowUPIPanel(app As String)
        selectedApp = app
        pnlUPIForm.Visible = True
        txtUPIAddress.Text = ""
    End Sub

    ' Cancel Button
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        pnlUPIForm.Visible = False
    End Sub

    ' Pay Now Button
    Private Sub btnPayNow_Click(sender As Object, e As EventArgs) Handles btnPayNow.Click
        Dim upi As String = txtUPIAddress.Text.Trim()
        If upi = "" Or Not upi.Contains("@") Then
            MessageBox.Show("Enter a valid UPI ID")
            Return
        End If

        ' Save UPI Payment details to the database
        SaveUPIPayment(selectedApp, upi)
    End Sub

    ' Save Method (Save to SQL Database)
    Private Sub SaveUPIPayment(app As String, upiAddress As String)
        Try
            ' Establishing connection to the database
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' SQL Insert query to save UPI payment details
                Dim query As String = "INSERT INTO UPI (transaction_id, Vehicle_number, amount,AppName, UPIAddress,paymentmethod) VALUES (@txn, @veh, @amt,@AppName, @UPIAddress,@method)"

                ' Create SqlCommand with parameters to avoid SQL injection
                Using command As New SqlCommand(query, connection)
                    command.Parameters.AddWithValue("@txn", If(TransactionID, DBNull.Value))
                    command.Parameters.AddWithValue("@veh", If(VehicleNo, DBNull.Value))
                    command.Parameters.AddWithValue("@amt", Amount)
                    command.Parameters.AddWithValue("@AppName", app)
                    command.Parameters.AddWithValue("@method", "UPI")
                    command.Parameters.AddWithValue("@UPIAddress", upiAddress)
                    command.Parameters.AddWithValue("@PaymentDate", DateTime.Now)

                    ' Execute the query
                    command.ExecuteNonQuery()
                End Using
            End Using

            ' Show a message after successful payment
            MessageBox.Show("Payment successful via " & app & vbCrLf & "UPI ID: " & upiAddress)
            pnlUPIForm.Visible = False
        Catch ex As Exception
            MessageBox.Show("Error saving payment: " & ex.Message)
        End Try
    End Sub
End Class
