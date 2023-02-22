<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TicketCancellation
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
        Me.Panel20 = New System.Windows.Forms.Panel()
        Me.txttime = New System.Windows.Forms.TextBox()
        Me.txtdate = New System.Windows.Forms.TextBox()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.btncancel = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtforbc = New System.Windows.Forms.TextBox()
        Me.txtrelec = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtforec = New System.Windows.Forms.TextBox()
        Me.txtrelbc = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.picfound = New System.Windows.Forms.PictureBox()
        Me.picnotfound = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txttransid = New System.Windows.Forms.TextBox()
        Me.dgvtktcancel = New System.Windows.Forms.DataGridView()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtflightid = New System.Windows.Forms.TextBox()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.txtflightstats = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtarrtime = New System.Windows.Forms.TextBox()
        Me.txtarrdate = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtdeptime = New System.Windows.Forms.TextBox()
        Me.txtdepdate = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtorig = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtdes = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtplaneid = New System.Windows.Forms.TextBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.Label40 = New System.Windows.Forms.Label()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.Timercancelnow = New System.Windows.Forms.Timer(Me.components)
        Me.timerupdateliveflight = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.tktflighid = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txttktstats = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.tktid = New System.Windows.Forms.TextBox()
        Me.txttktclass = New System.Windows.Forms.TextBox()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Panel20.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel5.SuspendLayout()
        CType(Me.picfound, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picnotfound, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvtktcancel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel8.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.Panel10.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel20
        '
        Me.Panel20.BackColor = System.Drawing.Color.Crimson
        Me.Panel20.Controls.Add(Me.txttime)
        Me.Panel20.Controls.Add(Me.txtdate)
        Me.Panel20.Controls.Add(Me.Label39)
        Me.Panel20.Controls.Add(Me.Label38)
        Me.Panel20.Location = New System.Drawing.Point(12, 12)
        Me.Panel20.Name = "Panel20"
        Me.Panel20.Size = New System.Drawing.Size(704, 37)
        Me.Panel20.TabIndex = 37
        '
        'txttime
        '
        Me.txttime.Location = New System.Drawing.Point(627, 9)
        Me.txttime.Name = "txttime"
        Me.txttime.ReadOnly = True
        Me.txttime.Size = New System.Drawing.Size(68, 20)
        Me.txttime.TabIndex = 37
        Me.txttime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtdate
        '
        Me.txtdate.Location = New System.Drawing.Point(521, 9)
        Me.txtdate.Name = "txtdate"
        Me.txtdate.ReadOnly = True
        Me.txtdate.Size = New System.Drawing.Size(100, 20)
        Me.txtdate.TabIndex = 13
        Me.txtdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.ForeColor = System.Drawing.Color.White
        Me.Label39.Location = New System.Drawing.Point(432, 13)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(78, 16)
        Me.Label39.TabIndex = 38
        Me.Label39.Text = "Date/Time:"
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Century Gothic", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.ForeColor = System.Drawing.Color.White
        Me.Label38.Location = New System.Drawing.Point(8, 6)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(240, 25)
        Me.Label38.TabIndex = 35
        Me.Label38.Text = "TICKET CANCELLATION"
        '
        'btncancel
        '
        Me.btncancel.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.cancell
        Me.btncancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btncancel.Location = New System.Drawing.Point(102, 15)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(150, 23)
        Me.btncancel.TabIndex = 34
        Me.btncancel.Text = "MARK AS CANCELLED"
        Me.btncancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btncancel.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.PaleTurquoise
        Me.Panel3.Controls.Add(Me.Panel7)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.Label9)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Location = New System.Drawing.Point(12, 55)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(349, 161)
        Me.Panel3.TabIndex = 41
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Panel7.Controls.Add(Me.Label4)
        Me.Panel7.Controls.Add(Me.txtforbc)
        Me.Panel7.Controls.Add(Me.txtrelec)
        Me.Panel7.Controls.Add(Me.Label7)
        Me.Panel7.Controls.Add(Me.txtforec)
        Me.Panel7.Controls.Add(Me.txtrelbc)
        Me.Panel7.Location = New System.Drawing.Point(13, 60)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(325, 85)
        Me.Panel7.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label4.Location = New System.Drawing.Point(23, 12)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(89, 16)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Tickets Paid:"
        '
        'txtforbc
        '
        Me.txtforbc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtforbc.Location = New System.Drawing.Point(160, 9)
        Me.txtforbc.Name = "txtforbc"
        Me.txtforbc.ReadOnly = True
        Me.txtforbc.Size = New System.Drawing.Size(52, 22)
        Me.txtforbc.TabIndex = 4
        Me.txtforbc.Text = "0"
        Me.txtforbc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtrelec
        '
        Me.txtrelec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtrelec.Location = New System.Drawing.Point(246, 49)
        Me.txtrelec.Name = "txtrelec"
        Me.txtrelec.ReadOnly = True
        Me.txtrelec.Size = New System.Drawing.Size(52, 22)
        Me.txtrelec.TabIndex = 12
        Me.txtrelec.Text = "0"
        Me.txtrelec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label7.Location = New System.Drawing.Point(23, 52)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(128, 16)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "Tickets Cancelled:"
        '
        'txtforec
        '
        Me.txtforec.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtforec.Location = New System.Drawing.Point(246, 9)
        Me.txtforec.Name = "txtforec"
        Me.txtforec.ReadOnly = True
        Me.txtforec.Size = New System.Drawing.Size(52, 22)
        Me.txtforec.TabIndex = 5
        Me.txtforec.Text = "0"
        Me.txtforec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtrelbc
        '
        Me.txtrelbc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtrelbc.Location = New System.Drawing.Point(160, 49)
        Me.txtrelbc.Name = "txtrelbc"
        Me.txtrelbc.ReadOnly = True
        Me.txtrelbc.Size = New System.Drawing.Size(52, 22)
        Me.txtrelbc.TabIndex = 9
        Me.txtrelbc.Text = "0"
        Me.txtrelbc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Indigo
        Me.Label8.Location = New System.Drawing.Point(181, 40)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(36, 16)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "(BC)"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Indigo
        Me.Label9.Location = New System.Drawing.Point(268, 40)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(35, 16)
        Me.Label9.TabIndex = 11
        Me.Label9.Text = "(EC)"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel5.Controls.Add(Me.picfound)
        Me.Panel5.Controls.Add(Me.picnotfound)
        Me.Panel5.Controls.Add(Me.Label2)
        Me.Panel5.Controls.Add(Me.txttransid)
        Me.Panel5.Location = New System.Drawing.Point(0, 0)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(374, 37)
        Me.Panel5.TabIndex = 37
        '
        'picfound
        '
        Me.picfound.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.check__1_
        Me.picfound.Location = New System.Drawing.Point(304, 7)
        Me.picfound.Name = "picfound"
        Me.picfound.Size = New System.Drawing.Size(23, 23)
        Me.picfound.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picfound.TabIndex = 4
        Me.picfound.TabStop = False
        Me.picfound.Visible = False
        '
        'picnotfound
        '
        Me.picnotfound.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.cross
        Me.picnotfound.Location = New System.Drawing.Point(304, 8)
        Me.picnotfound.Name = "picnotfound"
        Me.picnotfound.Size = New System.Drawing.Size(23, 23)
        Me.picnotfound.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picnotfound.TabIndex = 3
        Me.picnotfound.TabStop = False
        Me.picnotfound.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(34, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(121, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Enter Payment ID:"
        '
        'txttransid
        '
        Me.txttransid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttransid.Location = New System.Drawing.Point(161, 8)
        Me.txttransid.Name = "txttransid"
        Me.txttransid.Size = New System.Drawing.Size(137, 22)
        Me.txttransid.TabIndex = 2
        Me.txttransid.Text = "TRN000000"
        Me.txttransid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'dgvtktcancel
        '
        Me.dgvtktcancel.BackgroundColor = System.Drawing.Color.Pink
        Me.dgvtktcancel.Location = New System.Drawing.Point(12, 222)
        Me.dgvtktcancel.Name = "dgvtktcancel"
        Me.dgvtktcancel.ReadOnly = True
        Me.dgvtktcancel.Size = New System.Drawing.Size(349, 281)
        Me.dgvtktcancel.TabIndex = 43
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.MediumPurple
        Me.Panel8.Controls.Add(Me.Panel9)
        Me.Panel8.Controls.Add(Me.Panel10)
        Me.Panel8.Location = New System.Drawing.Point(367, 55)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(349, 264)
        Me.Panel8.TabIndex = 44
        '
        'Panel9
        '
        Me.Panel9.BackColor = System.Drawing.Color.DarkSlateBlue
        Me.Panel9.Controls.Add(Me.Label14)
        Me.Panel9.Controls.Add(Me.txtflightid)
        Me.Panel9.Location = New System.Drawing.Point(0, 0)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(349, 38)
        Me.Panel9.TabIndex = 0
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(78, 10)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(64, 16)
        Me.Label14.TabIndex = 32
        Me.Label14.Text = "Flight ID:"
        '
        'txtflightid
        '
        Me.txtflightid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtflightid.Location = New System.Drawing.Point(148, 7)
        Me.txtflightid.Name = "txtflightid"
        Me.txtflightid.ReadOnly = True
        Me.txtflightid.Size = New System.Drawing.Size(127, 22)
        Me.txtflightid.TabIndex = 31
        Me.txtflightid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Panel10
        '
        Me.Panel10.BackColor = System.Drawing.Color.SkyBlue
        Me.Panel10.Controls.Add(Me.txtflightstats)
        Me.Panel10.Controls.Add(Me.Label18)
        Me.Panel10.Controls.Add(Me.txtarrtime)
        Me.Panel10.Controls.Add(Me.txtarrdate)
        Me.Panel10.Controls.Add(Me.Label13)
        Me.Panel10.Controls.Add(Me.txtdeptime)
        Me.Panel10.Controls.Add(Me.txtdepdate)
        Me.Panel10.Controls.Add(Me.Label12)
        Me.Panel10.Controls.Add(Me.txtorig)
        Me.Panel10.Controls.Add(Me.Label11)
        Me.Panel10.Controls.Add(Me.txtdes)
        Me.Panel10.Controls.Add(Me.Label19)
        Me.Panel10.Controls.Add(Me.Label20)
        Me.Panel10.Controls.Add(Me.Label21)
        Me.Panel10.Controls.Add(Me.txtplaneid)
        Me.Panel10.Location = New System.Drawing.Point(21, 49)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Size = New System.Drawing.Size(306, 199)
        Me.Panel10.TabIndex = 36
        '
        'txtflightstats
        '
        Me.txtflightstats.Location = New System.Drawing.Point(124, 155)
        Me.txtflightstats.Name = "txtflightstats"
        Me.txtflightstats.ReadOnly = True
        Me.txtflightstats.Size = New System.Drawing.Size(167, 20)
        Me.txtflightstats.TabIndex = 57
        Me.txtflightstats.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label18.Location = New System.Drawing.Point(10, 159)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(102, 16)
        Me.Label18.TabIndex = 56
        Me.Label18.Text = "FLIGHT STATUS:"
        '
        'txtarrtime
        '
        Me.txtarrtime.Location = New System.Drawing.Point(214, 129)
        Me.txtarrtime.Name = "txtarrtime"
        Me.txtarrtime.ReadOnly = True
        Me.txtarrtime.Size = New System.Drawing.Size(74, 20)
        Me.txtarrtime.TabIndex = 47
        Me.txtarrtime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtarrdate
        '
        Me.txtarrdate.Location = New System.Drawing.Point(102, 128)
        Me.txtarrdate.Name = "txtarrdate"
        Me.txtarrdate.ReadOnly = True
        Me.txtarrdate.Size = New System.Drawing.Size(106, 20)
        Me.txtarrdate.TabIndex = 46
        Me.txtarrdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label13.Location = New System.Drawing.Point(29, 130)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(67, 16)
        Me.Label13.TabIndex = 45
        Me.Label13.Text = "ARRIVAL:"
        '
        'txtdeptime
        '
        Me.txtdeptime.Location = New System.Drawing.Point(214, 102)
        Me.txtdeptime.Name = "txtdeptime"
        Me.txtdeptime.ReadOnly = True
        Me.txtdeptime.Size = New System.Drawing.Size(74, 20)
        Me.txtdeptime.TabIndex = 44
        Me.txtdeptime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtdepdate
        '
        Me.txtdepdate.Location = New System.Drawing.Point(102, 102)
        Me.txtdepdate.Name = "txtdepdate"
        Me.txtdepdate.ReadOnly = True
        Me.txtdepdate.Size = New System.Drawing.Size(106, 20)
        Me.txtdepdate.TabIndex = 43
        Me.txtdepdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label12.Location = New System.Drawing.Point(13, 103)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(82, 16)
        Me.Label12.TabIndex = 42
        Me.Label12.Text = "DEPARTURE:"
        '
        'txtorig
        '
        Me.txtorig.Location = New System.Drawing.Point(16, 71)
        Me.txtorig.Name = "txtorig"
        Me.txtorig.ReadOnly = True
        Me.txtorig.Size = New System.Drawing.Size(118, 20)
        Me.txtorig.TabIndex = 41
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(141, 72)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(22, 16)
        Me.Label11.TabIndex = 40
        Me.Label11.Text = "To"
        '
        'txtdes
        '
        Me.txtdes.Location = New System.Drawing.Point(169, 71)
        Me.txtdes.Name = "txtdes"
        Me.txtdes.ReadOnly = True
        Me.txtdes.Size = New System.Drawing.Size(119, 20)
        Me.txtdes.TabIndex = 36
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label19.Location = New System.Drawing.Point(167, 46)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(96, 16)
        Me.Label19.TabIndex = 39
        Me.Label19.Text = "DESTINATION:"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label20.Location = New System.Drawing.Point(13, 46)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(60, 16)
        Me.Label20.TabIndex = 38
        Me.Label20.Text = "ORIGIN:"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.Label21.Location = New System.Drawing.Point(13, 18)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(69, 16)
        Me.Label21.TabIndex = 37
        Me.Label21.Text = "PLANE ID:"
        '
        'txtplaneid
        '
        Me.txtplaneid.Location = New System.Drawing.Point(93, 17)
        Me.txtplaneid.Name = "txtplaneid"
        Me.txtplaneid.ReadOnly = True
        Me.txtplaneid.Size = New System.Drawing.Size(85, 20)
        Me.txtplaneid.TabIndex = 34
        Me.txtplaneid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Crimson
        Me.Panel4.Controls.Add(Me.btnsearch)
        Me.Panel4.Controls.Add(Me.txtsearch)
        Me.Panel4.Controls.Add(Me.Label40)
        Me.Panel4.Location = New System.Drawing.Point(12, 511)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(303, 50)
        Me.Panel4.TabIndex = 45
        '
        'btnsearch
        '
        Me.btnsearch.BackColor = System.Drawing.Color.Gold
        Me.btnsearch.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.search
        Me.btnsearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnsearch.Location = New System.Drawing.Point(267, 16)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(20, 20)
        Me.btnsearch.TabIndex = 44
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'txtsearch
        '
        Me.txtsearch.Location = New System.Drawing.Point(122, 16)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(133, 20)
        Me.txtsearch.TabIndex = 43
        Me.txtsearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label40.ForeColor = System.Drawing.Color.White
        Me.Label40.Location = New System.Drawing.Point(21, 19)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(95, 16)
        Me.Label40.TabIndex = 42
        Me.Label40.Text = "Search Ticket"
        '
        'btnrefresh
        '
        Me.btnrefresh.BackColor = System.Drawing.Color.Cyan
        Me.btnrefresh.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.refresh
        Me.btnrefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnrefresh.Location = New System.Drawing.Point(324, 520)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(30, 30)
        Me.btnrefresh.TabIndex = 45
        Me.btnrefresh.UseVisualStyleBackColor = False
        '
        'Timercancelnow
        '
        '
        'timerupdateliveflight
        '
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.IndianRed
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.tktflighid)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.txttktstats)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.txttktclass)
        Me.Panel1.Location = New System.Drawing.Point(367, 325)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(348, 178)
        Me.Panel1.TabIndex = 46
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(31, 64)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(106, 16)
        Me.Label6.TabIndex = 63
        Me.Label6.Text = "Ticket Flight ID:"
        '
        'tktflighid
        '
        Me.tktflighid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tktflighid.Location = New System.Drawing.Point(148, 62)
        Me.tktflighid.Name = "tktflighid"
        Me.tktflighid.ReadOnly = True
        Me.tktflighid.Size = New System.Drawing.Size(167, 22)
        Me.tktflighid.TabIndex = 62
        Me.tktflighid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(47, 142)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(92, 16)
        Me.Label5.TabIndex = 61
        Me.Label5.Text = "Ticket Status:"
        '
        'txttktstats
        '
        Me.txttktstats.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttktstats.Location = New System.Drawing.Point(148, 139)
        Me.txttktstats.Name = "txttktstats"
        Me.txttktstats.ReadOnly = True
        Me.txttktstats.Size = New System.Drawing.Size(167, 22)
        Me.txttktstats.TabIndex = 60
        Me.txttktstats.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(18, 102)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(121, 16)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Ticket Seat Class:"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.OrangeRed
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.tktid)
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(349, 47)
        Me.Panel2.TabIndex = 59
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(75, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Ticket ID:"
        '
        'tktid
        '
        Me.tktid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tktid.Location = New System.Drawing.Point(148, 15)
        Me.tktid.Name = "tktid"
        Me.tktid.Size = New System.Drawing.Size(137, 22)
        Me.tktid.TabIndex = 5
        Me.tktid.Text = "TKT000001"
        Me.tktid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txttktclass
        '
        Me.txttktclass.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttktclass.Location = New System.Drawing.Point(148, 102)
        Me.txttktclass.Name = "txttktclass"
        Me.txttktclass.ReadOnly = True
        Me.txttktclass.Size = New System.Drawing.Size(167, 22)
        Me.txttktclass.TabIndex = 58
        Me.txttktclass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.OrangeRed
        Me.Panel6.Controls.Add(Me.btncancel)
        Me.Panel6.Location = New System.Drawing.Point(367, 509)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(349, 52)
        Me.Panel6.TabIndex = 60
        '
        'TicketCancellation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Maroon
        Me.ClientSize = New System.Drawing.Size(727, 571)
        Me.Controls.Add(Me.btnrefresh)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel8)
        Me.Controls.Add(Me.dgvtktcancel)
        Me.Controls.Add(Me.Panel20)
        Me.Controls.Add(Me.Panel3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.Name = "TicketCancellation"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MI_KS-AirlineBookingSystem (Ticket Cancellation)"
        Me.Panel20.ResumeLayout(False)
        Me.Panel20.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        CType(Me.picfound, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picnotfound, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvtktcancel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel8.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout()
        Me.Panel10.ResumeLayout(False)
        Me.Panel10.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btncancel As System.Windows.Forms.Button
    Friend WithEvents Panel20 As System.Windows.Forms.Panel
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtforbc As System.Windows.Forms.TextBox
    Friend WithEvents txtrelec As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtforec As System.Windows.Forms.TextBox
    Friend WithEvents txtrelbc As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents picfound As System.Windows.Forms.PictureBox
    Friend WithEvents picnotfound As System.Windows.Forms.PictureBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txttransid As System.Windows.Forms.TextBox
    Friend WithEvents txttime As System.Windows.Forms.TextBox
    Friend WithEvents txtdate As System.Windows.Forms.TextBox
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents dgvtktcancel As System.Windows.Forms.DataGridView
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtflightid As System.Windows.Forms.TextBox
    Friend WithEvents Panel10 As System.Windows.Forms.Panel
    Friend WithEvents txtflightstats As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents txtarrtime As System.Windows.Forms.TextBox
    Friend WithEvents txtarrdate As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtdeptime As System.Windows.Forms.TextBox
    Friend WithEvents txtdepdate As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtorig As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtdes As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtplaneid As System.Windows.Forms.TextBox
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents btnrefresh As System.Windows.Forms.Button
    Friend WithEvents btnsearch As System.Windows.Forms.Button
    Friend WithEvents txtsearch As System.Windows.Forms.TextBox
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents Timercancelnow As System.Windows.Forms.Timer
    Friend WithEvents timerupdateliveflight As System.Windows.Forms.Timer
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txttktclass As System.Windows.Forms.TextBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents tktid As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txttktstats As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents tktflighid As System.Windows.Forms.TextBox
End Class
