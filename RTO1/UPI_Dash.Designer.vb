<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UPI_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UPI_Dash))
        Label1 = New Label()
        btnGPay = New Button()
        btnPhonePe = New Button()
        btnBHIM = New Button()
        Label2 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label3 = New Label()
        Label4 = New Label()
        btnAmazonPay = New Button()
        btnPaytm = New Button()
        pnlUPIForm = New Panel()
        btnCancel = New Button()
        btnPayNow = New Button()
        txtUPIAddress = New TextBox()
        Text_Address = New Label()
        PictureBox8 = New PictureBox()
        Label5 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        pnlUPIForm.SuspendLayout()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(22, 35)
        Label1.Name = "Label1"
        Label1.Size = New Size(168, 23)
        Label1.TabIndex = 0
        Label1.Text = "Select a UPI App"
        ' 
        ' btnGPay
        ' 
        btnGPay.BackgroundImage = CType(resources.GetObject("btnGPay.BackgroundImage"), Image)
        btnGPay.BackgroundImageLayout = ImageLayout.Stretch
        btnGPay.FlatAppearance.BorderSize = 0
        btnGPay.FlatStyle = FlatStyle.Flat
        btnGPay.Location = New Point(263, 86)
        btnGPay.Name = "btnGPay"
        btnGPay.Size = New Size(104, 36)
        btnGPay.TabIndex = 1
        btnGPay.UseVisualStyleBackColor = True
        ' 
        ' btnPhonePe
        ' 
        btnPhonePe.BackgroundImage = CType(resources.GetObject("btnPhonePe.BackgroundImage"), Image)
        btnPhonePe.BackgroundImageLayout = ImageLayout.Stretch
        btnPhonePe.FlatAppearance.BorderSize = 0
        btnPhonePe.FlatStyle = FlatStyle.Flat
        btnPhonePe.Location = New Point(405, 86)
        btnPhonePe.Name = "btnPhonePe"
        btnPhonePe.Size = New Size(136, 36)
        btnPhonePe.TabIndex = 3
        btnPhonePe.UseVisualStyleBackColor = True
        ' 
        ' btnBHIM
        ' 
        btnBHIM.BackgroundImage = CType(resources.GetObject("btnBHIM.BackgroundImage"), Image)
        btnBHIM.BackgroundImageLayout = ImageLayout.Stretch
        btnBHIM.FlatAppearance.BorderSize = 0
        btnBHIM.FlatStyle = FlatStyle.Flat
        btnBHIM.Location = New Point(57, 85)
        btnBHIM.Name = "btnBHIM"
        btnBHIM.Size = New Size(166, 37)
        btnBHIM.TabIndex = 5
        btnBHIM.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.FlatStyle = FlatStyle.Flat
        Label2.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(406, 338)
        Label2.Name = "Label2"
        Label2.Size = New Size(105, 23)
        Label2.TabIndex = 10
        Label2.Text = "Supported"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(334, 334)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(66, 32)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 11
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(406, 374)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(77, 32)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 11
        PictureBox2.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.FlatStyle = FlatStyle.Flat
        Label3.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(295, 379)
        Label3.Name = "Label3"
        Label3.Size = New Size(116, 23)
        Label3.TabIndex = 10
        Label3.Text = "All Kind of "
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.FlatStyle = FlatStyle.Flat
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(489, 379)
        Label4.Name = "Label4"
        Label4.Size = New Size(92, 23)
        Label4.TabIndex = 10
        Label4.Text = "Accepted"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnAmazonPay
        ' 
        btnAmazonPay.BackgroundImage = CType(resources.GetObject("btnAmazonPay.BackgroundImage"), Image)
        btnAmazonPay.BackgroundImageLayout = ImageLayout.Stretch
        btnAmazonPay.FlatAppearance.BorderSize = 0
        btnAmazonPay.FlatStyle = FlatStyle.Flat
        btnAmazonPay.Location = New Point(570, 81)
        btnAmazonPay.Name = "btnAmazonPay"
        btnAmazonPay.Size = New Size(148, 46)
        btnAmazonPay.TabIndex = 12
        btnAmazonPay.UseVisualStyleBackColor = True
        ' 
        ' btnPaytm
        ' 
        btnPaytm.BackgroundImage = CType(resources.GetObject("btnPaytm.BackgroundImage"), Image)
        btnPaytm.BackgroundImageLayout = ImageLayout.Stretch
        btnPaytm.FlatAppearance.BorderSize = 0
        btnPaytm.FlatStyle = FlatStyle.Flat
        btnPaytm.Location = New Point(759, 77)
        btnPaytm.Name = "btnPaytm"
        btnPaytm.Size = New Size(125, 52)
        btnPaytm.TabIndex = 13
        btnPaytm.UseVisualStyleBackColor = True
        ' 
        ' pnlUPIForm
        ' 
        pnlUPIForm.Controls.Add(btnCancel)
        pnlUPIForm.Controls.Add(btnPayNow)
        pnlUPIForm.Controls.Add(txtUPIAddress)
        pnlUPIForm.Controls.Add(Text_Address)
        pnlUPIForm.Location = New Point(176, 147)
        pnlUPIForm.Name = "pnlUPIForm"
        pnlUPIForm.Size = New Size(524, 181)
        pnlUPIForm.TabIndex = 14
        pnlUPIForm.Visible = False
        ' 
        ' btnCancel
        ' 
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCancel.Location = New Point(173, 127)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(332, 29)
        btnCancel.TabIndex = 12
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
        btnPayNow.Location = New Point(172, 83)
        btnPayNow.Name = "btnPayNow"
        btnPayNow.Size = New Size(332, 38)
        btnPayNow.TabIndex = 13
        btnPayNow.Text = "PAY NOW"
        btnPayNow.UseVisualStyleBackColor = False
        ' 
        ' txtUPIAddress
        ' 
        txtUPIAddress.BorderStyle = BorderStyle.FixedSingle
        txtUPIAddress.Location = New Point(172, 25)
        txtUPIAddress.Name = "txtUPIAddress"
        txtUPIAddress.Size = New Size(332, 27)
        txtUPIAddress.TabIndex = 11
        ' 
        ' Text_Address
        ' 
        Text_Address.AutoSize = True
        Text_Address.Font = New Font("Baskerville Old Face", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Text_Address.Location = New Point(5, 29)
        Text_Address.Name = "Text_Address"
        Text_Address.Size = New Size(161, 23)
        Text_Address.TabIndex = 10
        Text_Address.Text = "Enter UPI Address"
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = CType(resources.GetObject("PictureBox8.Image"), Image)
        PictureBox8.Location = New Point(769, 390)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(149, 21)
        PictureBox8.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox8.TabIndex = 16
        PictureBox8.TabStop = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Baskerville Old Face", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(772, 372)
        Label5.Name = "Label5"
        Label5.Size = New Size(71, 14)
        Label5.TabIndex = 15
        Label5.Text = "Powered By"
        ' 
        ' UPI_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(930, 423)
        Controls.Add(PictureBox8)
        Controls.Add(Label5)
        Controls.Add(pnlUPIForm)
        Controls.Add(btnPaytm)
        Controls.Add(btnAmazonPay)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Label3)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(btnBHIM)
        Controls.Add(btnPhonePe)
        Controls.Add(btnGPay)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "UPI_Dash"
        Text = "UPI_Dash"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        pnlUPIForm.ResumeLayout(False)
        pnlUPIForm.PerformLayout()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnGPay As Button
    Friend WithEvents btnPhonePe As Button
    Friend WithEvents btnBHIM As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnAmazonPay As Button
    Friend WithEvents btnPaytm As Button
    Friend WithEvents pnlUPIForm As Panel
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnPayNow As Button
    Friend WithEvents txtUPIAddress As TextBox
    Friend WithEvents Text_Address As Label
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents Label5 As Label
End Class
