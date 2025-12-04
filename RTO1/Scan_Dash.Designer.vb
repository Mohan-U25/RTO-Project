<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Scan_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(scan_Dash))
        btnCancel = New Button()
        btnPayNow = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox8 = New PictureBox()
        Label2 = New Label()
        picQRCode = New PictureBox()
        btnGenerateQR = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        CType(picQRCode, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnCancel
        ' 
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCancel.Location = New Point(492, 309)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(276, 29)
        btnCancel.TabIndex = 9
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
        btnPayNow.Location = New Point(492, 268)
        btnPayNow.Name = "btnPayNow"
        btnPayNow.Size = New Size(276, 35)
        btnPayNow.TabIndex = 10
        btnPayNow.Text = "PAY NOW"
        btnPayNow.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(89, 40)
        Label1.Name = "Label1"
        Label1.Size = New Size(222, 28)
        Label1.TabIndex = 8
        Label1.Text = "Pay Using QR Code"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(12, 176)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(321, 235)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 7
        PictureBox1.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = CType(resources.GetObject("PictureBox8.Image"), Image)
        PictureBox8.Location = New Point(759, 390)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(149, 21)
        PictureBox8.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox8.TabIndex = 12
        PictureBox8.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Calibri", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(768, 372)
        Label2.Name = "Label2"
        Label2.Size = New Size(70, 15)
        Label2.TabIndex = 11
        Label2.Text = "Powered By"
        ' 
        ' picQRCode
        ' 
        picQRCode.BackgroundImageLayout = ImageLayout.Stretch
        picQRCode.Location = New Point(494, 40)
        picQRCode.Name = "picQRCode"
        picQRCode.Size = New Size(264, 206)
        picQRCode.SizeMode = PictureBoxSizeMode.StretchImage
        picQRCode.TabIndex = 13
        picQRCode.TabStop = False
        ' 
        ' btnGenerateQR
        ' 
        btnGenerateQR.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnGenerateQR.FlatAppearance.BorderSize = 0
        btnGenerateQR.FlatStyle = FlatStyle.Flat
        btnGenerateQR.Font = New Font("Viner Hand ITC", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnGenerateQR.ForeColor = Color.White
        btnGenerateQR.ImageAlign = ContentAlignment.MiddleLeft
        btnGenerateQR.Location = New Point(229, 84)
        btnGenerateQR.Name = "btnGenerateQR"
        btnGenerateQR.Size = New Size(222, 35)
        btnGenerateQR.TabIndex = 10
        btnGenerateQR.Text = "Generate"
        btnGenerateQR.UseVisualStyleBackColor = False
        ' 
        ' scan_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(930, 423)
        Controls.Add(picQRCode)
        Controls.Add(PictureBox8)
        Controls.Add(Label2)
        Controls.Add(btnCancel)
        Controls.Add(btnGenerateQR)
        Controls.Add(btnPayNow)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "scan_Dash"
        Text = "Scan_Dash"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        CType(picQRCode, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnCancel As Button
    Friend WithEvents btnPayNow As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents picQRCode As PictureBox
    Friend WithEvents btnGenerateQR As Button
End Class
