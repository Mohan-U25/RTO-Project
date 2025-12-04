<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class User_Vehicle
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(User_Vehicle))
        Panel1 = New Panel()
        Label1 = New Label()
        Label2 = New Label()
        Button1 = New Button()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label9 = New Label()
        GroupBox1 = New GroupBox()
        reg_no = New Label()
        lblrc_Status = New Label()
        Label16 = New Label()
        lblFast_No = New Label()
        lblIns_Name = New Label()
        lblMfd_Date = New Label()
        lblModal = New Label()
        lblseat_Capacity = New Label()
        lblEngine = New Label()
        lblIns_ply_No = New Label()
        lblColor = New Label()
        lblownership_Status = New Label()
        lblMake = New Label()
        lblFuel_Type = New Label()
        lblChassis = New Label()
        lblfast_Bank = New Label()
        lblReg_State = New Label()
        lblreg_No = New Label()
        Label7 = New Label()
        Label23 = New Label()
        Label22 = New Label()
        Label12 = New Label()
        Label8 = New Label()
        Label6 = New Label()
        Label24 = New Label()
        Label14 = New Label()
        Label13 = New Label()
        Label11 = New Label()
        Label18 = New Label()
        Label10 = New Label()
        Label3 = New Label()
        Label15 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        PictureBox3 = New PictureBox()
        btnChange = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = System.Drawing.Color.SkyBlue
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1680, 50)
        Panel1.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Engravers MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = System.Drawing.Color.Black
        Label1.Location = New Point(68, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(182, 32)
        Label1.TabIndex = 0
        Label1.Text = "VEHICLE"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = System.Drawing.Color.Transparent
        Label2.Font = New Font("Perpetua", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(554, 114)
        Label2.Name = "Label2"
        Label2.Size = New Size(366, 32)
        Label2.TabIndex = 2
        Label2.Text = "Havn't You register Your Vehicle ?"
        ' 
        ' Button1
        ' 
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Viner Hand ITC", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(926, 110)
        Button1.Name = "Button1"
        Button1.Size = New Size(230, 47)
        Button1.TabIndex = 4
        Button1.Text = "Register Here .."
        Button1.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(28, 84)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(348, 201)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 35
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(1313, 73)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(270, 201)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 35
        PictureBox2.TabStop = False
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(428, 184)
        Label9.Name = "Label9"
        Label9.Size = New Size(859, 92)
        Label9.TabIndex = 36
        Label9.Text = resources.GetString("Label9.Text")
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.ButtonHighlight
        GroupBox1.Controls.Add(reg_no)
        GroupBox1.Controls.Add(lblrc_Status)
        GroupBox1.Controls.Add(Label16)
        GroupBox1.Controls.Add(lblFast_No)
        GroupBox1.Controls.Add(lblIns_Name)
        GroupBox1.Controls.Add(lblMfd_Date)
        GroupBox1.Controls.Add(lblModal)
        GroupBox1.Controls.Add(lblseat_Capacity)
        GroupBox1.Controls.Add(lblEngine)
        GroupBox1.Controls.Add(lblIns_ply_No)
        GroupBox1.Controls.Add(lblColor)
        GroupBox1.Controls.Add(lblownership_Status)
        GroupBox1.Controls.Add(lblMake)
        GroupBox1.Controls.Add(lblFuel_Type)
        GroupBox1.Controls.Add(lblChassis)
        GroupBox1.Controls.Add(lblfast_Bank)
        GroupBox1.Controls.Add(lblReg_State)
        GroupBox1.Controls.Add(lblreg_No)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label23)
        GroupBox1.Controls.Add(Label22)
        GroupBox1.Controls.Add(Label12)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label24)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Controls.Add(Label13)
        GroupBox1.Controls.Add(Label11)
        GroupBox1.Controls.Add(Label18)
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label15)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox1.Location = New Point(273, 320)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1111, 511)
        GroupBox1.TabIndex = 37
        GroupBox1.TabStop = False
        GroupBox1.Text = "Detail Of Your Vehicle"
        ' 
        ' reg_no
        ' 
        reg_no.AutoSize = True
        reg_no.Location = New Point(314, 71)
        reg_no.Name = "reg_no"
        reg_no.Size = New Size(0, 22)
        reg_no.TabIndex = 73
        ' 
        ' lblrc_Status
        ' 
        lblrc_Status.AutoSize = True
        lblrc_Status.Location = New Point(796, 460)
        lblrc_Status.Name = "lblrc_Status"
        lblrc_Status.Size = New Size(0, 22)
        lblrc_Status.TabIndex = 72
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(611, 459)
        Label16.Name = "Label16"
        Label16.Size = New Size(105, 23)
        Label16.TabIndex = 71
        Label16.Text = "RC Status"
        ' 
        ' lblFast_No
        ' 
        lblFast_No.AutoSize = True
        lblFast_No.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblFast_No.Location = New Point(803, 54)
        lblFast_No.Name = "lblFast_No"
        lblFast_No.Size = New Size(0, 21)
        lblFast_No.TabIndex = 69
        ' 
        ' lblIns_Name
        ' 
        lblIns_Name.AutoSize = True
        lblIns_Name.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblIns_Name.Location = New Point(806, 359)
        lblIns_Name.Name = "lblIns_Name"
        lblIns_Name.Size = New Size(0, 21)
        lblIns_Name.TabIndex = 69
        ' 
        ' lblMfd_Date
        ' 
        lblMfd_Date.AutoSize = True
        lblMfd_Date.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblMfd_Date.Location = New Point(281, 276)
        lblMfd_Date.Name = "lblMfd_Date"
        lblMfd_Date.Size = New Size(0, 21)
        lblMfd_Date.TabIndex = 69
        ' 
        ' lblModal
        ' 
        lblModal.AutoSize = True
        lblModal.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblModal.Location = New Point(281, 424)
        lblModal.Name = "lblModal"
        lblModal.Size = New Size(0, 21)
        lblModal.TabIndex = 69
        ' 
        ' lblseat_Capacity
        ' 
        lblseat_Capacity.AutoSize = True
        lblseat_Capacity.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblseat_Capacity.Location = New Point(806, 308)
        lblseat_Capacity.Name = "lblseat_Capacity"
        lblseat_Capacity.Size = New Size(0, 21)
        lblseat_Capacity.TabIndex = 69
        ' 
        ' lblEngine
        ' 
        lblEngine.AutoSize = True
        lblEngine.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblEngine.Location = New Point(281, 226)
        lblEngine.Name = "lblEngine"
        lblEngine.Size = New Size(0, 21)
        lblEngine.TabIndex = 69
        ' 
        ' lblIns_ply_No
        ' 
        lblIns_ply_No.AutoSize = True
        lblIns_ply_No.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblIns_ply_No.Location = New Point(796, 411)
        lblIns_ply_No.Name = "lblIns_ply_No"
        lblIns_ply_No.Size = New Size(0, 21)
        lblIns_ply_No.TabIndex = 69
        ' 
        ' lblColor
        ' 
        lblColor.AutoSize = True
        lblColor.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblColor.Location = New Point(812, 210)
        lblColor.Name = "lblColor"
        lblColor.Size = New Size(0, 21)
        lblColor.TabIndex = 69
        ' 
        ' lblownership_Status
        ' 
        lblownership_Status.AutoSize = True
        lblownership_Status.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblownership_Status.Location = New Point(806, 258)
        lblownership_Status.Name = "lblownership_Status"
        lblownership_Status.Size = New Size(0, 21)
        lblownership_Status.TabIndex = 69
        ' 
        ' lblMake
        ' 
        lblMake.AutoSize = True
        lblMake.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblMake.Location = New Point(281, 374)
        lblMake.Name = "lblMake"
        lblMake.Size = New Size(0, 21)
        lblMake.TabIndex = 69
        ' 
        ' lblFuel_Type
        ' 
        lblFuel_Type.AutoSize = True
        lblFuel_Type.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblFuel_Type.Location = New Point(812, 161)
        lblFuel_Type.Name = "lblFuel_Type"
        lblFuel_Type.Size = New Size(0, 21)
        lblFuel_Type.TabIndex = 69
        ' 
        ' lblChassis
        ' 
        lblChassis.AutoSize = True
        lblChassis.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblChassis.Location = New Point(281, 174)
        lblChassis.Name = "lblChassis"
        lblChassis.Size = New Size(0, 21)
        lblChassis.TabIndex = 69
        ' 
        ' lblfast_Bank
        ' 
        lblfast_Bank.AutoSize = True
        lblfast_Bank.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblfast_Bank.Location = New Point(806, 106)
        lblfast_Bank.Name = "lblfast_Bank"
        lblfast_Bank.Size = New Size(0, 21)
        lblfast_Bank.TabIndex = 69
        ' 
        ' lblReg_State
        ' 
        lblReg_State.AutoSize = True
        lblReg_State.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblReg_State.Location = New Point(281, 326)
        lblReg_State.Name = "lblReg_State"
        lblReg_State.Size = New Size(0, 21)
        lblReg_State.TabIndex = 69
        ' 
        ' lblreg_No
        ' 
        lblreg_No.AutoSize = True
        lblreg_No.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Bold)
        lblreg_No.Location = New Point(281, 126)
        lblreg_No.Name = "lblreg_No"
        lblreg_No.Size = New Size(0, 21)
        lblreg_No.TabIndex = 69
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(569, 306)
        Label7.Name = "Label7"
        Label7.Size = New Size(168, 23)
        Label7.TabIndex = 68
        Label7.Text = "Seating Capacity"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label23.Location = New Point(583, 357)
        Label23.Name = "Label23"
        Label23.Size = New Size(154, 23)
        Label23.TabIndex = 66
        Label23.Text = "Insuance Name"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(547, 409)
        Label22.Name = "Label22"
        Label22.Size = New Size(190, 23)
        Label22.TabIndex = 67
        Label22.Text = "Insuance Policy_No"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(640, 208)
        Label12.Name = "Label12"
        Label12.Size = New Size(59, 23)
        Label12.TabIndex = 52
        Label12.Text = "Color"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(620, 159)
        Label8.Name = "Label8"
        Label8.Size = New Size(102, 23)
        Label8.TabIndex = 51
        Label8.Text = "Fuel Type"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(47, 71)
        Label6.Name = "Label6"
        Label6.Size = New Size(206, 23)
        Label6.TabIndex = 48
        Label6.Text = "Registration Number"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label24.Location = New Point(594, 106)
        Label24.Name = "Label24"
        Label24.Size = New Size(128, 23)
        Label24.TabIndex = 43
        Label24.Text = "Fastag Bank"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(592, 54)
        Label14.Name = "Label14"
        Label14.Size = New Size(155, 23)
        Label14.TabIndex = 43
        Label14.Text = "Fastag Number"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(569, 256)
        Label13.Name = "Label13"
        Label13.Size = New Size(178, 23)
        Label13.TabIndex = 41
        Label13.Text = "Ownership Status"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(117, 424)
        Label11.Name = "Label11"
        Label11.Size = New Size(67, 23)
        Label11.TabIndex = 43
        Label11.Text = "Modal" & vbCrLf
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(52, 126)
        Label18.Name = "Label18"
        Label18.Size = New Size(175, 23)
        Label18.TabIndex = 42
        Label18.Text = "Registration Date"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(122, 374)
        Label10.Name = "Label10"
        Label10.Size = New Size(62, 23)
        Label10.TabIndex = 45
        Label10.Text = "Make"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(37, 276)
        Label3.Name = "Label3"
        Label3.Size = New Size(199, 23)
        Label3.TabIndex = 46
        Label3.Text = "Manufacturing Year"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(52, 326)
        Label15.Name = "Label15"
        Label15.Size = New Size(180, 23)
        Label15.TabIndex = 40
        Label15.Text = "Registration State"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(65, 174)
        Label4.Name = "Label4"
        Label4.Size = New Size(162, 23)
        Label4.TabIndex = 44
        Label4.Text = "Chassis Number"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(70, 226)
        Label5.Name = "Label5"
        Label5.Size = New Size(157, 23)
        Label5.TabIndex = 47
        Label5.Text = "Engine Number"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(587, 873)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(613, 99)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 38
        PictureBox3.TabStop = False
        ' 
        ' btnChange
        ' 
        btnChange.FlatAppearance.BorderSize = 0
        btnChange.FlatStyle = FlatStyle.Flat
        btnChange.Font = New Font("Viner Hand ITC", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnChange.Location = New Point(273, 873)
        btnChange.Name = "btnChange"
        btnChange.Size = New Size(175, 61)
        btnChange.TabIndex = 39
        btnChange.Text = "Change"
        btnChange.UseVisualStyleBackColor = True
        ' 
        ' User_Vehicle
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = System.Drawing.Color.White
        ClientSize = New Size(1680, 990)
        Controls.Add(btnChange)
        Controls.Add(PictureBox3)
        Controls.Add(GroupBox1)
        Controls.Add(Label9)
        Controls.Add(Button1)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Cursor = Cursors.Hand
        FormBorderStyle = FormBorderStyle.None
        Name = "User_Vehicle"
        Text = "User_Vehicle"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label9 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label14 As Label
    Friend WithEvents lblFast_No As Label
    Friend WithEvents lblMfd_Date As Label
    Friend WithEvents lblModal As Label
    Friend WithEvents lblEngine As Label
    Friend WithEvents lblMake As Label
    Friend WithEvents lblChassis As Label
    Friend WithEvents lblReg_State As Label
    Friend WithEvents lblreg_No As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents lblIns_Name As Label
    Friend WithEvents lblseat_Capacity As Label
    Friend WithEvents lblIns_ply_No As Label
    Friend WithEvents lblColor As Label
    Friend WithEvents lblownership_Status As Label
    Friend WithEvents lblFuel_Type As Label
    Friend WithEvents lblfast_Bank As Label
    Friend WithEvents lblrc_Status As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents reg_no As Label
    Friend WithEvents btnChange As Button
End Class
