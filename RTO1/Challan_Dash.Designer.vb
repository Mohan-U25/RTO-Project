<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Challan_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Challan_Dash))
        Panel1 = New Panel()
        Button6 = New Button()
        Panel2 = New Panel()
        Label16 = New Label()
        Panel3 = New Panel()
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
        txtChallanNumber = New TextBox()
        txtVehicleNumber = New TextBox()
        txtOwnerName = New TextBox()
        txtViolationType = New TextBox()
        txtLocation = New TextBox()
        txtFineAmount = New TextBox()
        txtViolationDate = New TextBox()
        txtvehicetype = New TextBox()
        btnGetDetails = New Button()
        Timer1 = New Timer(components)
        btnReset = New Button()
        btnPay = New Button()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        PictureBox3 = New PictureBox()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), Image)
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Controls.Add(Button6)
        Panel1.Location = New Point(0, 1)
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
        Panel2.Location = New Point(0, 98)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1942, 50)
        Panel2.TabIndex = 258
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Viner Hand ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(823, 4)
        Label16.Name = "Label16"
        Label16.Size = New Size(143, 48)
        Label16.TabIndex = 0
        Label16.Text = "Challan"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel3.Location = New Point(0, 1052)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1942, 50)
        Panel3.TabIndex = 259
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(1031, 177)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 23)
        Label1.TabIndex = 260
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(606, 302)
        Label2.Name = "Label2"
        Label2.Size = New Size(164, 23)
        Label2.TabIndex = 261
        Label2.Text = "Challan Number"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(528, 357)
        Label3.Name = "Label3"
        Label3.Size = New Size(279, 23)
        Label3.TabIndex = 261
        Label3.Text = "Vehicle Registration Number"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(606, 408)
        Label4.Name = "Label4"
        Label4.Size = New Size(134, 23)
        Label4.TabIndex = 261
        Label4.Text = "Owner Name"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(563, 458)
        Label5.Name = "Label5"
        Label5.Size = New Size(226, 23)
        Label5.TabIndex = 261
        Label5.Text = "Date & Time of Violation"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(563, 507)
        Label6.Name = "Label6"
        Label6.Size = New Size(201, 23)
        Label6.TabIndex = 261
        Label6.Text = "Location of Violation"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(587, 666)
        Label7.Name = "Label7"
        Label7.Size = New Size(177, 23)
        Label7.TabIndex = 261
        Label7.Text = "Fine Amount (₹/$)"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(587, 613)
        Label8.Name = "Label8"
        Label8.Size = New Size(144, 23)
        Label8.TabIndex = 261
        Label8.Text = "Violation Type"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(587, 560)
        Label9.Name = "Label9"
        Label9.Size = New Size(128, 23)
        Label9.TabIndex = 261
        Label9.Text = "Vehicle Type"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Script MT Bold", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(734, 210)
        Label10.Name = "Label10"
        Label10.Size = New Size(312, 48)
        Label10.TabIndex = 0
        Label10.Text = " Challan Payment"
        ' 
        ' txtChallanNumber
        ' 
        txtChallanNumber.BorderStyle = BorderStyle.FixedSingle
        txtChallanNumber.Font = New Font("Century Schoolbook", 10.2F)
        txtChallanNumber.Location = New Point(836, 297)
        txtChallanNumber.Name = "txtChallanNumber"
        txtChallanNumber.Size = New Size(283, 28)
        txtChallanNumber.TabIndex = 262
        ' 
        ' txtVehicleNumber
        ' 
        txtVehicleNumber.BorderStyle = BorderStyle.FixedSingle
        txtVehicleNumber.Enabled = False
        txtVehicleNumber.Font = New Font("Century Schoolbook", 10.2F)
        txtVehicleNumber.Location = New Point(836, 352)
        txtVehicleNumber.Name = "txtVehicleNumber"
        txtVehicleNumber.Size = New Size(283, 28)
        txtVehicleNumber.TabIndex = 262
        ' 
        ' txtOwnerName
        ' 
        txtOwnerName.BorderStyle = BorderStyle.FixedSingle
        txtOwnerName.Enabled = False
        txtOwnerName.Font = New Font("Century Schoolbook", 10.2F)
        txtOwnerName.Location = New Point(836, 405)
        txtOwnerName.Name = "txtOwnerName"
        txtOwnerName.Size = New Size(283, 28)
        txtOwnerName.TabIndex = 262
        ' 
        ' txtViolationType
        ' 
        txtViolationType.BorderStyle = BorderStyle.FixedSingle
        txtViolationType.Enabled = False
        txtViolationType.Font = New Font("Century Schoolbook", 10.2F)
        txtViolationType.Location = New Point(836, 458)
        txtViolationType.Name = "txtViolationType"
        txtViolationType.Size = New Size(283, 28)
        txtViolationType.TabIndex = 262
        ' 
        ' txtLocation
        ' 
        txtLocation.BorderStyle = BorderStyle.FixedSingle
        txtLocation.Enabled = False
        txtLocation.Font = New Font("Century Schoolbook", 10.2F)
        txtLocation.Location = New Point(836, 502)
        txtLocation.Name = "txtLocation"
        txtLocation.Size = New Size(283, 28)
        txtLocation.TabIndex = 262
        ' 
        ' txtFineAmount
        ' 
        txtFineAmount.BorderStyle = BorderStyle.FixedSingle
        txtFineAmount.Enabled = False
        txtFineAmount.Font = New Font("Century Schoolbook", 10.2F)
        txtFineAmount.Location = New Point(836, 661)
        txtFineAmount.Name = "txtFineAmount"
        txtFineAmount.Size = New Size(283, 28)
        txtFineAmount.TabIndex = 262
        ' 
        ' txtViolationDate
        ' 
        txtViolationDate.BorderStyle = BorderStyle.FixedSingle
        txtViolationDate.Enabled = False
        txtViolationDate.Font = New Font("Century Schoolbook", 10.2F)
        txtViolationDate.Location = New Point(836, 610)
        txtViolationDate.Name = "txtViolationDate"
        txtViolationDate.Size = New Size(283, 28)
        txtViolationDate.TabIndex = 262
        ' 
        ' txtvehicetype
        ' 
        txtvehicetype.BorderStyle = BorderStyle.FixedSingle
        txtvehicetype.Enabled = False
        txtvehicetype.Font = New Font("Century Schoolbook", 10.2F)
        txtvehicetype.Location = New Point(836, 557)
        txtvehicetype.Name = "txtvehicetype"
        txtvehicetype.Size = New Size(283, 28)
        txtvehicetype.TabIndex = 262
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
        btnGetDetails.Location = New Point(1172, 288)
        btnGetDetails.Name = "btnGetDetails"
        btnGetDetails.Size = New Size(146, 37)
        btnGetDetails.TabIndex = 292
        btnGetDetails.Text = "Get Details"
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
        btnReset.Location = New Point(974, 750)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(105, 37)
        btnReset.TabIndex = 293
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
        btnPay.Location = New Point(882, 750)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(86, 37)
        btnPay.TabIndex = 294
        btnPay.Text = "Pay"
        btnPay.TextAlign = ContentAlignment.MiddleRight
        btnPay.UseVisualStyleBackColor = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(82, 295)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(303, 416)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 295
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(1336, 441)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(476, 248)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 295
        PictureBox1.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(734, 920)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(501, 126)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 295
        PictureBox3.TabStop = False
        ' 
        ' Challan_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1942, 1102)
        Controls.Add(PictureBox2)
        Controls.Add(btnReset)
        Controls.Add(btnPay)
        Controls.Add(btnGetDetails)
        Controls.Add(txtvehicetype)
        Controls.Add(txtViolationType)
        Controls.Add(txtViolationDate)
        Controls.Add(txtOwnerName)
        Controls.Add(txtFineAmount)
        Controls.Add(txtVehicleNumber)
        Controls.Add(txtLocation)
        Controls.Add(txtChallanNumber)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label7)
        Controls.Add(Label4)
        Controls.Add(Label8)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Panel3)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Challan_Dash"
        Text = "Challan_Dash"
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button6 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label16 As Label
    Friend WithEvents Panel3 As Panel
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
    Friend WithEvents txtChallanNumber As TextBox
    Friend WithEvents txtVehicleNumber As TextBox
    Friend WithEvents txtOwnerName As TextBox
    Friend WithEvents txtViolationType As TextBox
    Friend WithEvents txtLocation As TextBox
    Friend WithEvents txtFineAmount As TextBox
    Friend WithEvents txtViolationDate As TextBox
    Friend WithEvents txtvehicetype As TextBox
    Friend WithEvents btnGetDetails As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnReset As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
End Class
