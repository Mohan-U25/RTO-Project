<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Forgot_Password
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Forgot_Password))
        PictureBox1 = New PictureBox()
        btnResetPassword = New Button()
        txtConfirmNewPassword = New TextBox()
        txtNewPassword = New TextBox()
        txtOldPassword = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label5 = New Label()
        txtUsername = New TextBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(334, 11)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(39, 32)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 21
        PictureBox1.TabStop = False
        ' 
        ' btnResetPassword
        ' 
        btnResetPassword.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        btnResetPassword.FlatAppearance.BorderSize = 0
        btnResetPassword.FlatStyle = FlatStyle.Flat
        btnResetPassword.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnResetPassword.Location = New Point(119, 421)
        btnResetPassword.Name = "btnResetPassword"
        btnResetPassword.Size = New Size(188, 39)
        btnResetPassword.TabIndex = 4
        btnResetPassword.Text = "Reset Password"
        btnResetPassword.UseVisualStyleBackColor = False
        ' 
        ' txtConfirmNewPassword
        ' 
        txtConfirmNewPassword.BorderStyle = BorderStyle.FixedSingle
        txtConfirmNewPassword.Font = New Font("Century Schoolbook", 12F)
        txtConfirmNewPassword.Location = New Point(50, 363)
        txtConfirmNewPassword.Name = "txtConfirmNewPassword"
        txtConfirmNewPassword.Size = New Size(325, 32)
        txtConfirmNewPassword.TabIndex = 3
        ' 
        ' txtNewPassword
        ' 
        txtNewPassword.BorderStyle = BorderStyle.FixedSingle
        txtNewPassword.Font = New Font("Century Schoolbook", 12F)
        txtNewPassword.Location = New Point(50, 270)
        txtNewPassword.Name = "txtNewPassword"
        txtNewPassword.Size = New Size(325, 32)
        txtNewPassword.TabIndex = 2
        ' 
        ' txtOldPassword
        ' 
        txtOldPassword.BorderStyle = BorderStyle.FixedSingle
        txtOldPassword.Font = New Font("Century Schoolbook", 12F)
        txtOldPassword.Location = New Point(50, 176)
        txtOldPassword.Name = "txtOldPassword"
        txtOldPassword.Size = New Size(325, 32)
        txtOldPassword.TabIndex = 1
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Baskerville Old Face", 12F)
        Label4.Location = New Point(50, 328)
        Label4.Name = "Label4"
        Label4.Size = New Size(257, 23)
        Label4.TabIndex = 13
        Label4.Text = "Re-Enter Your NEW Password"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Baskerville Old Face", 12F)
        Label3.Location = New Point(50, 233)
        Label3.Name = "Label3"
        Label3.Size = New Size(230, 23)
        Label3.TabIndex = 14
        Label3.Text = "Enter Your NEW Password"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Baskerville Old Face", 12F)
        Label2.Location = New Point(50, 141)
        Label2.Name = "Label2"
        Label2.Size = New Size(225, 23)
        Label2.TabIndex = 15
        Label2.Text = "Enter Your OLD Password"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(141, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(145, 22)
        Label1.TabIndex = 16
        Label1.Text = "Forgot Password"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Baskerville Old Face", 12F)
        Label5.Location = New Point(50, 64)
        Label5.Name = "Label5"
        Label5.Size = New Size(152, 23)
        Label5.TabIndex = 15
        Label5.Text = "Enter Your Name"
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.Font = New Font("Century Schoolbook", 12F)
        txtUsername.Location = New Point(50, 99)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(325, 32)
        txtUsername.TabIndex = 0
        ' 
        ' Forgot_Password
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ScrollBar
        ClientSize = New Size(418, 493)
        Controls.Add(PictureBox1)
        Controls.Add(btnResetPassword)
        Controls.Add(txtConfirmNewPassword)
        Controls.Add(txtNewPassword)
        Controls.Add(txtUsername)
        Controls.Add(txtOldPassword)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label5)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Forgot_Password"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Forgot_Password"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnResetPassword As Button
    Friend WithEvents txtConfirmNewPassword As TextBox
    Friend WithEvents txtNewPassword As TextBox
    Friend WithEvents txtOldPassword As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtUsername As TextBox
End Class
