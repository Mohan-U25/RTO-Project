<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class User_Login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(User_Login))
        PictureBox5 = New PictureBox()
        PictureBox4 = New PictureBox()
        btn = New Button()
        btnLogin = New Button()
        Panel2 = New Panel()
        PictureBox3 = New PictureBox()
        txtPassword = New TextBox()
        Panel1 = New Panel()
        PictureBox2 = New PictureBox()
        txtUsername = New TextBox()
        btnforgotpassword = New Button()
        Button3 = New Button()
        Label2 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox5
        ' 
        PictureBox5.BackColor = Color.White
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(170, 444)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(47, 51)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 39
        PictureBox5.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackColor = Color.Blue
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(169, 386)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(48, 48)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 40
        PictureBox4.TabStop = False
        ' 
        ' btn
        ' 
        btn.BackColor = Color.White
        btn.Cursor = Cursors.Hand
        btn.FlatAppearance.BorderSize = 0
        btn.FlatStyle = FlatStyle.Flat
        btn.Font = New Font("Baskerville Old Face", 16.2F)
        btn.ForeColor = Color.Black
        btn.Location = New Point(152, 440)
        btn.Name = "btn"
        btn.Size = New Size(314, 55)
        btn.TabIndex = 36
        btn.Text = "Cancel"
        btn.UseVisualStyleBackColor = False
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.Blue
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Baskerville Old Face", 16.2F)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(152, 380)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(314, 54)
        btnLogin.TabIndex = 35
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(PictureBox3)
        Panel2.Controls.Add(txtPassword)
        Panel2.Location = New Point(154, 251)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(314, 57)
        Panel2.TabIndex = 33
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(12, 7)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(50, 43)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 1
        PictureBox3.TabStop = False
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Font = New Font("Century Schoolbook", 12F)
        txtPassword.Location = New Point(81, 15)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(200, 25)
        txtPassword.TabIndex = 0
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(txtUsername)
        Panel1.Location = New Point(154, 190)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(314, 55)
        Panel1.TabIndex = 32
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(12, 6)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(50, 43)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.None
        txtUsername.Font = New Font("Century Schoolbook", 12F)
        txtUsername.Location = New Point(81, 14)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(200, 25)
        txtUsername.TabIndex = 0
        ' 
        ' btnforgotpassword
        ' 
        btnforgotpassword.FlatAppearance.BorderSize = 0
        btnforgotpassword.FlatStyle = FlatStyle.Flat
        btnforgotpassword.Font = New Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnforgotpassword.Location = New Point(301, 314)
        btnforgotpassword.Name = "btnforgotpassword"
        btnforgotpassword.Size = New Size(156, 29)
        btnforgotpassword.TabIndex = 34
        btnforgotpassword.Text = "Forgot Password ?"
        btnforgotpassword.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(372, 140)
        Button3.Name = "Button3"
        Button3.Size = New Size(94, 29)
        Button3.TabIndex = 37
        Button3.Text = "Sign Up"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(152, 144)
        Label2.Name = "Label2"
        Label2.Size = New Size(221, 20)
        Label2.TabIndex = 42
        Label2.Text = "Doesn't have an account yet?"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tempus Sans ITC", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(225, 101)
        Label1.Name = "Label1"
        Label1.Size = New Size(154, 37)
        Label1.TabIndex = 41
        Label1.Text = "User Login"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(271, 25)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(72, 73)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 38
        PictureBox1.TabStop = False
        ' 
        ' User_Login
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(620, 540)
        Controls.Add(PictureBox5)
        Controls.Add(PictureBox4)
        Controls.Add(btn)
        Controls.Add(btnLogin)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(btnforgotpassword)
        Controls.Add(Button3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "User_Login"
        Text = "User_Login"
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents btn As Button
    Friend WithEvents btnLogin As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents btnforgotpassword As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
