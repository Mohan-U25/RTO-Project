Imports Microsoft.Data.SqlClient

Public Class Total_Fitness
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load Fitness Renewal Data into DataGridView
    Private Sub LoadFitnessData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Query to get Fitness Renewal records
                Dim query As String = "
                    SELECT  vehicleno,ChassisNumber, Make, Modal,  InsurancePolicyNo, InsuranceName,FitnessStatus, InspectionCenterName, EmissionTestResult, OdometerReadingKM, fitnesscertificatenumber
                    FROM FitnessRenewal"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No Fitness Certificate data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading Fitness data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Load Fitness Data when form loads
    Private Sub Total_Fitness_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFitnessData()
    End Sub

    ' ✅ Refresh button to reload Fitness data
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadFitnessData()
    End Sub
End Class
