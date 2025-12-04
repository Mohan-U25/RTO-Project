<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Profile_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Profile_Dash))
        btnsave = New Button()
        Cmbgender = New ComboBox()
        dtpDOB = New DateTimePicker()
        txtAddress = New TextBox()
        txtzipcode = New TextBox()
        txtcity = New TextBox()
        txtfullname = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        cmbstate = New ComboBox()
        User_Name = New Label()
        lblusername = New Label()
        SuspendLayout()
        ' 
        ' btnsave
        ' 
        btnsave.BackColor = Color.AntiqueWhite
        btnsave.FlatStyle = FlatStyle.Flat
        btnsave.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnsave.ForeColor = Color.Black
        btnsave.Image = CType(resources.GetObject("btnsave.Image"), Image)
        btnsave.Location = New Point(190, 468)
        btnsave.Name = "btnsave"
        btnsave.Size = New Size(118, 54)
        btnsave.TabIndex = 7
        btnsave.Text = "Save"
        btnsave.TextImageRelation = TextImageRelation.ImageBeforeText
        btnsave.UseVisualStyleBackColor = False
        ' 
        ' Cmbgender
        ' 
        Cmbgender.Font = New Font("Century Schoolbook", 10.2F)
        Cmbgender.FormattingEnabled = True
        Cmbgender.Items.AddRange(New Object() {"Male", "Female"})
        Cmbgender.Location = New Point(188, 404)
        Cmbgender.Name = "Cmbgender"
        Cmbgender.Size = New Size(237, 29)
        Cmbgender.TabIndex = 6
        ' 
        ' dtpDOB
        ' 
        dtpDOB.Font = New Font("Century Schoolbook", 10.2F)
        dtpDOB.Location = New Point(188, 129)
        dtpDOB.Name = "dtpDOB"
        dtpDOB.Size = New Size(237, 28)
        dtpDOB.TabIndex = 1
        ' 
        ' txtAddress
        ' 
        txtAddress.BackColor = Color.White
        txtAddress.BorderStyle = BorderStyle.FixedSingle
        txtAddress.Font = New Font("Century Schoolbook", 10.2F)
        txtAddress.Location = New Point(188, 179)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(237, 59)
        txtAddress.TabIndex = 2
        ' 
        ' txtzipcode
        ' 
        txtzipcode.BackColor = Color.White
        txtzipcode.BorderStyle = BorderStyle.FixedSingle
        txtzipcode.Font = New Font("Century Schoolbook", 10.2F)
        txtzipcode.Location = New Point(188, 358)
        txtzipcode.Name = "txtzipcode"
        txtzipcode.Size = New Size(237, 28)
        txtzipcode.TabIndex = 5
        ' 
        ' txtcity
        ' 
        txtcity.BackColor = Color.White
        txtcity.BorderStyle = BorderStyle.FixedSingle
        txtcity.Font = New Font("Century Schoolbook", 10.2F)
        txtcity.Location = New Point(188, 268)
        txtcity.Name = "txtcity"
        txtcity.Size = New Size(237, 28)
        txtcity.TabIndex = 3
        ' 
        ' txtfullname
        ' 
        txtfullname.BackColor = Color.White
        txtfullname.BorderStyle = BorderStyle.FixedSingle
        txtfullname.Font = New Font("Century Schoolbook", 10.2F)
        txtfullname.Location = New Point(188, 80)
        txtfullname.Name = "txtfullname"
        txtfullname.Size = New Size(237, 28)
        txtfullname.TabIndex = 0
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(58, 409)
        Label7.Name = "Label7"
        Label7.Size = New Size(78, 23)
        Label7.TabIndex = 22
        Label7.Text = "Gender"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(41, 358)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 23)
        Label6.TabIndex = 23
        Label6.Text = " Zip Code"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(58, 313)
        Label5.Name = "Label5"
        Label5.Size = New Size(60, 23)
        Label5.TabIndex = 24
        Label5.Text = "State"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(69, 268)
        Label4.Name = "Label4"
        Label4.Size = New Size(49, 23)
        Label4.TabIndex = 25
        Label4.Text = "City"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(54, 175)
        Label3.Name = "Label3"
        Label3.Size = New Size(83, 23)
        Label3.TabIndex = 26
        Label3.Text = "Address"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(33, 129)
        Label1.Name = "Label1"
        Label1.Size = New Size(139, 23)
        Label1.TabIndex = 27
        Label1.Text = "Date Of Birth"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(54, 80)
        Label2.Name = "Label2"
        Label2.Size = New Size(108, 23)
        Label2.TabIndex = 28
        Label2.Text = "Full Name"
        ' 
        ' cmbstate
        ' 
        cmbstate.Font = New Font("Century Schoolbook", 10.2F)
        cmbstate.FormattingEnabled = True
        cmbstate.Items.AddRange(New Object() {"Karnataka", "Goa", "kerala", "Andra Prdesh", "Maharashtra", "Gujarat"})
        cmbstate.Location = New Point(188, 314)
        cmbstate.Name = "cmbstate"
        cmbstate.Size = New Size(237, 29)
        cmbstate.TabIndex = 4
        ' 
        ' User_Name
        ' 
        User_Name.AutoSize = True
        User_Name.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        User_Name.Location = New Point(69, 32)
        User_Name.Name = "User_Name"
        User_Name.Size = New Size(78, 23)
        User_Name.TabIndex = 28
        User_Name.Text = "UserID"
        ' 
        ' lblusername
        ' 
        lblusername.AutoSize = True
        lblusername.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblusername.Location = New Point(188, 35)
        lblusername.Name = "lblusername"
        lblusername.Size = New Size(0, 21)
        lblusername.TabIndex = 37
        ' 
        ' Profile_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(487, 563)
        Controls.Add(lblusername)
        Controls.Add(btnsave)
        Controls.Add(cmbstate)
        Controls.Add(Cmbgender)
        Controls.Add(dtpDOB)
        Controls.Add(txtAddress)
        Controls.Add(txtzipcode)
        Controls.Add(txtcity)
        Controls.Add(txtfullname)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(User_Name)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Name = "Profile_Dash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Profile_Dash"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnsave As Button
    Friend WithEvents Cmbgender As ComboBox
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtzipcode As TextBox
    Friend WithEvents txtcity As TextBox
    Friend WithEvents txtfullname As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbstate As ComboBox
    Friend WithEvents User_Name As Label
    Friend WithEvents lblusername As Label
End Class
