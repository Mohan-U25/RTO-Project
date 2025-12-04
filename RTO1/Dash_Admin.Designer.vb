<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dash_Admin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dash_Admin))
        Admin_Home = New Button()
        Panel3 = New Panel()
        But_Notification = New Button()
        Label1 = New Label()
        PictureBox6 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox7 = New PictureBox()
        Menu = New Button()
        Label3 = New Label()
        Detail = New Panel()
        Button4 = New Button()
        Admin_EPay = New Button()
        Admin_About = New Button()
        Admin_Detail = New Panel()
        Panel2 = New Panel()
        Label2 = New Label()
        PictureBox5 = New PictureBox()
        But_History = New Button()
        Panel3.SuspendLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        Detail.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Admin_Home
        ' 
        Admin_Home.BackgroundImage = CType(resources.GetObject("Admin_Home.BackgroundImage"), Image)
        Admin_Home.BackgroundImageLayout = ImageLayout.None
        Admin_Home.FlatAppearance.BorderSize = 0
        Admin_Home.FlatStyle = FlatStyle.Flat
        Admin_Home.Font = New Font("Times New Roman", 18F)
        Admin_Home.ForeColor = Color.Black
        Admin_Home.ImageAlign = ContentAlignment.MiddleLeft
        Admin_Home.Location = New Point(6, 51)
        Admin_Home.Name = "Admin_Home"
        Admin_Home.Size = New Size(244, 71)
        Admin_Home.TabIndex = 1
        Admin_Home.Text = "Home"
        Admin_Home.TextAlign = ContentAlignment.MiddleRight
        Admin_Home.UseVisualStyleBackColor = True
        ' 
        ' Panel3
        ' 
        Panel3.BackgroundImage = CType(resources.GetObject("Panel3.BackgroundImage"), Image)
        Panel3.BackgroundImageLayout = ImageLayout.Stretch
        Panel3.Controls.Add(But_Notification)
        Panel3.Controls.Add(Label1)
        Panel3.Controls.Add(PictureBox6)
        Panel3.Controls.Add(PictureBox3)
        Panel3.Controls.Add(PictureBox7)
        Panel3.Controls.Add(Menu)
        Panel3.Controls.Add(Label3)
        Panel3.Location = New Point(250, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1692, 100)
        Panel3.TabIndex = 6
        ' 
        ' But_Notification
        ' 
        But_Notification.BackgroundImage = CType(resources.GetObject("But_Notification.BackgroundImage"), Image)
        But_Notification.BackgroundImageLayout = ImageLayout.Stretch
        But_Notification.FlatAppearance.BorderSize = 0
        But_Notification.FlatStyle = FlatStyle.Flat
        But_Notification.Location = New Point(1317, 27)
        But_Notification.Name = "But_Notification"
        But_Notification.Size = New Size(57, 53)
        But_Notification.TabIndex = 9
        But_Notification.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Baskerville Old Face", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(1609, 59)
        Label1.Name = "Label1"
        Label1.Size = New Size(59, 21)
        Label1.TabIndex = 9
        Label1.Text = "Online"
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(1449, 17)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(69, 72)
        PictureBox6.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox6.TabIndex = 13
        PictureBox6.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(1590, 59)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(20, 21)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 5
        PictureBox3.TabStop = False
        ' 
        ' PictureBox7
        ' 
        PictureBox7.BackColor = Color.White
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(1380, 27)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(57, 53)
        PictureBox7.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox7.TabIndex = 14
        PictureBox7.TabStop = False
        ' 
        ' Menu
        ' 
        Menu.BackColor = Color.White
        Menu.BackgroundImage = CType(resources.GetObject("Menu.BackgroundImage"), Image)
        Menu.FlatAppearance.BorderSize = 0
        Menu.FlatStyle = FlatStyle.Flat
        Menu.Location = New Point(4, 5)
        Menu.Name = "Menu"
        Menu.Size = New Size(65, 65)
        Menu.TabIndex = 1
        Menu.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(1527, 28)
        Label3.Name = "Label3"
        Label3.Size = New Size(148, 23)
        Label3.TabIndex = 0
        Label3.Text = "Welcome, RTO"
        ' 
        ' Detail
        ' 
        Detail.BackColor = Color.SkyBlue
        Detail.Controls.Add(But_History)
        Detail.Controls.Add(Button4)
        Detail.Controls.Add(Admin_EPay)
        Detail.Controls.Add(Admin_About)
        Detail.Controls.Add(Admin_Home)
        Detail.Location = New Point(0, 100)
        Detail.Name = "Detail"
        Detail.Size = New Size(250, 1004)
        Detail.TabIndex = 7
        ' 
        ' Button4
        ' 
        Button4.BackgroundImage = CType(resources.GetObject("Button4.BackgroundImage"), Image)
        Button4.BackgroundImageLayout = ImageLayout.None
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = Color.Black
        Button4.ImageAlign = ContentAlignment.MiddleLeft
        Button4.Location = New Point(3, 911)
        Button4.Name = "Button4"
        Button4.Size = New Size(247, 65)
        Button4.TabIndex = 10
        Button4.Text = "LogOut"
        Button4.TextAlign = ContentAlignment.MiddleRight
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Admin_EPay
        ' 
        Admin_EPay.BackgroundImage = CType(resources.GetObject("Admin_EPay.BackgroundImage"), Image)
        Admin_EPay.BackgroundImageLayout = ImageLayout.None
        Admin_EPay.FlatAppearance.BorderSize = 0
        Admin_EPay.FlatStyle = FlatStyle.Flat
        Admin_EPay.Font = New Font("Times New Roman", 18F)
        Admin_EPay.ForeColor = Color.Black
        Admin_EPay.ImageAlign = ContentAlignment.MiddleLeft
        Admin_EPay.Location = New Point(3, 150)
        Admin_EPay.Name = "Admin_EPay"
        Admin_EPay.Size = New Size(244, 71)
        Admin_EPay.TabIndex = 1
        Admin_EPay.Text = "Report"
        Admin_EPay.TextAlign = ContentAlignment.MiddleRight
        Admin_EPay.UseVisualStyleBackColor = True
        ' 
        ' Admin_About
        ' 
        Admin_About.BackgroundImage = CType(resources.GetObject("Admin_About.BackgroundImage"), Image)
        Admin_About.BackgroundImageLayout = ImageLayout.None
        Admin_About.FlatAppearance.BorderSize = 0
        Admin_About.FlatStyle = FlatStyle.Flat
        Admin_About.Font = New Font("Times New Roman", 18F)
        Admin_About.ForeColor = Color.Black
        Admin_About.ImageAlign = ContentAlignment.MiddleLeft
        Admin_About.Location = New Point(3, 369)
        Admin_About.Name = "Admin_About"
        Admin_About.Size = New Size(247, 71)
        Admin_About.TabIndex = 1
        Admin_About.Text = "About"
        Admin_About.TextAlign = ContentAlignment.MiddleRight
        Admin_About.UseVisualStyleBackColor = True
        ' 
        ' Admin_Detail
        ' 
        Admin_Detail.Location = New Point(250, 100)
        Admin_Detail.Name = "Admin_Detail"
        Admin_Detail.Size = New Size(1680, 990)
        Admin_Detail.TabIndex = 8
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(PictureBox5)
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(250, 100)
        Panel2.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(99, 45)
        Label2.Name = "Label2"
        Label2.Size = New Size(123, 26)
        Label2.TabIndex = 15
        Label2.Text = "mParivahan"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(29, 27)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(65, 47)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 14
        PictureBox5.TabStop = False
        ' 
        ' But_History
        ' 
        But_History.BackgroundImage = CType(resources.GetObject("But_History.BackgroundImage"), Image)
        But_History.BackgroundImageLayout = ImageLayout.None
        But_History.FlatAppearance.BorderSize = 0
        But_History.FlatStyle = FlatStyle.Flat
        But_History.Font = New Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        But_History.Location = New Point(3, 263)
        But_History.Name = "But_History"
        But_History.RightToLeft = RightToLeft.No
        But_History.Size = New Size(247, 71)
        But_History.TabIndex = 9
        But_History.Text = "History"
        But_History.TextAlign = ContentAlignment.MiddleRight
        But_History.UseVisualStyleBackColor = True
        ' 
        ' Dash_Admin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1942, 1102)
        Controls.Add(Panel2)
        Controls.Add(Admin_Detail)
        Controls.Add(Panel3)
        Controls.Add(Detail)
        FormBorderStyle = FormBorderStyle.None
        Name = "Dash_Admin"
        Text = "Dash_Admin"
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        Detail.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Admin_Home As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Menu As Button
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Detail As Panel
    Friend WithEvents Admin_EPay As Button
    Friend WithEvents Admin_About As Button
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents Admin_Detail As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents Button4 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents But_Notification As Button
    Friend WithEvents But_History As Button
End Class
