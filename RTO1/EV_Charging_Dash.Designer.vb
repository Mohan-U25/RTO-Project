<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EV_Charging_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EV_Charging_Dash))
        Label2 = New Label()
        Label4 = New Label()
        Label1 = New Label()
        Label3 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label10 = New Label()
        Label12 = New Label()
        Label11 = New Label()
        btnReset = New Button()
        btnPay = New Button()
        btnCalculate = New Button()
        txtPricingPerKWh = New TextBox()
        Label13 = New Label()
        GroupBox1 = New GroupBox()
        Label9 = New Label()
        txtTotalAmount = New TextBox()
        txtChargingAmount = New TextBox()
        Panel2 = New Panel()
        Label16 = New Label()
        Panel1 = New Panel()
        Button6 = New Button()
        Label14 = New Label()
        Timer1 = New Timer(components)
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox4 = New PictureBox()
        txtRegistrationNumber = New TextBox()
        txtChassisNumber = New TextBox()
        txtCustomerName = New TextBox()
        txtPhoneNumber = New TextBox()
        txtChargingStationID = New TextBox()
        txtStationName = New TextBox()
        PictureBox5 = New PictureBox()
        btnGetDetails = New Button()
        cmbChargerType = New ComboBox()
        cmbConnectorType = New ComboBox()
        Panel3 = New Panel()
        txtTotalHours = New TextBox()
        GroupBox1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(412, 283)
        Label2.Name = "Label2"
        Label2.Size = New Size(206, 23)
        Label2.TabIndex = 2
        Label2.Text = "Registration Number"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(425, 368)
        Label4.Name = "Label4"
        Label4.Size = New Size(162, 23)
        Label4.TabIndex = 3
        Label4.Text = "Chassis Number"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(862, 220)
        Label1.Name = "Label1"
        Label1.Size = New Size(223, 48)
        Label1.TabIndex = 4
        Label1.Text = "EV Charging"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(415, 508)
        Label3.Name = "Label3"
        Label3.Size = New Size(208, 23)
        Label3.TabIndex = 3
        Label3.Text = "Charging_Station_ID"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(979, 330)
        Label5.Name = "Label5"
        Label5.Size = New Size(143, 23)
        Label5.TabIndex = 3
        Label5.Text = "Station_Name"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(979, 379)
        Label6.Name = "Label6"
        Label6.Size = New Size(141, 23)
        Label6.TabIndex = 3
        Label6.Text = "Charger_Type"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(961, 428)
        Label7.Name = "Label7"
        Label7.Size = New Size(159, 23)
        Label7.TabIndex = 3
        Label7.Text = "Connector_Type" & vbTab
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(951, 481)
        Label8.Name = "Label8"
        Label8.Size = New Size(204, 23)
        Label8.TabIndex = 3
        Label8.Text = "Total Charging Hour"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(117, 42)
        Label10.Name = "Label10"
        Label10.Size = New Size(168, 23)
        Label10.TabIndex = 3
        Label10.Text = "Pricing_Per_kwh"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(431, 461)
        Label12.Name = "Label12"
        Label12.Size = New Size(153, 23)
        Label12.TabIndex = 250
        Label12.Text = "Phone_Number"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(434, 411)
        Label11.Name = "Label11"
        Label11.Size = New Size(165, 23)
        Label11.TabIndex = 251
        Label11.Text = "Customer_Name"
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
        btnReset.Location = New Point(1415, 786)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(105, 37)
        btnReset.TabIndex = 255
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
        btnPay.Location = New Point(1323, 786)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(86, 37)
        btnPay.TabIndex = 256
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
        btnCalculate.Location = New Point(1171, 786)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(146, 37)
        btnCalculate.TabIndex = 257
        btnCalculate.Text = "Calculate"
        btnCalculate.TextAlign = ContentAlignment.MiddleRight
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' txtPricingPerKWh
        ' 
        txtPricingPerKWh.BorderStyle = BorderStyle.FixedSingle
        txtPricingPerKWh.Enabled = False
        txtPricingPerKWh.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPricingPerKWh.Location = New Point(321, 37)
        txtPricingPerKWh.Name = "txtPricingPerKWh"
        txtPricingPerKWh.Size = New Size(286, 28)
        txtPricingPerKWh.TabIndex = 254
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(766, 777)
        Label13.Name = "Label13"
        Label13.Size = New Size(138, 23)
        Label13.TabIndex = 253
        Label13.Text = "Total Amount"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(txtChargingAmount)
        GroupBox1.Controls.Add(txtPricingPerKWh)
        GroupBox1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(434, 583)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1092, 151)
        GroupBox1.TabIndex = 252
        GroupBox1.TabStop = False
        GroupBox1.Text = "Calculate Charging Amount"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(117, 101)
        Label9.Name = "Label9"
        Label9.Size = New Size(173, 23)
        Label9.TabIndex = 253
        Label9.Text = "Charging amount"
        ' 
        ' txtTotalAmount
        ' 
        txtTotalAmount.BorderStyle = BorderStyle.FixedSingle
        txtTotalAmount.Enabled = False
        txtTotalAmount.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTotalAmount.Location = New Point(766, 803)
        txtTotalAmount.Name = "txtTotalAmount"
        txtTotalAmount.Size = New Size(320, 28)
        txtTotalAmount.TabIndex = 254
        ' 
        ' txtChargingAmount
        ' 
        txtChargingAmount.BorderStyle = BorderStyle.FixedSingle
        txtChargingAmount.Enabled = False
        txtChargingAmount.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtChargingAmount.Location = New Point(321, 96)
        txtChargingAmount.Name = "txtChargingAmount"
        txtChargingAmount.Size = New Size(286, 28)
        txtChargingAmount.TabIndex = 254
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel2.Controls.Add(Label16)
        Panel2.Location = New Point(1, 97)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1942, 50)
        Panel2.TabIndex = 259
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Viner Hand ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(823, 3)
        Label16.Name = "Label16"
        Label16.Size = New Size(397, 48)
        Label16.TabIndex = 0
        Label16.Text = "Payment FoR EV Charging"
        ' 
        ' Panel1
        ' 
        Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), Image)
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Controls.Add(Button6)
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1942, 97)
        Panel1.TabIndex = 258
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
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(1122, 166)
        Label14.Name = "Label14"
        Label14.Size = New Size(0, 23)
        Label14.TabIndex = 260
        ' 
        ' Timer1
        ' 
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(1520, 202)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(392, 216)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 261
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(54, 230)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(203, 142)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 261
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(13, 759)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(400, 287)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 261
        PictureBox3.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(1587, 860)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(245, 119)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 261
        PictureBox4.TabStop = False
        ' 
        ' txtRegistrationNumber
        ' 
        txtRegistrationNumber.BorderStyle = BorderStyle.FixedSingle
        txtRegistrationNumber.Location = New Point(647, 283)
        txtRegistrationNumber.Name = "txtRegistrationNumber"
        txtRegistrationNumber.Size = New Size(254, 27)
        txtRegistrationNumber.TabIndex = 262
        ' 
        ' txtChassisNumber
        ' 
        txtChassisNumber.BorderStyle = BorderStyle.FixedSingle
        txtChassisNumber.Enabled = False
        txtChassisNumber.Location = New Point(650, 364)
        txtChassisNumber.Name = "txtChassisNumber"
        txtChassisNumber.Size = New Size(254, 27)
        txtChassisNumber.TabIndex = 262
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.BorderStyle = BorderStyle.FixedSingle
        txtCustomerName.Enabled = False
        txtCustomerName.Location = New Point(650, 407)
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.Size = New Size(254, 27)
        txtCustomerName.TabIndex = 262
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.BorderStyle = BorderStyle.FixedSingle
        txtPhoneNumber.Enabled = False
        txtPhoneNumber.Location = New Point(650, 457)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(254, 27)
        txtPhoneNumber.TabIndex = 262
        ' 
        ' txtChargingStationID
        ' 
        txtChargingStationID.BorderStyle = BorderStyle.FixedSingle
        txtChargingStationID.Location = New Point(650, 509)
        txtChargingStationID.Name = "txtChargingStationID"
        txtChargingStationID.Size = New Size(254, 27)
        txtChargingStationID.TabIndex = 262
        ' 
        ' txtStationName
        ' 
        txtStationName.BorderStyle = BorderStyle.FixedSingle
        txtStationName.Location = New Point(1171, 326)
        txtStationName.Name = "txtStationName"
        txtStationName.Size = New Size(254, 27)
        txtStationName.TabIndex = 262
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(649, 915)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(616, 109)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 266
        PictureBox5.TabStop = False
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
        btnGetDetails.Location = New Point(701, 316)
        btnGetDetails.Name = "btnGetDetails"
        btnGetDetails.Size = New Size(146, 37)
        btnGetDetails.TabIndex = 267
        btnGetDetails.Text = "Get Details"
        btnGetDetails.TextAlign = ContentAlignment.MiddleRight
        btnGetDetails.UseVisualStyleBackColor = False
        ' 
        ' cmbChargerType
        ' 
        cmbChargerType.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbChargerType.FormattingEnabled = True
        cmbChargerType.Items.AddRange(New Object() {"AC Charging (Slow)", "AC Charging (Faster AC Charging)", "DC Charging (DC Fast Charging)", "Extreme DC Fast Charging"})
        cmbChargerType.Location = New Point(1171, 376)
        cmbChargerType.Name = "cmbChargerType"
        cmbChargerType.Size = New Size(254, 26)
        cmbChargerType.TabIndex = 268
        ' 
        ' cmbConnectorType
        ' 
        cmbConnectorType.Font = New Font("Century Schoolbook", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbConnectorType.FormattingEnabled = True
        cmbConnectorType.Items.AddRange(New Object() {"Type 1 (SAE J1772)", "Type 2 (Mennekes) ", "CCS (Combined Charging System)", "CHAdeMO", "GB/T", "NACS"})
        cmbConnectorType.Location = New Point(1171, 424)
        cmbConnectorType.Name = "cmbConnectorType"
        cmbConnectorType.Size = New Size(254, 26)
        cmbConnectorType.TabIndex = 268
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel3.Location = New Point(0, 1052)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1942, 50)
        Panel3.TabIndex = 269
        ' 
        ' txtTotalHours
        ' 
        txtTotalHours.BorderStyle = BorderStyle.FixedSingle
        txtTotalHours.Location = New Point(1171, 477)
        txtTotalHours.Name = "txtTotalHours"
        txtTotalHours.Size = New Size(254, 27)
        txtTotalHours.TabIndex = 262
        ' 
        ' EV_Charging_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1924, 1102)
        Controls.Add(Panel3)
        Controls.Add(cmbConnectorType)
        Controls.Add(Label13)
        Controls.Add(cmbChargerType)
        Controls.Add(txtTotalAmount)
        Controls.Add(btnGetDetails)
        Controls.Add(PictureBox5)
        Controls.Add(txtTotalHours)
        Controls.Add(txtStationName)
        Controls.Add(txtChargingStationID)
        Controls.Add(txtPhoneNumber)
        Controls.Add(txtCustomerName)
        Controls.Add(txtChassisNumber)
        Controls.Add(txtRegistrationNumber)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox4)
        Controls.Add(PictureBox1)
        Controls.Add(Label14)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(btnReset)
        Controls.Add(btnPay)
        Controls.Add(btnCalculate)
        Controls.Add(GroupBox1)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(Label1)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Label4)
        Controls.Add(Label2)
        FormBorderStyle = FormBorderStyle.None
        Name = "EV_Charging_Dash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EV_Charging_Dash"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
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

    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents btnReset As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents txtPricingPerKWh As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label16 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button6 As Button
    Friend WithEvents Label14 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents txtRegistrationNumber As TextBox
    Friend WithEvents txtChassisNumber As TextBox
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents txtChargingStationID As TextBox
    Friend WithEvents txtStationName As TextBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents btnGetDetails As Button
    Friend WithEvents cmbChargerType As ComboBox
    Friend WithEvents cmbConnectorType As ComboBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents txtTotalHours As TextBox
    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents txtChargingAmount As TextBox
    Friend WithEvents Label9 As Label
End Class
