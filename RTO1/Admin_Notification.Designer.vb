<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin_Notification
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Admin_Notification))
        Panel1 = New Panel()
        Label1 = New Label()
        Label7 = New Label()
        Label2 = New Label()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        GroupBox1 = New GroupBox()
        ButtonSave = New Button()
        DateTimePickerViolation = New DateTimePicker()
        TextBoxChallanNumber = New TextBox()
        TextBoxFineAmount = New TextBox()
        TextBoxLocation = New TextBox()
        TextBoxOwnerName = New TextBox()
        ComboBoxViolationType = New ComboBox()
        Label5 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Combovehicletype = New ComboBox()
        ComboBoxVehicleNumber = New ComboBox()
        Label8 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.SkyBlue
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1680, 50)
        Panel1.TabIndex = 38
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
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Script MT Bold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(691, 84)
        Label7.Name = "Label7"
        Label7.Size = New Size(181, 41)
        Label7.TabIndex = 42
        Label7.Text = "Notification"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(271, 144)
        Label2.Name = "Label2"
        Label2.Size = New Size(1165, 92)
        Label2.TabIndex = 41
        Label2.Text = resources.GetString("Label2.Text")
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(39, 72)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(193, 177)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 39
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(1459, 69)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(194, 180)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 40
        PictureBox1.TabStop = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(ButtonSave)
        GroupBox1.Controls.Add(DateTimePickerViolation)
        GroupBox1.Controls.Add(TextBoxChallanNumber)
        GroupBox1.Controls.Add(TextBoxFineAmount)
        GroupBox1.Controls.Add(TextBoxLocation)
        GroupBox1.Controls.Add(TextBoxOwnerName)
        GroupBox1.Controls.Add(ComboBoxViolationType)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Combovehicletype)
        GroupBox1.Controls.Add(ComboBoxVehicleNumber)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label11)
        GroupBox1.Controls.Add(Label12)
        GroupBox1.Font = New Font("Script MT Bold", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(271, 273)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1165, 362)
        GroupBox1.TabIndex = 43
        GroupBox1.TabStop = False
        GroupBox1.Text = "Challan"
        ' 
        ' ButtonSave
        ' 
        ButtonSave.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(255))
        ButtonSave.FlatAppearance.BorderSize = 0
        ButtonSave.FlatStyle = FlatStyle.Flat
        ButtonSave.Font = New Font("Viner Hand ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ButtonSave.Location = New Point(420, 289)
        ButtonSave.Name = "ButtonSave"
        ButtonSave.Size = New Size(386, 49)
        ButtonSave.TabIndex = 270
        ButtonSave.Text = "Send Notification"
        ButtonSave.UseVisualStyleBackColor = False
        ' 
        ' DateTimePickerViolation
        ' 
        DateTimePickerViolation.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DateTimePickerViolation.Location = New Point(320, 161)
        DateTimePickerViolation.Name = "DateTimePickerViolation"
        DateTimePickerViolation.Size = New Size(250, 28)
        DateTimePickerViolation.TabIndex = 269
        ' 
        ' TextBoxChallanNumber
        ' 
        TextBoxChallanNumber.BorderStyle = BorderStyle.FixedSingle
        TextBoxChallanNumber.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBoxChallanNumber.Location = New Point(831, 229)
        TextBoxChallanNumber.Name = "TextBoxChallanNumber"
        TextBoxChallanNumber.Size = New Size(246, 28)
        TextBoxChallanNumber.TabIndex = 268
        ' 
        ' TextBoxFineAmount
        ' 
        TextBoxFineAmount.BorderStyle = BorderStyle.FixedSingle
        TextBoxFineAmount.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBoxFineAmount.Location = New Point(831, 109)
        TextBoxFineAmount.Name = "TextBoxFineAmount"
        TextBoxFineAmount.Size = New Size(246, 28)
        TextBoxFineAmount.TabIndex = 268
        ' 
        ' TextBoxLocation
        ' 
        TextBoxLocation.BorderStyle = BorderStyle.FixedSingle
        TextBoxLocation.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TextBoxLocation.Location = New Point(320, 224)
        TextBoxLocation.Name = "TextBoxLocation"
        TextBoxLocation.Size = New Size(250, 28)
        TextBoxLocation.TabIndex = 268
        ' 
        ' TextBoxOwnerName
        ' 
        TextBoxOwnerName.BorderStyle = BorderStyle.FixedSingle
        TextBoxOwnerName.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBoxOwnerName.Location = New Point(320, 104)
        TextBoxOwnerName.Name = "TextBoxOwnerName"
        TextBoxOwnerName.Size = New Size(246, 28)
        TextBoxOwnerName.TabIndex = 268
        ' 
        ' ComboBoxViolationType
        ' 
        ComboBoxViolationType.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBoxViolationType.FormattingEnabled = True
        ComboBoxViolationType.Items.AddRange(New Object() {"Speeding", "Parking Violation", "Red Light Violation", "Overloading", "Drunk Driving", "No Seat Belt", "Using Mobile Phone While Driving", "Improper Lane Usage", "No Helmet (Two-Wheeler)", "Expired Registration", "No Insurance", "Overweight Vehicle", "Disobeying Traffic Signs", "Driving Without License", "Emissions Violation"})
        ComboBoxViolationType.Location = New Point(831, 45)
        ComboBoxViolationType.Name = "ComboBoxViolationType"
        ComboBoxViolationType.Size = New Size(246, 29)
        ComboBoxViolationType.TabIndex = 1
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(618, 229)
        Label5.Name = "Label5"
        Label5.Size = New Size(164, 23)
        Label5.TabIndex = 267
        Label5.Text = "Challan Number"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(638, 51)
        Label10.Name = "Label10"
        Label10.Size = New Size(144, 23)
        Label10.TabIndex = 264
        Label10.Text = "Violation Type"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(618, 171)
        Label9.Name = "Label9"
        Label9.Size = New Size(128, 23)
        Label9.TabIndex = 262
        Label9.Text = "Vehicle Type"
        ' 
        ' Combovehicletype
        ' 
        Combovehicletype.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Combovehicletype.FormattingEnabled = True
        Combovehicletype.Items.AddRange(New Object() {"Car", "Bike", "Scooter", "Bus", "Truck", "Van", "Auto Rickshaw", "Jeep", "Tractor", "Motorcycle"})
        Combovehicletype.Location = New Point(831, 170)
        Combovehicletype.Name = "Combovehicletype"
        Combovehicletype.Size = New Size(246, 29)
        Combovehicletype.TabIndex = 1
        ' 
        ' ComboBoxVehicleNumber
        ' 
        ComboBoxVehicleNumber.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBoxVehicleNumber.FormattingEnabled = True
        ComboBoxVehicleNumber.Location = New Point(320, 43)
        ComboBoxVehicleNumber.Name = "ComboBoxVehicleNumber"
        ComboBoxVehicleNumber.Size = New Size(246, 29)
        ComboBoxVehicleNumber.TabIndex = 1
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(605, 109)
        Label8.Name = "Label8"
        Label8.Size = New Size(177, 23)
        Label8.TabIndex = 263
        Label8.Text = "Fine Amount (₹/$)"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F)
        Label4.Location = New Point(95, 109)
        Label4.Name = "Label4"
        Label4.Size = New Size(134, 23)
        Label4.TabIndex = 0
        Label4.Text = "Owner Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F)
        Label3.Location = New Point(95, 51)
        Label3.Name = "Label3"
        Label3.Size = New Size(159, 23)
        Label3.TabIndex = 0
        Label3.Text = "Vehicle Number"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(66, 229)
        Label11.Name = "Label11"
        Label11.Size = New Size(201, 23)
        Label11.TabIndex = 265
        Label11.Text = "Location of Violation"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(41, 165)
        Label12.Name = "Label12"
        Label12.Size = New Size(226, 23)
        Label12.TabIndex = 266
        Label12.Text = "Date & Time of Violation"
        ' 
        ' Admin_Notification
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1680, 990)
        Controls.Add(GroupBox1)
        Controls.Add(Panel1)
        Controls.Add(Label7)
        Controls.Add(Label2)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Admin_Notification"
        Text = "Admin_Notification"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents ComboBoxVehicleNumber As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Combovehicletype As ComboBox
    Friend WithEvents ComboBoxViolationType As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents ButtonSave As Button
    Friend WithEvents DateTimePickerViolation As DateTimePicker
    Friend WithEvents TextBoxChallanNumber As TextBox
    Friend WithEvents TextBoxFineAmount As TextBox
    Friend WithEvents TextBoxLocation As TextBox
    Friend WithEvents TextBoxOwnerName As TextBox
End Class
