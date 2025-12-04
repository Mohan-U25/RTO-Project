Imports Microsoft.Data.SqlClient

Public Class Total_HSRP
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load HSRP Data into DataGridView
    Private Sub LoadHSRPData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Query to get HSRP records
                Dim query As String = "SELECT vehicleno, chassis_number, ownername, phone_number, hsrp_type, hsrp_order_type, appointment_date, center_address, total_Amount
                                       FROM HSRP"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No HSRP data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading HSRP data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Call this method when form loads
    Private Sub Total_User_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadHSRPData() ' Load HSRP data when form opens
    End Sub

    ' ✅ Optional: Add a button to refresh DataGridView
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadHSRPData() ' Reload HSRP data on button click
    End Sub
End Class
