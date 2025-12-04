Imports Microsoft.Data.SqlClient

Public Class Total_EV_Charging
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load EV Charging Data into DataGridView
    Private Sub LoadEVChargingData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Query to get EV Charging records
                Dim query As String = "SELECT vehicleno, StationName, ChassisNumber, ownername, PhoneNumber, ChargerType, TotalHours, PricingPerKWh, Total_Amount
                                       FROM EVCharging"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No EV Charging data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading EV Charging data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Call this method when form loads
    Private Sub Total_EVCharging_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadEVChargingData() ' Load EV Charging data when form opens
    End Sub

    ' ✅ Optional: Add a button to refresh DataGridView
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadEVChargingData() ' Reload EV Charging data on button click
    End Sub
End Class
