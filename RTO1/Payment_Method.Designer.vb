<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Payment_Method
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Payment_Method))
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        Card = New Button()
        Net_Banking = New Button()
        UPI = New Button()
        Scan_And_Pay = New Button()
        Payment_Detail = New Panel()
        txtTransactionNumber = New Label()
        txtTotalAmount = New Label()
        txtRegistrationNumber = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Dock = DockStyle.Top
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(957, 67)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(875, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(70, 64)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' Card
        ' 
        Card.BackColor = Color.SkyBlue
        Card.BackgroundImageLayout = ImageLayout.Center
        Card.Cursor = Cursors.Hand
        Card.FlatAppearance.BorderSize = 0
        Card.FlatStyle = FlatStyle.Flat
        Card.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Card.Image = CType(resources.GetObject("Card.Image"), Image)
        Card.ImageAlign = ContentAlignment.TopCenter
        Card.Location = New Point(82, 86)
        Card.Name = "Card"
        Card.Size = New Size(166, 66)
        Card.TabIndex = 2
        Card.Text = "Card"
        Card.TextAlign = ContentAlignment.BottomCenter
        Card.TextImageRelation = TextImageRelation.ImageAboveText
        Card.UseVisualStyleBackColor = False
        ' 
        ' Net_Banking
        ' 
        Net_Banking.BackColor = Color.SkyBlue
        Net_Banking.BackgroundImageLayout = ImageLayout.Center
        Net_Banking.Cursor = Cursors.Hand
        Net_Banking.FlatAppearance.BorderSize = 0
        Net_Banking.FlatStyle = FlatStyle.Flat
        Net_Banking.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Net_Banking.Image = CType(resources.GetObject("Net_Banking.Image"), Image)
        Net_Banking.ImageAlign = ContentAlignment.TopCenter
        Net_Banking.Location = New Point(254, 86)
        Net_Banking.Name = "Net_Banking"
        Net_Banking.Size = New Size(166, 66)
        Net_Banking.TabIndex = 2
        Net_Banking.Text = "Net Banking"
        Net_Banking.TextAlign = ContentAlignment.BottomCenter
        Net_Banking.TextImageRelation = TextImageRelation.ImageAboveText
        Net_Banking.UseVisualStyleBackColor = False
        ' 
        ' UPI
        ' 
        UPI.BackColor = Color.SkyBlue
        UPI.BackgroundImageLayout = ImageLayout.Center
        UPI.Cursor = Cursors.Hand
        UPI.FlatAppearance.BorderSize = 0
        UPI.FlatStyle = FlatStyle.Flat
        UPI.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        UPI.Image = CType(resources.GetObject("UPI.Image"), Image)
        UPI.ImageAlign = ContentAlignment.TopCenter
        UPI.Location = New Point(426, 86)
        UPI.Name = "UPI"
        UPI.Size = New Size(166, 66)
        UPI.TabIndex = 2
        UPI.Text = "UPI"
        UPI.TextAlign = ContentAlignment.BottomCenter
        UPI.TextImageRelation = TextImageRelation.ImageAboveText
        UPI.UseVisualStyleBackColor = False
        ' 
        ' Scan_And_Pay
        ' 
        Scan_And_Pay.BackColor = Color.SkyBlue
        Scan_And_Pay.BackgroundImageLayout = ImageLayout.Center
        Scan_And_Pay.Cursor = Cursors.Hand
        Scan_And_Pay.FlatAppearance.BorderSize = 0
        Scan_And_Pay.FlatStyle = FlatStyle.Flat
        Scan_And_Pay.Font = New Font("Century Schoolbook", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Scan_And_Pay.Image = CType(resources.GetObject("Scan_And_Pay.Image"), Image)
        Scan_And_Pay.ImageAlign = ContentAlignment.TopCenter
        Scan_And_Pay.Location = New Point(598, 86)
        Scan_And_Pay.Name = "Scan_And_Pay"
        Scan_And_Pay.Size = New Size(166, 66)
        Scan_And_Pay.TabIndex = 2
        Scan_And_Pay.Text = "Scan And Pay"
        Scan_And_Pay.TextAlign = ContentAlignment.BottomCenter
        Scan_And_Pay.TextImageRelation = TextImageRelation.ImageAboveText
        Scan_And_Pay.UseVisualStyleBackColor = False
        ' 
        ' Payment_Detail
        ' 
        Payment_Detail.Location = New Point(12, 178)
        Payment_Detail.Name = "Payment_Detail"
        Payment_Detail.Size = New Size(930, 423)
        Payment_Detail.TabIndex = 3
        ' 
        ' txtTransactionNumber
        ' 
        txtTransactionNumber.AutoSize = True
        txtTransactionNumber.Font = New Font("Century Schoolbook", 10.2F)
        txtTransactionNumber.Location = New Point(793, 114)
        txtTransactionNumber.Name = "txtTransactionNumber"
        txtTransactionNumber.Size = New Size(33, 21)
        txtTransactionNumber.TabIndex = 4
        txtTransactionNumber.Text = "13."
        ' 
        ' txtTotalAmount
        ' 
        txtTotalAmount.AutoSize = True
        txtTotalAmount.Font = New Font("Century Schoolbook", 10.2F)
        txtTotalAmount.Location = New Point(795, 146)
        txtTotalAmount.Name = "txtTotalAmount"
        txtTotalAmount.Size = New Size(19, 21)
        txtTotalAmount.TabIndex = 5
        txtTotalAmount.Text = "1"
        ' 
        ' txtRegistrationNumber
        ' 
        txtRegistrationNumber.AutoSize = True
        txtRegistrationNumber.Font = New Font("Century Schoolbook", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtRegistrationNumber.Location = New Point(795, 81)
        txtRegistrationNumber.Name = "txtRegistrationNumber"
        txtRegistrationNumber.Size = New Size(19, 21)
        txtRegistrationNumber.TabIndex = 6
        txtRegistrationNumber.Text = "1"
        ' 
        ' Payment_Method
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(957, 615)
        Controls.Add(txtRegistrationNumber)
        Controls.Add(txtTotalAmount)
        Controls.Add(txtTransactionNumber)
        Controls.Add(Payment_Detail)
        Controls.Add(Scan_And_Pay)
        Controls.Add(UPI)
        Controls.Add(Net_Banking)
        Controls.Add(Card)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Name = "Payment_Method"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Payment_Method"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Card As Button
    Friend WithEvents Net_Banking As Button
    Friend WithEvents UPI As Button
    Friend WithEvents Scan_And_Pay As Button
    Friend WithEvents Payment_Detail As Panel
    Friend WithEvents txtTransactionNumber As Label
    Friend WithEvents txtTotalAmount As Label
    Friend WithEvents txtRegistrationNumber As Label
End Class
