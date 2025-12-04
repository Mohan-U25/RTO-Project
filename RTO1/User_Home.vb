Public Class User_Home
    Dim i As Integer = 0

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        i = i + 1
        If (i = 6) Then
            i = 1
        End If
        Images_Pic.Image = Image.FromFile("D:\Home\" & i.ToString() & ".png")
    End Sub

    Private Sub User_Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub
End Class