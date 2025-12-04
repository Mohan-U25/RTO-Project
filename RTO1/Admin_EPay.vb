Public Class Admin_EPay

    Public Sub UpdateCount(hsrpCount As String, insurancecount As String, FastagRechargeCount As String, permitcount As String, BorderTaxCount As String, FitnessCertificateCount As String, LicenseRenewalCount As String, EVChargingCount As String, Challancount As String)
        lblHSRP.Text = hsrpCount.ToString()
        lblinsurance.Text = insurancecount.ToString()
        lblfastag.Text = FastagRechargeCount.ToString()
        lblPermit.Text = permitcount.ToString()
        lblborder_tax.Text = BorderTaxCount.ToString()
        lblFitness.Text = FitnessCertificateCount.ToString()
        lblDL.Text = LicenseRenewalCount.ToString()
        lblEVCharing.Text = EVChargingCount.ToString()
        lblchallan.Text = Challancount.ToString()
    End Sub

    Private Sub Border_Tax_Admin_Click(sender As Object, e As EventArgs) Handles Border_Tax_Admin.Click
        Total_Border_Tax.Show()
    End Sub


    Private Sub Permit_Admin_Click(sender As Object, e As EventArgs) Handles Permit_Admin.Click
        Total_Permit.Show()
    End Sub

    Private Sub Insurance_Admin_Click(sender As Object, e As EventArgs) Handles Insurance_Admin.Click
        Total_Insurance.Show()
    End Sub

    Private Sub EV_Admin_Click(sender As Object, e As EventArgs) Handles EV_Admin.Click
        Total_EV_Charging.Show()
    End Sub

    Private Sub Driving_License_Admin_Click(sender As Object, e As EventArgs) Handles Driving_License_Admin.Click
        Total_Driving.Show()
    End Sub

    Private Sub Fitness_Admin_Click(sender As Object, e As EventArgs) Handles Fitness_Admin.Click
        Total_Fitness.Show()
    End Sub

    Private Sub Challan_Admin_Click(sender As Object, e As EventArgs) Handles Challan_Admin.Click
        Total_Challan.Show()
    End Sub

    Private Sub Fastag_Admin_Click(sender As Object, e As EventArgs) Handles Fastag_Admin.Click
        Total_Fastag.Show()
    End Sub

    Private Sub HSRP_Admin_Click(sender As Object, e As EventArgs) Handles HSRP_Admin.Click
        Total_HSRP.Show()
    End Sub
End Class