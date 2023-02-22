<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PavoidPlease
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
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtvoidpass = New System.Windows.Forms.TextBox()
        Me.txtvoiduser = New System.Windows.Forms.TextBox()
        Me.txtresuser = New System.Windows.Forms.TextBox()
        Me.txtrespas = New System.Windows.Forms.TextBox()
        Me.txtrespos = New System.Windows.Forms.TextBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.White
        Me.Label20.Location = New System.Drawing.Point(24, 22)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(293, 16)
        Me.Label20.TabIndex = 59
        Me.Label20.Text = "WAIT FOR THE MANAGEMENT TO VOID SLOTS"
        '
        'txtvoidpass
        '
        Me.txtvoidpass.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtvoidpass.Location = New System.Drawing.Point(45, 102)
        Me.txtvoidpass.Name = "txtvoidpass"
        Me.txtvoidpass.Size = New System.Drawing.Size(248, 31)
        Me.txtvoidpass.TabIndex = 61
        Me.txtvoidpass.UseSystemPasswordChar = True
        '
        'txtvoiduser
        '
        Me.txtvoiduser.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtvoiduser.Location = New System.Drawing.Point(45, 64)
        Me.txtvoiduser.Name = "txtvoiduser"
        Me.txtvoiduser.Size = New System.Drawing.Size(248, 31)
        Me.txtvoiduser.TabIndex = 60
        Me.txtvoiduser.UseSystemPasswordChar = True
        '
        'txtresuser
        '
        Me.txtresuser.Location = New System.Drawing.Point(45, 171)
        Me.txtresuser.Name = "txtresuser"
        Me.txtresuser.Size = New System.Drawing.Size(31, 20)
        Me.txtresuser.TabIndex = 62
        '
        'txtrespas
        '
        Me.txtrespas.Location = New System.Drawing.Point(82, 171)
        Me.txtrespas.Name = "txtrespas"
        Me.txtrespas.Size = New System.Drawing.Size(31, 20)
        Me.txtrespas.TabIndex = 63
        '
        'txtrespos
        '
        Me.txtrespos.Location = New System.Drawing.Point(119, 171)
        Me.txtrespos.Name = "txtrespos"
        Me.txtrespos.Size = New System.Drawing.Size(31, 20)
        Me.txtrespos.TabIndex = 64
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.problem_solving
        Me.PictureBox2.Location = New System.Drawing.Point(45, 139)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 66
        Me.PictureBox2.TabStop = False
        Me.PictureBox2.Visible = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.check
        Me.PictureBox1.Location = New System.Drawing.Point(268, 139)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 65
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Visible = False
        '
        'PavoidPlease
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkSlateGray
        Me.ClientSize = New System.Drawing.Size(338, 196)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtrespos)
        Me.Controls.Add(Me.txtrespas)
        Me.Controls.Add(Me.txtresuser)
        Me.Controls.Add(Me.txtvoiduser)
        Me.Controls.Add(Me.txtvoidpass)
        Me.Controls.Add(Me.Label20)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.Name = "PavoidPlease"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MI_KS-AirlineBookingSystem (Void Slots)"
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtvoidpass As System.Windows.Forms.TextBox
    Friend WithEvents txtvoiduser As System.Windows.Forms.TextBox
    Friend WithEvents txtresuser As System.Windows.Forms.TextBox
    Friend WithEvents txtrespas As System.Windows.Forms.TextBox
    Friend WithEvents txtrespos As System.Windows.Forms.TextBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
End Class
