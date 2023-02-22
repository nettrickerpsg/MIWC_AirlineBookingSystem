<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnweb = New System.Windows.Forms.Button()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.btnregister = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.chkshowpass = New System.Windows.Forms.CheckBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnlogin = New System.Windows.Forms.Button()
        Me.txtpass = New System.Windows.Forms.TextBox()
        Me.txtuser = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtreslname = New System.Windows.Forms.TextBox()
        Me.txtresfname = New System.Windows.Forms.TextBox()
        Me.txtrespos = New System.Windows.Forms.TextBox()
        Me.txtresemp = New System.Windows.Forms.TextBox()
        Me.txtuserrs = New System.Windows.Forms.TextBox()
        Me.txtpassrs = New System.Windows.Forms.TextBox()
        Me.btnaddemployee = New System.Windows.Forms.Button()
        Me.titlelabel = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.SlateBlue
        Me.Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel1.Controls.Add(Me.btnweb)
        Me.Panel1.Controls.Add(Me.PictureBox4)
        Me.Panel1.Controls.Add(Me.PictureBox3)
        Me.Panel1.Controls.Add(Me.btnregister)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.chkshowpass)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.btnlogin)
        Me.Panel1.Controls.Add(Me.txtpass)
        Me.Panel1.Controls.Add(Me.txtuser)
        Me.Panel1.Location = New System.Drawing.Point(8, 68)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(301, 284)
        Me.Panel1.TabIndex = 1
        '
        'btnweb
        '
        Me.btnweb.BackColor = System.Drawing.Color.SlateBlue
        Me.btnweb.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.world_wide_web
        Me.btnweb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnweb.Location = New System.Drawing.Point(4, 249)
        Me.btnweb.Name = "btnweb"
        Me.btnweb.Size = New System.Drawing.Size(30, 30)
        Me.btnweb.TabIndex = 18
        Me.btnweb.UseVisualStyleBackColor = False
        '
        'PictureBox4
        '
        Me.PictureBox4.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.lock
        Me.PictureBox4.Location = New System.Drawing.Point(38, 125)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(29, 29)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 11
        Me.PictureBox4.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.logintao21
        Me.PictureBox3.Location = New System.Drawing.Point(38, 90)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(29, 29)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 10
        Me.PictureBox3.TabStop = False
        '
        'btnregister
        '
        Me.btnregister.BackColor = System.Drawing.Color.White
        Me.btnregister.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.add_user__1_
        Me.btnregister.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnregister.Location = New System.Drawing.Point(136, 230)
        Me.btnregister.Name = "btnregister"
        Me.btnregister.Size = New System.Drawing.Size(30, 30)
        Me.btnregister.TabIndex = 2
        Me.btnregister.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(107, 263)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "No Account Yet?"
        '
        'chkshowpass
        '
        Me.chkshowpass.AutoSize = True
        Me.chkshowpass.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkshowpass.ForeColor = System.Drawing.Color.White
        Me.chkshowpass.Location = New System.Drawing.Point(161, 160)
        Me.chkshowpass.Name = "chkshowpass"
        Me.chkshowpass.Size = New System.Drawing.Size(102, 17)
        Me.chkshowpass.TabIndex = 9
        Me.chkshowpass.Text = "Show Password"
        Me.chkshowpass.UseVisualStyleBackColor = True
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.user
        Me.PictureBox2.Location = New System.Drawing.Point(126, 22)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(49, 48)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 8
        Me.PictureBox2.TabStop = False
        '
        'btnlogin
        '
        Me.btnlogin.BackColor = System.Drawing.Color.SkyBlue
        Me.btnlogin.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnlogin.Location = New System.Drawing.Point(38, 183)
        Me.btnlogin.Name = "btnlogin"
        Me.btnlogin.Size = New System.Drawing.Size(225, 23)
        Me.btnlogin.TabIndex = 7
        Me.btnlogin.Text = "LOGIN"
        Me.btnlogin.UseVisualStyleBackColor = False
        '
        'txtpass
        '
        Me.txtpass.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpass.Location = New System.Drawing.Point(73, 125)
        Me.txtpass.Name = "txtpass"
        Me.txtpass.Size = New System.Drawing.Size(190, 29)
        Me.txtpass.TabIndex = 6
        Me.txtpass.UseSystemPasswordChar = True
        '
        'txtuser
        '
        Me.txtuser.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtuser.Location = New System.Drawing.Point(73, 90)
        Me.txtuser.Name = "txtuser"
        Me.txtuser.Size = New System.Drawing.Size(190, 29)
        Me.txtuser.TabIndex = 1
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Goldenrod
        Me.Panel2.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.bglogin
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Controls.Add(Me.txtreslname)
        Me.Panel2.Controls.Add(Me.txtresfname)
        Me.Panel2.Controls.Add(Me.txtrespos)
        Me.Panel2.Controls.Add(Me.txtresemp)
        Me.Panel2.Controls.Add(Me.txtuserrs)
        Me.Panel2.Controls.Add(Me.txtpassrs)
        Me.Panel2.Controls.Add(Me.btnaddemployee)
        Me.Panel2.Controls.Add(Me.titlelabel)
        Me.Panel2.Location = New System.Drawing.Point(315, 5)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(258, 347)
        Me.Panel2.TabIndex = 2
        '
        'txtreslname
        '
        Me.txtreslname.Location = New System.Drawing.Point(225, 188)
        Me.txtreslname.Name = "txtreslname"
        Me.txtreslname.Size = New System.Drawing.Size(25, 20)
        Me.txtreslname.TabIndex = 17
        '
        'txtresfname
        '
        Me.txtresfname.Location = New System.Drawing.Point(225, 218)
        Me.txtresfname.Name = "txtresfname"
        Me.txtresfname.Size = New System.Drawing.Size(25, 20)
        Me.txtresfname.TabIndex = 16
        '
        'txtrespos
        '
        Me.txtrespos.Location = New System.Drawing.Point(225, 244)
        Me.txtrespos.Name = "txtrespos"
        Me.txtrespos.Size = New System.Drawing.Size(25, 20)
        Me.txtrespos.TabIndex = 15
        '
        'txtresemp
        '
        Me.txtresemp.Location = New System.Drawing.Point(225, 270)
        Me.txtresemp.Name = "txtresemp"
        Me.txtresemp.Size = New System.Drawing.Size(25, 20)
        Me.txtresemp.TabIndex = 14
        '
        'txtuserrs
        '
        Me.txtuserrs.Location = New System.Drawing.Point(225, 296)
        Me.txtuserrs.Name = "txtuserrs"
        Me.txtuserrs.Size = New System.Drawing.Size(25, 20)
        Me.txtuserrs.TabIndex = 13
        '
        'txtpassrs
        '
        Me.txtpassrs.Location = New System.Drawing.Point(225, 322)
        Me.txtpassrs.Name = "txtpassrs"
        Me.txtpassrs.Size = New System.Drawing.Size(25, 20)
        Me.txtpassrs.TabIndex = 12
        '
        'btnaddemployee
        '
        Me.btnaddemployee.BackColor = System.Drawing.Color.SkyBlue
        Me.btnaddemployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnaddemployee.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnaddemployee.ForeColor = System.Drawing.Color.Black
        Me.btnaddemployee.Location = New System.Drawing.Point(94, 107)
        Me.btnaddemployee.Name = "btnaddemployee"
        Me.btnaddemployee.Size = New System.Drawing.Size(75, 44)
        Me.btnaddemployee.TabIndex = 7
        Me.btnaddemployee.Text = "ADD STAFF"
        Me.btnaddemployee.UseVisualStyleBackColor = False
        Me.btnaddemployee.Visible = False
        '
        'titlelabel
        '
        Me.titlelabel.AutoSize = True
        Me.titlelabel.BackColor = System.Drawing.Color.White
        Me.titlelabel.Font = New System.Drawing.Font("Bookman Old Style", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.titlelabel.ForeColor = System.Drawing.Color.SteelBlue
        Me.titlelabel.Location = New System.Drawing.Point(31, 63)
        Me.titlelabel.Name = "titlelabel"
        Me.titlelabel.Size = New System.Drawing.Size(205, 16)
        Me.titlelabel.TabIndex = 5
        Me.titlelabel.Text = "   AIRLINE BOOKING SYSTEM"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.istockphoto_615422292_170667a
        Me.PictureBox1.Location = New System.Drawing.Point(30, -61)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(258, 137)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(577, 359)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PictureBox1)
        Me.MaximizeBox = False
        Me.Name = "Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MI_KS-AirlineBookingSystem (Login)"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnregister As System.Windows.Forms.Button
    Friend WithEvents txtuser As System.Windows.Forms.TextBox
    Friend WithEvents titlelabel As System.Windows.Forms.Label
    Friend WithEvents txtpass As System.Windows.Forms.TextBox
    Friend WithEvents btnlogin As System.Windows.Forms.Button
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents chkshowpass As System.Windows.Forms.CheckBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnaddemployee As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox4 As System.Windows.Forms.PictureBox
    Friend WithEvents txtuserrs As System.Windows.Forms.TextBox
    Friend WithEvents txtpassrs As System.Windows.Forms.TextBox
    Friend WithEvents txtreslname As System.Windows.Forms.TextBox
    Friend WithEvents txtresfname As System.Windows.Forms.TextBox
    Friend WithEvents txtrespos As System.Windows.Forms.TextBox
    Friend WithEvents txtresemp As System.Windows.Forms.TextBox
    Friend WithEvents btnweb As System.Windows.Forms.Button
End Class
