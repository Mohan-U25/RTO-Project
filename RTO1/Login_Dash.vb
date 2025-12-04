Public Class Login_Dash
    Private Sub Admin_Login_CheckedChanged(sender As Object, e As EventArgs) Handles Admin_Login.CheckedChanged
        While Me.Panel1.Controls.Count > 0
            Me.Panel1.Controls(0).Dispose()
        End While
        Dim nf As New Admin_Login With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        Me.Panel1.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub User_Login_CheckedChanged(sender As Object, e As EventArgs) Handles User_Login.CheckedChanged
        While Me.Panel1.Controls.Count > 0
            Me.Panel1.Controls(0).Dispose()
        End While
        Dim nf As New User_Login With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        Me.Panel1.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Me.Close()
    End Sub
End Class