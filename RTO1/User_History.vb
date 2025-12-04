Imports Microsoft.Data.SqlClient

Public Class User_History
    Private connectionString As String = "Data Source=DESKTOP-JGO4TON\SQLEXPRESS;Initial Catalog=ProjectDB;Integrated Security=True;TrustServerCertificate=True"

    Private Sub LoadTotalUserTransactions()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "
SELECT 
    vehicleno AS VehicleNumber,
    Paymethod AS Method,
    OwnerName AS CustomerName,
    total_amount AS Amount,
    TaxMode AS Tax,
    NULL AS New_Number,
    NULL AS HSRP,
    NULL AS CenterAdress,
    NULL AS StationName,
    NULL AS Hours
FROM borderTax

UNION ALL

SELECT 
    NULL AS VehicleNumber,
    Paymethod AS Method, 
    OwnerName AS CustomerName,
    total_amount AS Amount,
    NULL AS Tax,
    new_dl_number AS New_Number,
    NULL AS HSRP,
    NULL AS CenterAdress,
    NULL AS StationName,
    NULL AS Hours
FROM DL_Renewal

UNION ALL

SELECT
    vehicleno AS VehicleNumber,
    Paymethod AS Method,
    ownername AS CustomerName,
    total_amount AS Amount,
    NULL AS Tax,
    NULL AS New_Number,
    hsrp_order_type AS HSRP,
    center_address AS CenterAdress,
    NULL AS StationName,
    NULL AS Hours
FROM HSRP

UNION ALL

SELECT
    vehicleno AS VehicleNumber,
    Paymethod AS Method,
    ownername AS CustomerName,
    total_amount AS Amount,
    NULL AS Tax,
    NULL AS New_Number,
    NULL AS HSRP,
    NULL AS CenterAdress,
    StationName AS StationName,
    TotalHours AS Hours
FROM EVCharging

UNION ALL

SELECT
    vehicleno AS VehicleNumber,
    Paymethod AS Method,
    ownername AS CustomerName,
    total_amount AS Amount,
    NULL AS Tax,
    New_Policy_Number AS New_Number,
    NULL AS HSRP,
    NULL AS CenterAdress,
    NULL AS StationName,
    NULL AS Hours
FROM InsuranceDetails

UNION ALL

SELECT
    vehicleno AS VehicleNumber,
    Paymethod AS Method,
    ownername AS CustomerName,
    total_amount AS Amount,
    Permit_Mode AS TAX,
    permit_number AS New_Number,
    NULL AS HSRP,
    NULL AS CenterAdress,
    NULL AS StationName,
    NULL AS Hours
FROM PermitDetails

UNION ALL

SELECT
    vehicleno AS VehicleNumber,
    Paymethod AS Method,
    ownername AS CustomerName,
    total_amount AS Amount,
    NULL AS TAX,
    NULL AS New_Number,
    NULL AS HSRP,
    NULL AS CenterAdress,
    NULL AS StationName,
    NULL AS Hours
FROM FastagRecharge

UNION ALL

SELECT
    vehicleno AS VehicleNumber,
    Paymethod AS Method,
    NULL AS CustomerName,
    NULL AS Amount,
    NULL AS TAX,
    fitnesscertificatenumber AS New_Number,
    NULL AS HSRP,
    NULL AS CenterAdress,
    NULL AS StationName,
    NULL AS Hours
FROM FitnessRenewal

UNION ALL

SELECT
    vehicleno AS VehicleNumber,
    Paymethod AS Method,
    ownername AS CustomerName,
    total_amount AS Amount,
    NULL AS TAX,
    ChallanNumber AS New_Number,
    NULL AS HSRP,
    NULL AS CenterAdress,
    NULL AS StationName,
    NULL AS Hours
FROM Challan


"
                Using cmd As New SqlCommand(query, conn)
                    Using adapter As New SqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        If dt.Rows.Count > 0 Then
                            TotalTransactionsDataGridView.DataSource = dt
                        Else
                            MessageBox.Show("No transaction data found!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading total transactions: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub User_Total_Transactions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTotalUserTransactions()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadTotalUserTransactions()
    End Sub
End Class
