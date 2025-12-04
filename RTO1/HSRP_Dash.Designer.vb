<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HSRP_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HSRP_Dash))
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        btnGetDetails = New Button()
        btnReset = New Button()
        btnPay = New Button()
        btnCalculate = New Button()
        GroupBox1 = New GroupBox()
        Label23 = New Label()
        Label22 = New Label()
        Label21 = New Label()
        txtTotalAmount = New TextBox()
        txtGST = New TextBox()
        txtHSRPBaseAmount = New TextBox()
        Label15 = New Label()
        Panel1 = New Panel()
        Button6 = New Button()
        Panel2 = New Panel()
        Label16 = New Label()
        Label1 = New Label()
        Timer1 = New Timer(components)
        dtpAppointmentDate = New DateTimePicker()
        txtRegistrationNumber = New TextBox()
        txtChassisNumber = New TextBox()
        txtEngineNumber = New TextBox()
        txtOwnerName = New TextBox()
        txtPhoneNumber = New TextBox()
        txtEmail = New TextBox()
        cmbColorCode = New ComboBox()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox4 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox6 = New PictureBox()
        PictureBox7 = New PictureBox()
        Label17 = New Label()
        txtAddress = New TextBox()
        cmbHSRPType = New ComboBox()
        Label18 = New Label()
        cmbState = New ComboBox()
        Label5 = New Label()
        cmbHSRPOrderType = New ComboBox()
        cmbFittingLocation = New ComboBox()
        Label19 = New Label()
        txtVehicleMake = New TextBox()
        cmbPreferredTimeSlot = New ComboBox()
        txtCenterAddress = New TextBox()
        Label20 = New Label()
        GroupBox1.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(1086, 256)
        Label2.Name = "Label2"
        Label2.Size = New Size(206, 23)
        Label2.TabIndex = 2
        Label2.Text = "Registration Number"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(1133, 480)
        Label3.Name = "Label3"
        Label3.Size = New Size(134, 23)
        Label3.TabIndex = 2
        Label3.Text = "Owner Name"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(444, 314)
        Label4.Name = "Label4"
        Label4.Size = New Size(122, 23)
        Label4.TabIndex = 2
        Label4.Text = "HSRP_Type"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(1122, 434)
        Label6.Name = "Label6"
        Label6.Size = New Size(157, 23)
        Label6.TabIndex = 4
        Label6.Text = "Engine Number"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(1117, 389)
        Label7.Name = "Label7"
        Label7.Size = New Size(162, 23)
        Label7.TabIndex = 5
        Label7.Text = "Chassis Number"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(444, 400)
        Label8.Name = "Label8"
        Label8.Size = New Size(114, 23)
        Label8.TabIndex = 2
        Label8.Text = "Color_Code"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(423, 446)
        Label9.Name = "Label9"
        Label9.Size = New Size(159, 23)
        Label9.TabIndex = 2
        Label9.Text = "Fitting Location"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(1117, 523)
        Label10.Name = "Label10"
        Label10.Size = New Size(149, 23)
        Label10.TabIndex = 2
        Label10.Text = "Phone Number"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(397, 481)
        Label11.Name = "Label11"
        Label11.Size = New Size(185, 23)
        Label11.TabIndex = 2
        Label11.Text = "Appointment_Date"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(397, 524)
        Label12.Name = "Label12"
        Label12.Size = New Size(202, 23)
        Label12.TabIndex = 2
        Label12.Text = "Preferred_Time_Slot" & vbTab
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(420, 569)
        Label13.Name = "Label13"
        Label13.Size = New Size(156, 23)
        Label13.TabIndex = 2
        Label13.Text = "Center_Address"
        ' 
        ' btnGetDetails
        ' 
        btnGetDetails.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnGetDetails.BackgroundImage = CType(resources.GetObject("btnGetDetails.BackgroundImage"), Image)
        btnGetDetails.BackgroundImageLayout = ImageLayout.None
        btnGetDetails.Font = New Font("Lucida Calligraphy", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnGetDetails.Location = New Point(1418, 285)
        btnGetDetails.Name = "btnGetDetails"
        btnGetDetails.Size = New Size(152, 44)
        btnGetDetails.TabIndex = 6
        btnGetDetails.Text = "Get Detail"
        btnGetDetails.TextAlign = ContentAlignment.MiddleRight
        btnGetDetails.UseVisualStyleBackColor = False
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
        btnReset.Location = New Point(1706, 906)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(105, 37)
        btnReset.TabIndex = 252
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
        btnPay.Location = New Point(1614, 906)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(86, 37)
        btnPay.TabIndex = 253
        btnPay.Text = "Pay"
        btnPay.TextAlign = ContentAlignment.MiddleRight
        btnPay.UseVisualStyleBackColor = False
        ' 
        ' btnCalculate
        ' 
        btnCalculate.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        btnCalculate.BackgroundImage = CType(resources.GetObject("btnCalculate.BackgroundImage"), Image)
        btnCalculate.BackgroundImageLayout = ImageLayout.None
        btnCalculate.FlatAppearance.BorderSize = 0
        btnCalculate.FlatStyle = FlatStyle.Flat
        btnCalculate.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCalculate.ImageAlign = ContentAlignment.MiddleLeft
        btnCalculate.Location = New Point(1462, 906)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(146, 37)
        btnCalculate.TabIndex = 254
        btnCalculate.Text = "Calculate"
        btnCalculate.TextAlign = ContentAlignment.MiddleRight
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label23)
        GroupBox1.Controls.Add(Label22)
        GroupBox1.Controls.Add(Label21)
        GroupBox1.Controls.Add(txtTotalAmount)
        GroupBox1.Controls.Add(txtGST)
        GroupBox1.Controls.Add(txtHSRPBaseAmount)
        GroupBox1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(334, 651)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1514, 198)
        GroupBox1.TabIndex = 249
        GroupBox1.TabStop = False
        GroupBox1.Text = "Calculate HSRP Amount"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(397, 137)
        Label23.Name = "Label23"
        Label23.Size = New Size(70, 23)
        Label23.TabIndex = 0
        Label23.Text = "Total :"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(354, 98)
        Label22.Name = "Label22"
        Label22.Size = New Size(124, 23)
        Label22.TabIndex = 0
        Label22.Text = "GST @18% :"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(53, 49)
        Label21.Name = "Label21"
        Label21.Size = New Size(414, 23)
        Label21.TabIndex = 0
        Label21.Text = "Total amount based on HSRP  Order Type :"
        ' 
        ' txtTotalAmount
        ' 
        txtTotalAmount.BorderStyle = BorderStyle.FixedSingle
        txtTotalAmount.Enabled = False
        txtTotalAmount.Font = New Font("Century Schoolbook", 10.2F)
        txtTotalAmount.Location = New Point(489, 139)
        txtTotalAmount.Name = "txtTotalAmount"
        txtTotalAmount.Size = New Size(298, 28)
        txtTotalAmount.TabIndex = 258
        ' 
        ' txtGST
        ' 
        txtGST.BorderStyle = BorderStyle.FixedSingle
        txtGST.Enabled = False
        txtGST.Font = New Font("Century Schoolbook", 10.2F)
        txtGST.Location = New Point(489, 95)
        txtGST.Name = "txtGST"
        txtGST.Size = New Size(298, 28)
        txtGST.TabIndex = 258
        ' 
        ' txtHSRPBaseAmount
        ' 
        txtHSRPBaseAmount.BorderStyle = BorderStyle.FixedSingle
        txtHSRPBaseAmount.Enabled = False
        txtHSRPBaseAmount.Font = New Font("Century Schoolbook", 10.2F)
        txtHSRPBaseAmount.Location = New Point(489, 49)
        txtHSRPBaseAmount.Name = "txtHSRPBaseAmount"
        txtHSRPBaseAmount.Size = New Size(298, 28)
        txtHSRPBaseAmount.TabIndex = 258
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(1161, 570)
        Label15.Name = "Label15"
        Label15.Size = New Size(65, 23)
        Label15.TabIndex = 2
        Label15.Text = "Email"
        ' 
        ' Panel1
        ' 
        Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), Image)
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Controls.Add(Button6)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1942, 97)
        Panel1.TabIndex = 255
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
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel2.Controls.Add(Label16)
        Panel2.Location = New Point(0, 97)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1942, 50)
        Panel2.TabIndex = 256
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Viner Hand ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(823, 3)
        Label16.Name = "Label16"
        Label16.Size = New Size(230, 48)
        Label16.TabIndex = 0
        Label16.Text = "HSRP Booking"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(1136, 159)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 23)
        Label1.TabIndex = 0
        ' 
        ' Timer1
        ' 
        ' 
        ' dtpAppointmentDate
        ' 
        dtpAppointmentDate.Location = New Point(634, 477)
        dtpAppointmentDate.Name = "dtpAppointmentDate"
        dtpAppointmentDate.Size = New Size(298, 27)
        dtpAppointmentDate.TabIndex = 257
        ' 
        ' txtRegistrationNumber
        ' 
        txtRegistrationNumber.BorderStyle = BorderStyle.FixedSingle
        txtRegistrationNumber.Font = New Font("Century", 9F)
        txtRegistrationNumber.Location = New Point(1378, 252)
        txtRegistrationNumber.Name = "txtRegistrationNumber"
        txtRegistrationNumber.Size = New Size(223, 26)
        txtRegistrationNumber.TabIndex = 258
        ' 
        ' txtChassisNumber
        ' 
        txtChassisNumber.BorderStyle = BorderStyle.FixedSingle
        txtChassisNumber.Enabled = False
        txtChassisNumber.Font = New Font("Century", 9F)
        txtChassisNumber.Location = New Point(1385, 385)
        txtChassisNumber.Name = "txtChassisNumber"
        txtChassisNumber.Size = New Size(223, 26)
        txtChassisNumber.TabIndex = 258
        ' 
        ' txtEngineNumber
        ' 
        txtEngineNumber.BorderStyle = BorderStyle.FixedSingle
        txtEngineNumber.Enabled = False
        txtEngineNumber.Font = New Font("Century", 9F)
        txtEngineNumber.Location = New Point(1385, 434)
        txtEngineNumber.Name = "txtEngineNumber"
        txtEngineNumber.Size = New Size(223, 26)
        txtEngineNumber.TabIndex = 258
        ' 
        ' txtOwnerName
        ' 
        txtOwnerName.BorderStyle = BorderStyle.FixedSingle
        txtOwnerName.Enabled = False
        txtOwnerName.Font = New Font("Century", 9F)
        txtOwnerName.Location = New Point(1381, 480)
        txtOwnerName.Name = "txtOwnerName"
        txtOwnerName.Size = New Size(223, 26)
        txtOwnerName.TabIndex = 258
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.BorderStyle = BorderStyle.FixedSingle
        txtPhoneNumber.Enabled = False
        txtPhoneNumber.Font = New Font("Century", 9F)
        txtPhoneNumber.Location = New Point(1380, 524)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(223, 26)
        txtPhoneNumber.TabIndex = 258
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Enabled = False
        txtEmail.Font = New Font("Century", 9F)
        txtEmail.Location = New Point(1380, 572)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(223, 26)
        txtEmail.TabIndex = 258
        ' 
        ' cmbColorCode
        ' 
        cmbColorCode.BackColor = Color.White
        cmbColorCode.Cursor = Cursors.Hand
        cmbColorCode.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbColorCode.FormattingEnabled = True
        cmbColorCode.Items.AddRange(New Object() {"White Plate", "Yellow Plate", "Green Plate", "Black Plate"})
        cmbColorCode.Location = New Point(634, 397)
        cmbColorCode.Name = "cmbColorCode"
        cmbColorCode.Size = New Size(298, 26)
        cmbColorCode.TabIndex = 259
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(670, 883)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(316, 183)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 260
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(30, 874)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(279, 192)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 260
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(28, 442)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(279, 170)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 260
        PictureBox3.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(28, 651)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(279, 182)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 260
        PictureBox4.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(343, 883)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(306, 183)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 260
        PictureBox5.TabStop = False
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(1654, 375)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(232, 165)
        PictureBox6.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox6.TabIndex = 260
        PictureBox6.TabStop = False
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(70, 222)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(303, 181)
        PictureBox7.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox7.TabIndex = 260
        PictureBox7.TabStop = False
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(1154, 617)
        Label17.Name = "Label17"
        Label17.Size = New Size(72, 23)
        Label17.TabIndex = 2
        Label17.Text = "Adress"
        ' 
        ' txtAddress
        ' 
        txtAddress.BorderStyle = BorderStyle.FixedSingle
        txtAddress.Enabled = False
        txtAddress.Font = New Font("Century", 9F)
        txtAddress.Location = New Point(1380, 619)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(223, 26)
        txtAddress.TabIndex = 258
        ' 
        ' cmbHSRPType
        ' 
        cmbHSRPType.BackColor = Color.White
        cmbHSRPType.Cursor = Cursors.Hand
        cmbHSRPType.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbHSRPType.FormattingEnabled = True
        cmbHSRPType.Items.AddRange(New Object() {"Private Vehicle", "Heavy Motor Vehicle", "Commercial Vehicle", "Electric Vehicle"})
        cmbHSRPType.Location = New Point(634, 315)
        cmbHSRPType.Name = "cmbHSRPType"
        cmbHSRPType.Size = New Size(298, 26)
        cmbHSRPType.TabIndex = 259
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(489, 272)
        Label18.Name = "Label18"
        Label18.Size = New Size(60, 23)
        Label18.TabIndex = 2
        Label18.Text = "State"
        ' 
        ' cmbState
        ' 
        cmbState.BackColor = Color.White
        cmbState.Cursor = Cursors.Hand
        cmbState.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbState.FormattingEnabled = True
        cmbState.Items.AddRange(New Object() {"Gujarat", "Assam", "Rajasthan", "Madhya Pradesh", "Karnataka", "Uttar Pradesh", "Daman And Diu", "Chandigarh", "Goa", "Haryana", "Odisha", "Delhi"})
        cmbState.Location = New Point(634, 269)
        cmbState.Name = "cmbState"
        cmbState.Size = New Size(298, 26)
        cmbState.TabIndex = 259
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(420, 358)
        Label5.Name = "Label5"
        Label5.Size = New Size(179, 23)
        Label5.TabIndex = 2
        Label5.Text = "HSRP Order Type"
        ' 
        ' cmbHSRPOrderType
        ' 
        cmbHSRPOrderType.BackColor = Color.White
        cmbHSRPOrderType.Cursor = Cursors.Hand
        cmbHSRPOrderType.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbHSRPOrderType.FormattingEnabled = True
        cmbHSRPOrderType.Items.AddRange(New Object() {"Old Vehicle HSRP Kit", "Damage Front HSRP Kit", "Damage Rear HSRP Kit", "Damage Both HSRP Kit"})
        cmbHSRPOrderType.Location = New Point(634, 355)
        cmbHSRPOrderType.Name = "cmbHSRPOrderType"
        cmbHSRPOrderType.Size = New Size(298, 26)
        cmbHSRPOrderType.TabIndex = 259
        ' 
        ' cmbFittingLocation
        ' 
        cmbFittingLocation.BackColor = Color.White
        cmbFittingLocation.Cursor = Cursors.Hand
        cmbFittingLocation.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbFittingLocation.FormattingEnabled = True
        cmbFittingLocation.Items.AddRange(New Object() {"Dealer Premises", "Home Fitment"})
        cmbFittingLocation.Location = New Point(634, 439)
        cmbFittingLocation.Name = "cmbFittingLocation"
        cmbFittingLocation.Size = New Size(298, 26)
        cmbFittingLocation.TabIndex = 259
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label19.Location = New Point(1133, 350)
        Label19.Name = "Label19"
        Label19.Size = New Size(135, 23)
        Label19.TabIndex = 5
        Label19.Text = "Vehicle Make"
        ' 
        ' txtVehicleMake
        ' 
        txtVehicleMake.BorderStyle = BorderStyle.FixedSingle
        txtVehicleMake.Enabled = False
        txtVehicleMake.Font = New Font("Century", 9F)
        txtVehicleMake.Location = New Point(1385, 339)
        txtVehicleMake.Name = "txtVehicleMake"
        txtVehicleMake.Size = New Size(223, 26)
        txtVehicleMake.TabIndex = 258
        ' 
        ' cmbPreferredTimeSlot
        ' 
        cmbPreferredTimeSlot.BackColor = Color.White
        cmbPreferredTimeSlot.Cursor = Cursors.Hand
        cmbPreferredTimeSlot.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbPreferredTimeSlot.FormattingEnabled = True
        cmbPreferredTimeSlot.Items.AddRange(New Object() {"10.00AM-11.00AM", "12.00PM-1.00PM", "2.00PM-3.00PM", "4.00PM-5.00PM"})
        cmbPreferredTimeSlot.Location = New Point(634, 519)
        cmbPreferredTimeSlot.Name = "cmbPreferredTimeSlot"
        cmbPreferredTimeSlot.Size = New Size(298, 26)
        cmbPreferredTimeSlot.TabIndex = 259
        ' 
        ' txtCenterAddress
        ' 
        txtCenterAddress.BorderStyle = BorderStyle.FixedSingle
        txtCenterAddress.Font = New Font("Century", 9F)
        txtCenterAddress.Location = New Point(634, 566)
        txtCenterAddress.Name = "txtCenterAddress"
        txtCenterAddress.Size = New Size(298, 26)
        txtCenterAddress.TabIndex = 258
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Script MT Bold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label20.Location = New Point(815, 200)
        Label20.Name = "Label20"
        Label20.Size = New Size(238, 41)
        Label20.TabIndex = 2
        Label20.Text = "HSRP Booking"
        ' 
        ' HSRP_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1942, 1102)
        Controls.Add(PictureBox4)
        Controls.Add(PictureBox5)
        Controls.Add(PictureBox6)
        Controls.Add(PictureBox7)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(cmbState)
        Controls.Add(cmbHSRPOrderType)
        Controls.Add(cmbHSRPType)
        Controls.Add(cmbPreferredTimeSlot)
        Controls.Add(cmbFittingLocation)
        Controls.Add(cmbColorCode)
        Controls.Add(txtCenterAddress)
        Controls.Add(txtAddress)
        Controls.Add(txtEmail)
        Controls.Add(txtPhoneNumber)
        Controls.Add(txtOwnerName)
        Controls.Add(txtEngineNumber)
        Controls.Add(txtVehicleMake)
        Controls.Add(txtChassisNumber)
        Controls.Add(txtRegistrationNumber)
        Controls.Add(dtpAppointmentDate)
        Controls.Add(Label1)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(btnReset)
        Controls.Add(btnPay)
        Controls.Add(btnCalculate)
        Controls.Add(GroupBox1)
        Controls.Add(btnGetDetails)
        Controls.Add(Label19)
        Controls.Add(Label6)
        Controls.Add(Label7)
        Controls.Add(Label3)
        Controls.Add(Label15)
        Controls.Add(Label17)
        Controls.Add(Label10)
        Controls.Add(Label8)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(Label13)
        Controls.Add(Label9)
        Controls.Add(Label5)
        Controls.Add(Label20)
        Controls.Add(Label18)
        Controls.Add(Label4)
        Controls.Add(Label2)
        FormBorderStyle = FormBorderStyle.None
        Name = "HSRP_Dash"
        StartPosition = FormStartPosition.Manual
        Text = "HSRP_Dash"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents btnGetDetails As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label16 As Label
    Friend WithEvents dtpAppointmentDate As DateTimePicker
    Friend WithEvents txtRegistrationNumber As TextBox
    Friend WithEvents txtChassisNumber As TextBox
    Friend WithEvents txtEngineNumber As TextBox
    Friend WithEvents txtOwnerName As TextBox
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents cmbColorCode As ComboBox
    Friend WithEvents Button6 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents cmbHSRPType As ComboBox
    Friend WithEvents Label18 As Label
    Friend WithEvents cmbState As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbHSRPOrderType As ComboBox
    Friend WithEvents cmbFittingLocation As ComboBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtVehicleMake As TextBox
    Friend WithEvents cmbPreferredTimeSlot As ComboBox
    Friend WithEvents txtCenterAddress As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents txtGST As TextBox
    Friend WithEvents txtHSRPBaseAmount As TextBox
End Class
