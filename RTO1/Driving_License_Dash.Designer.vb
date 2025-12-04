<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Driving_License_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Driving_License_Dash))
        Panel1 = New Panel()
        Button6 = New Button()
        Panel2 = New Panel()
        Label16 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label17 = New Label()
        Label18 = New Label()
        cmbTimeSlot = New ComboBox()
        dtpAppointmentDate = New DateTimePicker()
        Label13 = New Label()
        Label19 = New Label()
        txtFullName = New TextBox()
        txtAddress = New TextBox()
        txtBloodGroup = New TextBox()
        cmbVehicleClass = New ComboBox()
        txtEmail = New TextBox()
        txtCity = New TextBox()
        txtContactNumber = New TextBox()
        txtState = New TextBox()
        txtRTOName = New TextBox()
        txtPinCode = New TextBox()
        Label20 = New Label()
        txtGST = New TextBox()
        btnReset = New Button()
        btnPay = New Button()
        btnCalculate = New Button()
        PictureBox1 = New PictureBox()
        Timer1 = New Timer(components)
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        Panel3 = New Panel()
        btnGetDetails = New Button()
        txtDOB = New TextBox()
        Label21 = New Label()
        txtNewDLNumber = New TextBox()
        GroupBox1 = New GroupBox()
        txtDLAmount = New TextBox()
        Label22 = New Label()
        txtTotal = New TextBox()
        Label23 = New Label()
        txtOldLicenseID = New TextBox()
        dtpissuedate = New DateTimePicker()
        dtpExpiryDate = New DateTimePicker()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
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
        Label16.Size = New Size(229, 48)
        Label16.TabIndex = 0
        Label16.Text = "Driving license"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(1074, 170)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 23)
        Label1.TabIndex = 259
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(700, 220)
        Label2.Name = "Label2"
        Label2.Size = New Size(462, 48)
        Label2.TabIndex = 260
        Label2.Text = "Renewal of Driving License"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(911, 333)
        Label3.Name = "Label3"
        Label3.Size = New Size(152, 23)
        Label3.TabIndex = 261
        Label3.Text = "Old License_ID"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(390, 330)
        Label4.Name = "Label4"
        Label4.Size = New Size(112, 23)
        Label4.TabIndex = 261
        Label4.Text = "Full_Name"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(410, 434)
        Label5.Name = "Label5"
        Label5.Size = New Size(56, 23)
        Label5.TabIndex = 261
        Label5.Text = "DOB"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(390, 481)
        Label6.Name = "Label6"
        Label6.Size = New Size(83, 23)
        Label6.TabIndex = 261
        Label6.Text = "Address"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(911, 384)
        Label7.Name = "Label7"
        Label7.Size = New Size(124, 23)
        Label7.TabIndex = 261
        Label7.Text = "Issued_Date"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(897, 433)
        Label8.Name = "Label8"
        Label8.Size = New Size(127, 23)
        Label8.TabIndex = 261
        Label8.Text = "Expiry_Date"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(895, 487)
        Label9.Name = "Label9"
        Label9.Size = New Size(129, 23)
        Label9.TabIndex = 261
        Label9.Text = "Blood_Group"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(895, 580)
        Label10.Name = "Label10"
        Label10.Size = New Size(136, 23)
        Label10.TabIndex = 261
        Label10.Text = "Vehicle_Class" & vbTab
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(354, 537)
        Label11.Name = "Label11"
        Label11.Size = New Size(164, 23)
        Label11.TabIndex = 261
        Label11.Text = "Contact Number"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(401, 584)
        Label12.Name = "Label12"
        Label12.Size = New Size(65, 23)
        Label12.TabIndex = 261
        Label12.Text = "Email"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(406, 730)
        Label14.Name = "Label14"
        Label14.Size = New Size(86, 23)
        Label14.TabIndex = 261
        Label14.Text = "PinCode"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(406, 632)
        Label15.Name = "Label15"
        Label15.Size = New Size(60, 23)
        Label15.TabIndex = 261
        Label15.Text = "State"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(417, 676)
        Label17.Name = "Label17"
        Label17.Size = New Size(49, 23)
        Label17.TabIndex = 261
        Label17.Text = "City"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(922, 531)
        Label18.Name = "Label18"
        Label18.Size = New Size(114, 23)
        Label18.TabIndex = 261
        Label18.Text = "RTO Name"
        ' 
        ' cmbTimeSlot
        ' 
        cmbTimeSlot.BackColor = Color.White
        cmbTimeSlot.Cursor = Cursors.Hand
        cmbTimeSlot.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbTimeSlot.FormattingEnabled = True
        cmbTimeSlot.Items.AddRange(New Object() {"10.00AM-11.00AM", "12.00PM-1.00PM", "2.00PM-3.00PM", "4.00PM-5.00PM"})
        cmbTimeSlot.Location = New Point(1090, 662)
        cmbTimeSlot.Name = "cmbTimeSlot"
        cmbTimeSlot.Size = New Size(250, 26)
        cmbTimeSlot.TabIndex = 265
        ' 
        ' dtpAppointmentDate
        ' 
        dtpAppointmentDate.Location = New Point(1090, 620)
        dtpAppointmentDate.Name = "dtpAppointmentDate"
        dtpAppointmentDate.Size = New Size(250, 27)
        dtpAppointmentDate.TabIndex = 264
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(867, 661)
        Label13.Name = "Label13"
        Label13.Size = New Size(202, 23)
        Label13.TabIndex = 262
        Label13.Text = "Preferred_Time_Slot" & vbTab
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label19.Location = New Point(867, 618)
        Label19.Name = "Label19"
        Label19.Size = New Size(185, 23)
        Label19.TabIndex = 263
        Label19.Text = "Appointment_Date"
        ' 
        ' txtFullName
        ' 
        txtFullName.BorderStyle = BorderStyle.FixedSingle
        txtFullName.Location = New Point(568, 331)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(250, 27)
        txtFullName.TabIndex = 266
        ' 
        ' txtAddress
        ' 
        txtAddress.BorderStyle = BorderStyle.FixedSingle
        txtAddress.Enabled = False
        txtAddress.Location = New Point(562, 487)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(250, 27)
        txtAddress.TabIndex = 266
        ' 
        ' txtBloodGroup
        ' 
        txtBloodGroup.BorderStyle = BorderStyle.FixedSingle
        txtBloodGroup.Location = New Point(1090, 481)
        txtBloodGroup.Name = "txtBloodGroup"
        txtBloodGroup.Size = New Size(250, 27)
        txtBloodGroup.TabIndex = 266
        ' 
        ' cmbVehicleClass
        ' 
        cmbVehicleClass.FormattingEnabled = True
        cmbVehicleClass.Items.AddRange(New Object() {"MCWG", "LMV", "HMV", "Commercial"})
        cmbVehicleClass.Location = New Point(1088, 580)
        cmbVehicleClass.Name = "cmbVehicleClass"
        cmbVehicleClass.Size = New Size(250, 28)
        cmbVehicleClass.TabIndex = 268
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Enabled = False
        txtEmail.Location = New Point(556, 590)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(262, 27)
        txtEmail.TabIndex = 266
        ' 
        ' txtCity
        ' 
        txtCity.BorderStyle = BorderStyle.FixedSingle
        txtCity.Enabled = False
        txtCity.Location = New Point(556, 685)
        txtCity.Name = "txtCity"
        txtCity.Size = New Size(262, 27)
        txtCity.TabIndex = 266
        ' 
        ' txtContactNumber
        ' 
        txtContactNumber.BorderStyle = BorderStyle.FixedSingle
        txtContactNumber.Enabled = False
        txtContactNumber.Location = New Point(556, 538)
        txtContactNumber.Name = "txtContactNumber"
        txtContactNumber.Size = New Size(262, 27)
        txtContactNumber.TabIndex = 266
        ' 
        ' txtState
        ' 
        txtState.BorderStyle = BorderStyle.FixedSingle
        txtState.Enabled = False
        txtState.Location = New Point(556, 636)
        txtState.Name = "txtState"
        txtState.Size = New Size(262, 27)
        txtState.TabIndex = 266
        ' 
        ' txtRTOName
        ' 
        txtRTOName.BorderStyle = BorderStyle.FixedSingle
        txtRTOName.Location = New Point(1088, 532)
        txtRTOName.Name = "txtRTOName"
        txtRTOName.Size = New Size(250, 27)
        txtRTOName.TabIndex = 266
        ' 
        ' txtPinCode
        ' 
        txtPinCode.BorderStyle = BorderStyle.FixedSingle
        txtPinCode.Enabled = False
        txtPinCode.Location = New Point(556, 731)
        txtPinCode.Name = "txtPinCode"
        txtPinCode.Size = New Size(262, 27)
        txtPinCode.TabIndex = 266
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label20.Location = New Point(166, 105)
        Label20.Name = "Label20"
        Label20.Size = New Size(112, 23)
        Label20.TabIndex = 261
        Label20.Text = "GST @18%"
        ' 
        ' txtGST
        ' 
        txtGST.BorderStyle = BorderStyle.FixedSingle
        txtGST.Enabled = False
        txtGST.Font = New Font("Century Schoolbook", 10.2F)
        txtGST.Location = New Point(346, 100)
        txtGST.Name = "txtGST"
        txtGST.Size = New Size(307, 28)
        txtGST.TabIndex = 266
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
        btnReset.Location = New Point(1239, 1000)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(105, 37)
        btnReset.TabIndex = 269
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
        btnPay.Location = New Point(1147, 1000)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(86, 37)
        btnPay.TabIndex = 270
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
        btnCalculate.Location = New Point(995, 1000)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(146, 37)
        btnCalculate.TabIndex = 271
        btnCalculate.Text = "Calculate"
        btnCalculate.TextAlign = ContentAlignment.MiddleRight
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(1479, 306)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(388, 208)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 272
        PictureBox1.TabStop = False
        ' 
        ' Timer1
        ' 
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(25, 283)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(308, 166)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 272
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(37, 768)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(252, 233)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 272
        PictureBox3.TabStop = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel3.Location = New Point(0, 1052)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1942, 50)
        Panel3.TabIndex = 273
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
        btnGetDetails.Location = New Point(610, 376)
        btnGetDetails.Name = "btnGetDetails"
        btnGetDetails.Size = New Size(146, 37)
        btnGetDetails.TabIndex = 274
        btnGetDetails.Text = "Get Details"
        btnGetDetails.TextAlign = ContentAlignment.MiddleRight
        btnGetDetails.UseVisualStyleBackColor = False
        ' 
        ' txtDOB
        ' 
        txtDOB.BorderStyle = BorderStyle.FixedSingle
        txtDOB.Enabled = False
        txtDOB.Location = New Point(568, 430)
        txtDOB.Name = "txtDOB"
        txtDOB.Size = New Size(250, 27)
        txtDOB.TabIndex = 266
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label21.Location = New Point(883, 719)
        Label21.Name = "Label21"
        Label21.Size = New Size(169, 23)
        Label21.TabIndex = 262
        Label21.Text = "New DL Number"
        ' 
        ' txtNewDLNumber
        ' 
        txtNewDLNumber.BorderStyle = BorderStyle.FixedSingle
        txtNewDLNumber.Enabled = False
        txtNewDLNumber.Location = New Point(1094, 715)
        txtNewDLNumber.Name = "txtNewDLNumber"
        txtNewDLNumber.Size = New Size(250, 27)
        txtNewDLNumber.TabIndex = 266
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtDLAmount)
        GroupBox1.Controls.Add(Label22)
        GroupBox1.Controls.Add(txtTotal)
        GroupBox1.Controls.Add(Label23)
        GroupBox1.Controls.Add(txtGST)
        GroupBox1.Controls.Add(Label20)
        GroupBox1.Font = New Font("Script MT Bold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(354, 787)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(990, 207)
        GroupBox1.TabIndex = 275
        GroupBox1.TabStop = False
        GroupBox1.Text = "Total Amount To Be paid"
        ' 
        ' txtDLAmount
        ' 
        txtDLAmount.BorderStyle = BorderStyle.FixedSingle
        txtDLAmount.Enabled = False
        txtDLAmount.Font = New Font("Century Schoolbook", 10.2F)
        txtDLAmount.Location = New Point(346, 45)
        txtDLAmount.Name = "txtDLAmount"
        txtDLAmount.Size = New Size(307, 28)
        txtDLAmount.TabIndex = 266
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(166, 57)
        Label22.Name = "Label22"
        Label22.Size = New Size(125, 23)
        Label22.TabIndex = 261
        Label22.Text = "DL Amount "
        ' 
        ' txtTotal
        ' 
        txtTotal.BorderStyle = BorderStyle.FixedSingle
        txtTotal.Enabled = False
        txtTotal.Font = New Font("Century Schoolbook", 10.2F)
        txtTotal.Location = New Point(346, 149)
        txtTotal.Name = "txtTotal"
        txtTotal.Size = New Size(307, 28)
        txtTotal.TabIndex = 266
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label23.Location = New Point(124, 161)
        Label23.Name = "Label23"
        Label23.Size = New Size(190, 23)
        Label23.TabIndex = 261
        Label23.Text = "Amount To Be Paid" & vbTab
        ' 
        ' txtOldLicenseID
        ' 
        txtOldLicenseID.BorderStyle = BorderStyle.FixedSingle
        txtOldLicenseID.Location = New Point(1090, 335)
        txtOldLicenseID.Name = "txtOldLicenseID"
        txtOldLicenseID.Size = New Size(250, 27)
        txtOldLicenseID.TabIndex = 266
        ' 
        ' dtpissuedate
        ' 
        dtpissuedate.Location = New Point(1088, 386)
        dtpissuedate.Name = "dtpissuedate"
        dtpissuedate.Size = New Size(250, 27)
        dtpissuedate.TabIndex = 264
        ' 
        ' dtpExpiryDate
        ' 
        dtpExpiryDate.Location = New Point(1088, 434)
        dtpExpiryDate.Name = "dtpExpiryDate"
        dtpExpiryDate.Size = New Size(250, 27)
        dtpExpiryDate.TabIndex = 264
        ' 
        ' Driving_License_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1942, 1102)
        Controls.Add(GroupBox1)
        Controls.Add(btnGetDetails)
        Controls.Add(Panel3)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(btnReset)
        Controls.Add(btnPay)
        Controls.Add(btnCalculate)
        Controls.Add(cmbVehicleClass)
        Controls.Add(txtPinCode)
        Controls.Add(txtState)
        Controls.Add(txtContactNumber)
        Controls.Add(txtAddress)
        Controls.Add(txtNewDLNumber)
        Controls.Add(txtRTOName)
        Controls.Add(txtCity)
        Controls.Add(txtBloodGroup)
        Controls.Add(txtEmail)
        Controls.Add(txtDOB)
        Controls.Add(txtFullName)
        Controls.Add(txtOldLicenseID)
        Controls.Add(cmbTimeSlot)
        Controls.Add(dtpExpiryDate)
        Controls.Add(dtpissuedate)
        Controls.Add(dtpAppointmentDate)
        Controls.Add(Label21)
        Controls.Add(Label13)
        Controls.Add(Label19)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label18)
        Controls.Add(Label17)
        Controls.Add(Label14)
        Controls.Add(Label12)
        Controls.Add(Label15)
        Controls.Add(Label11)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Name = "Driving_License_Dash"
        Text = "Driving_License_Dash"
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button6 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label16 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents cmbTimeSlot As ComboBox
    Friend WithEvents dtpAppointmentDate As DateTimePicker
    Friend WithEvents Label13 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtBloodGroup As TextBox
    Friend WithEvents cmbVehicleClass As ComboBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtCity As TextBox
    Friend WithEvents txtContactNumber As TextBox
    Friend WithEvents txtState As TextBox
    Friend WithEvents txtRTOName As TextBox
    Friend WithEvents txtPinCode As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents txtGST As TextBox
    Friend WithEvents btnReset As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnGetDetails As Button
    Friend WithEvents txtDOB As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents txtNewDLNumber As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtDLAmount As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents txtOldLicenseID As TextBox
    Friend WithEvents dtpissuedate As DateTimePicker
    Friend WithEvents dtpExpiryDate As DateTimePicker
End Class
