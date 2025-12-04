Imports Microsoft.Data.SqlClient

Public Class Admin_Notification
    Private ReadOnly ConnectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"
    Private ReadOnly ViolationFineDictionary As New Dictionary(Of String, Decimal) From {
        {"Speeding", 500},
        {"Parking Violation", 300},
        {"Red Light Violation", 1000},
        {"Overloading", 2000},
        {"Drunk Driving", 5000},
        {"No Seat Belt", 200},
        {"Using Mobile Phone While Driving", 500},
        {"Improper Lane Usage", 400},
        {"No Helmet (Two-Wheeler)", 600},
        {"Expired Registration", 1000},
        {"No Insurance", 1500},
        {"Overweight Vehicle", 2500},
        {"Disobeying Traffic Signs", 300},
        {"Driving Without License", 5000},
        {"Emissions Violation", 800}
    }

    Private Sub Admin_Notification_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Populate ComboBox with Vehicle Numbers
            Using connection As New SqlConnection(ConnectionString)
                Dim query As String = "SELECT registration_number FROM Vehicle_details"
                Dim command As New SqlCommand(query, connection)
                Dim adapter As New SqlDataAdapter(command)
                Dim table As New DataTable()

                connection.Open()
                adapter.Fill(table)
                connection.Close()

                For Each row As DataRow In table.Rows
                    ComboBoxVehicleNumber.Items.Add(row("registration_number").ToString())
                Next
            End Using

            ' Populate Violation Types
            ComboBoxViolationType.Items.AddRange(ViolationFineDictionary.Keys.ToArray())

            ' Generate random Challan Number
            GenerateRandomChallanNumber()

        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    Private Sub GenerateRandomChallanNumber()
        Dim challanNumber As String = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper()
        TextBoxChallanNumber.Text = challanNumber
    End Sub

    Private Sub ComboBoxVehicleNumber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxVehicleNumber.SelectedIndexChanged
        Try
            ' Display Owner Name based on selected Vehicle Number
            Using connection As New SqlConnection(ConnectionString)
                Dim query As String = "SELECT username FROM Vehicle_details WHERE registration_number = @VehicleNumber"
                Dim command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@VehicleNumber", ComboBoxVehicleNumber.SelectedItem.ToString())

                connection.Open()
                Dim username As Object = command.ExecuteScalar()
                connection.Close()

                If username IsNot Nothing Then
                    TextBoxOwnerName.Text = username.ToString()
                Else
                    TextBoxOwnerName.Text = "Not Found"
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching owner name: " & ex.Message)
        End Try
    End Sub

    Private Sub ComboBoxViolationType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxViolationType.SelectedIndexChanged
        Dim selectedViolation As String = ComboBoxViolationType.SelectedItem?.ToString()
        If Not String.IsNullOrEmpty(selectedViolation) AndAlso ViolationFineDictionary.ContainsKey(selectedViolation) Then
            TextBoxFineAmount.Text = ViolationFineDictionary(selectedViolation).ToString()
        Else
            TextBoxFineAmount.Text = "0" ' Default fine if violation type is not found
        End If
    End Sub

    Private Sub ButtonSave_Click(sender As Object, e As EventArgs) Handles ButtonSave.Click
        Try
            ' Validate inputs
            If ComboBoxVehicleNumber.SelectedItem Is Nothing Then
                MessageBox.Show("Please select a vehicle number.")
                Exit Sub
            End If
            If ComboBoxViolationType.SelectedItem Is Nothing Then
                MessageBox.Show("Please select a violation type.")
                Exit Sub
            End If
            If String.IsNullOrWhiteSpace(TextBoxLocation.Text) Then
                MessageBox.Show("Please enter the location of violation.")
                Exit Sub
            End If

            ' Save Challan and send notification
            Using connection As New SqlConnection(ConnectionString)
                Dim query As String = "INSERT INTO Challan (ChallanNumber, Vehicleno, Ownername, DateTimeOfViolation, LocationOfViolation, total_amount, ViolationType,VehicleType, Paymethod) VALUES (@ChallanNumber, @VehicleNumber, @OwnerName, @DateTimeOfViolation, @LocationOfViolation, @FineAmount, @ViolationType,@vehicletype, @pay)"
                Dim command As New SqlCommand(query, connection)

                command.Parameters.AddWithValue("@ChallanNumber", TextBoxChallanNumber.Text)
                command.Parameters.AddWithValue("@VehicleNumber", ComboBoxVehicleNumber.SelectedItem.ToString())
                command.Parameters.AddWithValue("@OwnerName", TextBoxOwnerName.Text)
                command.Parameters.AddWithValue("@DateTimeOfViolation", DateTimePickerViolation.Value)
                command.Parameters.AddWithValue("@LocationOfViolation", TextBoxLocation.Text)
                command.Parameters.AddWithValue("@FineAmount", Convert.ToDecimal(TextBoxFineAmount.Text))
                command.Parameters.AddWithValue("@ViolationType", ComboBoxViolationType.SelectedItem.ToString())
                command.Parameters.AddWithValue("@vehicletype", Combovehicletype.SelectedItem.ToString())
                command.Parameters.AddWithValue("@pay", "Challan")

                connection.Open()
                command.ExecuteNonQuery()
                connection.Close()

                MessageBox.Show("Challan saved successfully and notification sent!")
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving challan: " & ex.Message)
        End Try
    End Sub
End Class