<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Insurance_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Insurance_Dash))
        GroupBox1 = New GroupBox()
        txtPremiumTotalAmount = New TextBox()
        txtGST = New TextBox()
        txtServiceCharge = New TextBox()
        txtPremiumAmount = New TextBox()
        Label29 = New Label()
        Label23 = New Label()
        Label1 = New Label()
        Label28 = New Label()
        btnGetDetails = New Button()
        btnCalculate = New Button()
        btnPay = New Button()
        btnReset = New Button()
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
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label16 = New Label()
        Label17 = New Label()
        Label18 = New Label()
        Label19 = New Label()
        Label22 = New Label()
        Label24 = New Label()
        txtVehicleNumber = New TextBox()
        Button6 = New Button()
        Panel1 = New Panel()
        Label25 = New Label()
        Panel2 = New Panel()
        txtRegDate = New TextBox()
        txtChassisNo = New TextBox()
        txtEngineNo = New TextBox()
        txtName = New TextBox()
        txtDOB = New TextBox()
        txtEmail = New TextBox()
        txtGender = New TextBox()
        txtPhoneNumber = New TextBox()
        txtState = New TextBox()
        txtAddress = New TextBox()
        txtPostalCode = New TextBox()
        txtVehicleClass = New TextBox()
        txtColor = New TextBox()
        txtMake = New TextBox()
        txtModel = New TextBox()
        Label21 = New Label()
        txtOldPolicyNumber = New TextBox()
        txtOldInsuranceName = New TextBox()
        cmbNewInsuranceProvider = New ComboBox()
        cmbPolicyMonths = New ComboBox()
        txtNewPolicyNumber = New TextBox()
        Label26 = New Label()
        Timer1 = New Timer(components)
        Label27 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        Panel3 = New Panel()
        GroupBox1.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtPremiumTotalAmount)
        GroupBox1.Controls.Add(txtGST)
        GroupBox1.Controls.Add(txtServiceCharge)
        GroupBox1.Controls.Add(txtPremiumAmount)
        GroupBox1.Controls.Add(Label29)
        GroupBox1.Controls.Add(Label23)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label28)
        GroupBox1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(348, 638)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1430, 232)
        GroupBox1.TabIndex = 245
        GroupBox1.TabStop = False
        GroupBox1.Text = "Calculate Policy Amount"
        ' 
        ' txtPremiumTotalAmount
        ' 
        txtPremiumTotalAmount.BorderStyle = BorderStyle.FixedSingle
        txtPremiumTotalAmount.Enabled = False
        txtPremiumTotalAmount.Location = New Point(526, 169)
        txtPremiumTotalAmount.Name = "txtPremiumTotalAmount"
        txtPremiumTotalAmount.Size = New Size(317, 32)
        txtPremiumTotalAmount.TabIndex = 250
        ' 
        ' txtGST
        ' 
        txtGST.BorderStyle = BorderStyle.FixedSingle
        txtGST.Enabled = False
        txtGST.Location = New Point(526, 122)
        txtGST.Name = "txtGST"
        txtGST.Size = New Size(317, 32)
        txtGST.TabIndex = 250
        ' 
        ' txtServiceCharge
        ' 
        txtServiceCharge.BorderStyle = BorderStyle.FixedSingle
        txtServiceCharge.Enabled = False
        txtServiceCharge.Location = New Point(526, 80)
        txtServiceCharge.Name = "txtServiceCharge"
        txtServiceCharge.Size = New Size(317, 32)
        txtServiceCharge.TabIndex = 250
        ' 
        ' txtPremiumAmount
        ' 
        txtPremiumAmount.BorderStyle = BorderStyle.FixedSingle
        txtPremiumAmount.Enabled = False
        txtPremiumAmount.Location = New Point(526, 37)
        txtPremiumAmount.Name = "txtPremiumAmount"
        txtPremiumAmount.Size = New Size(317, 32)
        txtPremiumAmount.TabIndex = 250
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label29.Location = New Point(304, 138)
        Label29.Name = "Label29"
        Label29.Size = New Size(112, 23)
        Label29.TabIndex = 249
        Label29.Text = "GST @18%"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label23.Location = New Point(275, 86)
        Label23.Name = "Label23"
        Label23.Size = New Size(151, 23)
        Label23.TabIndex = 249
        Label23.Text = "Service Charge"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(250, 178)
        Label1.Name = "Label1"
        Label1.Size = New Size(230, 23)
        Label1.TabIndex = 249
        Label1.Text = "Premium Total Amount"
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label28.Location = New Point(259, 40)
        Label28.Name = "Label28"
        Label28.Size = New Size(176, 23)
        Label28.TabIndex = 249
        Label28.Text = "Premium Amount"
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
        btnGetDetails.Location = New Point(547, 297)
        btnGetDetails.Name = "btnGetDetails"
        btnGetDetails.Size = New Size(146, 37)
        btnGetDetails.TabIndex = 248
        btnGetDetails.Text = "Get Details"
        btnGetDetails.TextAlign = ContentAlignment.MiddleRight
        btnGetDetails.UseVisualStyleBackColor = False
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
        btnCalculate.Location = New Point(1429, 903)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(146, 37)
        btnCalculate.TabIndex = 248
        btnCalculate.Text = "Calculate"
        btnCalculate.TextAlign = ContentAlignment.MiddleRight
        btnCalculate.UseVisualStyleBackColor = False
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
        btnPay.Location = New Point(1581, 903)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(86, 37)
        btnPay.TabIndex = 248
        btnPay.Text = "Pay"
        btnPay.TextAlign = ContentAlignment.MiddleRight
        btnPay.UseVisualStyleBackColor = False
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
        btnReset.Location = New Point(1673, 903)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(105, 37)
        btnReset.TabIndex = 248
        btnReset.Text = "Reset"
        btnReset.TextAlign = ContentAlignment.MiddleRight
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(321, 465)
        Label2.Name = "Label2"
        Label2.Size = New Size(165, 23)
        Label2.TabIndex = 249
        Label2.Text = "Customer_Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(370, 508)
        Label3.Name = "Label3"
        Label3.Size = New Size(56, 23)
        Label3.TabIndex = 249
        Label3.Text = "DOB"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(348, 550)
        Label4.Name = "Label4"
        Label4.Size = New Size(78, 23)
        Label4.TabIndex = 249
        Label4.Text = "Gender"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(361, 592)
        Label5.Name = "Label5"
        Label5.Size = New Size(65, 23)
        Label5.TabIndex = 249
        Label5.Text = "Email"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(333, 265)
        Label6.Name = "Label6"
        Label6.Size = New Size(159, 23)
        Label6.TabIndex = 249
        Label6.Text = "Vehicle Number"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(348, 343)
        Label7.Name = "Label7"
        Label7.Size = New Size(100, 23)
        Label7.TabIndex = 249
        Label7.Text = "Reg_Date"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(338, 386)
        Label8.Name = "Label8"
        Label8.Size = New Size(116, 23)
        Label8.TabIndex = 249
        Label8.Text = "Chassis_No"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(354, 424)
        Label9.Name = "Label9"
        Label9.Size = New Size(111, 23)
        Label9.TabIndex = 249
        Label9.Text = "Engine_No"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(1208, 424)
        Label10.Name = "Label10"
        Label10.Size = New Size(235, 23)
        Label10.TabIndex = 249
        Label10.Text = "New Insurance Provider"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(1261, 464)
        Label11.Name = "Label11"
        Label11.Size = New Size(141, 23)
        Label11.TabIndex = 249
        Label11.Text = "Policy Months"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(775, 274)
        Label12.Name = "Label12"
        Label12.Size = New Size(153, 23)
        Label12.TabIndex = 249
        Label12.Text = "Phone_Number"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(824, 479)
        Label13.Name = "Label13"
        Label13.Size = New Size(59, 23)
        Label13.TabIndex = 249
        Label13.Text = "Color"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(824, 317)
        Label14.Name = "Label14"
        Label14.Size = New Size(60, 23)
        Label14.TabIndex = 249
        Label14.Text = "State"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(823, 523)
        Label15.Name = "Label15"
        Label15.Size = New Size(62, 23)
        Label15.TabIndex = 249
        Label15.Text = "Make"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(802, 357)
        Label16.Name = "Label16"
        Label16.Size = New Size(83, 23)
        Label16.TabIndex = 249
        Label16.Text = "Address"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(818, 565)
        Label17.Name = "Label17"
        Label17.Size = New Size(66, 23)
        Label17.TabIndex = 249
        Label17.Text = "Model"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(788, 399)
        Label18.Name = "Label18"
        Label18.Size = New Size(122, 23)
        Label18.TabIndex = 249
        Label18.Text = "Postal_Code"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label19.Location = New Point(788, 443)
        Label19.Name = "Label19"
        Label19.Size = New Size(136, 23)
        Label19.TabIndex = 249
        Label19.Text = "Vehicle_Class"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(1228, 508)
        Label22.Name = "Label22"
        Label22.Size = New Size(195, 23)
        Label22.TabIndex = 249
        Label22.Text = "New Policy Number"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label24.Location = New Point(1223, 340)
        Label24.Name = "Label24"
        Label24.Size = New Size(190, 23)
        Label24.TabIndex = 249
        Label24.Text = "Old Policy_Number"
        ' 
        ' txtVehicleNumber
        ' 
        txtVehicleNumber.BorderStyle = BorderStyle.FixedSingle
        txtVehicleNumber.Font = New Font("Century Schoolbook", 9F)
        txtVehicleNumber.Location = New Point(516, 265)
        txtVehicleNumber.Name = "txtVehicleNumber"
        txtVehicleNumber.Size = New Size(219, 26)
        txtVehicleNumber.TabIndex = 250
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
        ' Panel1
        ' 
        Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), Image)
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Controls.Add(Button6)
        Panel1.Location = New Point(0, 4)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1942, 97)
        Panel1.TabIndex = 259
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Viner Hand ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label25.Location = New Point(823, 3)
        Label25.Name = "Label25"
        Label25.Size = New Size(257, 48)
        Label25.TabIndex = 0
        Label25.Text = "Insurance Policy"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel2.Controls.Add(Label25)
        Panel2.Location = New Point(0, 97)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1942, 50)
        Panel2.TabIndex = 260
        ' 
        ' txtRegDate
        ' 
        txtRegDate.BorderStyle = BorderStyle.FixedSingle
        txtRegDate.Enabled = False
        txtRegDate.Font = New Font("Century Schoolbook", 9F)
        txtRegDate.Location = New Point(516, 343)
        txtRegDate.Name = "txtRegDate"
        txtRegDate.Size = New Size(219, 26)
        txtRegDate.TabIndex = 261
        ' 
        ' txtChassisNo
        ' 
        txtChassisNo.BorderStyle = BorderStyle.FixedSingle
        txtChassisNo.Enabled = False
        txtChassisNo.Font = New Font("Century Schoolbook", 9F)
        txtChassisNo.Location = New Point(516, 381)
        txtChassisNo.Name = "txtChassisNo"
        txtChassisNo.Size = New Size(219, 26)
        txtChassisNo.TabIndex = 261
        ' 
        ' txtEngineNo
        ' 
        txtEngineNo.BorderStyle = BorderStyle.FixedSingle
        txtEngineNo.Enabled = False
        txtEngineNo.Font = New Font("Century Schoolbook", 9F)
        txtEngineNo.Location = New Point(516, 422)
        txtEngineNo.Name = "txtEngineNo"
        txtEngineNo.Size = New Size(219, 26)
        txtEngineNo.TabIndex = 261
        ' 
        ' txtName
        ' 
        txtName.BorderStyle = BorderStyle.FixedSingle
        txtName.Enabled = False
        txtName.Font = New Font("Century Schoolbook", 9F)
        txtName.Location = New Point(517, 461)
        txtName.Name = "txtName"
        txtName.Size = New Size(219, 26)
        txtName.TabIndex = 261
        ' 
        ' txtDOB
        ' 
        txtDOB.BorderStyle = BorderStyle.FixedSingle
        txtDOB.Enabled = False
        txtDOB.Font = New Font("Century Schoolbook", 9F)
        txtDOB.Location = New Point(516, 504)
        txtDOB.Name = "txtDOB"
        txtDOB.Size = New Size(219, 26)
        txtDOB.TabIndex = 261
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Enabled = False
        txtEmail.Font = New Font("Century Schoolbook", 9F)
        txtEmail.Location = New Point(516, 588)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(219, 26)
        txtEmail.TabIndex = 261
        ' 
        ' txtGender
        ' 
        txtGender.BorderStyle = BorderStyle.FixedSingle
        txtGender.Enabled = False
        txtGender.Font = New Font("Century Schoolbook", 9F)
        txtGender.Location = New Point(516, 546)
        txtGender.Name = "txtGender"
        txtGender.Size = New Size(219, 26)
        txtGender.TabIndex = 261
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.BorderStyle = BorderStyle.FixedSingle
        txtPhoneNumber.Enabled = False
        txtPhoneNumber.Font = New Font("Century Schoolbook", 9F)
        txtPhoneNumber.Location = New Point(957, 276)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(219, 26)
        txtPhoneNumber.TabIndex = 261
        ' 
        ' txtState
        ' 
        txtState.BorderStyle = BorderStyle.FixedSingle
        txtState.Enabled = False
        txtState.Font = New Font("Century Schoolbook", 9F)
        txtState.Location = New Point(957, 313)
        txtState.Name = "txtState"
        txtState.Size = New Size(219, 26)
        txtState.TabIndex = 261
        ' 
        ' txtAddress
        ' 
        txtAddress.BorderStyle = BorderStyle.FixedSingle
        txtAddress.Enabled = False
        txtAddress.Font = New Font("Century Schoolbook", 9F)
        txtAddress.Location = New Point(957, 353)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(219, 26)
        txtAddress.TabIndex = 261
        ' 
        ' txtPostalCode
        ' 
        txtPostalCode.BorderStyle = BorderStyle.FixedSingle
        txtPostalCode.Enabled = False
        txtPostalCode.Font = New Font("Century Schoolbook", 9F)
        txtPostalCode.Location = New Point(957, 395)
        txtPostalCode.Name = "txtPostalCode"
        txtPostalCode.Size = New Size(219, 26)
        txtPostalCode.TabIndex = 261
        ' 
        ' txtVehicleClass
        ' 
        txtVehicleClass.BorderStyle = BorderStyle.FixedSingle
        txtVehicleClass.Enabled = False
        txtVehicleClass.Font = New Font("Century Schoolbook", 9F)
        txtVehicleClass.Location = New Point(957, 439)
        txtVehicleClass.Name = "txtVehicleClass"
        txtVehicleClass.Size = New Size(219, 26)
        txtVehicleClass.TabIndex = 261
        ' 
        ' txtColor
        ' 
        txtColor.BorderStyle = BorderStyle.FixedSingle
        txtColor.Enabled = False
        txtColor.Font = New Font("Century Schoolbook", 9F)
        txtColor.Location = New Point(957, 479)
        txtColor.Name = "txtColor"
        txtColor.Size = New Size(219, 26)
        txtColor.TabIndex = 261
        ' 
        ' txtMake
        ' 
        txtMake.BorderStyle = BorderStyle.FixedSingle
        txtMake.Enabled = False
        txtMake.Font = New Font("Century Schoolbook", 9F)
        txtMake.Location = New Point(957, 524)
        txtMake.Name = "txtMake"
        txtMake.Size = New Size(219, 26)
        txtMake.TabIndex = 261
        ' 
        ' txtModel
        ' 
        txtModel.BorderStyle = BorderStyle.FixedSingle
        txtModel.Enabled = False
        txtModel.Font = New Font("Century Schoolbook", 9F)
        txtModel.Location = New Point(957, 566)
        txtModel.Name = "txtModel"
        txtModel.Size = New Size(219, 26)
        txtModel.TabIndex = 261
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label21.Location = New Point(1221, 385)
        Label21.Name = "Label21"
        Label21.Size = New Size(202, 23)
        Label21.TabIndex = 249
        Label21.Text = "Old Insurance Name"
        ' 
        ' txtOldPolicyNumber
        ' 
        txtOldPolicyNumber.BorderStyle = BorderStyle.FixedSingle
        txtOldPolicyNumber.Enabled = False
        txtOldPolicyNumber.Font = New Font("Century Schoolbook", 9F)
        txtOldPolicyNumber.Location = New Point(1477, 336)
        txtOldPolicyNumber.Name = "txtOldPolicyNumber"
        txtOldPolicyNumber.Size = New Size(301, 26)
        txtOldPolicyNumber.TabIndex = 261
        ' 
        ' txtOldInsuranceName
        ' 
        txtOldInsuranceName.BorderStyle = BorderStyle.FixedSingle
        txtOldInsuranceName.Enabled = False
        txtOldInsuranceName.Font = New Font("Century Schoolbook", 9F)
        txtOldInsuranceName.Location = New Point(1477, 381)
        txtOldInsuranceName.Name = "txtOldInsuranceName"
        txtOldInsuranceName.Size = New Size(301, 26)
        txtOldInsuranceName.TabIndex = 261
        ' 
        ' cmbNewInsuranceProvider
        ' 
        cmbNewInsuranceProvider.BackColor = Color.White
        cmbNewInsuranceProvider.Font = New Font("Century Schoolbook", 9F)
        cmbNewInsuranceProvider.FormattingEnabled = True
        cmbNewInsuranceProvider.Items.AddRange(New Object() {"United India Insurance Company Limited", "National Insurance Company Limited", "ICICI Lombard General Insurance", "Bajaj Allianz General Insurance", "HDFC ERGO General Insurance", "Tata AIG General Insurance", "SBI General Insurance", "Reliance General Insurance", "Kotak Mahindra General Insurance", "ACKO General Insurance", "Shriram General Insurance", "Digit General Insurance"})
        cmbNewInsuranceProvider.Location = New Point(1477, 424)
        cmbNewInsuranceProvider.Name = "cmbNewInsuranceProvider"
        cmbNewInsuranceProvider.Size = New Size(301, 26)
        cmbNewInsuranceProvider.TabIndex = 262
        ' 
        ' cmbPolicyMonths
        ' 
        cmbPolicyMonths.BackColor = Color.White
        cmbPolicyMonths.Font = New Font("Century Schoolbook", 9F)
        cmbPolicyMonths.FormattingEnabled = True
        cmbPolicyMonths.Items.AddRange(New Object() {"6", "12", "18", "24"})
        cmbPolicyMonths.Location = New Point(1477, 462)
        cmbPolicyMonths.Name = "cmbPolicyMonths"
        cmbPolicyMonths.Size = New Size(301, 26)
        cmbPolicyMonths.TabIndex = 262
        ' 
        ' txtNewPolicyNumber
        ' 
        txtNewPolicyNumber.BorderStyle = BorderStyle.FixedSingle
        txtNewPolicyNumber.Enabled = False
        txtNewPolicyNumber.Font = New Font("Century Schoolbook", 9F)
        txtNewPolicyNumber.Location = New Point(1477, 504)
        txtNewPolicyNumber.Name = "txtNewPolicyNumber"
        txtNewPolicyNumber.Size = New Size(301, 26)
        txtNewPolicyNumber.TabIndex = 261
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label26.Location = New Point(1210, 167)
        Label26.Name = "Label26"
        Label26.Size = New Size(0, 23)
        Label26.TabIndex = 263
        ' 
        ' Timer1
        ' 
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label27.Location = New Point(874, 197)
        Label27.Name = "Label27"
        Label27.Size = New Size(185, 48)
        Label27.TabIndex = 264
        Label27.Text = "Insurance"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(763, 925)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(616, 109)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 265
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(54, 274)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(239, 184)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 266
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(0, 806)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(330, 216)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 266
        PictureBox3.TabStop = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel3.Location = New Point(0, 1052)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1942, 50)
        Panel3.TabIndex = 267
        ' 
        ' Insurance_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1942, 1102)
        Controls.Add(Panel3)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Label27)
        Controls.Add(Label26)
        Controls.Add(cmbPolicyMonths)
        Controls.Add(cmbNewInsuranceProvider)
        Controls.Add(txtGender)
        Controls.Add(txtEmail)
        Controls.Add(txtDOB)
        Controls.Add(txtName)
        Controls.Add(txtEngineNo)
        Controls.Add(txtChassisNo)
        Controls.Add(txtModel)
        Controls.Add(txtMake)
        Controls.Add(txtColor)
        Controls.Add(txtVehicleClass)
        Controls.Add(txtPostalCode)
        Controls.Add(txtAddress)
        Controls.Add(txtState)
        Controls.Add(txtNewPolicyNumber)
        Controls.Add(txtOldInsuranceName)
        Controls.Add(txtOldPolicyNumber)
        Controls.Add(txtPhoneNumber)
        Controls.Add(txtRegDate)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Controls.Add(txtVehicleNumber)
        Controls.Add(Label11)
        Controls.Add(Label24)
        Controls.Add(Label19)
        Controls.Add(Label6)
        Controls.Add(Label10)
        Controls.Add(Label18)
        Controls.Add(Label21)
        Controls.Add(Label22)
        Controls.Add(Label5)
        Controls.Add(Label17)
        Controls.Add(Label9)
        Controls.Add(Label16)
        Controls.Add(Label4)
        Controls.Add(Label15)
        Controls.Add(Label8)
        Controls.Add(Label14)
        Controls.Add(Label3)
        Controls.Add(Label13)
        Controls.Add(Label7)
        Controls.Add(Label12)
        Controls.Add(Label2)
        Controls.Add(btnReset)
        Controls.Add(btnPay)
        Controls.Add(btnCalculate)
        Controls.Add(btnGetDetails)
        Controls.Add(GroupBox1)
        Controls.Add(PictureBox3)
        FormBorderStyle = FormBorderStyle.None
        Name = "Insurance_Dash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Insurance_Dash"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnGetDetails As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents btnReset As Button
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
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents txtVehicleNumber As TextBox
    Friend WithEvents Button6 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label25 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtRegDate As TextBox
    Friend WithEvents txtChassisNo As TextBox
    Friend WithEvents txtEngineNo As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtDOB As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtGender As TextBox
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents txtState As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPostalCode As TextBox
    Friend WithEvents txtVehicleClass As TextBox
    Friend WithEvents txtColor As TextBox
    Friend WithEvents txtMake As TextBox
    Friend WithEvents txtModel As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents txtOldPolicyNumber As TextBox
    Friend WithEvents txtOldInsuranceName As TextBox
    Friend WithEvents cmbNewInsuranceProvider As ComboBox
    Friend WithEvents cmbPolicyMonths As ComboBox
    Friend WithEvents txtNewPolicyNumber As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label27 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label28 As Label
    Friend WithEvents txtPremiumTotalAmount As TextBox
    Friend WithEvents txtGST As TextBox
    Friend WithEvents txtServiceCharge As TextBox
    Friend WithEvents txtPremiumAmount As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label1 As Label
End Class
