Imports Microsoft.Data.SqlClient

Public Class Fastag_Dash
    Dim connStr As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS;Initial Catalog=ProjectDB;Integrated Security=True;TrustServerCertificate=True"
    Dim conn As New SqlConnection(connStr)
    Dim cmd As SqlCommand

    Private Sub btnGetDetails_Click(sender As Object, e As EventArgs) Handles btnGetDetails.Click
        If txtRegNumber.Text = "" Then
            MessageBox.Show("Please enter registration number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "SELECT v.chassis_number, P.fullname, U.PhoneNumber, v.fastag_issuing_bank, v.fastag_number
                                   FROM vehicle_details v
                                   JOIN users u ON v.username = u.username
                                   JOIN profile p ON v.username = p.username
                                   WHERE v.registration_number = @regNo"
            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@regNo", txtRegNumber.Text)

            Dim reader As SqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                txtChassis.Text = reader("chassis_number").ToString()
                txtUserName.Text = reader("fullname").ToString()
                txtPhone.Text = reader("PhoneNumber").ToString()
                txtBank.Text = reader("fastag_issuing_bank").ToString()
                txtFastag.Text = reader("fastag_number").ToString()
            Else
                MessageBox.Show("No record found!")
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub radioSecurity_CheckedChanged(sender As Object, e As EventArgs) Handles radioSecurity.CheckedChanged
        If radioSecurity.Checked Then
            txtTotal.Text = "200.00"
            txtTotal.ReadOnly = True
        End If
    End Sub

    Private Sub radioAmount_CheckedChanged(sender As Object, e As EventArgs) Handles radioAmount.CheckedChanged
        If radioAmount.Checked Then
            txtTotal.Text = ""
            txtTotal.ReadOnly = False
        End If
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        If txtRegNumber.Text = "" OrElse txtTotal.Text = "" Then
            MessageBox.Show("Please fill all required fields!", "Error")
            Return
        End If

        Dim rechargeType As String = If(radioSecurity.Checked, "Security_Deposit", "Amount")
        Dim transId As String = "TR" & New Random().Next(100000, 999999).ToString()

        Try
            conn.Open()
            Dim query As String = "INSERT INTO FastagRecharge 
                ( vehicleno, ChassisNumber, FastagNumber, IssuingBank, TagStatus, ownername, PhoneNumber, RechargeType, total_amount,Paymethod)
                VALUES ( @reg, @chassis, @fastag, @bank, @status, @name, @phone, @type, @total, @pay)"

            cmd = New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@reg", txtRegNumber.Text)
            cmd.Parameters.AddWithValue("@chassis", txtChassis.Text)
            cmd.Parameters.AddWithValue("@fastag", txtFastag.Text)
            cmd.Parameters.AddWithValue("@bank", txtBank.Text)
            cmd.Parameters.AddWithValue("@status", cmbTagStatus.SelectedItem?.ToString())
            cmd.Parameters.AddWithValue("@name", txtUserName.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
            cmd.Parameters.AddWithValue("@type", rechargeType)
            cmd.Parameters.AddWithValue("@total", Decimal.Parse(txtTotal.Text))
            cmd.Parameters.AddWithValue("@pay", "Fastag")

            cmd.ExecuteNonQuery()

            conn.Close()

            ' Open payment form AFTER saving
            Dim payForm As New Payment_Method() With {
                .TransactionNumber = transId,
                .RegistrationNumber = txtRegNumber.Text,
                .TotalAmount = Decimal.Parse(txtTotal.Text)
            }
            payForm.ShowDialog()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox Then
                CType(ctrl, TextBox).Clear()
            End If
        Next
        radioAmount.Checked = False
        radioSecurity.Checked = False
        cmbTagStatus.SelectedIndex = -1
    End Sub



    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub

    Private Sub Fastag_Dash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label10.Text = "FASTag is an RFID-based toll payment system that enables automatic toll deductions from a prepaid account without stopping at toll plazas."
        Label10.Left = Me.ClientSize.Width
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label10.Left -= 6
        If Label10.Right < 0 Then
            Label10.Left = Me.ClientSize.Width
        End If
    End Sub
End Class