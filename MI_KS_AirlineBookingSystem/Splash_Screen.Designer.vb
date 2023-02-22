<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Splash_Screen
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
        Me.components = New System.ComponentModel.Container()
        Me.Splash_Timer = New System.Windows.Forms.Timer(Me.components)
        Me.SplashProgressBar = New System.Windows.Forms.ProgressBar()
        Me.splashpercentlabel = New System.Windows.Forms.Label()
        Me.lblcurrentstats = New System.Windows.Forms.Label()
        Me.titlelabel = New System.Windows.Forms.Label()
        Me.airplanepic = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.airplanepic, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Splash_Timer
        '
        Me.Splash_Timer.Interval = 500
        '
        'SplashProgressBar
        '
        Me.SplashProgressBar.Location = New System.Drawing.Point(0, 284)
        Me.SplashProgressBar.Name = "SplashProgressBar"
        Me.SplashProgressBar.Size = New System.Drawing.Size(483, 12)
        Me.SplashProgressBar.TabIndex = 0
        '
        'splashpercentlabel
        '
        Me.splashpercentlabel.AutoSize = True
        Me.splashpercentlabel.BackColor = System.Drawing.Color.Transparent
        Me.splashpercentlabel.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.splashpercentlabel.ForeColor = System.Drawing.Color.MintCream
        Me.splashpercentlabel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.splashpercentlabel.Location = New System.Drawing.Point(12, 263)
        Me.splashpercentlabel.Name = "splashpercentlabel"
        Me.splashpercentlabel.Size = New System.Drawing.Size(110, 16)
        Me.splashpercentlabel.TabIndex = 1
        Me.splashpercentlabel.Text = "System Loading"
        Me.splashpercentlabel.TextAlign = System.Drawing.ContentAlignment.BottomRight
        '
        'lblcurrentstats
        '
        Me.lblcurrentstats.AutoSize = True
        Me.lblcurrentstats.BackColor = System.Drawing.Color.Transparent
        Me.lblcurrentstats.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcurrentstats.ForeColor = System.Drawing.Color.CadetBlue
        Me.lblcurrentstats.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblcurrentstats.Location = New System.Drawing.Point(274, 263)
        Me.lblcurrentstats.Name = "lblcurrentstats"
        Me.lblcurrentstats.Size = New System.Drawing.Size(20, 16)
        Me.lblcurrentstats.TabIndex = 3
        Me.lblcurrentstats.Text = "..."
        Me.lblcurrentstats.TextAlign = System.Drawing.ContentAlignment.BottomRight
        '
        'titlelabel
        '
        Me.titlelabel.AutoSize = True
        Me.titlelabel.BackColor = System.Drawing.Color.White
        Me.titlelabel.Font = New System.Drawing.Font("Bookman Old Style", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.titlelabel.ForeColor = System.Drawing.Color.SteelBlue
        Me.titlelabel.Location = New System.Drawing.Point(-4, 9)
        Me.titlelabel.Name = "titlelabel"
        Me.titlelabel.Size = New System.Drawing.Size(331, 24)
        Me.titlelabel.TabIndex = 4
        Me.titlelabel.Text = "   AIRLINE BOOKING SYSTEM"
        '
        'airplanepic
        '
        Me.airplanepic.BackColor = System.Drawing.Color.Transparent
        Me.airplanepic.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.plane__4_1
        Me.airplanepic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.airplanepic.Location = New System.Drawing.Point(246, 230)
        Me.airplanepic.Name = "airplanepic"
        Me.airplanepic.Size = New System.Drawing.Size(30, 30)
        Me.airplanepic.TabIndex = 5
        Me.airplanepic.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.placeholder1
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.placeholder
        Me.PictureBox1.Location = New System.Drawing.Point(404, 60)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(20, 20)
        Me.PictureBox1.TabIndex = 6
        Me.PictureBox1.TabStop = False
        '
        'Splash_Screen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.small_splash
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(481, 293)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.airplanepic)
        Me.Controls.Add(Me.titlelabel)
        Me.Controls.Add(Me.lblcurrentstats)
        Me.Controls.Add(Me.splashpercentlabel)
        Me.Controls.Add(Me.SplashProgressBar)
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.Name = "Splash_Screen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Splash_Screen"
        CType(Me.airplanepic, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Splash_Timer As System.Windows.Forms.Timer
    Friend WithEvents SplashProgressBar As System.Windows.Forms.ProgressBar
    Friend WithEvents splashpercentlabel As System.Windows.Forms.Label
    Friend WithEvents lblcurrentstats As System.Windows.Forms.Label
    Friend WithEvents titlelabel As System.Windows.Forms.Label
    Friend WithEvents airplanepic As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
End Class
