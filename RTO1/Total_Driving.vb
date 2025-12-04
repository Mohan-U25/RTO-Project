Imports Microsoft.Data.SqlClient

Public Class Total_Driving
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load License Data into DataGridView
    Private Sub LoadLicenseData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Query to get License Renewal records
                Dim query As String = "SELECT OwnerName, old_license_id, dob, address, phone, state, pincode, blood_group, rto, vehicle_class,
                                              appointment_date, total_amount, new_dl_number
                                       FROM DL_Renewal"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No Driving License Renewal data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading license data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Call this method when form loads
    Private Sub Total_License_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLicenseData() ' Load DL data when form opens
    End Sub

    ' ✅ Optional: Add a button to refresh DataGridView
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadLicenseData() ' Reload DL data on button click
    End Sub
End Class
