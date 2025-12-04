<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Admin_Login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Admin_Login))
        PictureBox5 = New PictureBox()
        PictureBox4 = New PictureBox()
        Admin_Cancel = New Button()
        btnLoginAdmin = New Button()
        Panel2 = New Panel()
        PictureBox3 = New PictureBox()
        txtPasswordAdmin = New TextBox()
        Panel1 = New Panel()
        PictureBox2 = New PictureBox()
        txtUsernameAdmin = New TextBox()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox5
        ' 
        PictureBox5.BackColor = Color.White
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(170, 423)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(47, 51)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 23
        PictureBox5.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackColor = Color.Blue
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(169, 365)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(48, 48)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 24
        PictureBox4.TabStop = False
        ' 
        ' Admin_Cancel
        ' 
        Admin_Cancel.BackColor = Color.White
        Admin_Cancel.Cursor = Cursors.Hand
        Admin_Cancel.FlatAppearance.BorderSize = 0
        Admin_Cancel.FlatStyle = FlatStyle.Flat
        Admin_Cancel.Font = New Font("Baskerville Old Face", 16.2F)
        Admin_Cancel.ForeColor = Color.Black
        Admin_Cancel.Location = New Point(152, 419)
        Admin_Cancel.Name = "Admin_Cancel"
        Admin_Cancel.Size = New Size(314, 55)
        Admin_Cancel.TabIndex = 21
        Admin_Cancel.Text = "Cancel"
        Admin_Cancel.UseVisualStyleBackColor = False
        ' 
        ' btnLoginAdmin
        ' 
        btnLoginAdmin.BackColor = Color.Blue
        btnLoginAdmin.Cursor = Cursors.Hand
        btnLoginAdmin.FlatAppearance.BorderSize = 0
        btnLoginAdmin.FlatStyle = FlatStyle.Flat
        btnLoginAdmin.Font = New Font("Baskerville Old Face", 16.2F)
        btnLoginAdmin.ForeColor = Color.White
        btnLoginAdmin.Location = New Point(152, 359)
        btnLoginAdmin.Name = "btnLoginAdmin"
        btnLoginAdmin.Size = New Size(314, 54)
        btnLoginAdmin.TabIndex = 20
        btnLoginAdmin.Text = "Login"
        btnLoginAdmin.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(PictureBox3)
        Panel2.Controls.Add(txtPasswordAdmin)
        Panel2.Location = New Point(154, 254)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(314, 57)
        Panel2.TabIndex = 19
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(12, 7)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(50, 43)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 1
        PictureBox3.TabStop = False
        ' 
        ' txtPasswordAdmin
        ' 
        txtPasswordAdmin.BorderStyle = BorderStyle.None
        txtPasswordAdmin.Font = New Font("Century Schoolbook", 12F)
        txtPasswordAdmin.Location = New Point(81, 15)
        txtPasswordAdmin.Name = "txtPasswordAdmin"
        txtPasswordAdmin.Size = New Size(200, 25)
        txtPasswordAdmin.TabIndex = 0
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(txtUsernameAdmin)
        Panel1.Location = New Point(154, 193)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(314, 55)
        Panel1.TabIndex = 18
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(12, 6)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(50, 43)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' txtUsernameAdmin
        ' 
        txtUsernameAdmin.BorderStyle = BorderStyle.None
        txtUsernameAdmin.Font = New Font("Century Schoolbook", 12F)
        txtUsernameAdmin.Location = New Point(81, 14)
        txtUsernameAdmin.Name = "txtUsernameAdmin"
        txtUsernameAdmin.Size = New Size(200, 25)
        txtUsernameAdmin.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tempus Sans ITC", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(239, 142)
        Label1.Name = "Label1"
        Label1.Size = New Size(185, 37)
        Label1.TabIndex = 25
        Label1.Text = "Admin Login"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(292, 66)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(72, 73)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 22
        PictureBox1.TabStop = False
        ' 
        ' Admin_Login
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(620, 540)
        Controls.Add(PictureBox5)
        Controls.Add(PictureBox4)
        Controls.Add(Admin_Cancel)
        Controls.Add(btnLoginAdmin)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Admin_Login"
        Text = "Admin_Login"
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Admin_Cancel As Button
    Friend WithEvents btnLoginAdmin As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents txtPasswordAdmin As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents txtUsernameAdmin As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
