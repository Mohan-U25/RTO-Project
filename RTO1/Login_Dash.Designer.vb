<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login_Dash))
        Panel1 = New Panel()
        User_Login = New RadioButton()
        Admin_Login = New RadioButton()
        PictureBox3 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label2 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        Panel2 = New Panel()
        Panel3 = New Panel()
        Panel4 = New Panel()
        Panel5 = New Panel()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(467, 118)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(620, 540)
        Panel1.TabIndex = 20
        ' 
        ' User_Login
        ' 
        User_Login.AutoSize = True
        User_Login.Font = New Font("Baskerville Old Face", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        User_Login.Location = New Point(842, 82)
        User_Login.Name = "User_Login"
        User_Login.Size = New Size(135, 30)
        User_Login.TabIndex = 18
        User_Login.TabStop = True
        User_Login.Text = "User Login"
        User_Login.UseVisualStyleBackColor = True
        ' 
        ' Admin_Login
        ' 
        Admin_Login.AutoSize = True
        Admin_Login.Font = New Font("Baskerville Old Face", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Admin_Login.Location = New Point(606, 82)
        Admin_Login.Name = "Admin_Login"
        Admin_Login.Size = New Size(156, 30)
        Admin_Login.TabIndex = 19
        Admin_Login.TabStop = True
        Admin_Login.Text = "Admin Login"
        Admin_Login.UseVisualStyleBackColor = True
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(1027, 30)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(44, 39)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 16
        PictureBox3.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(31, 30)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(62, 51)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 17
        PictureBox2.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Baskerville Old Face", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(99, 55)
        Label2.Name = "Label2"
        Label2.Size = New Size(121, 26)
        Label2.TabIndex = 14
        Label2.Text = "mParivahan"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(606, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(348, 26)
        Label1.TabIndex = 15
        Label1.Text = "DriveEase: RTO Management Portal"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(61, 172)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(375, 354)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 13
        PictureBox1.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1118, 15)
        Panel2.TabIndex = 21
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel3.Dock = DockStyle.Bottom
        Panel3.Location = New Point(0, 673)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1118, 15)
        Panel3.TabIndex = 22
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel4.Dock = DockStyle.Left
        Panel4.Location = New Point(0, 15)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(15, 658)
        Panel4.TabIndex = 23
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        Panel5.Dock = DockStyle.Right
        Panel5.Location = New Point(1103, 15)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(15, 658)
        Panel5.TabIndex = 24
        ' 
        ' Login_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1118, 688)
        Controls.Add(Panel5)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(User_Login)
        Controls.Add(Admin_Login)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Login_Dash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login_Dash"
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents User_Login As RadioButton
    Friend WithEvents Admin_Login As RadioButton
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
End Class
