Imports Microsoft.Data.SqlClient

Public Class Card_Dash
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' These properties will be set from the Card_Click handler in the parent form
    Public Property TransactionID As String
    Public Property VehicleNo As String
    Public Property Amount As Decimal

    Private Sub btnPayNow_Click(sender As Object, e As EventArgs) Handles btnPayNow.Click
        Dim cardType As String = If(rdoCredit.Checked, "Credit Card", If(rdoDebit.Checked, "Debit Card", ""))
        Dim cardNumber As String = txtCardNumber.Text.Trim()
        Dim cvv As String = txtCVV.Text.Trim()

        ' Basic validations
        If cardType = "" OrElse cardNumber = "" OrElse cvv = "" Then
            MessageBox.Show("Please fill in all fields and select a card type.")
            Return
        End If

        If cardNumber.Length < 13 OrElse cardNumber.Length > 19 OrElse Not IsNumeric(cardNumber) Then
            MessageBox.Show("Invalid card number. It should be between 13 to 19 digits.")
            Return
        End If

        If cvv.Length <> 3 OrElse Not IsNumeric(cvv) Then
            MessageBox.Show("Invalid CVV. It should be a 3-digit number.")
            Return
        End If

        ' Save card payment
        SaveCardPayment(cardType, cardNumber)
    End Sub

    Private Sub SaveCardPayment(cardType As String, cardNumber As String)
        Try
            Using conn As New SqlConnection(connectionString)
                ' Map card type string to integer
                Dim cardTypeId As Integer = MapCardTypeToId(cardType)

                Dim query As String = "
                    INSERT INTO card
                    (transaction_id, Vehicle_number, amount, paymentmethod, card_type, card_last4) 
                    VALUES (@txn, @veh, @amt, @method, @ctype, @last4)"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@txn", If(TransactionID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@veh", If(VehicleNo, DBNull.Value))
                    cmd.Parameters.AddWithValue("@amt", Amount)
                    cmd.Parameters.AddWithValue("@method", "Card")
                    cmd.Parameters.AddWithValue("@ctype", cardTypeId) ' Use mapped integer
                    cmd.Parameters.AddWithValue("@last4", Integer.Parse(cardNumber.Substring(cardNumber.Length - 4)))

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Payment Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Clear fields
            txtCardNumber.Clear()
            txtCVV.Clear()
            rdoCredit.Checked = False
            rdoDebit.Checked = False

        Catch ex As Exception
            ' Log error for detailed info
            MessageBox.Show("Error saving payment: " & ex.ToString(), "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function MapCardTypeToId(cardType As String) As Integer
        ' Map string card type to integer ID
        Select Case cardType?.ToLower()
            Case "debit card"
                Return 1
            Case "credit card"
                Return 2
            Case Else
                Throw New ArgumentException("Invalid card type.")
        End Select
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class