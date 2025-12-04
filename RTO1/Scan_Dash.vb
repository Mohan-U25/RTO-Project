Imports QRCoder
Imports Microsoft.Data.SqlClient
Imports System.Drawing

Public Class scan_Dash
    ' Properties to hold payment details
    Public Property TransactionID As String
    Public Property VehicleNo As String
    Public Property Amount As Decimal

    ' SQL connection string (replace with your actual connection details)
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' Generate QR Code Button Click Event
    Private Sub btnGenerateQR_Click(sender As Object, e As EventArgs) Handles btnGenerateQR.Click
        Try
            ' Prepare the QR code data string
            Dim qrDetails As String = $"TransactionID:{TransactionID};VehicleNo:{VehicleNo};Amount:{Amount}"

            ' Generate the QR Code using QRCoder library
            Dim qrGenerator As New QRCodeGenerator()
            Dim qrData = qrGenerator.CreateQrCode(qrDetails, QRCodeGenerator.ECCLevel.Q)
            Dim qrCode As New QRCode(qrData)

            ' Convert QR Code to a Bitmap for display
            Dim qrImage As Bitmap = qrCode.GetGraphic(20)

            ' Display the QR Code in the PictureBox
            picQRCode.Image = qrImage
            MessageBox.Show("QR Code generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show($"Error generating QR Code: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Pay Now Button Click Event
    Private Sub btnPayNow_Click(sender As Object, e As EventArgs) Handles btnPayNow.Click
        ' Ensure a QR Code is displayed before proceeding
        If picQRCode.Image IsNot Nothing Then
            Try
                ' Establish a connection to the database
                Using conn As New SqlConnection(connectionString)
                    ' Prepare the SQL INSERT query
                    Dim query As String = "INSERT INTO payment_transactions (transaction_id, vehicle_number, amount, payment_method) " &
                                          "VALUES (@TransactionID, @VehicleNo, @Amount, @PaymentMethod)"

                    Using cmd As New SqlCommand(query, conn)
                        ' Parameterized query to prevent SQL injection
                        cmd.Parameters.AddWithValue("@TransactionID", TransactionID)
                        cmd.Parameters.AddWithValue("@VehicleNo", VehicleNo)
                        cmd.Parameters.AddWithValue("@Amount", Amount)
                        cmd.Parameters.AddWithValue("@PaymentMethod", "QR Code")

                        ' Open the database connection and execute the query
                        conn.Open()
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                ' Success message and clearing the QR Code
                MessageBox.Show("Payment successful and recorded in the database!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                picQRCode.Image = Nothing ' Clear QR Code for security

            Catch ex As Exception
                MessageBox.Show($"Error saving payment to the database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            ' Inform the user to generate a QR Code first
            MessageBox.Show("No QR Code generated yet. Please generate a QR Code first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Cancel Button Click Event
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' Clear the QR Code from the PictureBox
        If picQRCode.Image IsNot Nothing Then
            picQRCode.Image = Nothing
            MessageBox.Show("QR Code cleared successfully!", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("No QR Code to clear.", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
End Class