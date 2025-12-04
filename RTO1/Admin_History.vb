Imports Microsoft.Data.SqlClient

Public Class Admin_History
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS;Initial Catalog=ProjectDB;Integrated Security=True;TrustServerCertificate=True"

    Private Sub LoadPaymentHistory()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Dim query As String = "
                    SELECT 
                        Transaction_id AS TransactionID, 
                        Vehicle_number AS VehicleNumber, 
                        Paymentmethod AS PaymentMethod, 
                        Amount AS Amount, 
                        appname AS AppName, 
                        NULL AS PreferredBank, 
                        NULL AS CardType
                    FROM UPI

                    UNION ALL

                    SELECT 
                        Transaction_id AS TransactionID, 
                        Vehicle_number AS VehicleNumber, 
                        PaymentMethod AS PaymentMethod, 
                        Amount AS Amount, 
                        NULL AS AppName, 
                        NULL AS PreferredBank, 
                        card_type AS CardType
                    FROM Card

                    UNION ALL

                    SELECT 
                        Transaction_id AS TransactionID, 
                        Vehicle_number AS VehicleNumber, 
                        method AS PaymentMethod, 
                        Amount AS Amount, 
                        NULL AS AppName, 
                        preferred_bank AS PreferredBank, 
                        NULL AS CardType
                    FROM Banking

                    UNION ALL

                    SELECT 
                        Transaction_id AS TransactionID, 
                        Vehicle_number AS VehicleNumber, 
                        Payment_method AS PaymentMethod, 
                        Amount AS Amount, 
                        NULL AS AppName, 
                        NULL AS PreferredBank, 
                        NULL AS CardType
                    FROM payment_transactions
                "

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        If dt.Rows.Count > 0 Then
                            PaymentDetailsDataGridView.DataSource = dt
                        Else
                            MessageBox.Show("No payment history found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading payment history: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Admin_History_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPaymentHistory()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadPaymentHistory()
    End Sub
End Class