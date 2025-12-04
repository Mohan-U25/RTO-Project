Public Class User_About
    Private Sub Term_Click(sender As Object, e As EventArgs) Handles Term.Click
        While About_Detail.Controls.Count > 0
            About_Detail.Controls(0).Dispose()
        End While
        Dim nf As New Term With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        About_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub Private_Policy_Click(sender As Object, e As EventArgs) Handles Private_Policy.Click
        While About_Detail.Controls.Count > 0
            About_Detail.Controls(0).Dispose()
        End While
        Dim nf As New Privacy_About With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        About_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub About_Click(sender As Object, e As EventArgs) Handles About.Click, About.Click
        While About_Detail.Controls.Count > 0
            About_Detail.Controls(0).Dispose()
        End While
        Dim nf As New About_Dash With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        About_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        While About_Detail.Controls.Count > 0
            About_Detail.Controls(0).Dispose()
        End While
        Dim nf As New Contact_About With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        About_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub Website_Click(sender As Object, e As EventArgs) Handles Website.Click
        While About_Detail.Controls.Count > 0
            About_Detail.Controls(0).Dispose()
        End While
        Dim nf As New Website_about With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        About_Detail.Controls.Add(nf)
        nf.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        While About_Detail.Controls.Count > 0
            About_Detail.Controls(0).Dispose()
        End While
        Dim nf As New Hyperlink_About With {.TopMost = False, .AutoSize = False}
        nf.TopLevel = False
        nf.Dock = DockStyle.Fill
        About_Detail.Controls.Add(nf)
        nf.Show()
    End Sub
End Class