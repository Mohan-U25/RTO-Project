Imports Microsoft.Data.SqlClient

Public Class banking_dash

    ' Properties to be set from the parent form
    Public Property TransactionID As String
    Public Property VehicleNo As String
    Public Property Amount As Decimal

    Private Sub banking_dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' List of banks directly added to the combo box
        Dim banks As String() = {
            "State Bank of India (SBI)",
            "Canara Bank",
            "Union Bank of India",
            "Bank of Baroda",
            "Indian Bank",
            "Indian Overseas Bank",
            "Punjab National Bank (PNB)",
            "Karnataka Bank",
            "ICICI Bank",
            "HDFC Bank",
            "Axis Bank",
            "IndusInd Bank",
            "Yes Bank",
            "Kotak Mahindra Bank",
            "IDFC FIRST Bank",
            "Karur Vysya Bank",
            "City Union Bank"
        }

        cmbPreferredBank.Items.AddRange(banks)
    End Sub

    ' Pay Now Button
    Private Sub btnPayNow_Click(sender As Object, e As EventArgs) Handles btnPayNow.Click
        Dim bank As String = cmbPreferredBank.SelectedItem?.ToString()
        Dim userID As String = txtUserID.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        ' Validate required fields
        If String.IsNullOrWhiteSpace(bank) OrElse String.IsNullOrWhiteSpace(userID) OrElse String.IsNullOrWhiteSpace(password) Then
            MessageBox.Show("Please fill in all fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Confirm payment
        If MessageBox.Show($"Confirm payment of ₹{Amount} via {bank}?", "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        ' Save payment
        SaveNetBankingPayment(bank, userID, password)
    End Sub

    ' Cancel Button
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' Reset form fields
        ClearNetBankingForm()
    End Sub

    ' Save payment to banking table
    Private Sub SaveNetBankingPayment(bank As String, userID As String, password As String)
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True")
                Dim query As String = "
                    INSERT INTO banking (transaction_id, vehicle_number, method, preferred_bank, user_id, password, amount)
                    VALUES (@transaction_id, @vehicle_no, @method, @preferred_bank, @user_id, @password, @amount)"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@transaction_id", TransactionID)
                    cmd.Parameters.AddWithValue("@vehicle_no", VehicleNo)
                    cmd.Parameters.AddWithValue("@method", "Net Banking")
                    cmd.Parameters.AddWithValue("@preferred_bank", bank)
                    cmd.Parameters.AddWithValue("@user_id", userID)
                    cmd.Parameters.AddWithValue("@password", password) ' ⚠️ For demo purposes only
                    cmd.Parameters.AddWithValue("@amount", Amount)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Payment successful!" & vbCrLf &
                            "Bank: " & bank & vbCrLf &
                            "Txn ID: " & TransactionID & vbCrLf &
                            "Amount: ₹" & Amount.ToString("F2"),
                            "Payment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ClearNetBankingForm()

        Catch ex As Exception
            MessageBox.Show("Payment failed. " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Clear input fields
    Private Sub ClearNetBankingForm()
        cmbPreferredBank.SelectedIndex = -1
        txtUserID.Clear()
        txtPassword.Clear()
    End Sub

End Class