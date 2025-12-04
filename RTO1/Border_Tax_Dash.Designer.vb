<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Border_Tax_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Border_Tax_Dash))
        btnReset = New Button()
        btnPay = New Button()
        Label3 = New Label()
        Label2 = New Label()
        Label7 = New Label()
        Permit_No = New Label()
        Permit_Validity = New Label()
        dtpTaxUpto = New DateTimePicker()
        dtpTaxFrom = New DateTimePicker()
        Label5 = New Label()
        pa = New Label()
        PAV = New Label()
        Label4 = New Label()
        Checkpost__Name = New Label()
        cmbTaxMode = New ComboBox()
        cmbcheck = New ComboBox()
        cmbDistrict = New ComboBox()
        txtPermitType = New ComboBox()
        txtIssuingAuthority = New TextBox()
        txtTaxAmount = New TextBox()
        txtPermitNo = New TextBox()
        txtAdditionalSeat = New TextBox()
        txtSleeperCapacity = New TextBox()
        txtregnodate = New TextBox()
        txtPermitAuthNo = New TextBox()
        txtSeatingCapacity = New TextBox()
        txtVehicleClass = New TextBox()
        txtVehicleType = New TextBox()
        txtMobileNo = New TextBox()
        txtchassisno = New TextBox()
        txtFromState = New TextBox()
        txtOwnerName = New TextBox()
        txtVehicleNo = New TextBox()
        Fitness_Validity = New Label()
        Tax_Upto = New Label()
        Vehicle_Class = New Label()
        Tax_From = New Label()
        Vehicle_Type = New Label()
        Issuing_Authority = New Label()
        Insurance_Validity = New Label()
        Tax_Mode = New Label()
        btnGetDetail = New Button()
        Permit_Type = New Label()
        From_State = New Label()
        Mobile_No = New Label()
        Owner_Name = New Label()
        Registration_Date = New Label()
        Chassis_No = New Label()
        Vehicle_No = New Label()
        btnCalculateTax = New Button()
        GroupBox1 = New GroupBox()
        Label10 = New Label()
        Label9 = New Label()
        txtTotalAmount = New TextBox()
        txtGST = New TextBox()
        Panel1 = New Panel()
        Button6 = New Button()
        Panel2 = New Panel()
        Label16 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        Timer1 = New Timer(components)
        PictureBox3 = New PictureBox()
        Label8 = New Label()
        Panel3 = New Panel()
        txtAdditionalSleep = New TextBox()
        Label6 = New Label()
        dtpInsurance = New DateTimePicker()
        dtpFitness = New DateTimePicker()
        dtpPermitAuthValid = New DateTimePicker()
        dtpPermitValid = New DateTimePicker()
        GroupBox1.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(255))
        btnReset.BackgroundImage = CType(resources.GetObject("btnReset.BackgroundImage"), Image)
        btnReset.BackgroundImageLayout = ImageLayout.None
        btnReset.Cursor = Cursors.Hand
        btnReset.FlatAppearance.BorderSize = 0
        btnReset.FlatStyle = FlatStyle.Flat
        btnReset.Font = New Font("Century Schoolbook", 10.8F)
        btnReset.ForeColor = Color.Black
        btnReset.Location = New Point(1569, 974)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(93, 38)
        btnReset.TabIndex = 10
        btnReset.Text = "Reset"
        btnReset.TextAlign = ContentAlignment.MiddleRight
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' btnPay
        ' 
        btnPay.BackColor = Color.DimGray
        btnPay.BackgroundImage = CType(resources.GetObject("btnPay.BackgroundImage"), Image)
        btnPay.BackgroundImageLayout = ImageLayout.None
        btnPay.Cursor = Cursors.Hand
        btnPay.FlatAppearance.BorderSize = 0
        btnPay.FlatStyle = FlatStyle.Flat
        btnPay.Font = New Font("Century Schoolbook", 10.8F)
        btnPay.ForeColor = Color.White
        btnPay.Location = New Point(1436, 973)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(127, 37)
        btnPay.TabIndex = 9
        btnPay.Text = "Pay Tax"
        btnPay.TextAlign = ContentAlignment.MiddleRight
        btnPay.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 10.2F)
        Label3.Location = New Point(658, 518)
        Label3.Name = "Label3"
        Label3.Size = New Size(145, 21)
        Label3.TabIndex = 85
        Label3.Text = "Sleeper Capacity"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 10.2F)
        Label2.Location = New Point(295, 518)
        Label2.Name = "Label2"
        Label2.Size = New Size(292, 21)
        Label2.TabIndex = 84
        Label2.Text = "Seating Capacity (Including Driver)"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 10.2F)
        Label7.Location = New Point(981, 532)
        Label7.Name = "Label7"
        Label7.Size = New Size(236, 21)
        Label7.TabIndex = 83
        Label7.Text = "Additional Seating Capacity."
        ' 
        ' Permit_No
        ' 
        Permit_No.AutoSize = True
        Permit_No.Font = New Font("Century Schoolbook", 10.2F)
        Permit_No.Location = New Point(1327, 713)
        Permit_No.Name = "Permit_No"
        Permit_No.Size = New Size(93, 21)
        Permit_No.TabIndex = 81
        Permit_No.Text = "Permit No"
        ' 
        ' Permit_Validity
        ' 
        Permit_Validity.AutoSize = True
        Permit_Validity.Font = New Font("Century Schoolbook", 10.2F)
        Permit_Validity.Location = New Point(978, 716)
        Permit_Validity.Name = "Permit_Validity"
        Permit_Validity.Size = New Size(132, 21)
        Permit_Validity.TabIndex = 80
        Permit_Validity.Text = "Permit Validity"
        ' 
        ' dtpTaxUpto
        ' 
        dtpTaxUpto.Location = New Point(1327, 674)
        dtpTaxUpto.Name = "dtpTaxUpto"
        dtpTaxUpto.Size = New Size(314, 27)
        dtpTaxUpto.TabIndex = 7
        ' 
        ' dtpTaxFrom
        ' 
        dtpTaxFrom.Location = New Point(978, 677)
        dtpTaxFrom.Name = "dtpTaxFrom"
        dtpTaxFrom.Size = New Size(306, 27)
        dtpTaxFrom.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 10.2F)
        Label5.Location = New Point(295, 713)
        Label5.Name = "Label5"
        Label5.Size = New Size(174, 21)
        Label5.TabIndex = 77
        Label5.Text = "District / RTO Name"
        ' 
        ' pa
        ' 
        pa.AutoSize = True
        pa.Font = New Font("Century Schoolbook", 10.2F)
        pa.Location = New Point(295, 640)
        pa.Name = "pa"
        pa.Size = New Size(207, 21)
        pa.TabIndex = 76
        pa.Text = "Permit Authorization No"
        ' 
        ' PAV
        ' 
        PAV.AutoSize = True
        PAV.Font = New Font("Century Schoolbook", 10.2F)
        PAV.Location = New Point(623, 640)
        PAV.Name = "PAV"
        PAV.Size = New Size(246, 21)
        PAV.TabIndex = 75
        PAV.Text = "Permit Authorization Validity"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(217, 35)
        Label4.Name = "Label4"
        Label4.Size = New Size(126, 22)
        Label4.TabIndex = 74
        Label4.Text = "Total Amount"
        ' 
        ' Checkpost__Name
        ' 
        Checkpost__Name.AutoSize = True
        Checkpost__Name.Font = New Font("Century Schoolbook", 10.2F)
        Checkpost__Name.Location = New Point(623, 713)
        Checkpost__Name.Name = "Checkpost__Name"
        Checkpost__Name.Size = New Size(145, 21)
        Checkpost__Name.TabIndex = 73
        Checkpost__Name.Text = "Checkpost Name"
        ' 
        ' cmbTaxMode
        ' 
        cmbTaxMode.FormattingEnabled = True
        cmbTaxMode.Items.AddRange(New Object() {"WEEKLY", "MONTHLY", "QUARTERLY"})
        cmbTaxMode.Location = New Point(1327, 607)
        cmbTaxMode.Name = "cmbTaxMode"
        cmbTaxMode.Size = New Size(311, 28)
        cmbTaxMode.TabIndex = 5
        ' 
        ' cmbcheck
        ' 
        cmbcheck.FormattingEnabled = True
        cmbcheck.Items.AddRange(New Object() {"ARTO,ALAND (I/C)", "ARTO,ALAND (O/G)", "ARTO,ANMOD (I/C)", "ARTO,ANMOD (O/G)", "ARTO,ATTIBELE (I/C)", "ARTO,ATTIBELE (O/G)", "ARTO,BAGEPALLI (I/C)", "ARTO,BAGEPALLI (O/G)", "ARTO,DHOLKHED (I/C)", "ARTO,DHOLKHED (O/G)", "ARTO,GUNDLUPET (I/C)", "ARTO,GUNDLUPET (O/G)", "ARTO,HAGARI (I/C)", "ARTO,HAGARI (O/G)", "ARTO,HUMNABAD (I/C)", "ARTO,HUMNABAD(O/G)", "ARTO,KAGAWADA (I/C)", "ARTO,KAGAWADA (O/G)", "ARTO,KOGNALLI (I/C)", "ARTO,KOGNALLI (O/G)", "ARTO,NANGLI (I/C)", "ARTO,NANGLI (O/G)", "ARTO,PUNAJANUR (I/C)", "ARTO,PUNAJANUR", "ARTO,TALAPADI (I/C)", "ARTO,TALAPADI (O/G)", "GOWRIBIDANUR C.P. (I/C)", "GOWRIBIDANUR C.P. (O/G)", "RAYALPADU (I/C)", "RAYALPADU (O/G)", "COIMBATORE WEST (I/C)", "COIMBATORE WEST (O/G)", "GOBICHETTIPALAYAM (I/C)", "GOBICHETTIPALAYAM (O/G)", "HOSUR (I/C)", "HOSUR (O/G)", "KRISHNAGIRI (I/C)", "KRISHNAGIRI (O/G)", "MARTHANDAM (I/C)", "MARTHANDAM (O/G)", "OOTY (I/C)", "OOTY (O/G)", "PETHIKUPPAM (I/C)", "PETHIKUPPAM (O/G)", "POLLACHI (I/C)", "POLLACHI", "POONAMALLEE (I/C)", "POONAMALLEE", "TENKASI (I/C)", "TENKASI (O/G)", "THENI (I/C)", "THENI (O/G)", "THIRUVALLUR (I/C)", "THIRUVALLUR (O/G)", "TINDIVANAM (I/C)", "TINDIVANAM (O/G)", "VELLORE (I/C)", "VELLORE (O/G)", "IDUKKI (I/C)", "IDUKKI (O/G)", "KANNUR (I/C)", "KANNUR (O/G)", "KASARGODE (I/C)", "KASARGODE (O/G)", "KOLLAM (I/C)", "KOLLAM (O/G)", "MALAPPURAM", "MALAPPURAM (O/G)", "PALAKKAD (I/C)", "PALAKKAD (O/G)", "THIRUVANANTHAPURAM (I/C)", "THIRUVANANTHAPURAM (O/G)", "WAYANAD (I/C)", "WAYANAD (O/G)"})
        cmbcheck.Location = New Point(623, 737)
        cmbcheck.Name = "cmbcheck"
        cmbcheck.Size = New Size(310, 28)
        cmbcheck.TabIndex = 4
        ' 
        ' cmbDistrict
        ' 
        cmbDistrict.FormattingEnabled = True
        cmbDistrict.Items.AddRange(New Object() {"ARTO,ALAND", "ARTO,ANMOD", "ARTO,ATTIBELE", "ARTO,BAGEPALLI", "ARTO,DHOLKHED", "ARTO,GUNDLUPET", "ARTO,HAGARI", "ARTO,HUMNABAD", "ARTO,KAGAWADA", "ARTO,KOGNALLI", "ARTO,NANGLI", "ARTO,PUNAJANUR", "ARTO,TALAPADI", "GOWRIBIDANUR C.P.", "RAYALPADU", "COIMBATORE WEST", "GOBICHETTIPALAYAM", "HOSUR", "KRISHNAGIRI", "MARTHANDAM", "OOTY", "PETHIKUPPAM", "POLLACHI", "POONAMALLEE", "TENKASI", "THENI", "THIRUVALLUR", "TINDIVANAM", "VELLORE", "IDUKKI", "KANNUR", "KASARGODE", "KOLLAM", "MALAPPURAM", "PALAKKAD", "THIRUVANANTHAPURAM", "WAYANAD"})
        cmbDistrict.Location = New Point(295, 737)
        cmbDistrict.Name = "cmbDistrict"
        cmbDistrict.Size = New Size(295, 28)
        cmbDistrict.TabIndex = 3
        ' 
        ' txtPermitType
        ' 
        txtPermitType.FormattingEnabled = True
        txtPermitType.Items.AddRange(New Object() {"CONTRACT CARRIAGE PERMIT", "ALL INDIA TOURIST PERMIT"})
        txtPermitType.Location = New Point(1038, 479)
        txtPermitType.Name = "txtPermitType"
        txtPermitType.Size = New Size(247, 28)
        txtPermitType.TabIndex = 69
        ' 
        ' txtIssuingAuthority
        ' 
        txtIssuingAuthority.BorderStyle = BorderStyle.FixedSingle
        txtIssuingAuthority.Font = New Font("Century Schoolbook", 9F)
        txtIssuingAuthority.Location = New Point(1328, 476)
        txtIssuingAuthority.Name = "txtIssuingAuthority"
        txtIssuingAuthority.Size = New Size(245, 26)
        txtIssuingAuthority.TabIndex = 67
        ' 
        ' txtTaxAmount
        ' 
        txtTaxAmount.BorderStyle = BorderStyle.FixedSingle
        txtTaxAmount.Enabled = False
        txtTaxAmount.Font = New Font("Century Schoolbook", 9F)
        txtTaxAmount.Location = New Point(382, 119)
        txtTaxAmount.Name = "txtTaxAmount"
        txtTaxAmount.Size = New Size(311, 26)
        txtTaxAmount.TabIndex = 66
        ' 
        ' txtPermitNo
        ' 
        txtPermitNo.BorderStyle = BorderStyle.FixedSingle
        txtPermitNo.Font = New Font("Century Schoolbook", 9F)
        txtPermitNo.Location = New Point(1327, 740)
        txtPermitNo.Name = "txtPermitNo"
        txtPermitNo.Size = New Size(310, 26)
        txtPermitNo.TabIndex = 65
        ' 
        ' txtAdditionalSeat
        ' 
        txtAdditionalSeat.BackColor = Color.White
        txtAdditionalSeat.BorderStyle = BorderStyle.FixedSingle
        txtAdditionalSeat.Font = New Font("Century Schoolbook", 9F)
        txtAdditionalSeat.ForeColor = SystemColors.WindowText
        txtAdditionalSeat.Location = New Point(978, 560)
        txtAdditionalSeat.Name = "txtAdditionalSeat"
        txtAdditionalSeat.Size = New Size(302, 26)
        txtAdditionalSeat.TabIndex = 62
        txtAdditionalSeat.Text = "0"
        ' 
        ' txtSleeperCapacity
        ' 
        txtSleeperCapacity.BackColor = Color.White
        txtSleeperCapacity.BorderStyle = BorderStyle.FixedSingle
        txtSleeperCapacity.Font = New Font("Century Schoolbook", 9F)
        txtSleeperCapacity.ForeColor = SystemColors.WindowText
        txtSleeperCapacity.Location = New Point(623, 546)
        txtSleeperCapacity.Name = "txtSleeperCapacity"
        txtSleeperCapacity.Size = New Size(309, 26)
        txtSleeperCapacity.TabIndex = 61
        txtSleeperCapacity.Text = "0"
        ' 
        ' txtregnodate
        ' 
        txtregnodate.BorderStyle = BorderStyle.FixedSingle
        txtregnodate.Font = New Font("Century Schoolbook", 9F)
        txtregnodate.Location = New Point(981, 612)
        txtregnodate.Name = "txtregnodate"
        txtregnodate.Size = New Size(303, 26)
        txtregnodate.TabIndex = 60
        ' 
        ' txtPermitAuthNo
        ' 
        txtPermitAuthNo.BorderStyle = BorderStyle.FixedSingle
        txtPermitAuthNo.Font = New Font("Century Schoolbook", 9F)
        txtPermitAuthNo.Location = New Point(295, 664)
        txtPermitAuthNo.Name = "txtPermitAuthNo"
        txtPermitAuthNo.Size = New Size(295, 26)
        txtPermitAuthNo.TabIndex = 58
        ' 
        ' txtSeatingCapacity
        ' 
        txtSeatingCapacity.BorderStyle = BorderStyle.FixedSingle
        txtSeatingCapacity.Font = New Font("Century Schoolbook", 9F)
        txtSeatingCapacity.Location = New Point(295, 542)
        txtSeatingCapacity.Name = "txtSeatingCapacity"
        txtSeatingCapacity.Size = New Size(295, 26)
        txtSeatingCapacity.TabIndex = 57
        ' 
        ' txtVehicleClass
        ' 
        txtVehicleClass.BorderStyle = BorderStyle.FixedSingle
        txtVehicleClass.Enabled = False
        txtVehicleClass.Font = New Font("Century Schoolbook", 9F)
        txtVehicleClass.Location = New Point(685, 479)
        txtVehicleClass.Name = "txtVehicleClass"
        txtVehicleClass.Size = New Size(310, 26)
        txtVehicleClass.TabIndex = 55
        ' 
        ' txtVehicleType
        ' 
        txtVehicleType.BackColor = Color.White
        txtVehicleType.BorderStyle = BorderStyle.FixedSingle
        txtVehicleType.Enabled = False
        txtVehicleType.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtVehicleType.Location = New Point(302, 476)
        txtVehicleType.Name = "txtVehicleType"
        txtVehicleType.Size = New Size(371, 26)
        txtVehicleType.TabIndex = 54
        txtVehicleType.Text = "CONTRACT CARRIAGE/PASSENGER VEHICLES"
        ' 
        ' txtMobileNo
        ' 
        txtMobileNo.BorderStyle = BorderStyle.FixedSingle
        txtMobileNo.Enabled = False
        txtMobileNo.Font = New Font("Century Schoolbook", 9F)
        txtMobileNo.Location = New Point(309, 408)
        txtMobileNo.Name = "txtMobileNo"
        txtMobileNo.Size = New Size(519, 26)
        txtMobileNo.TabIndex = 53
        ' 
        ' txtchassisno
        ' 
        txtchassisno.BorderStyle = BorderStyle.FixedSingle
        txtchassisno.Enabled = False
        txtchassisno.Font = New Font("Century Schoolbook", 9F)
        txtchassisno.Location = New Point(309, 347)
        txtchassisno.Name = "txtchassisno"
        txtchassisno.Size = New Size(519, 26)
        txtchassisno.TabIndex = 52
        ' 
        ' txtFromState
        ' 
        txtFromState.BorderStyle = BorderStyle.FixedSingle
        txtFromState.Enabled = False
        txtFromState.Font = New Font("Century Schoolbook", 9F)
        txtFromState.Location = New Point(1075, 395)
        txtFromState.Name = "txtFromState"
        txtFromState.Size = New Size(505, 26)
        txtFromState.TabIndex = 2
        ' 
        ' txtOwnerName
        ' 
        txtOwnerName.BorderStyle = BorderStyle.FixedSingle
        txtOwnerName.Enabled = False
        txtOwnerName.Font = New Font("Century Schoolbook", 9F)
        txtOwnerName.Location = New Point(1075, 337)
        txtOwnerName.Name = "txtOwnerName"
        txtOwnerName.Size = New Size(505, 26)
        txtOwnerName.TabIndex = 50
        ' 
        ' txtVehicleNo
        ' 
        txtVehicleNo.BorderStyle = BorderStyle.FixedSingle
        txtVehicleNo.Font = New Font("Century Schoolbook", 9F)
        txtVehicleNo.Location = New Point(309, 286)
        txtVehicleNo.Name = "txtVehicleNo"
        txtVehicleNo.Size = New Size(519, 26)
        txtVehicleNo.TabIndex = 0
        ' 
        ' Fitness_Validity
        ' 
        Fitness_Validity.AutoSize = True
        Fitness_Validity.Font = New Font("Century Schoolbook", 10.2F)
        Fitness_Validity.Location = New Point(623, 575)
        Fitness_Validity.Name = "Fitness_Validity"
        Fitness_Validity.Size = New Size(135, 21)
        Fitness_Validity.TabIndex = 48
        Fitness_Validity.Text = "Fitness Validity"
        ' 
        ' Tax_Upto
        ' 
        Tax_Upto.AutoSize = True
        Tax_Upto.Font = New Font("Century Schoolbook", 10.2F)
        Tax_Upto.Location = New Point(1327, 650)
        Tax_Upto.Name = "Tax_Upto"
        Tax_Upto.Size = New Size(84, 21)
        Tax_Upto.TabIndex = 47
        Tax_Upto.Text = "Tax Upto"
        ' 
        ' Vehicle_Class
        ' 
        Vehicle_Class.AutoSize = True
        Vehicle_Class.Font = New Font("Century Schoolbook", 10.2F)
        Vehicle_Class.Location = New Point(688, 455)
        Vehicle_Class.Name = "Vehicle_Class"
        Vehicle_Class.Size = New Size(115, 21)
        Vehicle_Class.TabIndex = 46
        Vehicle_Class.Text = "Vehicle Class"
        ' 
        ' Tax_From
        ' 
        Tax_From.AutoSize = True
        Tax_From.Font = New Font("Century Schoolbook", 10.2F)
        Tax_From.Location = New Point(981, 653)
        Tax_From.Name = "Tax_From"
        Tax_From.Size = New Size(87, 21)
        Tax_From.TabIndex = 45
        Tax_From.Text = "Tax From"
        ' 
        ' Vehicle_Type
        ' 
        Vehicle_Type.AutoSize = True
        Vehicle_Type.Font = New Font("Century Schoolbook", 10.2F)
        Vehicle_Type.Location = New Point(302, 451)
        Vehicle_Type.Name = "Vehicle_Type"
        Vehicle_Type.Size = New Size(112, 21)
        Vehicle_Type.TabIndex = 44
        Vehicle_Type.Text = "Vehicle Type"
        ' 
        ' Issuing_Authority
        ' 
        Issuing_Authority.AutoSize = True
        Issuing_Authority.Font = New Font("Century Schoolbook", 10.2F)
        Issuing_Authority.Location = New Point(1328, 453)
        Issuing_Authority.Name = "Issuing_Authority"
        Issuing_Authority.Size = New Size(149, 21)
        Issuing_Authority.TabIndex = 43
        Issuing_Authority.Text = "Issuing Authority"
        ' 
        ' Insurance_Validity
        ' 
        Insurance_Validity.AutoSize = True
        Insurance_Validity.Font = New Font("Century Schoolbook", 10.2F)
        Insurance_Validity.Location = New Point(295, 575)
        Insurance_Validity.Name = "Insurance_Validity"
        Insurance_Validity.Size = New Size(156, 21)
        Insurance_Validity.TabIndex = 42
        Insurance_Validity.Text = "Insurance Validity"
        ' 
        ' Tax_Mode
        ' 
        Tax_Mode.AutoSize = True
        Tax_Mode.Font = New Font("Century Schoolbook", 10.2F)
        Tax_Mode.Location = New Point(1327, 585)
        Tax_Mode.Name = "Tax_Mode"
        Tax_Mode.Size = New Size(88, 21)
        Tax_Mode.TabIndex = 41
        Tax_Mode.Text = "Tax Mode"
        ' 
        ' btnGetDetail
        ' 
        btnGetDetail.BackColor = Color.Blue
        btnGetDetail.BackgroundImage = CType(resources.GetObject("btnGetDetail.BackgroundImage"), Image)
        btnGetDetail.BackgroundImageLayout = ImageLayout.None
        btnGetDetail.Cursor = Cursors.Hand
        btnGetDetail.FlatAppearance.BorderSize = 0
        btnGetDetail.FlatStyle = FlatStyle.Flat
        btnGetDetail.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnGetDetail.ForeColor = Color.White
        btnGetDetail.Location = New Point(933, 278)
        btnGetDetail.Name = "btnGetDetail"
        btnGetDetail.Size = New Size(142, 37)
        btnGetDetail.TabIndex = 1
        btnGetDetail.Text = "Get Detail"
        btnGetDetail.TextAlign = ContentAlignment.MiddleRight
        btnGetDetail.UseVisualStyleBackColor = False
        ' 
        ' Permit_Type
        ' 
        Permit_Type.AutoSize = True
        Permit_Type.Font = New Font("Century Schoolbook", 10.2F)
        Permit_Type.Location = New Point(1038, 439)
        Permit_Type.Name = "Permit_Type"
        Permit_Type.Size = New Size(109, 21)
        Permit_Type.TabIndex = 39
        Permit_Type.Text = "Permit Type"
        ' 
        ' From_State
        ' 
        From_State.AutoSize = True
        From_State.Font = New Font("Century Schoolbook", 10.2F)
        From_State.Location = New Point(937, 403)
        From_State.Name = "From_State"
        From_State.Size = New Size(101, 21)
        From_State.TabIndex = 38
        From_State.Text = "From State"
        ' 
        ' Mobile_No
        ' 
        Mobile_No.AutoSize = True
        Mobile_No.Font = New Font("Century Schoolbook", 10.2F)
        Mobile_No.Location = New Point(309, 384)
        Mobile_No.Name = "Mobile_No"
        Mobile_No.Size = New Size(95, 21)
        Mobile_No.TabIndex = 37
        Mobile_No.Text = "Mobile_No"
        ' 
        ' Owner_Name
        ' 
        Owner_Name.AutoSize = True
        Owner_Name.Font = New Font("Century Schoolbook", 10.2F)
        Owner_Name.Location = New Point(937, 342)
        Owner_Name.Name = "Owner_Name"
        Owner_Name.Size = New Size(114, 21)
        Owner_Name.TabIndex = 36
        Owner_Name.Text = "Owner Name"
        ' 
        ' Registration_Date
        ' 
        Registration_Date.AutoSize = True
        Registration_Date.Font = New Font("Century Schoolbook", 10.2F)
        Registration_Date.Location = New Point(981, 588)
        Registration_Date.Name = "Registration_Date"
        Registration_Date.Size = New Size(151, 21)
        Registration_Date.TabIndex = 35
        Registration_Date.Text = "Registration Date"
        ' 
        ' Chassis_No
        ' 
        Chassis_No.AutoSize = True
        Chassis_No.Font = New Font("Century Schoolbook", 10.2F)
        Chassis_No.Location = New Point(309, 323)
        Chassis_No.Name = "Chassis_No"
        Chassis_No.Size = New Size(102, 21)
        Chassis_No.TabIndex = 34
        Chassis_No.Text = "Chassis_No"
        ' 
        ' Vehicle_No
        ' 
        Vehicle_No.AutoSize = True
        Vehicle_No.Font = New Font("Century Schoolbook", 10.2F)
        Vehicle_No.Location = New Point(309, 262)
        Vehicle_No.Name = "Vehicle_No"
        Vehicle_No.Size = New Size(96, 21)
        Vehicle_No.TabIndex = 33
        Vehicle_No.Text = "Vehicle No"
        ' 
        ' btnCalculateTax
        ' 
        btnCalculateTax.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        btnCalculateTax.BackgroundImage = CType(resources.GetObject("btnCalculateTax.BackgroundImage"), Image)
        btnCalculateTax.BackgroundImageLayout = ImageLayout.None
        btnCalculateTax.Cursor = Cursors.Hand
        btnCalculateTax.FlatAppearance.BorderSize = 0
        btnCalculateTax.FlatStyle = FlatStyle.Flat
        btnCalculateTax.Font = New Font("Century Schoolbook", 10.8F)
        btnCalculateTax.ForeColor = Color.Black
        btnCalculateTax.Location = New Point(1270, 973)
        btnCalculateTax.Name = "btnCalculateTax"
        btnCalculateTax.Size = New Size(160, 37)
        btnCalculateTax.TabIndex = 8
        btnCalculateTax.Text = "Calculate Tax"
        btnCalculateTax.TextAlign = ContentAlignment.MiddleRight
        btnCalculateTax.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txtTotalAmount)
        GroupBox1.Controls.Add(txtGST)
        GroupBox1.Controls.Add(txtTaxAmount)
        GroupBox1.Font = New Font("Script MT Bold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(302, 788)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1360, 179)
        GroupBox1.TabIndex = 89
        GroupBox1.TabStop = False
        GroupBox1.Text = "Calculate Amount"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(243, 77)
        Label10.Name = "Label10"
        Label10.Size = New Size(100, 21)
        Label10.TabIndex = 0
        Label10.Text = "GST @18% "
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(202, 124)
        Label9.Name = "Label9"
        Label9.Size = New Size(153, 21)
        Label9.TabIndex = 0
        Label9.Text = "Total Tax Amount"
        ' 
        ' txtTotalAmount
        ' 
        txtTotalAmount.BorderStyle = BorderStyle.FixedSingle
        txtTotalAmount.Enabled = False
        txtTotalAmount.Font = New Font("Century Schoolbook", 9F)
        txtTotalAmount.Location = New Point(382, 31)
        txtTotalAmount.Name = "txtTotalAmount"
        txtTotalAmount.Size = New Size(311, 26)
        txtTotalAmount.TabIndex = 66
        ' 
        ' txtGST
        ' 
        txtGST.BorderStyle = BorderStyle.FixedSingle
        txtGST.Enabled = False
        txtGST.Font = New Font("Century Schoolbook", 9F)
        txtGST.Location = New Point(382, 72)
        txtGST.Name = "txtGST"
        txtGST.Size = New Size(311, 26)
        txtGST.TabIndex = 66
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
        Label16.Size = New Size(213, 48)
        Label16.TabIndex = 0
        Label16.Text = "Tax Payment"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(38, 778)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(238, 155)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 259
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(1625, 199)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(305, 191)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 259
        PictureBox2.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(1369, 161)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 23)
        Label1.TabIndex = 260
        ' 
        ' Timer1
        ' 
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(38, 278)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(238, 148)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 259
        PictureBox3.TabStop = False
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Script MT Bold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(797, 212)
        Label8.Name = "Label8"
        Label8.Size = New Size(198, 44)
        Label8.TabIndex = 261
        Label8.Text = "Border Tax"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel3.Location = New Point(0, 1051)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1942, 50)
        Panel3.TabIndex = 262
        ' 
        ' txtAdditionalSleep
        ' 
        txtAdditionalSleep.BackColor = Color.White
        txtAdditionalSleep.BorderStyle = BorderStyle.FixedSingle
        txtAdditionalSleep.Font = New Font("Century Schoolbook", 9F)
        txtAdditionalSleep.ForeColor = SystemColors.WindowText
        txtAdditionalSleep.Location = New Point(1327, 557)
        txtAdditionalSleep.Name = "txtAdditionalSleep"
        txtAdditionalSleep.Size = New Size(310, 26)
        txtAdditionalSleep.TabIndex = 63
        txtAdditionalSleep.Text = "0"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 10.2F)
        Label6.Location = New Point(1341, 529)
        Label6.Name = "Label6"
        Label6.Size = New Size(232, 21)
        Label6.TabIndex = 82
        Label6.Text = "Additional Sleeper Capacity"
        ' 
        ' dtpInsurance
        ' 
        dtpInsurance.Location = New Point(295, 600)
        dtpInsurance.Name = "dtpInsurance"
        dtpInsurance.Size = New Size(306, 27)
        dtpInsurance.TabIndex = 6
        ' 
        ' dtpFitness
        ' 
        dtpFitness.Location = New Point(627, 600)
        dtpFitness.Name = "dtpFitness"
        dtpFitness.Size = New Size(306, 27)
        dtpFitness.TabIndex = 6
        ' 
        ' dtpPermitAuthValid
        ' 
        dtpPermitAuthValid.Location = New Point(627, 674)
        dtpPermitAuthValid.Name = "dtpPermitAuthValid"
        dtpPermitAuthValid.Size = New Size(306, 27)
        dtpPermitAuthValid.TabIndex = 6
        ' 
        ' dtpPermitValid
        ' 
        dtpPermitValid.Location = New Point(981, 740)
        dtpPermitValid.Name = "dtpPermitValid"
        dtpPermitValid.Size = New Size(306, 27)
        dtpPermitValid.TabIndex = 6
        ' 
        ' Border_Tax_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1942, 1102)
        Controls.Add(Panel3)
        Controls.Add(Label8)
        Controls.Add(Label1)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox1)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Controls.Add(GroupBox1)
        Controls.Add(btnReset)
        Controls.Add(btnCalculateTax)
        Controls.Add(btnPay)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Permit_No)
        Controls.Add(Permit_Validity)
        Controls.Add(dtpTaxUpto)
        Controls.Add(dtpInsurance)
        Controls.Add(dtpFitness)
        Controls.Add(dtpPermitAuthValid)
        Controls.Add(dtpPermitValid)
        Controls.Add(dtpTaxFrom)
        Controls.Add(Label5)
        Controls.Add(pa)
        Controls.Add(PAV)
        Controls.Add(Checkpost__Name)
        Controls.Add(cmbTaxMode)
        Controls.Add(cmbcheck)
        Controls.Add(cmbDistrict)
        Controls.Add(txtPermitType)
        Controls.Add(txtIssuingAuthority)
        Controls.Add(txtPermitNo)
        Controls.Add(txtAdditionalSleep)
        Controls.Add(txtAdditionalSeat)
        Controls.Add(txtSleeperCapacity)
        Controls.Add(txtregnodate)
        Controls.Add(txtPermitAuthNo)
        Controls.Add(txtSeatingCapacity)
        Controls.Add(txtVehicleClass)
        Controls.Add(txtVehicleType)
        Controls.Add(txtMobileNo)
        Controls.Add(txtchassisno)
        Controls.Add(txtFromState)
        Controls.Add(txtOwnerName)
        Controls.Add(txtVehicleNo)
        Controls.Add(Fitness_Validity)
        Controls.Add(Tax_Upto)
        Controls.Add(Vehicle_Class)
        Controls.Add(Tax_From)
        Controls.Add(Vehicle_Type)
        Controls.Add(Issuing_Authority)
        Controls.Add(Insurance_Validity)
        Controls.Add(Tax_Mode)
        Controls.Add(btnGetDetail)
        Controls.Add(Permit_Type)
        Controls.Add(From_State)
        Controls.Add(Mobile_No)
        Controls.Add(Owner_Name)
        Controls.Add(Registration_Date)
        Controls.Add(Chassis_No)
        Controls.Add(Vehicle_No)
        Controls.Add(PictureBox2)
        FormBorderStyle = FormBorderStyle.None
        Name = "Border_Tax_Dash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Border_Tax_Dash"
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

    Friend WithEvents btnReset As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Permit_No As Label
    Friend WithEvents Permit_Validity As Label
    Friend WithEvents dtpTaxUpto As DateTimePicker
    Friend WithEvents dtpTaxFrom As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents pa As Label
    Friend WithEvents PAV As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Checkpost__Name As Label
    Friend WithEvents cmbTaxMode As ComboBox
    Friend WithEvents cmbcheck As ComboBox
    Friend WithEvents cmbDistrict As ComboBox
    Friend WithEvents txtPermitType As ComboBox
    Friend WithEvents txtIssuingAuthority As TextBox
    Friend WithEvents txtTaxAmount As TextBox
    Friend WithEvents txtPermitNo As TextBox
    Friend WithEvents txtAdditionalSeat As TextBox
    Friend WithEvents txtSleeperCapacity As TextBox
    Friend WithEvents txtregnodate As TextBox
    Friend WithEvents txtPermitAuthNo As TextBox
    Friend WithEvents txtSeatingCapacity As TextBox
    Friend WithEvents txtVehicleClass As TextBox
    Friend WithEvents txtVehicleType As TextBox
    Friend WithEvents txtMobileNo As TextBox
    Friend WithEvents txtchassisno As TextBox
    Friend WithEvents txtFromState As TextBox
    Friend WithEvents txtOwnerName As TextBox
    Friend WithEvents txtVehicleNo As TextBox
    Friend WithEvents Fitness_Validity As Label
    Friend WithEvents Tax_Upto As Label
    Friend WithEvents Vehicle_Class As Label
    Friend WithEvents Tax_From As Label
    Friend WithEvents Vehicle_Type As Label
    Friend WithEvents Issuing_Authority As Label
    Friend WithEvents Insurance_Validity As Label
    Friend WithEvents Tax_Mode As Label
    Friend WithEvents btnGetDetail As Button
    Friend WithEvents Permit_Type As Label
    Friend WithEvents From_State As Label
    Friend WithEvents Mobile_No As Label
    Friend WithEvents Owner_Name As Label
    Friend WithEvents Registration_Date As Label
    Friend WithEvents Chassis_No As Label
    Friend WithEvents Vehicle_No As Label
    Friend WithEvents btnCalculateTax As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button6 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label16 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents txtGST As TextBox
    Friend WithEvents txtAdditionalSleep As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents dtpInsurance As DateTimePicker
    Friend WithEvents dtpFitness As DateTimePicker
    Friend WithEvents dtpPermitAuthValid As DateTimePicker
    Friend WithEvents dtpPermitValid As DateTimePicker
End Class
