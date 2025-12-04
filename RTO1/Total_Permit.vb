Imports Microsoft.Data.SqlClient

Public Class Total_Permit
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load Permit Data into DataGridView
    Private Sub LoadPermitData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Query to get Permit records
                Dim query As String = "SELECT vehicleno, Reg_Date, Chassis_No, Engine_No,make, model, ownername, Phone_Number, Permit_Mode, Permit_Date, Total_Amount 
                                       FROM PermitDetails"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No Permit data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading Permit data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Call this method when form loads
    Private Sub Total_Permit_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPermitData() ' Load Permit data when form opens
    End Sub

    ' ✅ Optional: Add a button to refresh DataGridView
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadPermitData() ' Reload permit data on button click
    End Sub
End Class
