Imports System.Data.SqlTypes
Imports Microsoft.Data.SqlClient

Public Class User_notification
    ' Properties for the currently displayed challan
    Public Property challan_number As String
    Public Property vehicle_no As String
    Public Property owner_name As String
    Public Property date_time_of_violation As String
    Public Property location_of_violation As String
    Public Property total_amount As Decimal
    Public Property violation_type As String
    Public Property vehicletype As String

    ' Database connection string
    Private ReadOnly connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS;Initial Catalog=ProjectDB;Integrated Security=True;TrustServerCertificate=True"

    ' List to store all challans for the logged-in user
    Private challanList As New List(Of DataRow)
    Private currentIndex As Integer = 0 ' Track the currently displayed challan

    ' Load challan details when the form loads
    Private Sub User_Challan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Fetch all challans for the user
        FetchUserChallans()

        ' Display the first challan, if available
        If challanList.Count > 0 Then
            DisplayChallanDetails(challanList(currentIndex))
        Else
            MessageBox.Show("No challans found for the user.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Fetch all challans for the logged-in user
    Private Sub FetchUserChallans()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT * FROM Challan WHERE Vehicleno IN (SELECT registration_number FROM Vehicle_details WHERE Username = @LoggedInUsername)"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@LoggedInUsername", Vehicle_Dash.LoggedInUsername) ' Assuming Vehicle_Dash holds the logged-in username
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        challanList = dt.AsEnumerable().ToList() ' Store the records in challanList
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching challan details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Display the challan details on the form
    Private Sub DisplayChallanDetails(challan As DataRow)
        challan_number = challan("ChallanNumber").ToString()
        vehicle_no = challan("Vehicleno").ToString()
        owner_name = challan("Ownername").ToString()
        date_time_of_violation = challan("DateTimeOfViolation").ToString()
        location_of_violation = challan("LocationOfViolation").ToString()
        total_amount = Convert.ToDecimal(challan("total_amount"))
        violation_type = challan("ViolationType").ToString()
        vehicletype = challan("vehicletype").ToString()

        ' Update the UI labels
        lblChallanNumber.Text = challan_number
        lblVehicleNumber.Text = vehicle_no
        lblOwnerName.Text = owner_name
        lblDateTime.Text = date_time_of_violation
        lblLocation.Text = location_of_violation
        lblFineAmount.Text = total_amount.ToString("C") ' Format as currency
        lblViolationType.Text = violation_type
        txtvehicletype.Text = vehicletype
    End Sub

    ' Handle the "Next" button click to show the next challan
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If challanList.Count > 0 Then
            ' Move to the next challan
            currentIndex += 1
            If currentIndex >= challanList.Count Then
                currentIndex = 0 ' Loop back to the first challan
            End If

            ' Display the new challan details
            DisplayChallanDetails(challanList(currentIndex))
        Else
            MessageBox.Show("No challans available to display.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Handle the "Previous" button click to show the previous challan
    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        If challanList.Count > 0 Then
            ' Move to the previous challan
            currentIndex -= 1
            If currentIndex < 0 Then
                currentIndex = challanList.Count - 1 ' Loop back to the last challan
            End If

            ' Display the new challan details
            DisplayChallanDetails(challanList(currentIndex))
        Else
            MessageBox.Show("No challans available to display.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class