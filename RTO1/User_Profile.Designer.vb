<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class User_Profile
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(user_Profile))
        Panel1 = New Panel()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        Label2 = New Label()
        btnupdate = New Button()
        Label3 = New Label()
        PictureBox2 = New PictureBox()
        GroupBox1 = New GroupBox()
        lblGmail = New Label()
        lblUsername = New Label()
        lblZipCode = New Label()
        lblPhone = New Label()
        lblState = New Label()
        lblCity = New Label()
        lblAddress = New Label()
        lblGender = New Label()
        lblDOB = New Label()
        lblFullName = New Label()
        Label12 = New Label()
        Label11 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label8 = New Label()
        Label13 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        PictureBox3 = New PictureBox()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.SkyBlue
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1680, 50)
        Panel1.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Engravers MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(71, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(255, 32)
        Label1.TabIndex = 0
        Label1.Text = "my profile"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(60, 79)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(126, 108)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 2
        PictureBox1.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(567, 79)
        Label2.Name = "Label2"
        Label2.Size = New Size(227, 26)
        Label2.TabIndex = 3
        Label2.Text = "Update Your Profile ... "
        ' 
        ' btnupdate
        ' 
        btnupdate.FlatStyle = FlatStyle.Flat
        btnupdate.Font = New Font("Viner Hand ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnupdate.Location = New Point(824, 75)
        btnupdate.Name = "btnupdate"
        btnupdate.Size = New Size(124, 41)
        btnupdate.TabIndex = 4
        btnupdate.Text = "Update"
        btnupdate.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(343, 129)
        Label3.Name = "Label3"
        Label3.Size = New Size(879, 69)
        Label3.TabIndex = 5
        Label3.Text = resources.GetString("Label3.Text")
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.White
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(1387, 79)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(166, 146)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 2
        PictureBox2.TabStop = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(lblGmail)
        GroupBox1.Controls.Add(lblUsername)
        GroupBox1.Controls.Add(lblZipCode)
        GroupBox1.Controls.Add(lblPhone)
        GroupBox1.Controls.Add(lblState)
        GroupBox1.Controls.Add(lblCity)
        GroupBox1.Controls.Add(lblAddress)
        GroupBox1.Controls.Add(lblGender)
        GroupBox1.Controls.Add(lblDOB)
        GroupBox1.Controls.Add(lblFullName)
        GroupBox1.Controls.Add(Label12)
        GroupBox1.Controls.Add(Label11)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Label13)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Font = New Font("Script MT Bold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(281, 253)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(934, 392)
        GroupBox1.TabIndex = 6
        GroupBox1.TabStop = False
        GroupBox1.Text = "MY Profile"
        ' 
        ' lblGmail
        ' 
        lblGmail.AutoSize = True
        lblGmail.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblGmail.Location = New Point(259, 190)
        lblGmail.Name = "lblGmail"
        lblGmail.Size = New Size(0, 20)
        lblGmail.TabIndex = 77
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblUsername.Location = New Point(254, 86)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(0, 20)
        lblUsername.TabIndex = 75
        ' 
        ' lblZipCode
        ' 
        lblZipCode.AutoSize = True
        lblZipCode.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblZipCode.Location = New Point(646, 292)
        lblZipCode.Name = "lblZipCode"
        lblZipCode.Size = New Size(0, 20)
        lblZipCode.TabIndex = 73
        ' 
        ' lblPhone
        ' 
        lblPhone.AutoSize = True
        lblPhone.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblPhone.Location = New Point(254, 137)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(0, 20)
        lblPhone.TabIndex = 76
        ' 
        ' lblState
        ' 
        lblState.AutoSize = True
        lblState.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblState.Location = New Point(646, 249)
        lblState.Name = "lblState"
        lblState.Size = New Size(0, 20)
        lblState.TabIndex = 72
        ' 
        ' lblCity
        ' 
        lblCity.AutoSize = True
        lblCity.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblCity.Location = New Point(646, 194)
        lblCity.Name = "lblCity"
        lblCity.Size = New Size(0, 20)
        lblCity.TabIndex = 71
        ' 
        ' lblAddress
        ' 
        lblAddress.AutoSize = True
        lblAddress.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblAddress.Location = New Point(646, 137)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(0, 20)
        lblAddress.TabIndex = 70
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblGender.Location = New Point(259, 296)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(0, 20)
        lblGender.TabIndex = 69
        ' 
        ' lblDOB
        ' 
        lblDOB.AutoSize = True
        lblDOB.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblDOB.Location = New Point(646, 86)
        lblDOB.Name = "lblDOB"
        lblDOB.Size = New Size(0, 20)
        lblDOB.TabIndex = 68
        ' 
        ' lblFullName
        ' 
        lblFullName.AutoSize = True
        lblFullName.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold Or FontStyle.Italic)
        lblFullName.Location = New Point(254, 245)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(0, 20)
        lblFullName.TabIndex = 67
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F)
        Label12.Location = New Point(88, 137)
        Label12.Name = "Label12"
        Label12.Size = New Size(149, 23)
        Label12.TabIndex = 53
        Label12.Text = "Phone Number"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F)
        Label11.Location = New Point(115, 188)
        Label11.Name = "Label11"
        Label11.Size = New Size(68, 23)
        Label11.TabIndex = 52
        Label11.Text = "GMail"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F)
        Label7.Location = New Point(120, 298)
        Label7.Name = "Label7"
        Label7.Size = New Size(78, 23)
        Label7.TabIndex = 3
        Label7.Text = "Gender"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(479, 298)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 23)
        Label6.TabIndex = 4
        Label6.Text = " Zip Code"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(498, 247)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 23)
        Label5.TabIndex = 5
        Label5.Text = "State"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(498, 192)
        Label4.Name = "Label4"
        Label4.Size = New Size(49, 23)
        Label4.TabIndex = 6
        Label4.Text = "City"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(492, 141)
        Label8.Name = "Label8"
        Label8.Size = New Size(83, 23)
        Label8.TabIndex = 7
        Label8.Text = "Address"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Schoolbook", 12F)
        Label13.Location = New Point(115, 84)
        Label13.Name = "Label13"
        Label13.Size = New Size(84, 23)
        Label13.TabIndex = 9
        Label13.Text = "User ID"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(449, 86)
        Label9.Name = "Label9"
        Label9.Size = New Size(139, 23)
        Label9.TabIndex = 8
        Label9.Text = "Date Of Birth"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F)
        Label10.Location = New Point(101, 243)
        Label10.Name = "Label10"
        Label10.Size = New Size(108, 23)
        Label10.TabIndex = 9
        Label10.Text = "Full Name"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackColor = Color.White
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(1221, 597)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(443, 379)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 2
        PictureBox3.TabStop = False
        ' 
        ' user_Profile
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1680, 990)
        Controls.Add(GroupBox1)
        Controls.Add(Label3)
        Controls.Add(btnupdate)
        Controls.Add(Label2)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Panel1)
        Controls.Add(PictureBox3)
        FormBorderStyle = FormBorderStyle.None
        Name = "user_Profile"
        Text = "User_Profile"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnupdate As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents lblGender As Label
    Friend WithEvents lblDOB As Label
    Friend WithEvents lblFullName As Label
    Friend WithEvents lblZipCode As Label
    Friend WithEvents lblState As Label
    Friend WithEvents lblCity As Label
    Friend WithEvents lblAddress As Label
    Friend WithEvents lblGmail As Label
    Friend WithEvents lblPhone As Label
    Friend WithEvents lblUsername As Label
End Class
