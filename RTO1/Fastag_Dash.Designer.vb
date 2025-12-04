<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fastag_Dash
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Fastag_Dash))
        Label4 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label3 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        radioSecurity = New RadioButton()
        radioAmount = New RadioButton()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        btnReset = New Button()
        btnPay = New Button()
        Panel2 = New Panel()
        Label16 = New Label()
        Panel1 = New Panel()
        Button6 = New Button()
        txtRegNumber = New TextBox()
        txtChassis = New TextBox()
        txtFastag = New TextBox()
        txtBank = New TextBox()
        txtUserName = New TextBox()
        txtPhone = New TextBox()
        txtTotal = New TextBox()
        Label13 = New Label()
        btnGetDetails = New Button()
        cmbTagStatus = New ComboBox()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox4 = New PictureBox()
        Label10 = New Label()
        Timer1 = New Timer(components)
        PictureBox5 = New PictureBox()
        Panel3 = New Panel()
        Panel2.SuspendLayout()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(584, 366)
        Label4.Name = "Label4"
        Label4.Size = New Size(162, 23)
        Label4.TabIndex = 2
        Label4.Text = "Chassis Number"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(568, 321)
        Label2.Name = "Label2"
        Label2.Size = New Size(206, 23)
        Label2.TabIndex = 3
        Label2.Text = "Registration Number"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(584, 415)
        Label1.Name = "Label1"
        Label1.Size = New Size(159, 23)
        Label1.TabIndex = 2
        Label1.Text = "Fastag_Number"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(596, 456)
        Label3.Name = "Label3"
        Label3.Size = New Size(136, 23)
        Label3.TabIndex = 2
        Label3.Text = "Issuing_Bank"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(596, 588)
        Label5.Name = "Label5"
        Label5.Size = New Size(116, 23)
        Label5.TabIndex = 2
        Label5.Text = "Tag_Status"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(1083, 505)
        Label6.Name = "Label6"
        Label6.Size = New Size(180, 23)
        Label6.TabIndex = 2
        Label6.Text = "Recharge_Amount"
        ' 
        ' radioSecurity
        ' 
        radioSecurity.AutoSize = True
        radioSecurity.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        radioSecurity.Location = New Point(1098, 538)
        radioSecurity.Name = "radioSecurity"
        radioSecurity.Size = New Size(189, 27)
        radioSecurity.TabIndex = 4
        radioSecurity.TabStop = True
        radioSecurity.Text = "Security_Deposit" & vbTab
        radioSecurity.UseVisualStyleBackColor = True
        ' 
        ' radioAmount
        ' 
        radioAmount.AutoSize = True
        radioAmount.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        radioAmount.Location = New Point(1098, 580)
        radioAmount.Name = "radioAmount"
        radioAmount.Size = New Size(105, 27)
        radioAmount.TabIndex = 4
        radioAmount.TabStop = True
        radioAmount.Text = "Amount" & vbTab
        radioAmount.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(871, 235)
        Label7.Name = "Label7"
        Label7.Size = New Size(293, 48)
        Label7.TabIndex = 5
        Label7.Text = "Fastag Recharge"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(597, 499)
        Label8.Name = "Label8"
        Label8.Size = New Size(115, 23)
        Label8.TabIndex = 2
        Label8.Text = "User Name"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(584, 542)
        Label9.Name = "Label9"
        Label9.Size = New Size(149, 23)
        Label9.TabIndex = 2
        Label9.Text = "Phone Number"
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.Gainsboro
        btnReset.BackgroundImage = CType(resources.GetObject("btnReset.BackgroundImage"), Image)
        btnReset.BackgroundImageLayout = ImageLayout.None
        btnReset.FlatAppearance.BorderSize = 0
        btnReset.FlatStyle = FlatStyle.Flat
        btnReset.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnReset.ImageAlign = ContentAlignment.MiddleLeft
        btnReset.Location = New Point(1224, 671)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(105, 37)
        btnReset.TabIndex = 254
        btnReset.Text = "Reset"
        btnReset.TextAlign = ContentAlignment.MiddleRight
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' btnPay
        ' 
        btnPay.BackColor = Color.DimGray
        btnPay.BackgroundImage = CType(resources.GetObject("btnPay.BackgroundImage"), Image)
        btnPay.BackgroundImageLayout = ImageLayout.None
        btnPay.FlatAppearance.BorderSize = 0
        btnPay.FlatStyle = FlatStyle.Flat
        btnPay.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPay.ImageAlign = ContentAlignment.MiddleLeft
        btnPay.Location = New Point(1113, 671)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(105, 37)
        btnPay.TabIndex = 255
        btnPay.Text = "Pay"
        btnPay.TextAlign = ContentAlignment.MiddleRight
        btnPay.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel2.Controls.Add(Label16)
        Panel2.Location = New Point(0, 97)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1942, 50)
        Panel2.TabIndex = 258
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Viner Hand ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(823, 3)
        Label16.Name = "Label16"
        Label16.Size = New Size(245, 48)
        Label16.TabIndex = 0
        Label16.Text = "Fastag Recharge"
        ' 
        ' Panel1
        ' 
        Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), Image)
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Controls.Add(Button6)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1942, 97)
        Panel1.TabIndex = 257
        ' 
        ' Button6
        ' 
        Button6.BackgroundImage = CType(resources.GetObject("Button6.BackgroundImage"), Image)
        Button6.BackgroundImageLayout = ImageLayout.Stretch
        Button6.FlatAppearance.BorderSize = 0
        Button6.FlatStyle = FlatStyle.Flat
        Button6.Location = New Point(12, 12)
        Button6.Name = "Button6"
        Button6.Size = New Size(67, 61)
        Button6.TabIndex = 262
        Button6.UseVisualStyleBackColor = True
        ' 
        ' txtRegNumber
        ' 
        txtRegNumber.BorderStyle = BorderStyle.FixedSingle
        txtRegNumber.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtRegNumber.Location = New Point(802, 321)
        txtRegNumber.Name = "txtRegNumber"
        txtRegNumber.Size = New Size(255, 26)
        txtRegNumber.TabIndex = 259
        ' 
        ' txtChassis
        ' 
        txtChassis.BorderStyle = BorderStyle.FixedSingle
        txtChassis.Enabled = False
        txtChassis.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtChassis.Location = New Point(802, 368)
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(255, 26)
        txtChassis.TabIndex = 259
        ' 
        ' txtFastag
        ' 
        txtFastag.BorderStyle = BorderStyle.FixedSingle
        txtFastag.Enabled = False
        txtFastag.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFastag.Location = New Point(802, 412)
        txtFastag.Name = "txtFastag"
        txtFastag.Size = New Size(255, 26)
        txtFastag.TabIndex = 259
        ' 
        ' txtBank
        ' 
        txtBank.BorderStyle = BorderStyle.FixedSingle
        txtBank.Enabled = False
        txtBank.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtBank.Location = New Point(802, 456)
        txtBank.Name = "txtBank"
        txtBank.Size = New Size(255, 26)
        txtBank.TabIndex = 259
        ' 
        ' txtUserName
        ' 
        txtUserName.BorderStyle = BorderStyle.FixedSingle
        txtUserName.Enabled = False
        txtUserName.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUserName.Location = New Point(802, 499)
        txtUserName.Name = "txtUserName"
        txtUserName.Size = New Size(255, 26)
        txtUserName.TabIndex = 259
        ' 
        ' txtPhone
        ' 
        txtPhone.BorderStyle = BorderStyle.FixedSingle
        txtPhone.Enabled = False
        txtPhone.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPhone.Location = New Point(802, 539)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(255, 26)
        txtPhone.TabIndex = 259
        ' 
        ' txtTotal
        ' 
        txtTotal.BorderStyle = BorderStyle.FixedSingle
        txtTotal.Location = New Point(541, 659)
        txtTotal.Name = "txtTotal"
        txtTotal.Size = New Size(449, 27)
        txtTotal.TabIndex = 261
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(541, 622)
        Label13.Name = "Label13"
        Label13.Size = New Size(58, 23)
        Label13.TabIndex = 260
        Label13.Text = "Total"
        ' 
        ' btnGetDetails
        ' 
        btnGetDetails.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnGetDetails.BackgroundImage = CType(resources.GetObject("btnGetDetails.BackgroundImage"), Image)
        btnGetDetails.BackgroundImageLayout = ImageLayout.None
        btnGetDetails.FlatAppearance.BorderSize = 0
        btnGetDetails.FlatStyle = FlatStyle.Flat
        btnGetDetails.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnGetDetails.ImageAlign = ContentAlignment.MiddleLeft
        btnGetDetails.Location = New Point(1099, 314)
        btnGetDetails.Name = "btnGetDetails"
        btnGetDetails.Size = New Size(146, 37)
        btnGetDetails.TabIndex = 262
        btnGetDetails.Text = "Get Details"
        btnGetDetails.TextAlign = ContentAlignment.MiddleRight
        btnGetDetails.UseVisualStyleBackColor = False
        ' 
        ' cmbTagStatus
        ' 
        cmbTagStatus.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbTagStatus.FormattingEnabled = True
        cmbTagStatus.Items.AddRange(New Object() {"Active ", "Low Balance ", "Blacklisted / Suspended"})
        cmbTagStatus.Location = New Point(802, 583)
        cmbTagStatus.Name = "cmbTagStatus"
        cmbTagStatus.Size = New Size(255, 26)
        cmbTagStatus.TabIndex = 263
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(1393, 294)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(419, 211)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 264
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(12, 759)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(561, 286)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 264
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(1642, 804)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(288, 232)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 264
        PictureBox3.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(66, 294)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(358, 141)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 264
        PictureBox4.TabStop = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(1297, 177)
        Label10.Name = "Label10"
        Label10.Size = New Size(0, 23)
        Label10.TabIndex = 265
        ' 
        ' Timer1
        ' 
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(743, 923)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(634, 90)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 264
        PictureBox5.TabStop = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel3.Location = New Point(0, 1051)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1942, 55)
        Panel3.TabIndex = 297
        ' 
        ' Fastag_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1942, 1102)
        Controls.Add(Panel3)
        Controls.Add(Label10)
        Controls.Add(PictureBox5)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox4)
        Controls.Add(PictureBox1)
        Controls.Add(cmbTagStatus)
        Controls.Add(btnGetDetails)
        Controls.Add(txtTotal)
        Controls.Add(Label13)
        Controls.Add(txtPhone)
        Controls.Add(txtUserName)
        Controls.Add(txtBank)
        Controls.Add(txtFastag)
        Controls.Add(txtChassis)
        Controls.Add(txtRegNumber)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(btnReset)
        Controls.Add(btnPay)
        Controls.Add(Label7)
        Controls.Add(radioAmount)
        Controls.Add(radioSecurity)
        Controls.Add(Label6)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(Label4)
        Controls.Add(Label2)
        FormBorderStyle = FormBorderStyle.None
        Name = "Fastag_Dash"
        Text = "Fastag_Dash"
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel1.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents radioSecurity As RadioButton
    Friend WithEvents radioAmount As RadioButton
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents btnReset As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label16 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button6 As Button
    Friend WithEvents txtRegNumber As TextBox
    Friend WithEvents txtChassis As TextBox
    Friend WithEvents txtFastag As TextBox
    Friend WithEvents txtBank As TextBox
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents btnGetDetails As Button
    Friend WithEvents cmbTagStatus As ComboBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents Panel3 As Panel
End Class
