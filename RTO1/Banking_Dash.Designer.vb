<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Banking_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(banking_dash))
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        cmbPreferredBank = New ComboBox()
        PictureBox8 = New PictureBox()
        Label2 = New Label()
        Label3 = New Label()
        txtUserID = New TextBox()
        Label4 = New Label()
        btnCancel = New Button()
        btnPayNow = New Button()
        Label5 = New Label()
        txtPassword = New TextBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(2, 160)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(297, 261)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(809, 12)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(109, 98)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 0
        PictureBox2.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Baskerville Old Face", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(247, 85)
        Label1.Name = "Label1"
        Label1.Size = New Size(126, 23)
        Label1.TabIndex = 1
        Label1.Text = "Prefered Bank"
        ' 
        ' cmbPreferredBank
        ' 
        cmbPreferredBank.Font = New Font("Century Schoolbook", 9F)
        cmbPreferredBank.FormattingEnabled = True
        cmbPreferredBank.Location = New Point(425, 82)
        cmbPreferredBank.Name = "cmbPreferredBank"
        cmbPreferredBank.Size = New Size(346, 26)
        cmbPreferredBank.TabIndex = 2
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = CType(resources.GetObject("PictureBox8.Image"), Image)
        PictureBox8.Location = New Point(769, 392)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(149, 21)
        PictureBox8.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox8.TabIndex = 14
        PictureBox8.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Baskerville Old Face", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(772, 374)
        Label2.Name = "Label2"
        Label2.Size = New Size(71, 14)
        Label2.TabIndex = 13
        Label2.Text = "Powered By"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Baskerville Old Face", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(289, 133)
        Label3.Name = "Label3"
        Label3.Size = New Size(75, 23)
        Label3.TabIndex = 1
        Label3.Text = "User ID"
        ' 
        ' txtUserID
        ' 
        txtUserID.BorderStyle = BorderStyle.FixedSingle
        txtUserID.Font = New Font("Century Schoolbook", 9F)
        txtUserID.Location = New Point(425, 134)
        txtUserID.Name = "txtUserID"
        txtUserID.Size = New Size(346, 26)
        txtUserID.TabIndex = 15
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(28, 24)
        Label4.Name = "Label4"
        Label4.Size = New Size(222, 41)
        Label4.TabIndex = 16
        Label4.Text = "𝒩𝑒𝓉 𝐵𝒶𝓃𝓀𝒾𝓃𝑔"
        ' 
        ' btnCancel
        ' 
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCancel.Location = New Point(426, 274)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(346, 29)
        btnCancel.TabIndex = 17
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' btnPayNow
        ' 
        btnPayNow.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnPayNow.FlatAppearance.BorderSize = 0
        btnPayNow.FlatStyle = FlatStyle.Flat
        btnPayNow.Font = New Font("Viner Hand ITC", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPayNow.ForeColor = Color.White
        btnPayNow.ImageAlign = ContentAlignment.MiddleLeft
        btnPayNow.Location = New Point(425, 230)
        btnPayNow.Name = "btnPayNow"
        btnPayNow.Size = New Size(346, 38)
        btnPayNow.TabIndex = 18
        btnPayNow.Text = "PAY NOW"
        btnPayNow.UseVisualStyleBackColor = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Baskerville Old Face", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(289, 174)
        Label5.Name = "Label5"
        Label5.Size = New Size(84, 23)
        Label5.TabIndex = 1
        Label5.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Font = New Font("Century Schoolbook", 9F)
        txtPassword.Location = New Point(426, 175)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(346, 26)
        txtPassword.TabIndex = 15
        ' 
        ' banking_dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(930, 423)
        Controls.Add(btnCancel)
        Controls.Add(btnPayNow)
        Controls.Add(Label4)
        Controls.Add(txtPassword)
        Controls.Add(txtUserID)
        Controls.Add(PictureBox8)
        Controls.Add(Label2)
        Controls.Add(Label5)
        Controls.Add(cmbPreferredBank)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "banking_dash"
        Text = "Banking_Dash"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbPreferredBank As ComboBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtUserID As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnPayNow As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents txtPassword As TextBox
End Class
