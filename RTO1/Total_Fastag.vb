Imports Microsoft.Data.SqlClient

Public Class Total_Fastag
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load Fastag Data into DataGridView
    Private Sub LoadFastagData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Query to get Fastag records
                Dim query As String = "SELECT vehicleno, ChassisNumber, FastagNumber, IssuingBank, TagStatus, ownername, PhoneNumber, RechargeType, total_amount
                                       FROM FastagRecharge"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No Fastag data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading Fastag data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Call this method when form loads
    Private Sub Total_Fastag_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFastagData() ' Load Fastag data when form opens
    End Sub

    ' ✅ Optional: Add a button to refresh DataGridView
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadFastagData() ' Reload Fastag data on button click
    End Sub
End Class
