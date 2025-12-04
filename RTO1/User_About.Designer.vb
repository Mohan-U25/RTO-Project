<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class User_About
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Label1 = New Label()
        Panel2 = New Panel()
        Button1 = New Button()
        Website = New Button()
        Button5 = New Button()
        About = New Button()
        Private_Policy = New Button()
        Term = New Button()
        About_Detail = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.SkyBlue
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1680, 50)
        Panel1.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Engravers MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(41, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(211, 32)
        Label1.TabIndex = 0
        Label1.Text = "About Us"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Gainsboro
        Panel2.Controls.Add(Button1)
        Panel2.Controls.Add(Website)
        Panel2.Controls.Add(Button5)
        Panel2.Controls.Add(About)
        Panel2.Controls.Add(Private_Policy)
        Panel2.Controls.Add(Term)
        Panel2.Location = New Point(0, 50)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(230, 942)
        Panel2.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(0, 337)
        Button1.Name = "Button1"
        Button1.Size = New Size(227, 59)
        Button1.TabIndex = 0
        Button1.Text = "Hyperlink Policy"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Website
        ' 
        Website.FlatAppearance.BorderSize = 0
        Website.FlatStyle = FlatStyle.Flat
        Website.Font = New Font("Century Schoolbook", 13.8F)
        Website.Location = New Point(3, 261)
        Website.Name = "Website"
        Website.Size = New Size(224, 52)
        Website.TabIndex = 7
        Website.Text = "Website Policies"
        Website.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.FlatAppearance.BorderSize = 0
        Button5.FlatStyle = FlatStyle.Flat
        Button5.Font = New Font("Century Schoolbook", 13.8F)
        Button5.Location = New Point(0, 425)
        Button5.Name = "Button5"
        Button5.Size = New Size(227, 52)
        Button5.TabIndex = 6
        Button5.Text = "Contact Us"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' About
        ' 
        About.FlatAppearance.BorderSize = 0
        About.FlatStyle = FlatStyle.Flat
        About.Font = New Font("Century Schoolbook", 13.8F)
        About.Location = New Point(0, 28)
        About.Name = "About"
        About.Size = New Size(227, 48)
        About.TabIndex = 5
        About.Text = "About Us"
        About.UseVisualStyleBackColor = True
        ' 
        ' Private_Policy
        ' 
        Private_Policy.FlatAppearance.BorderSize = 0
        Private_Policy.FlatStyle = FlatStyle.Flat
        Private_Policy.Font = New Font("Century Schoolbook", 13.8F)
        Private_Policy.Location = New Point(3, 183)
        Private_Policy.Name = "Private_Policy"
        Private_Policy.Size = New Size(224, 51)
        Private_Policy.TabIndex = 4
        Private_Policy.Text = "Privacy Policy"
        Private_Policy.UseVisualStyleBackColor = True
        ' 
        ' Term
        ' 
        Term.FlatAppearance.BorderSize = 0
        Term.FlatStyle = FlatStyle.Flat
        Term.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Term.ForeColor = Color.Black
        Term.Location = New Point(3, 113)
        Term.Name = "Term"
        Term.Size = New Size(224, 44)
        Term.TabIndex = 4
        Term.Text = "Term Of Use"
        Term.UseVisualStyleBackColor = True
        ' 
        ' About_Detail
        ' 
        About_Detail.Location = New Point(245, 65)
        About_Detail.Name = "About_Detail"
        About_Detail.Size = New Size(1415, 915)
        About_Detail.TabIndex = 4
        ' 
        ' User_About
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1680, 990)
        Controls.Add(About_Detail)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "User_About"
        Text = "User_About"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Button5 As Button
    Friend WithEvents About As Button
    Friend WithEvents Private_Policy As Button
    Friend WithEvents Term As Button
    Friend WithEvents About_Detail As Panel
    Friend WithEvents Website As Button
    Friend WithEvents Button1 As Button
End Class
