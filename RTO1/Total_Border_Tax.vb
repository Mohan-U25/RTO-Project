Imports Microsoft.Data.SqlClient

Public Class Total_Border_Tax
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load Border Tax Data into DataGridView
    Private Sub LoadBorderTaxData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Query to get Border Tax records
                Dim query As String = "SELECT VehicleNo,RegistrationDate, ChassisNo, OwnerName,  DistrictOrRTOName, CheckpostName, taxmode, taxfrom, taxupto, total_amount
                                       FROM BorderTax"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No Border Tax data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading Border Tax data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Call this method when form loads
    Private Sub Total_Border_Tax_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBorderTaxData() ' Load data on form load
    End Sub

    ' ✅ Optional: Button to refresh/reload the data
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadBorderTaxData()
    End Sub
End Class
