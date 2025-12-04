Imports Microsoft.Data.SqlClient

Public Class Total_User_Dash
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    ' ✅ Function to Load Data into DataGridView
    Private Sub LoadUserData()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' ✅ Corrected Query: Remove duplicate column & ensure correct table references
                Dim query As String = "SELECT p.FullName, u.PhoneNumber, u.Gmail, p.DOB, p.Address, p.ZipCode " &
                                      "FROM Users u " &
                                      "INNER JOIN Profile p ON u.Username = p.Username"

                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        ' ✅ Bind DataTable to DataGridView
                        If dt.Rows.Count > 0 Then
                            DataGridView1.DataSource = dt
                        Else
                            MessageBox.Show("No user data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Call this method when form loads
    Private Sub Total_User_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUserData() ' Load data when form opens
    End Sub

    ' ✅ Optional: Add a button to refresh DataGridView
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadUserData() ' Reload data on button click
    End Sub
End Class
