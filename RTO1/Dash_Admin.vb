Imports Microsoft.Data.SqlClient


Public Class Dash_Admin
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS; Database=ProjectDB; Integrated Security=True; TrustServerCertificate=True"

    Private Sub Admin_Home_Click(sender As Object, e As EventArgs) Handles Admin_Home.Click
        ' Remove existing controls before adding new ones
        Admin_Detail.Controls.Clear()

        ' Create a new instance of Admin_Home
        Dim nf As New Admin_Home
        nf.TopLevel = False
        nf.AutoSize = False
        nf.Dock = DockStyle.Fill

        ' Add the new form to Admin_Detail panel
        Admin_Detail.Controls.Add(nf)
        nf.Show()

        ' Retrieve and update user & vehicle counts
        Dim userCount As Integer = GetRegisteredUserCount()
        Dim vehicleCount As Integer = GetRegisteredVehicleCount()
        nf.UpdateCounts(userCount, vehicleCount) ' ✅ Call the new method in Admin_Home
    End Sub

    ' Function to get total registered users
    Private Function GetRegisteredUserCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM Users"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Try
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error retrieving user count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return count
    End Function

    ' Function to get total registered vehicles
    Private Function GetRegisteredVehicleCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM vehicle_details"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Try
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error retrieving vehicle count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return count
    End Function


    Private Sub Admin_EPay_Click(sender As Object, e As EventArgs) Handles Admin_EPay.Click
        ' Clear existing controls
        Admin_Detail.Controls.Clear()

        ' Create Admin_EPay instance
        Dim nf As New Admin_EPay
        nf.TopLevel = False
        nf.AutoSize = False
        nf.Dock = DockStyle.Fill
        Admin_Detail.Controls.Add(nf)

        ' Retrieve counts
        Dim hsrpCount As Integer = GetHSRPCount()
        Dim insuranceCount As Integer = GetInsuranceCount() ' ✅ Use same case in both declaration and usage
        Dim FastagRechargeCount As Integer = GetFastagRechargeCount()
        Dim PermitCount As Integer = GetPermitCount()
        Dim BorderTaxCount As Integer = GetBorderTaxCount()
        Dim FitnessCertificateCount As Integer = GetFitnessCertificateCount()
        Dim LicenseRenewalCount As Integer = GetLicenseRenewalCount()
        Dim EVChargingCount As Integer = GetEVChargingCount()
        Dim Challancount As Integer = GetChallancount()

        ' Update the Admin_EPay UI with counts
        nf.UpdateCount(hsrpCount, insuranceCount, FastagRechargeCount, PermitCount, BorderTaxCount, FitnessCertificateCount, LicenseRenewalCount, EVChargingCount, Challancount)

        nf.Show()
    End Sub

    ' ✅ Get total HSRP registered entries
    Private Function GetHSRPCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM HSRP"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Try
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error retrieving HSRP count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return count
    End Function

    ' ✅ Get total Insurance registered entries
    Private Function GetInsuranceCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM InsuranceDetails"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Try
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error retrieving Insurance count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return count
    End Function

    Private Function GetFastagRechargeCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM FastagRecharge"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Try
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error retrieving Fastag recharge count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return count
    End Function

    Private Function GetPermitCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM PermitDetails"

        Try
            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving permit count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return count
    End Function


    Private Function GetBorderTaxCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM BorderTax"

        Try
            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving permit count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return count
    End Function

    Private Function GetFitnessCertificateCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM FitnessRenewal"

        Try
            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving permit count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return count
    End Function

    Private Function GetLicenseRenewalCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM DL_Renewal"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Try
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error retrieving License Renewal count: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return count
    End Function

    Private Function GetEVChargingCount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM EVCharging"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Try
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error retrieving EV charging count:" & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return count
    End Function

    Private Function GetChallancount() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM Challan"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Try
                    conn.Open()
                    count = Convert.ToInt32(cmd.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error retrieving EV charging count:" & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return count
    End Function

    Private Sub Admin_About_Click(sender As Object, e As EventArgs) Handles Admin_About.Click
        While Admin_Detail.Controls.Count > 0
            Admin_Detail.Controls(0).Dispose()
        End While
        Dim nf As New User_About With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        Admin_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub But_Notification_Click(sender As Object, e As EventArgs) Handles But_Notification.Click
        While Admin_Detail.Controls.Count > 0
            Admin_Detail.Controls(0).Dispose()
        End While
        Dim nf As New Admin_Notification With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        Admin_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub But_History_Click(sender As Object, e As EventArgs) Handles But_History.Click
        ' Remove all existing controls from the Admin_Detail panel
        While Admin_Detail.Controls.Count > 0
            Admin_Detail.Controls(0).Dispose()
        End While

        ' Create a new instance of the admin_History form
        Dim nf As New admin_History With {
        .TopMost = False,
        .AutoSize = False,
        .TopLevel = False,  ' Indicates that it's a child form
        .Dock = DockStyle.Fill ' Fills the panel
    }

        ' Add the form to the Admin_Detail panel
        Admin_Detail.Controls.Add(nf)

        ' Show the form
        nf.Show()
    End Sub
End Class