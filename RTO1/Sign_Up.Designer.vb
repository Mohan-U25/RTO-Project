<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Sign_Up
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Sign_Up))
        PictureBox5 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox4 = New PictureBox()
        btnSignUp = New Button()
        txtpassword = New TextBox()
        txtgmail = New TextBox()
        txtphone = New TextBox()
        txtusername = New TextBox()
        Label6 = New Label()
        Label5 = New Label()
        Label7 = New Label()
        Label4 = New Label()
        Button3 = New Button()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(1054, 23)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(44, 39)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 53
        PictureBox5.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(24, 23)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(105, 74)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 52
        PictureBox2.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackColor = Color.Blue
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(639, 545)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(48, 48)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 51
        PictureBox4.TabStop = False
        ' 
        ' btnSignUp
        ' 
        btnSignUp.BackColor = Color.Blue
        btnSignUp.Cursor = Cursors.Hand
        btnSignUp.FlatAppearance.BorderSize = 0
        btnSignUp.FlatStyle = FlatStyle.Flat
        btnSignUp.Font = New Font("Baskerville Old Face", 16.2F)
        btnSignUp.ForeColor = Color.White
        btnSignUp.Location = New Point(622, 539)
        btnSignUp.Name = "btnSignUp"
        btnSignUp.Size = New Size(314, 54)
        btnSignUp.TabIndex = 45
        btnSignUp.Text = "   Create Account"
        btnSignUp.UseVisualStyleBackColor = False
        ' 
        ' txtpassword
        ' 
        txtpassword.BorderStyle = BorderStyle.None
        txtpassword.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtpassword.Location = New Point(557, 493)
        txtpassword.Name = "txtpassword"
        txtpassword.Size = New Size(447, 25)
        txtpassword.TabIndex = 44
        ' 
        ' txtgmail
        ' 
        txtgmail.BorderStyle = BorderStyle.None
        txtgmail.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtgmail.Location = New Point(557, 401)
        txtgmail.Name = "txtgmail"
        txtgmail.Size = New Size(447, 25)
        txtgmail.TabIndex = 43
        ' 
        ' txtphone
        ' 
        txtphone.BorderStyle = BorderStyle.None
        txtphone.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtphone.Location = New Point(557, 311)
        txtphone.Name = "txtphone"
        txtphone.Size = New Size(447, 25)
        txtphone.TabIndex = 39
        ' 
        ' txtusername
        ' 
        txtusername.BorderStyle = BorderStyle.None
        txtusername.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtusername.Location = New Point(557, 223)
        txtusername.Name = "txtusername"
        txtusername.Size = New Size(447, 25)
        txtusername.TabIndex = 38
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Baskerville Old Face", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(557, 458)
        Label6.Name = "Label6"
        Label6.Size = New Size(92, 23)
        Label6.TabIndex = 48
        Label6.Text = "Password"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Baskerville Old Face", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(557, 368)
        Label5.Name = "Label5"
        Label5.Size = New Size(67, 23)
        Label5.TabIndex = 49
        Label5.Text = "GMail"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(557, 281)
        Label7.Name = "Label7"
        Label7.Size = New Size(134, 23)
        Label7.TabIndex = 50
        Label7.Text = "Phone Number"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(557, 193)
        Label4.Name = "Label4"
        Label4.Size = New Size(76, 23)
        Label4.TabIndex = 47
        Label4.Text = "User ID"
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Transparent
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(894, 64)
        Button3.Name = "Button3"
        Button3.Size = New Size(94, 29)
        Button3.TabIndex = 46
        Button3.Text = "Login"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Baskerville Old Face", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(606, 134)
        Label3.Name = "Label3"
        Label3.Size = New Size(188, 23)
        Label3.TabIndex = 42
        Label3.Text = "Register Your Account"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(685, 68)
        Label2.Name = "Label2"
        Label2.Size = New Size(210, 20)
        Label2.TabIndex = 41
        Label2.Text = "Already Have An Account ?"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(496, 109)
        Label1.Name = "Label1"
        Label1.Size = New Size(575, 25)
        Label1.TabIndex = 40
        Label1.Text = "Welcome to RTO Hub: Manage Your Transport Services"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(24, 160)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(450, 454)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 37
        PictureBox1.TabStop = False
        ' 
        ' Sign_Up
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1110, 665)
        Controls.Add(PictureBox5)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox4)
        Controls.Add(btnSignUp)
        Controls.Add(txtpassword)
        Controls.Add(txtgmail)
        Controls.Add(txtphone)
        Controls.Add(txtusername)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label7)
        Controls.Add(Label4)
        Controls.Add(Button3)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Sign_Up"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Sign_Up"
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents btnSignUp As Button
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents txtgmail As TextBox
    Friend WithEvents txtphone As TextBox
    Friend WithEvents txtusername As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
