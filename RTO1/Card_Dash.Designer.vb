<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Card_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Card_Dash))
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox4 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox6 = New PictureBox()
        PictureBox7 = New PictureBox()
        GroupBox1 = New GroupBox()
        PictureBox9 = New PictureBox()
        PictureBox8 = New PictureBox()
        Label2 = New Label()
        Label3 = New Label()
        rdoCredit = New RadioButton()
        rdoDebit = New RadioButton()
        btnPayNow = New Button()
        btnCancel = New Button()
        Label4 = New Label()
        txtCardNumber = New TextBox()
        Label5 = New Label()
        txtCVV = New TextBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(PictureBox9, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(189, 22)
        Label1.Name = "Label1"
        Label1.Size = New Size(105, 23)
        Label1.TabIndex = 0
        Label1.Text = "Pay Using"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(392, 22)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(91, 44)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(303, 22)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(83, 44)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(489, 22)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(80, 44)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 1
        PictureBox3.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(575, 22)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(75, 44)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 1
        PictureBox4.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(656, 22)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(76, 44)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 1
        PictureBox5.TabStop = False
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(33, 60)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(236, 206)
        PictureBox6.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox6.TabIndex = 1
        PictureBox6.TabStop = False
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(177, 26)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(394, 55)
        PictureBox7.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox7.TabIndex = 1
        PictureBox7.TabStop = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(PictureBox7)
        GroupBox1.Controls.Add(PictureBox9)
        GroupBox1.Controls.Add(PictureBox8)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Location = New Point(12, 263)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(906, 148)
        GroupBox1.TabIndex = 2
        GroupBox1.TabStop = False
        ' 
        ' PictureBox9
        ' 
        PictureBox9.Image = CType(resources.GetObject("PictureBox9.Image"), Image)
        PictureBox9.Location = New Point(41, 26)
        PictureBox9.Name = "PictureBox9"
        PictureBox9.Size = New Size(130, 55)
        PictureBox9.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox9.TabIndex = 1
        PictureBox9.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = CType(resources.GetObject("PictureBox8.Image"), Image)
        PictureBox8.Location = New Point(751, 60)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(149, 21)
        PictureBox8.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox8.TabIndex = 1
        PictureBox8.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Calibri", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(779, 41)
        Label2.Name = "Label2"
        Label2.Size = New Size(70, 15)
        Label2.TabIndex = 0
        Label2.Text = "Powered By"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(41, 98)
        Label3.Name = "Label3"
        Label3.Size = New Size(760, 36)
        Label3.TabIndex = 0
        Label3.Text = "Your transaction is processed through a secure 2048 bit https internet connection based on secure socket layer technology. " & vbCrLf & "For security purpose, your following details have been logged."
        ' 
        ' rdoCredit
        ' 
        rdoCredit.AutoSize = True
        rdoCredit.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rdoCredit.Location = New Point(537, 81)
        rdoCredit.Name = "rdoCredit"
        rdoCredit.Size = New Size(126, 25)
        rdoCredit.TabIndex = 3
        rdoCredit.TabStop = True
        rdoCredit.Text = "Credit Card"
        rdoCredit.UseVisualStyleBackColor = True
        ' 
        ' rdoDebit
        ' 
        rdoDebit.AutoSize = True
        rdoDebit.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rdoDebit.Location = New Point(694, 81)
        rdoDebit.Name = "rdoDebit"
        rdoDebit.Size = New Size(118, 25)
        rdoDebit.TabIndex = 3
        rdoDebit.TabStop = True
        rdoDebit.Text = "Debit Card"
        rdoDebit.UseVisualStyleBackColor = True
        ' 
        ' btnPayNow
        ' 
        btnPayNow.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        btnPayNow.FlatAppearance.BorderSize = 0
        btnPayNow.FlatStyle = FlatStyle.Flat
        btnPayNow.Font = New Font("Viner Hand ITC", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPayNow.ForeColor = Color.White
        btnPayNow.ImageAlign = ContentAlignment.MiddleLeft
        btnPayNow.Location = New Point(537, 196)
        btnPayNow.Name = "btnPayNow"
        btnPayNow.Size = New Size(276, 35)
        btnPayNow.TabIndex = 4
        btnPayNow.Text = "PAY NOW"
        btnPayNow.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCancel.Location = New Point(537, 237)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(276, 29)
        btnCancel.TabIndex = 4
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(327, 124)
        Label4.Name = "Label4"
        Label4.Size = New Size(196, 23)
        Label4.TabIndex = 0
        Label4.Text = "Enter Card Number"
        ' 
        ' txtCardNumber
        ' 
        txtCardNumber.BorderStyle = BorderStyle.FixedSingle
        txtCardNumber.Font = New Font("Century Schoolbook", 9F)
        txtCardNumber.Location = New Point(537, 124)
        txtCardNumber.Name = "txtCardNumber"
        txtCardNumber.Size = New Size(275, 26)
        txtCardNumber.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(414, 164)
        Label5.Name = "Label5"
        Label5.Size = New Size(52, 23)
        Label5.TabIndex = 0
        Label5.Text = "CVV"
        ' 
        ' txtCVV
        ' 
        txtCVV.BorderStyle = BorderStyle.FixedSingle
        txtCVV.Font = New Font("Century Schoolbook", 9F)
        txtCVV.Location = New Point(537, 160)
        txtCVV.Name = "txtCVV"
        txtCVV.Size = New Size(275, 26)
        txtCVV.TabIndex = 5
        ' 
        ' Card_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(930, 423)
        Controls.Add(txtCVV)
        Controls.Add(txtCardNumber)
        Controls.Add(btnCancel)
        Controls.Add(btnPayNow)
        Controls.Add(rdoDebit)
        Controls.Add(rdoCredit)
        Controls.Add(GroupBox1)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox5)
        Controls.Add(PictureBox4)
        Controls.Add(PictureBox6)
        Controls.Add(PictureBox3)
        Controls.Add(Label5)
        Controls.Add(PictureBox1)
        Controls.Add(Label4)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "Card_Dash"
        Text = "Card_Dash"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(PictureBox9, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents rdoCredit As RadioButton
    Friend WithEvents rdoDebit As RadioButton
    Friend WithEvents btnPayNow As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtCardNumber As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtCVV As TextBox
End Class
