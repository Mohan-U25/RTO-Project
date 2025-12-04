<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Permit_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Permit_Dash))
        Panel1 = New Panel()
        Button6 = New Button()
        Panel2 = New Panel()
        Label16 = New Label()
        cmbPermitStatus = New ComboBox()
        permit_Id = New Label()
        Permit_status = New Label()
        cmbPermitMode = New ComboBox()
        txtPolicyNumber = New TextBox()
        Tax_Mode = New Label()
        Label1 = New Label()
        GroupBox1 = New GroupBox()
        txtWelfareTax = New TextBox()
        txtGST = New TextBox()
        txtBaseAmount = New TextBox()
        txtTotalAmount = New TextBox()
        Label28 = New Label()
        Label27 = New Label()
        Label26 = New Label()
        Label14 = New Label()
        btnReset = New Button()
        btnPay = New Button()
        btnCalculate = New Button()
        Label3 = New Label()
        Label7 = New Label()
        txtgender = New TextBox()
        txtEmail = New TextBox()
        txtdob = New TextBox()
        txtOwnerName = New TextBox()
        txtEngineNumber = New TextBox()
        txtChassisNumber = New TextBox()
        txtmodel = New TextBox()
        txtVehicleMake = New TextBox()
        Txtcolor = New TextBox()
        txtvehicle_Class = New TextBox()
        txtZipcode = New TextBox()
        txtAddress = New TextBox()
        txtstate = New TextBox()
        txtPhoneNumber = New TextBox()
        txtregistration_date = New TextBox()
        txtRegistrationNumber = New TextBox()
        Label19 = New Label()
        Label6 = New Label()
        Label18 = New Label()
        Label5 = New Label()
        Label17 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label10 = New Label()
        Label15 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label20 = New Label()
        Label21 = New Label()
        Label22 = New Label()
        Label23 = New Label()
        btnGetDetails = New Button()
        txtmfd = New TextBox()
        txtseat = New TextBox()
        Label2 = New Label()
        dtpPermitDate = New DateTimePicker()
        Label4 = New Label()
        Timer1 = New Timer(components)
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        txtrto_Code = New TextBox()
        Label24 = New Label()
        Label25 = New Label()
        txtowner_Ship = New TextBox()
        Panel3 = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        Label16.Size = New Size(118, 48)
        Label16.TabIndex = 0
        Label16.Text = "Permit"
        ' 
        ' cmbPermitStatus
        ' 
        cmbPermitStatus.Font = New Font("Century Schoolbook", 10.2F)
        cmbPermitStatus.FormattingEnabled = True
        cmbPermitStatus.Items.AddRange(New Object() {"Active", "UnActive"})
        cmbPermitStatus.Location = New Point(1340, 534)
        cmbPermitStatus.Name = "cmbPermitStatus"
        cmbPermitStatus.Size = New Size(254, 29)
        cmbPermitStatus.TabIndex = 280
        ' 
        ' permit_Id
        ' 
        permit_Id.AutoSize = True
        permit_Id.Font = New Font("Century Schoolbook", 12F)
        permit_Id.Location = New Point(1168, 440)
        permit_Id.Margin = New Padding(4, 0, 4, 0)
        permit_Id.Name = "permit_Id"
        permit_Id.Size = New Size(156, 23)
        permit_Id.TabIndex = 276
        permit_Id.Text = "Permit Number"
        ' 
        ' Permit_status
        ' 
        Permit_status.AutoSize = True
        Permit_status.Font = New Font("Century Schoolbook", 12F)
        Permit_status.Location = New Point(1167, 534)
        Permit_status.Margin = New Padding(4, 0, 4, 0)
        Permit_status.Name = "Permit_status"
        Permit_status.Size = New Size(141, 23)
        Permit_status.TabIndex = 275
        Permit_status.Text = "Permit_status"
        ' 
        ' cmbPermitMode
        ' 
        cmbPermitMode.BackColor = Color.White
        cmbPermitMode.Font = New Font("Century Schoolbook", 10.2F)
        cmbPermitMode.FormattingEnabled = True
        cmbPermitMode.Items.AddRange(New Object() {"Quarterly", "1 Year", "2 Years", "3 Years"})
        cmbPermitMode.Location = New Point(1340, 490)
        cmbPermitMode.Name = "cmbPermitMode"
        cmbPermitMode.Size = New Size(254, 29)
        cmbPermitMode.TabIndex = 273
        ' 
        ' txtPolicyNumber
        ' 
        txtPolicyNumber.BackColor = Color.White
        txtPolicyNumber.BorderStyle = BorderStyle.FixedSingle
        txtPolicyNumber.Enabled = False
        txtPolicyNumber.Font = New Font("Century Schoolbook", 10.2F)
        txtPolicyNumber.Location = New Point(1340, 440)
        txtPolicyNumber.Name = "txtPolicyNumber"
        txtPolicyNumber.Size = New Size(254, 28)
        txtPolicyNumber.TabIndex = 272
        ' 
        ' Tax_Mode
        ' 
        Tax_Mode.AutoSize = True
        Tax_Mode.Font = New Font("Century Schoolbook", 12F)
        Tax_Mode.Location = New Point(1183, 493)
        Tax_Mode.Name = "Tax_Mode"
        Tax_Mode.Size = New Size(130, 23)
        Tax_Mode.TabIndex = 270
        Tax_Mode.Text = "Permit Mode"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(848, 195)
        Label1.Name = "Label1"
        Label1.Size = New Size(127, 48)
        Label1.TabIndex = 259
        Label1.Text = "Permit"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtWelfareTax)
        GroupBox1.Controls.Add(txtGST)
        GroupBox1.Controls.Add(txtBaseAmount)
        GroupBox1.Controls.Add(txtTotalAmount)
        GroupBox1.Controls.Add(Label28)
        GroupBox1.Controls.Add(Label27)
        GroupBox1.Controls.Add(Label26)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(245, 668)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1395, 240)
        GroupBox1.TabIndex = 284
        GroupBox1.TabStop = False
        GroupBox1.Text = "Calculate Permit Amount"
        ' 
        ' txtWelfareTax
        ' 
        txtWelfareTax.BorderStyle = BorderStyle.FixedSingle
        txtWelfareTax.Enabled = False
        txtWelfareTax.Location = New Point(456, 133)
        txtWelfareTax.Name = "txtWelfareTax"
        txtWelfareTax.Size = New Size(330, 32)
        txtWelfareTax.TabIndex = 286
        ' 
        ' txtGST
        ' 
        txtGST.BorderStyle = BorderStyle.FixedSingle
        txtGST.Enabled = False
        txtGST.Location = New Point(457, 89)
        txtGST.Name = "txtGST"
        txtGST.Size = New Size(330, 32)
        txtGST.TabIndex = 286
        ' 
        ' txtBaseAmount
        ' 
        txtBaseAmount.BorderStyle = BorderStyle.FixedSingle
        txtBaseAmount.Enabled = False
        txtBaseAmount.Location = New Point(457, 45)
        txtBaseAmount.Name = "txtBaseAmount"
        txtBaseAmount.Size = New Size(330, 32)
        txtBaseAmount.TabIndex = 286
        ' 
        ' txtTotalAmount
        ' 
        txtTotalAmount.BorderStyle = BorderStyle.FixedSingle
        txtTotalAmount.Enabled = False
        txtTotalAmount.Location = New Point(456, 175)
        txtTotalAmount.Name = "txtTotalAmount"
        txtTotalAmount.Size = New Size(330, 32)
        txtTotalAmount.TabIndex = 286
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label28.Location = New Point(227, 132)
        Label28.Name = "Label28"
        Label28.Size = New Size(124, 23)
        Label28.TabIndex = 285
        Label28.Text = "Welfare Tax"
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label27.Location = New Point(227, 89)
        Label27.Name = "Label27"
        Label27.Size = New Size(112, 23)
        Label27.TabIndex = 285
        Label27.Text = "GST @18%"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label26.Location = New Point(215, 45)
        Label26.Name = "Label26"
        Label26.Size = New Size(154, 23)
        Label26.TabIndex = 285
        Label26.Text = "Permit Amount"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(261, 177)
        Label14.Name = "Label14"
        Label14.Size = New Size(58, 23)
        Label14.TabIndex = 285
        Label14.Text = "Total"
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
        btnReset.Location = New Point(1538, 922)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(105, 37)
        btnReset.TabIndex = 287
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
        btnPay.ForeColor = Color.White
        btnPay.ImageAlign = ContentAlignment.MiddleLeft
        btnPay.Location = New Point(1446, 922)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(86, 37)
        btnPay.TabIndex = 288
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
        btnCalculate.Location = New Point(1294, 922)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(146, 37)
        btnCalculate.TabIndex = 289
        btnCalculate.Text = "Calculate"
        btnCalculate.TextAlign = ContentAlignment.MiddleRight
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F)
        Label3.Location = New Point(749, 611)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 23)
        Label3.TabIndex = 277
        Label3.Text = "MFD"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(1145, 311)
        Label7.Name = "Label7"
        Label7.Size = New Size(168, 23)
        Label7.TabIndex = 290
        Label7.Text = "Seating Capacity"
        ' 
        ' txtgender
        ' 
        txtgender.BorderStyle = BorderStyle.FixedSingle
        txtgender.Enabled = False
        txtgender.Font = New Font("Century Schoolbook", 10.2F)
        txtgender.Location = New Point(426, 550)
        txtgender.Name = "txtgender"
        txtgender.Size = New Size(219, 28)
        txtgender.TabIndex = 323
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Enabled = False
        txtEmail.Font = New Font("Century Schoolbook", 10.2F)
        txtEmail.Location = New Point(426, 592)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(219, 28)
        txtEmail.TabIndex = 322
        ' 
        ' txtdob
        ' 
        txtdob.BorderStyle = BorderStyle.FixedSingle
        txtdob.Enabled = False
        txtdob.Font = New Font("Century Schoolbook", 10.2F)
        txtdob.Location = New Point(426, 508)
        txtdob.Name = "txtdob"
        txtdob.Size = New Size(219, 28)
        txtdob.TabIndex = 321
        ' 
        ' txtOwnerName
        ' 
        txtOwnerName.BorderStyle = BorderStyle.FixedSingle
        txtOwnerName.Enabled = False
        txtOwnerName.Font = New Font("Century Schoolbook", 10.2F)
        txtOwnerName.Location = New Point(427, 465)
        txtOwnerName.Name = "txtOwnerName"
        txtOwnerName.Size = New Size(219, 28)
        txtOwnerName.TabIndex = 320
        ' 
        ' txtEngineNumber
        ' 
        txtEngineNumber.BorderStyle = BorderStyle.FixedSingle
        txtEngineNumber.Enabled = False
        txtEngineNumber.Font = New Font("Century Schoolbook", 10.2F)
        txtEngineNumber.Location = New Point(426, 426)
        txtEngineNumber.Name = "txtEngineNumber"
        txtEngineNumber.Size = New Size(219, 28)
        txtEngineNumber.TabIndex = 319
        ' 
        ' txtChassisNumber
        ' 
        txtChassisNumber.BorderStyle = BorderStyle.FixedSingle
        txtChassisNumber.Enabled = False
        txtChassisNumber.Font = New Font("Century Schoolbook", 10.2F)
        txtChassisNumber.Location = New Point(426, 385)
        txtChassisNumber.Name = "txtChassisNumber"
        txtChassisNumber.Size = New Size(219, 28)
        txtChassisNumber.TabIndex = 318
        ' 
        ' txtmodel
        ' 
        txtmodel.BorderStyle = BorderStyle.FixedSingle
        txtmodel.Enabled = False
        txtmodel.Font = New Font("Century Schoolbook", 10.2F)
        txtmodel.Location = New Point(883, 563)
        txtmodel.Name = "txtmodel"
        txtmodel.Size = New Size(219, 28)
        txtmodel.TabIndex = 317
        ' 
        ' txtVehicleMake
        ' 
        txtVehicleMake.BorderStyle = BorderStyle.FixedSingle
        txtVehicleMake.Enabled = False
        txtVehicleMake.Font = New Font("Century Schoolbook", 10.2F)
        txtVehicleMake.Location = New Point(883, 521)
        txtVehicleMake.Name = "txtVehicleMake"
        txtVehicleMake.Size = New Size(219, 28)
        txtVehicleMake.TabIndex = 316
        ' 
        ' Txtcolor
        ' 
        Txtcolor.BorderStyle = BorderStyle.FixedSingle
        Txtcolor.Enabled = False
        Txtcolor.Font = New Font("Century Schoolbook", 10.2F)
        Txtcolor.Location = New Point(883, 476)
        Txtcolor.Name = "Txtcolor"
        Txtcolor.Size = New Size(219, 28)
        Txtcolor.TabIndex = 315
        ' 
        ' txtvehicle_Class
        ' 
        txtvehicle_Class.BorderStyle = BorderStyle.FixedSingle
        txtvehicle_Class.Enabled = False
        txtvehicle_Class.Font = New Font("Century Schoolbook", 10.2F)
        txtvehicle_Class.Location = New Point(883, 436)
        txtvehicle_Class.Name = "txtvehicle_Class"
        txtvehicle_Class.Size = New Size(219, 28)
        txtvehicle_Class.TabIndex = 314
        ' 
        ' txtZipcode
        ' 
        txtZipcode.BorderStyle = BorderStyle.FixedSingle
        txtZipcode.Enabled = False
        txtZipcode.Font = New Font("Century Schoolbook", 10.2F)
        txtZipcode.Location = New Point(883, 392)
        txtZipcode.Name = "txtZipcode"
        txtZipcode.Size = New Size(219, 28)
        txtZipcode.TabIndex = 313
        ' 
        ' txtAddress
        ' 
        txtAddress.BorderStyle = BorderStyle.FixedSingle
        txtAddress.Enabled = False
        txtAddress.Font = New Font("Century Schoolbook", 10.2F)
        txtAddress.Location = New Point(883, 350)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(219, 28)
        txtAddress.TabIndex = 312
        ' 
        ' txtstate
        ' 
        txtstate.BorderStyle = BorderStyle.FixedSingle
        txtstate.Enabled = False
        txtstate.Font = New Font("Century Schoolbook", 10.2F)
        txtstate.Location = New Point(883, 310)
        txtstate.Name = "txtstate"
        txtstate.Size = New Size(219, 28)
        txtstate.TabIndex = 311
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.BorderStyle = BorderStyle.FixedSingle
        txtPhoneNumber.Enabled = False
        txtPhoneNumber.Font = New Font("Century Schoolbook", 10.2F)
        txtPhoneNumber.Location = New Point(883, 273)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(219, 28)
        txtPhoneNumber.TabIndex = 310
        ' 
        ' txtregistration_date
        ' 
        txtregistration_date.BorderStyle = BorderStyle.FixedSingle
        txtregistration_date.Enabled = False
        txtregistration_date.Font = New Font("Century Schoolbook", 10.2F)
        txtregistration_date.Location = New Point(426, 347)
        txtregistration_date.Name = "txtregistration_date"
        txtregistration_date.Size = New Size(219, 28)
        txtregistration_date.TabIndex = 309
        ' 
        ' txtRegistrationNumber
        ' 
        txtRegistrationNumber.BorderStyle = BorderStyle.FixedSingle
        txtRegistrationNumber.Font = New Font("Century Schoolbook", 10.2F)
        txtRegistrationNumber.Location = New Point(424, 273)
        txtRegistrationNumber.Name = "txtRegistrationNumber"
        txtRegistrationNumber.Size = New Size(219, 28)
        txtRegistrationNumber.TabIndex = 308
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label19.Location = New Point(714, 440)
        Label19.Name = "Label19"
        Label19.Size = New Size(136, 23)
        Label19.TabIndex = 307
        Label19.Text = "Vehicle_Class"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(241, 273)
        Label6.Name = "Label6"
        Label6.Size = New Size(159, 23)
        Label6.TabIndex = 305
        Label6.Text = "Vehicle Number"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(714, 396)
        Label18.Name = "Label18"
        Label18.Size = New Size(122, 23)
        Label18.TabIndex = 304
        Label18.Text = "Postal_Code"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(271, 596)
        Label5.Name = "Label5"
        Label5.Size = New Size(65, 23)
        Label5.TabIndex = 303
        Label5.Text = "Email"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(744, 562)
        Label17.Name = "Label17"
        Label17.Size = New Size(66, 23)
        Label17.TabIndex = 302
        Label17.Text = "Model"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(264, 428)
        Label9.Name = "Label9"
        Label9.Size = New Size(111, 23)
        Label9.TabIndex = 301
        Label9.Text = "Engine_No"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(728, 354)
        Label8.Name = "Label8"
        Label8.Size = New Size(83, 23)
        Label8.TabIndex = 300
        Label8.Text = "Address"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(258, 554)
        Label10.Name = "Label10"
        Label10.Size = New Size(78, 23)
        Label10.TabIndex = 299
        Label10.Text = "Gender"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(749, 520)
        Label15.Name = "Label15"
        Label15.Size = New Size(62, 23)
        Label15.TabIndex = 298
        Label15.Text = "Make"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(248, 390)
        Label11.Name = "Label11"
        Label11.Size = New Size(116, 23)
        Label11.TabIndex = 297
        Label11.Text = "Chassis_No"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(750, 314)
        Label12.Name = "Label12"
        Label12.Size = New Size(60, 23)
        Label12.TabIndex = 296
        Label12.Text = "State"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(280, 512)
        Label13.Name = "Label13"
        Label13.Size = New Size(56, 23)
        Label13.TabIndex = 295
        Label13.Text = "DOB"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label20.Location = New Point(750, 476)
        Label20.Name = "Label20"
        Label20.Size = New Size(59, 23)
        Label20.TabIndex = 294
        Label20.Text = "Color"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label21.Location = New Point(258, 347)
        Label21.Name = "Label21"
        Label21.Size = New Size(100, 23)
        Label21.TabIndex = 293
        Label21.Text = "Reg_Date"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(701, 271)
        Label22.Name = "Label22"
        Label22.Size = New Size(153, 23)
        Label22.TabIndex = 292
        Label22.Text = "Phone_Number"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label23.Location = New Point(231, 469)
        Label23.Name = "Label23"
        Label23.Size = New Size(165, 23)
        Label23.TabIndex = 306
        Label23.Text = "Customer_Name"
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
        btnGetDetails.Location = New Point(457, 305)
        btnGetDetails.Name = "btnGetDetails"
        btnGetDetails.Size = New Size(146, 37)
        btnGetDetails.TabIndex = 291
        btnGetDetails.Text = "Get Details"
        btnGetDetails.TextAlign = ContentAlignment.MiddleRight
        btnGetDetails.UseVisualStyleBackColor = False
        ' 
        ' txtmfd
        ' 
        txtmfd.BorderStyle = BorderStyle.FixedSingle
        txtmfd.Enabled = False
        txtmfd.Font = New Font("Century Schoolbook", 10.2F)
        txtmfd.Location = New Point(883, 611)
        txtmfd.Name = "txtmfd"
        txtmfd.Size = New Size(219, 28)
        txtmfd.TabIndex = 317
        ' 
        ' txtseat
        ' 
        txtseat.BorderStyle = BorderStyle.FixedSingle
        txtseat.Enabled = False
        txtseat.Font = New Font("Century Schoolbook", 10.2F)
        txtseat.Location = New Point(1340, 308)
        txtseat.Name = "txtseat"
        txtseat.Size = New Size(254, 28)
        txtseat.TabIndex = 310
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F)
        Label2.Location = New Point(1172, 577)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(129, 23)
        Label2.TabIndex = 275
        Label2.Text = "Permit_Date"
        ' 
        ' dtpPermitDate
        ' 
        dtpPermitDate.Location = New Point(1340, 577)
        dtpPermitDate.Name = "dtpPermitDate"
        dtpPermitDate.Size = New Size(254, 27)
        dtpPermitDate.TabIndex = 324
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(1265, 163)
        Label4.Name = "Label4"
        Label4.Size = New Size(0, 23)
        Label4.TabIndex = 325
        ' 
        ' Timer1
        ' 
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(1648, 271)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(266, 209)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 326
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(12, 273)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(220, 111)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 326
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(627, 914)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(612, 116)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 327
        PictureBox3.TabStop = False
        ' 
        ' txtrto_Code
        ' 
        txtrto_Code.BackColor = Color.White
        txtrto_Code.BorderStyle = BorderStyle.FixedSingle
        txtrto_Code.Enabled = False
        txtrto_Code.Font = New Font("Century Schoolbook", 10.2F)
        txtrto_Code.Location = New Point(1340, 356)
        txtrto_Code.Name = "txtrto_Code"
        txtrto_Code.Size = New Size(254, 28)
        txtrto_Code.TabIndex = 329
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label24.Location = New Point(1176, 353)
        Label24.Name = "Label24"
        Label24.Size = New Size(104, 23)
        Label24.TabIndex = 328
        Label24.Text = "RTO Code"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label25.Location = New Point(1135, 393)
        Label25.Name = "Label25"
        Label25.Size = New Size(178, 23)
        Label25.TabIndex = 330
        Label25.Text = "Ownership Status"
        ' 
        ' txtowner_Ship
        ' 
        txtowner_Ship.BackColor = Color.White
        txtowner_Ship.BorderStyle = BorderStyle.FixedSingle
        txtowner_Ship.Enabled = False
        txtowner_Ship.Font = New Font("Century Schoolbook", 10.2F)
        txtowner_Ship.Location = New Point(1340, 396)
        txtowner_Ship.Name = "txtowner_Ship"
        txtowner_Ship.Size = New Size(254, 28)
        txtowner_Ship.TabIndex = 329
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel3.Location = New Point(0, 1052)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1942, 50)
        Panel3.TabIndex = 331
        ' 
        ' Permit_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1942, 1102)
        Controls.Add(Panel3)
        Controls.Add(Label25)
        Controls.Add(txtowner_Ship)
        Controls.Add(txtrto_Code)
        Controls.Add(Label24)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(txtPolicyNumber)
        Controls.Add(Label4)
        Controls.Add(permit_Id)
        Controls.Add(dtpPermitDate)
        Controls.Add(txtgender)
        Controls.Add(txtEmail)
        Controls.Add(txtdob)
        Controls.Add(txtOwnerName)
        Controls.Add(txtEngineNumber)
        Controls.Add(txtChassisNumber)
        Controls.Add(txtmfd)
        Controls.Add(txtmodel)
        Controls.Add(txtVehicleMake)
        Controls.Add(Txtcolor)
        Controls.Add(txtvehicle_Class)
        Controls.Add(txtZipcode)
        Controls.Add(txtAddress)
        Controls.Add(txtstate)
        Controls.Add(txtseat)
        Controls.Add(txtPhoneNumber)
        Controls.Add(txtregistration_date)
        Controls.Add(txtRegistrationNumber)
        Controls.Add(Label19)
        Controls.Add(Label6)
        Controls.Add(Label18)
        Controls.Add(Label5)
        Controls.Add(Label17)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label10)
        Controls.Add(Label15)
        Controls.Add(Label11)
        Controls.Add(Label12)
        Controls.Add(Label13)
        Controls.Add(Label20)
        Controls.Add(Label21)
        Controls.Add(Label22)
        Controls.Add(Label23)
        Controls.Add(btnGetDetails)
        Controls.Add(Label7)
        Controls.Add(btnReset)
        Controls.Add(btnPay)
        Controls.Add(btnCalculate)
        Controls.Add(GroupBox1)
        Controls.Add(cmbPermitStatus)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Permit_status)
        Controls.Add(cmbPermitMode)
        Controls.Add(Tax_Mode)
        Controls.Add(Label1)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Name = "Permit_Dash"
        Text = "Permit_Dash"
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button6 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label16 As Label
    Friend WithEvents cmbPermitStatus As ComboBox
    Friend WithEvents permit_Id As Label
    Friend WithEvents Permit_status As Label
    Friend WithEvents cmbPermitMode As ComboBox
    Friend WithEvents txtPolicyNumber As TextBox
    Friend WithEvents Tax_Mode As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnReset As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtgender As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtdob As TextBox
    Friend WithEvents txtOwnerName As TextBox
    Friend WithEvents txtEngineNumber As TextBox
    Friend WithEvents txtChassisNumber As TextBox
    Friend WithEvents txtmodel As TextBox
    Friend WithEvents txtVehicleMake As TextBox
    Friend WithEvents Txtcolor As TextBox
    Friend WithEvents txtvehicle_Class As TextBox
    Friend WithEvents txtZipcode As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtstate As TextBox
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents txtregistration_date As TextBox
    Friend WithEvents txtRegistrationNumber As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents btnGetDetails As Button
    Friend WithEvents txtmfd As TextBox
    Friend WithEvents txtseat As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpPermitDate As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents txtrto_Code As TextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents txtowner_Ship As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label27 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents txtWelfareTax As TextBox
    Friend WithEvents txtGST As TextBox
    Friend WithEvents txtBaseAmount As TextBox
End Class
