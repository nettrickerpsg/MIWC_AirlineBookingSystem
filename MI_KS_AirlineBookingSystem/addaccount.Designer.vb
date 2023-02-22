<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class addaccount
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
        Me.txtlogid = New System.Windows.Forms.TextBox()
        Me.txtempid = New System.Windows.Forms.TextBox()
        Me.txtusername = New System.Windows.Forms.TextBox()
        Me.txtpassword = New System.Windows.Forms.TextBox()
        Me.txtconfirm = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btncreate = New System.Windows.Forms.Button()
        Me.btnreload = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.chkshowpass = New System.Windows.Forms.CheckBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtrsuser = New System.Windows.Forms.TextBox()
        Me.txtrsempid = New System.Windows.Forms.TextBox()
        Me.txtsearchrs = New System.Windows.Forms.TextBox()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtlogid
        '
        Me.txtlogid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlogid.Location = New System.Drawing.Point(106, 9)
        Me.txtlogid.Name = "txtlogid"
        Me.txtlogid.ReadOnly = True
        Me.txtlogid.Size = New System.Drawing.Size(124, 22)
        Me.txtlogid.TabIndex = 20
        Me.txtlogid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtempid
        '
        Me.txtempid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtempid.Location = New System.Drawing.Point(164, 14)
        Me.txtempid.Name = "txtempid"
        Me.txtempid.Size = New System.Drawing.Size(103, 22)
        Me.txtempid.TabIndex = 1
        '
        'txtusername
        '
        Me.txtusername.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtusername.Location = New System.Drawing.Point(164, 49)
        Me.txtusername.Name = "txtusername"
        Me.txtusername.Size = New System.Drawing.Size(154, 22)
        Me.txtusername.TabIndex = 2
        '
        'txtpassword
        '
        Me.txtpassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpassword.Location = New System.Drawing.Point(164, 84)
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.Size = New System.Drawing.Size(154, 22)
        Me.txtpassword.TabIndex = 3
        Me.txtpassword.UseSystemPasswordChar = True
        '
        'txtconfirm
        '
        Me.txtconfirm.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtconfirm.Location = New System.Drawing.Point(164, 117)
        Me.txtconfirm.Name = "txtconfirm"
        Me.txtconfirm.Size = New System.Drawing.Size(154, 22)
        Me.txtconfirm.TabIndex = 4
        Me.txtconfirm.UseSystemPasswordChar = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label1.Location = New System.Drawing.Point(51, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Employee ID:"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.SteelBlue
        Me.Panel1.Controls.Add(Me.Panel5)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Location = New System.Drawing.Point(143, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(374, 317)
        Me.Panel1.TabIndex = 6
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.DarkSlateBlue
        Me.Panel5.Controls.Add(Me.btnupdate)
        Me.Panel5.Controls.Add(Me.btncreate)
        Me.Panel5.Controls.Add(Me.btnreload)
        Me.Panel5.Location = New System.Drawing.Point(16, 240)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(344, 58)
        Me.Panel5.TabIndex = 8
        '
        'btncreate
        '
        Me.btncreate.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btncreate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncreate.ForeColor = System.Drawing.Color.Black
        Me.btncreate.Location = New System.Drawing.Point(37, 14)
        Me.btncreate.Name = "btncreate"
        Me.btncreate.Size = New System.Drawing.Size(217, 26)
        Me.btncreate.TabIndex = 0
        Me.btncreate.Text = "CREATE ACCOUNT"
        Me.btncreate.UseVisualStyleBackColor = False
        '
        'btnreload
        '
        Me.btnreload.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.refresh
        Me.btnreload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnreload.Location = New System.Drawing.Point(269, 14)
        Me.btnreload.Name = "btnreload"
        Me.btnreload.Size = New System.Drawing.Size(26, 26)
        Me.btnreload.TabIndex = 2
        Me.btnreload.UseVisualStyleBackColor = True
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Cyan
        Me.Panel4.Controls.Add(Me.txtrsuser)
        Me.Panel4.Controls.Add(Me.chkshowpass)
        Me.Panel4.Controls.Add(Me.txtrsempid)
        Me.Panel4.Controls.Add(Me.Label5)
        Me.Panel4.Controls.Add(Me.txtsearchrs)
        Me.Panel4.Controls.Add(Me.txtconfirm)
        Me.Panel4.Controls.Add(Me.btnsearch)
        Me.Panel4.Controls.Add(Me.Label4)
        Me.Panel4.Controls.Add(Me.txtpassword)
        Me.Panel4.Controls.Add(Me.Label3)
        Me.Panel4.Controls.Add(Me.Label1)
        Me.Panel4.Controls.Add(Me.txtempid)
        Me.Panel4.Controls.Add(Me.txtusername)
        Me.Panel4.Location = New System.Drawing.Point(16, 58)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(344, 176)
        Me.Panel4.TabIndex = 7
        '
        'chkshowpass
        '
        Me.chkshowpass.AutoSize = True
        Me.chkshowpass.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkshowpass.ForeColor = System.Drawing.Color.Black
        Me.chkshowpass.Location = New System.Drawing.Point(222, 147)
        Me.chkshowpass.Name = "chkshowpass"
        Me.chkshowpass.Size = New System.Drawing.Size(102, 17)
        Me.chkshowpass.TabIndex = 0
        Me.chkshowpass.Text = "Show Password"
        Me.chkshowpass.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label5.Location = New System.Drawing.Point(17, 120)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(127, 16)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Confirm Password:"
        '
        'btnsearch
        '
        Me.btnsearch.BackColor = System.Drawing.Color.Gold
        Me.btnsearch.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.search
        Me.btnsearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnsearch.Location = New System.Drawing.Point(273, 14)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(22, 22)
        Me.btnsearch.TabIndex = 0
        Me.btnsearch.UseVisualStyleBackColor = False
        Me.btnsearch.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label4.Location = New System.Drawing.Point(72, 87)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 16)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Password:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label3.Location = New System.Drawing.Point(68, 52)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 16)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Username:"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.DarkSlateBlue
        Me.Panel2.Controls.Add(Me.txtlogid)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(16, 14)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(344, 38)
        Me.Panel2.TabIndex = 20
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.PapayaWhip
        Me.Label2.Location = New System.Drawing.Point(17, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 16)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Account ID:"
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightSkyBlue
        Me.Panel3.Location = New System.Drawing.Point(12, 12)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(125, 317)
        Me.Panel3.TabIndex = 7
        '
        'txtrsuser
        '
        Me.txtrsuser.Location = New System.Drawing.Point(86, 147)
        Me.txtrsuser.Name = "txtrsuser"
        Me.txtrsuser.Size = New System.Drawing.Size(26, 20)
        Me.txtrsuser.TabIndex = 0
        '
        'txtrsempid
        '
        Me.txtrsempid.Location = New System.Drawing.Point(54, 147)
        Me.txtrsempid.Name = "txtrsempid"
        Me.txtrsempid.Size = New System.Drawing.Size(26, 20)
        Me.txtrsempid.TabIndex = 1
        '
        'txtsearchrs
        '
        Me.txtsearchrs.Location = New System.Drawing.Point(20, 147)
        Me.txtsearchrs.Name = "txtsearchrs"
        Me.txtsearchrs.Size = New System.Drawing.Size(26, 20)
        Me.txtsearchrs.TabIndex = 2
        '
        'btnupdate
        '
        Me.btnupdate.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.edit
        Me.btnupdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnupdate.Location = New System.Drawing.Point(303, 14)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(26, 26)
        Me.btnupdate.TabIndex = 1
        Me.btnupdate.UseVisualStyleBackColor = True
        Me.btnupdate.Visible = False
        '
        'addaccount
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.RoyalBlue
        Me.ClientSize = New System.Drawing.Size(529, 341)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.ForeColor = System.Drawing.SystemColors.ControlDark
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.Name = "addaccount"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MI_KS-AirlineBookingSystem (Create Account)"
        Me.Panel1.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtlogid As System.Windows.Forms.TextBox
    Friend WithEvents txtempid As System.Windows.Forms.TextBox
    Friend WithEvents txtusername As System.Windows.Forms.TextBox
    Friend WithEvents txtpassword As System.Windows.Forms.TextBox
    Friend WithEvents txtconfirm As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents btncreate As System.Windows.Forms.Button
    Friend WithEvents txtrsuser As System.Windows.Forms.TextBox
    Friend WithEvents txtrsempid As System.Windows.Forms.TextBox
    Friend WithEvents btnsearch As System.Windows.Forms.Button
    Friend WithEvents btnreload As System.Windows.Forms.Button
    Friend WithEvents btnupdate As System.Windows.Forms.Button
    Friend WithEvents txtsearchrs As System.Windows.Forms.TextBox
    Friend WithEvents chkshowpass As System.Windows.Forms.CheckBox
End Class
