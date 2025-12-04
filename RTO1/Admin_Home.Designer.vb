<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin_Home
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Admin_Home))
        Panel1 = New Panel()
        Label1 = New Label()
        Panel2 = New Panel()
        lblVehicleCount = New Label()
        Label3 = New Label()
        PictureBox1 = New PictureBox()
        Button1 = New Button()
        Label2 = New Label()
        Images_Pic = New PictureBox()
        Timer1 = New Timer(components)
        PictureBox4 = New PictureBox()
        Panel3 = New Panel()
        lblUserCount = New Label()
        PictureBox5 = New PictureBox()
        Button2 = New Button()
        Label7 = New Label()
        PictureBox6 = New PictureBox()
        PictureBox7 = New PictureBox()
        PictureBox8 = New PictureBox()
        PictureBox9 = New PictureBox()
        PictureBox10 = New PictureBox()
        PictureBox11 = New PictureBox()
        PictureBox12 = New PictureBox()
        Label4 = New Label()
        PictureBox2 = New PictureBox()
        Label5 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(Images_Pic, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox12, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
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
        Label1.Location = New Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(127, 32)
        Label1.TabIndex = 0
        Label1.Text = "Home"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Gold
        Panel2.Controls.Add(lblVehicleCount)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Controls.Add(Button1)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(1210, 665)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(304, 171)
        Panel2.TabIndex = 3
        ' 
        ' lblVehicleCount
        ' 
        lblVehicleCount.AutoSize = True
        lblVehicleCount.Font = New Font("Tempus Sans ITC", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblVehicleCount.Location = New Point(67, 30)
        lblVehicleCount.Name = "lblVehicleCount"
        lblVehicleCount.Size = New Size(0, 53)
        lblVehicleCount.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(61, 30)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 33)
        Label3.TabIndex = 7
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(186, 30)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(95, 76)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 4
        PictureBox1.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackgroundImageLayout = ImageLayout.None
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Viner Hand ITC", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Image = CType(resources.GetObject("Button1.Image"), Image)
        Button1.ImageAlign = ContentAlignment.MiddleRight
        Button1.Location = New Point(0, 126)
        Button1.Name = "Button1"
        Button1.Size = New Size(304, 50)
        Button1.TabIndex = 6
        Button1.Text = "More Info"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Baskerville Old Face", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(28, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(138, 26)
        Label2.TabIndex = 5
        Label2.Text = "Total Vehicle"
        ' 
        ' Images_Pic
        ' 
        Images_Pic.Location = New Point(172, 107)
        Images_Pic.Name = "Images_Pic"
        Images_Pic.Size = New Size(1342, 448)
        Images_Pic.SizeMode = PictureBoxSizeMode.StretchImage
        Images_Pic.TabIndex = 6
        Images_Pic.TabStop = False
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 1000
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(12, 56)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(140, 111)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 7
        PictureBox4.TabStop = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Gold
        Panel3.Controls.Add(lblUserCount)
        Panel3.Controls.Add(PictureBox5)
        Panel3.Controls.Add(Button2)
        Panel3.Controls.Add(Label7)
        Panel3.Location = New Point(848, 665)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(304, 171)
        Panel3.TabIndex = 3
        ' 
        ' lblUserCount
        ' 
        lblUserCount.AutoSize = True
        lblUserCount.Font = New Font("Tempus Sans ITC", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUserCount.Location = New Point(73, 30)
        lblUserCount.Name = "lblUserCount"
        lblUserCount.Size = New Size(0, 49)
        lblUserCount.TabIndex = 7
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(186, 30)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(95, 76)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 4
        PictureBox5.TabStop = False
        ' 
        ' Button2
        ' 
        Button2.BackgroundImageLayout = ImageLayout.None
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Viner Hand ITC", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button2.Image = CType(resources.GetObject("Button2.Image"), Image)
        Button2.ImageAlign = ContentAlignment.MiddleRight
        Button2.Location = New Point(0, 126)
        Button2.Name = "Button2"
        Button2.Size = New Size(304, 50)
        Button2.TabIndex = 6
        Button2.Text = "More Info"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Baskerville Old Face", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(41, 88)
        Label7.Name = "Label7"
        Label7.Size = New Size(111, 26)
        Label7.TabIndex = 5
        Label7.Text = "Total User"
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(188, 875)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(181, 69)
        PictureBox6.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox6.TabIndex = 8
        PictureBox6.TabStop = False
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(370, 875)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(181, 69)
        PictureBox7.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox7.TabIndex = 8
        PictureBox7.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = CType(resources.GetObject("PictureBox8.Image"), Image)
        PictureBox8.Location = New Point(552, 875)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(181, 69)
        PictureBox8.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox8.TabIndex = 8
        PictureBox8.TabStop = False
        ' 
        ' PictureBox9
        ' 
        PictureBox9.Image = CType(resources.GetObject("PictureBox9.Image"), Image)
        PictureBox9.Location = New Point(734, 875)
        PictureBox9.Name = "PictureBox9"
        PictureBox9.Size = New Size(181, 69)
        PictureBox9.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox9.TabIndex = 8
        PictureBox9.TabStop = False
        ' 
        ' PictureBox10
        ' 
        PictureBox10.Image = CType(resources.GetObject("PictureBox10.Image"), Image)
        PictureBox10.Location = New Point(916, 875)
        PictureBox10.Name = "PictureBox10"
        PictureBox10.Size = New Size(181, 69)
        PictureBox10.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox10.TabIndex = 8
        PictureBox10.TabStop = False
        ' 
        ' PictureBox11
        ' 
        PictureBox11.Image = CType(resources.GetObject("PictureBox11.Image"), Image)
        PictureBox11.Location = New Point(1098, 875)
        PictureBox11.Name = "PictureBox11"
        PictureBox11.Size = New Size(181, 69)
        PictureBox11.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox11.TabIndex = 8
        PictureBox11.TabStop = False
        ' 
        ' PictureBox12
        ' 
        PictureBox12.Image = CType(resources.GetObject("PictureBox12.Image"), Image)
        PictureBox12.Location = New Point(1280, 875)
        PictureBox12.Name = "PictureBox12"
        PictureBox12.Size = New Size(181, 69)
        PictureBox12.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox12.TabIndex = 8
        PictureBox12.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Viner Hand ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(652, 571)
        Label4.Name = "Label4"
        Label4.Size = New Size(375, 48)
        Label4.TabIndex = 9
        Label4.Text = "RTO Management System"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(12, 571)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(296, 298)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 10
        PictureBox2.TabStop = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(398, 684)
        Label5.Name = "Label5"
        Label5.Size = New Size(375, 92)
        Label5.TabIndex = 11
        Label5.Text = "The RTO Management System helps " & vbCrLf & "admins manage registrations, licenses, " & vbCrLf & "permits, enforcement, and reports," & vbCrLf & " ensuring efficiency and transparency."
        ' 
        ' Admin_Home
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1680, 990)
        Controls.Add(Label5)
        Controls.Add(PictureBox2)
        Controls.Add(Label4)
        Controls.Add(PictureBox11)
        Controls.Add(PictureBox8)
        Controls.Add(PictureBox10)
        Controls.Add(PictureBox7)
        Controls.Add(PictureBox12)
        Controls.Add(PictureBox9)
        Controls.Add(PictureBox6)
        Controls.Add(PictureBox4)
        Controls.Add(Images_Pic)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Admin_Home"
        Text = "Admin_Home"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(Images_Pic, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox12, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Images_Pic As PictureBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lblVehicleCount As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents lblUserCount As Label
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents PictureBox11 As PictureBox
    Friend WithEvents PictureBox12 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label5 As Label
End Class
