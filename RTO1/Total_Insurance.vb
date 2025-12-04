Imports Microsoft.Data.SqlClient

Public Class Total_Insurance
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load Insurance Data into DataGridView
    Private Sub LoadInsuranceData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Dim query As String = "
                    SELECT vehicleno,ownername, phone_number, state, address, postal_code, vehicle_class, make, model, new_insurance_provider, policy_months, new_policy_number,Total_Amount
                    FROM InsuranceDetails"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No Insurance data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading Insurance data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Load Insurance data when form opens
    Private Sub Total_Insurance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadInsuranceData()
    End Sub

    ' ✅ Optional Refresh Button
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadInsuranceData()
    End Sub
End Class