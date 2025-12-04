<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class User_Notification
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(User_notification))
        Panel1 = New Panel()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label2 = New Label()
        Label7 = New Label()
        Challan = New GroupBox()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label3 = New Label()
        lblFineAmount = New TextBox()
        lblDateTime = New TextBox()
        lblViolationType = New TextBox()
        lblOwnerName = New TextBox()
        txtvehicletype = New TextBox()
        lblVehicleNumber = New TextBox()
        lblLocation = New TextBox()
        lblChallanNumber = New TextBox()
        btnPrevious = New Button()
        btnNext = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Challan.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.SkyBlue
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1680, 50)
        Panel1.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Engravers MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(83, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(260, 32)
        Label1.TabIndex = 0
        Label1.Text = "Notifation"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(1459, 69)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(194, 180)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(39, 72)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(193, 177)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(271, 144)
        Label2.Name = "Label2"
        Label2.Size = New Size(1165, 92)
        Label2.TabIndex = 4
        Label2.Text = resources.GetString("Label2.Text")
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Script MT Bold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(691, 84)
        Label7.Name = "Label7"
        Label7.Size = New Size(181, 41)
        Label7.TabIndex = 37
        Label7.Text = "Notification"
        ' 
        ' Challan
        ' 
        Challan.Controls.Add(Label10)
        Challan.Controls.Add(Label9)
        Challan.Controls.Add(Label8)
        Challan.Controls.Add(Label4)
        Challan.Controls.Add(Label5)
        Challan.Controls.Add(Label11)
        Challan.Controls.Add(Label12)
        Challan.Controls.Add(Label3)
        Challan.Controls.Add(lblFineAmount)
        Challan.Controls.Add(lblDateTime)
        Challan.Controls.Add(lblViolationType)
        Challan.Controls.Add(lblOwnerName)
        Challan.Controls.Add(txtvehicletype)
        Challan.Controls.Add(lblVehicleNumber)
        Challan.Controls.Add(lblLocation)
        Challan.Controls.Add(lblChallanNumber)
        Challan.Font = New Font("Script MT Bold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Challan.Location = New Point(271, 312)
        Challan.Name = "Challan"
        Challan.Size = New Size(1165, 320)
        Challan.TabIndex = 38
        Challan.TabStop = False
        Challan.Text = "Challan Details"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(616, 188)
        Label10.Name = "Label10"
        Label10.Size = New Size(144, 23)
        Label10.TabIndex = 271
        Label10.Text = "Violation Type"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(632, 133)
        Label9.Name = "Label9"
        Label9.Size = New Size(128, 23)
        Label9.TabIndex = 269
        Label9.Text = "Vehicle Type"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(616, 234)
        Label8.Name = "Label8"
        Label8.Size = New Size(177, 23)
        Label8.TabIndex = 270
        Label8.Text = "Fine Amount (₹/$)"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F)
        Label4.Location = New Point(112, 182)
        Label4.Name = "Label4"
        Label4.Size = New Size(134, 23)
        Label4.TabIndex = 267
        Label4.Text = "Owner Name"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F)
        Label5.Location = New Point(103, 127)
        Label5.Name = "Label5"
        Label5.Size = New Size(159, 23)
        Label5.TabIndex = 268
        Label5.Text = "Vehicle Number"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(603, 78)
        Label11.Name = "Label11"
        Label11.Size = New Size(201, 23)
        Label11.TabIndex = 272
        Label11.Text = "Location of Violation"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(78, 246)
        Label12.Name = "Label12"
        Label12.Size = New Size(226, 23)
        Label12.TabIndex = 273
        Label12.Text = "Date & Time of Violation"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(103, 72)
        Label3.Name = "Label3"
        Label3.Size = New Size(164, 23)
        Label3.TabIndex = 1
        Label3.Text = "Challan Number"
        ' 
        ' lblFineAmount
        ' 
        lblFineAmount.BorderStyle = BorderStyle.FixedSingle
        lblFineAmount.Enabled = False
        lblFineAmount.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFineAmount.Location = New Point(851, 237)
        lblFineAmount.Name = "lblFineAmount"
        lblFineAmount.Size = New Size(256, 29)
        lblFineAmount.TabIndex = 0
        ' 
        ' lblDateTime
        ' 
        lblDateTime.BorderStyle = BorderStyle.FixedSingle
        lblDateTime.Enabled = False
        lblDateTime.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDateTime.Location = New Point(310, 237)
        lblDateTime.Name = "lblDateTime"
        lblDateTime.Size = New Size(256, 29)
        lblDateTime.TabIndex = 0
        ' 
        ' lblViolationType
        ' 
        lblViolationType.BorderStyle = BorderStyle.FixedSingle
        lblViolationType.Enabled = False
        lblViolationType.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblViolationType.Location = New Point(849, 176)
        lblViolationType.Name = "lblViolationType"
        lblViolationType.Size = New Size(256, 29)
        lblViolationType.TabIndex = 0
        ' 
        ' lblOwnerName
        ' 
        lblOwnerName.BorderStyle = BorderStyle.FixedSingle
        lblOwnerName.Enabled = False
        lblOwnerName.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblOwnerName.Location = New Point(308, 176)
        lblOwnerName.Name = "lblOwnerName"
        lblOwnerName.Size = New Size(256, 29)
        lblOwnerName.TabIndex = 0
        ' 
        ' txtvehicletype
        ' 
        txtvehicletype.BorderStyle = BorderStyle.FixedSingle
        txtvehicletype.Enabled = False
        txtvehicletype.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtvehicletype.Location = New Point(849, 121)
        txtvehicletype.Name = "txtvehicletype"
        txtvehicletype.Size = New Size(256, 29)
        txtvehicletype.TabIndex = 0
        ' 
        ' lblVehicleNumber
        ' 
        lblVehicleNumber.BorderStyle = BorderStyle.FixedSingle
        lblVehicleNumber.Enabled = False
        lblVehicleNumber.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblVehicleNumber.Location = New Point(308, 121)
        lblVehicleNumber.Name = "lblVehicleNumber"
        lblVehicleNumber.Size = New Size(256, 29)
        lblVehicleNumber.TabIndex = 0
        ' 
        ' lblLocation
        ' 
        lblLocation.BorderStyle = BorderStyle.FixedSingle
        lblLocation.Enabled = False
        lblLocation.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLocation.Location = New Point(849, 66)
        lblLocation.Name = "lblLocation"
        lblLocation.Size = New Size(256, 29)
        lblLocation.TabIndex = 0
        ' 
        ' lblChallanNumber
        ' 
        lblChallanNumber.BorderStyle = BorderStyle.FixedSingle
        lblChallanNumber.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblChallanNumber.Location = New Point(308, 66)
        lblChallanNumber.Name = "lblChallanNumber"
        lblChallanNumber.Size = New Size(256, 29)
        lblChallanNumber.TabIndex = 0
        ' 
        ' btnPrevious
        ' 
        btnPrevious.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnPrevious.BackgroundImage = CType(resources.GetObject("btnPrevious.BackgroundImage"), Image)
        btnPrevious.BackgroundImageLayout = ImageLayout.None
        btnPrevious.FlatAppearance.BorderSize = 0
        btnPrevious.FlatStyle = FlatStyle.Flat
        btnPrevious.Font = New Font("Viner Hand ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPrevious.ImageAlign = ContentAlignment.BottomLeft
        btnPrevious.Location = New Point(271, 677)
        btnPrevious.Name = "btnPrevious"
        btnPrevious.Size = New Size(132, 38)
        btnPrevious.TabIndex = 39
        btnPrevious.Text = "Previous"
        btnPrevious.TextAlign = ContentAlignment.MiddleRight
        btnPrevious.UseVisualStyleBackColor = False
        ' 
        ' btnNext
        ' 
        btnNext.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnNext.BackgroundImageLayout = ImageLayout.Zoom
        btnNext.FlatAppearance.BorderSize = 0
        btnNext.FlatStyle = FlatStyle.Flat
        btnNext.Font = New Font("Viner Hand ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNext.Image = CType(resources.GetObject("btnNext.Image"), Image)
        btnNext.ImageAlign = ContentAlignment.TopRight
        btnNext.Location = New Point(1336, 677)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(100, 38)
        btnNext.TabIndex = 40
        btnNext.Text = "Next"
        btnNext.TextAlign = ContentAlignment.MiddleLeft
        btnNext.UseVisualStyleBackColor = False
        ' 
        ' User_notification
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1680, 990)
        Controls.Add(btnNext)
        Controls.Add(btnPrevious)
        Controls.Add(Challan)
        Controls.Add(Label7)
        Controls.Add(Label2)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "User_notification"
        Text = "User_Notification"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Challan.ResumeLayout(False)
        Challan.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Challan As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lblOwnerName As TextBox
    Friend WithEvents lblVehicleNumber As TextBox
    Friend WithEvents lblChallanNumber As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblFineAmount As TextBox
    Friend WithEvents lblDateTime As TextBox
    Friend WithEvents lblViolationType As TextBox
    Friend WithEvents txtvehicletype As TextBox
    Friend WithEvents lblLocation As TextBox
    Friend WithEvents btnPrevious As Button
    Friend WithEvents btnNext As Button
End Class
