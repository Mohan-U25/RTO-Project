Public Class Admin_Home

    Dim i As Integer = 0
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        i = i + 1
        If (i = 6) Then
            i = 1
        End If
        Images_Pic.Image = Image.FromFile("D:\Home\" & i.ToString() & ".png")
    End Sub

    Public Sub UpdateCounts(userCount As Integer, vehicleCount As Integer)
        lblUserCount.Text = userCount.ToString()
        lblVehicleCount.Text = vehicleCount.ToString()
    End Sub

    Private Sub Admin_Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Total_User_Dash.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Total_Vehicle_Dash.Show()
    End Sub
End Class