<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Total_Vehicle_Dash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Total_Vehicle_Dash))
        DataGridView1 = New DataGridView()
        btnRefresh = New Button()
        Label1 = New Label()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.GridColor = Color.White
        DataGridView1.Location = New Point(13, 66)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1054, 399)
        DataGridView1.TabIndex = 0
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.DarkKhaki
        btnRefresh.BackgroundImage = CType(resources.GetObject("btnRefresh.BackgroundImage"), Image)
        btnRefresh.BackgroundImageLayout = ImageLayout.None
        btnRefresh.FlatAppearance.BorderSize = 0
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Century Schoolbook", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRefresh.Location = New Point(962, 24)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(105, 33)
        btnRefresh.TabIndex = 2
        btnRefresh.Text = "Refresh"
        btnRefresh.TextAlign = ContentAlignment.MiddleRight
        btnRefresh.UseCompatibleTextRendering = True
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Viner Hand ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(418, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(245, 48)
        Label1.TabIndex = 3
        Label1.Text = "Vehicle Details"
        ' 
        ' Total_Vehicle_Dash
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1083, 486)
        Controls.Add(Label1)
        Controls.Add(btnRefresh)
        Controls.Add(DataGridView1)
        Name = "Total_Vehicle_Dash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Total_Vehicle_Dash"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Label1 As Label
End Class
