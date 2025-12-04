Imports Microsoft.Data.SqlClient

Public Class Total_Vehicle_Dash
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load Data into DataGridView
    Private Sub LoadVehicleData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ SQL Query to fetch required columns
                Dim query As String = "SELECT username, registration_number, registration_date, chassis_number, make, model, vehicle_class, seating_capacity FROM vehicle_details"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No vehicle data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Call this method when form loads
    Private Sub Vehicle_Details_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadVehicleData() ' Load data when form opens
    End Sub

    ' ✅ Optional: Add a button to refresh DataGridView
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadVehicleData() ' Reload data on button click
    End Sub
End Class
