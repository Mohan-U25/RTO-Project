Imports Microsoft.Data.SqlClient


Public Class Payment_Method
    Public Property TransactionNumber As String
    Public Property RegistrationNumber As String
    Public Property TotalAmount As Decimal

    Private Sub Card_Click(sender As Object, e As EventArgs) Handles Card.Click
        ' Clear existing controls in the Payment_Detail panel
        While Payment_Detail.Controls.Count > 0
            Payment_Detail.Controls(0).Dispose()
        End While

        ' Use the textboxes for values
        Dim transactionId As String = txtTransactionNumber.Text.Trim()
        Dim regNo As String = txtRegistrationNumber.Text.Trim()
        Dim total As Decimal
        Decimal.TryParse(txtTotalAmount.Text.Trim(), total)  ' Convert the amount to Decimal safely

        ' Ensure values are valid before proceeding
        If String.IsNullOrEmpty(transactionId) OrElse String.IsNullOrEmpty(regNo) OrElse total <= 0 Then
            MessageBox.Show("Please provide valid transaction details.")
            Return
        End If

        ' Create an instance of Card_Dash and pass values to the properties
        Dim nf As New Card_Dash() With {
        .TopMost = False,
        .AutoSize = False,
        .TopLevel = False,
        .Dock = DockStyle.Fill,
        .TransactionID = transactionId,
        .VehicleNo = regNo,
        .Amount = total
    }

        ' Add the Card_Dash form to the Payment_Detail panel
        Payment_Detail.Controls.Add(nf)
        nf.Show()
    End Sub




    Private Sub Upi_Click(sender As Object, e As EventArgs) Handles UPI.Click
        ' Clear existing controls in the Payment_Detail panel
        While Payment_Detail.Controls.Count > 0
            Payment_Detail.Controls(0).Dispose()
        End While

        ' Use the textboxes for values
        Dim transactionId As String = txtTransactionNumber.Text.Trim()
        Dim regNo As String = txtRegistrationNumber.Text.Trim()
        Dim total As Decimal
        Decimal.TryParse(txtTotalAmount.Text.Trim(), total) ' Convert the amount to Decimal safely

        ' Ensure values are valid before proceeding
        If String.IsNullOrEmpty(transactionId) OrElse String.IsNullOrEmpty(regNo) OrElse total <= 0 Then
            MessageBox.Show("Please provide valid transaction details.")
            Return
        End If

        ' Create an instance of Upi_Dash and pass values to the properties
        Dim nf As New UPI_Dash() With {
        .TopMost = False,
        .AutoSize = False,
        .TopLevel = False,
        .Dock = DockStyle.Fill,
        .TransactionID = transactionId,
        .VehicleNo = regNo,
        .Amount = total
    }

        ' Add the Upi_Dash form to the Payment_Detail panel
        Payment_Detail.Controls.Add(nf)
        nf.Show()
    End Sub


    Private Sub Net_Banking_Click(sender As Object, e As EventArgs) Handles Net_Banking.Click
        ' Clear existing controls in the Payment_Detail panel
        While Payment_Detail.Controls.Count > 0
            Payment_Detail.Controls(0).Dispose()
        End While

        ' Use the textboxes for values
        Dim transactionId As String = txtTransactionNumber.Text.Trim()
        Dim regNo As String = txtRegistrationNumber.Text.Trim()
        Dim total As Decimal
        Decimal.TryParse(txtTotalAmount.Text.Trim(), total) ' Convert the amount to Decimal safely

        ' Ensure values are valid before proceeding
        If String.IsNullOrEmpty(transactionId) OrElse String.IsNullOrEmpty(regNo) OrElse total <= 0 Then
            MessageBox.Show("Please provide valid transaction details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Create an instance of BankingDash and pass values to the properties
        Dim nf As New banking_dash() With {
            .TopMost = False,
            .AutoSize = False,
            .TopLevel = False,
            .Dock = DockStyle.Fill,
            .transactionId = transactionId,
            .VehicleNo = regNo,
            .Amount = total
        }

        ' Add the BankingDash form to the Payment_Detail panel
        Payment_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub Scan_And_Pay_Click(sender As Object, e As EventArgs) Handles Scan_And_Pay.Click
        ' Clear existing controls in the Payment_Detail panel
        While Payment_Detail.Controls.Count > 0
            Payment_Detail.Controls(0).Dispose()
        End While

        ' Retrieve data from form inputs
        Dim transactionId As String = txtTransactionNumber.Text.Trim() ' TransactionID from form
        Dim regNo As String = txtRegistrationNumber.Text.Trim() ' VehicleNo from form
        Dim total As Decimal
        Decimal.TryParse(txtTotalAmount.Text.Trim(), total) ' Amount from form (safe parsing)

        ' Ensure values are valid before proceeding
        If String.IsNullOrEmpty(transactionId) OrElse String.IsNullOrEmpty(regNo) OrElse total <= 0 Then
            MessageBox.Show("Please provide valid transaction details in the form.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Create an instance of Scan_Dash or relevant form and pass values to properties
        Dim nf As New scan_Dash() With {
        .TopMost = False,
        .AutoSize = False,
        .TopLevel = False,
        .Dock = DockStyle.Fill,
        .TransactionID = transactionId,
        .VehicleNo = regNo,
        .Amount = total
    }

        ' Add the Scan_Dash form to the Payment_Detail panel
        Payment_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub Payment_Method_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtTransactionNumber.Text = transactionNumber
        txtTotalAmount.Text = TotalAmount
        txtRegistrationNumber.Text = RegistrationNumber
    End Sub
End Class