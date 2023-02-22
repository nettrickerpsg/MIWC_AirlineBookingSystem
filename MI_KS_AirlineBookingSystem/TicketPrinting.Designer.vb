<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TicketPrinting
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TicketPrinting))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.txttime = New System.Windows.Forms.TextBox()
        Me.txtdate = New System.Windows.Forms.TextBox()
        Me.dgvtkt = New System.Windows.Forms.DataGridView()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.txttktid = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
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
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtflightid = New System.Windows.Forms.TextBox()
        Me.cmbclass = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.Label40 = New System.Windows.Forms.Label()
        Me.btnnew = New System.Windows.Forms.Button()
        Me.btnpassinfo = New System.Windows.Forms.Button()
        Me.btnreleasemark = New System.Windows.Forms.Button()
        Me.btnprint = New System.Windows.Forms.Button()
        Me.TimerUpdateFlightStats = New System.Windows.Forms.Timer(Me.components)
        Me.TimerDateTimeToday = New System.Windows.Forms.Timer(Me.components)
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.txtresult = New System.Windows.Forms.TextBox()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.PrintTicket = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog_Ticket = New System.Windows.Forms.PrintPreviewDialog()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtprintid = New System.Windows.Forms.TextBox()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvtkt, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel5.SuspendLayout()
        CType(Me.picfound, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picnotfound, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel10.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.Panel13.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Indigo
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(349, 63)
        Me.Panel1.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.PaleTurquoise
        Me.Label1.Location = New System.Drawing.Point(30, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(291, 38)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "TICKET RELEASING"
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.ForeColor = System.Drawing.Color.White
        Me.Label39.Location = New System.Drawing.Point(21, 12)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(78, 16)
        Me.Label39.TabIndex = 38
        Me.Label39.Text = "Date/Time:"
        '
        'txttime
        '
        Me.txttime.Location = New System.Drawing.Point(216, 10)
        Me.txttime.Name = "txttime"
        Me.txttime.ReadOnly = True
        Me.txttime.Size = New System.Drawing.Size(68, 20)
        Me.txttime.TabIndex = 37
        Me.txttime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtdate
        '
        Me.txtdate.Location = New System.Drawing.Point(110, 10)
        Me.txtdate.Name = "txtdate"
        Me.txtdate.ReadOnly = True
        Me.txtdate.Size = New System.Drawing.Size(100, 20)
        Me.txtdate.TabIndex = 13
        Me.txtdate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'dgvtkt
        '
        Me.dgvtkt.BackgroundColor = System.Drawing.Color.MediumPurple
        Me.dgvtkt.Location = New System.Drawing.Point(366, 137)
        Me.dgvtkt.Name = "dgvtkt"
        Me.dgvtkt.ReadOnly = True
        Me.dgvtkt.Size = New System.Drawing.Size(519, 435)
        Me.dgvtkt.TabIndex = 30
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.Purple
        Me.Panel6.Controls.Add(Me.txttktid)
        Me.Panel6.Controls.Add(Me.Label3)
        Me.Panel6.Location = New System.Drawing.Point(0, 9)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(256, 34)
        Me.Panel6.TabIndex = 28
        '
        'txttktid
        '
        Me.txttktid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttktid.Location = New System.Drawing.Point(140, 6)
        Me.txttktid.Name = "txttktid"
        Me.txttktid.ReadOnly = True
        Me.txttktid.Size = New System.Drawing.Size(107, 22)
        Me.txttktid.TabIndex = 0
        Me.txttktid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(13, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(70, 16)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "TICKET ID:"
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.PaleTurquoise
        Me.Panel3.Controls.Add(Me.Panel7)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.Label9)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Location = New System.Drawing.Point(12, 81)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(349, 161)
        Me.Panel3.TabIndex = 2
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
        Me.Label7.Size = New System.Drawing.Size(120, 16)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "Tickets Released:"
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
        'cmbclass
        '
        Me.cmbclass.FormattingEnabled = True
        Me.cmbclass.Items.AddRange(New Object() {"Select", "BUSINESS CLASS", "ECONOMY CLASS"})
        Me.cmbclass.Location = New System.Drawing.Point(53, 72)
        Me.cmbclass.Name = "cmbclass"
        Me.cmbclass.Size = New System.Drawing.Size(231, 21)
        Me.cmbclass.TabIndex = 30
        Me.cmbclass.Text = "Select"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(104, 52)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(121, 16)
        Me.Label10.TabIndex = 2
        Me.Label10.Text = "Ticket Seat Class:"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Indigo
        Me.Panel4.Controls.Add(Me.btnrefresh)
        Me.Panel4.Controls.Add(Me.btnsearch)
        Me.Panel4.Controls.Add(Me.txtsearch)
        Me.Panel4.Controls.Add(Me.Label40)
        Me.Panel4.Location = New System.Drawing.Point(366, 81)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(519, 50)
        Me.Panel4.TabIndex = 29
        '
        'btnrefresh
        '
        Me.btnrefresh.BackColor = System.Drawing.Color.Cyan
        Me.btnrefresh.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.refresh
        Me.btnrefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnrefresh.Location = New System.Drawing.Point(477, 17)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(20, 20)
        Me.btnrefresh.TabIndex = 45
        Me.btnrefresh.UseVisualStyleBackColor = False
        '
        'btnsearch
        '
        Me.btnsearch.BackColor = System.Drawing.Color.Gold
        Me.btnsearch.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.search
        Me.btnsearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnsearch.Location = New System.Drawing.Point(451, 17)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(20, 20)
        Me.btnsearch.TabIndex = 44
        Me.btnsearch.UseVisualStyleBackColor = False
        '
        'txtsearch
        '
        Me.txtsearch.Location = New System.Drawing.Point(312, 17)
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
        Me.Label40.Location = New System.Drawing.Point(208, 21)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(95, 16)
        Me.Label40.TabIndex = 42
        Me.Label40.Text = "Search Ticket"
        '
        'btnnew
        '
        Me.btnnew.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnnew.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnnew.ForeColor = System.Drawing.Color.White
        Me.btnnew.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnnew.Location = New System.Drawing.Point(452, 30)
        Me.btnnew.Name = "btnnew"
        Me.btnnew.Size = New System.Drawing.Size(54, 34)
        Me.btnnew.TabIndex = 47
        Me.btnnew.Text = "NEW"
        Me.btnnew.UseVisualStyleBackColor = False
        '
        'btnpassinfo
        '
        Me.btnpassinfo.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.pass
        Me.btnpassinfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnpassinfo.Location = New System.Drawing.Point(179, 107)
        Me.btnpassinfo.Name = "btnpassinfo"
        Me.btnpassinfo.Size = New System.Drawing.Size(159, 34)
        Me.btnpassinfo.TabIndex = 46
        Me.btnpassinfo.Text = "ADD PASSENGER INFO"
        Me.btnpassinfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnpassinfo.UseVisualStyleBackColor = True
        '
        'btnreleasemark
        '
        Me.btnreleasemark.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.release
        Me.btnreleasemark.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreleasemark.Location = New System.Drawing.Point(13, 107)
        Me.btnreleasemark.Name = "btnreleasemark"
        Me.btnreleasemark.Size = New System.Drawing.Size(159, 34)
        Me.btnreleasemark.TabIndex = 29
        Me.btnreleasemark.Text = "MARK AS RELEASED"
        Me.btnreleasemark.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnreleasemark.UseVisualStyleBackColor = True
        '
        'btnprint
        '
        Me.btnprint.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.tkt
        Me.btnprint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnprint.Location = New System.Drawing.Point(331, 30)
        Me.btnprint.Name = "btnprint"
        Me.btnprint.Size = New System.Drawing.Size(115, 34)
        Me.btnprint.TabIndex = 3
        Me.btnprint.Text = "PRINT TICKET"
        Me.btnprint.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnprint.UseVisualStyleBackColor = True
        '
        'TimerUpdateFlightStats
        '
        '
        'TimerDateTimeToday
        '
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.MediumPurple
        Me.Panel8.Controls.Add(Me.Panel9)
        Me.Panel8.Controls.Add(Me.Panel10)
        Me.Panel8.Location = New System.Drawing.Point(12, 248)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(349, 264)
        Me.Panel8.TabIndex = 39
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
        'Panel11
        '
        Me.Panel11.BackColor = System.Drawing.Color.Indigo
        Me.Panel11.Controls.Add(Me.Panel6)
        Me.Panel11.Controls.Add(Me.cmbclass)
        Me.Panel11.Controls.Add(Me.btnpassinfo)
        Me.Panel11.Controls.Add(Me.btnreleasemark)
        Me.Panel11.Controls.Add(Me.Label10)
        Me.Panel11.Location = New System.Drawing.Point(12, 518)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Size = New System.Drawing.Size(349, 151)
        Me.Panel11.TabIndex = 40
        '
        'Panel12
        '
        Me.Panel12.BackColor = System.Drawing.Color.DarkTurquoise
        Me.Panel12.Controls.Add(Me.txtresult)
        Me.Panel12.Location = New System.Drawing.Point(367, 12)
        Me.Panel12.Name = "Panel12"
        Me.Panel12.Size = New System.Drawing.Size(518, 63)
        Me.Panel12.TabIndex = 8
        '
        'txtresult
        '
        Me.txtresult.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtresult.Location = New System.Drawing.Point(451, 8)
        Me.txtresult.Name = "txtresult"
        Me.txtresult.Size = New System.Drawing.Size(30, 22)
        Me.txtresult.TabIndex = 48
        Me.txtresult.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel13
        '
        Me.Panel13.BackColor = System.Drawing.Color.DarkSlateBlue
        Me.Panel13.Controls.Add(Me.txttime)
        Me.Panel13.Controls.Add(Me.txtdate)
        Me.Panel13.Controls.Add(Me.Label39)
        Me.Panel13.Location = New System.Drawing.Point(468, 12)
        Me.Panel13.Name = "Panel13"
        Me.Panel13.Size = New System.Drawing.Size(297, 38)
        Me.Panel13.TabIndex = 41
        '
        'PrintPreviewDialog_Ticket
        '
        Me.PrintPreviewDialog_Ticket.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog_Ticket.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog_Ticket.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog_Ticket.Enabled = True
        Me.PrintPreviewDialog_Ticket.Icon = CType(resources.GetObject("PrintPreviewDialog_Ticket.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog_Ticket.Name = "PrintPreviewDialog_Ticket"
        Me.PrintPreviewDialog_Ticket.Visible = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.BurlyWood
        Me.Panel2.Controls.Add(Me.txtprintid)
        Me.Panel2.Controls.Add(Me.btnnew)
        Me.Panel2.Controls.Add(Me.btnprint)
        Me.Panel2.Location = New System.Drawing.Point(366, 578)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(519, 91)
        Me.Panel2.TabIndex = 42
        '
        'txtprintid
        '
        Me.txtprintid.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtprintid.Location = New System.Drawing.Point(26, 22)
        Me.txtprintid.Name = "txtprintid"
        Me.txtprintid.Size = New System.Drawing.Size(299, 47)
        Me.txtprintid.TabIndex = 46
        Me.txtprintid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TicketPrinting
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SlateBlue
        Me.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.HD_wallpaper_blue_purple_waves_shapes_gradient_abstract
        Me.ClientSize = New System.Drawing.Size(896, 681)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.dgvtkt)
        Me.Controls.Add(Me.Panel13)
        Me.Controls.Add(Me.Panel12)
        Me.Controls.Add(Me.Panel11)
        Me.Controls.Add(Me.Panel8)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.Name = "TicketPrinting"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MI_KS-AirlineBookingSystem (Ticket Printing/Releasing)"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgvtkt, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        CType(Me.picfound, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picnotfound, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel10.ResumeLayout(False)
        Me.Panel10.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel8.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout()
        Me.Panel11.ResumeLayout(False)
        Me.Panel11.PerformLayout()
        Me.Panel12.ResumeLayout(False)
        Me.Panel12.PerformLayout()
        Me.Panel13.ResumeLayout(False)
        Me.Panel13.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents txttktid As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents txtforec As System.Windows.Forms.TextBox
    Friend WithEvents txtforbc As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txttransid As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtrelec As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtrelbc As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents btnprint As System.Windows.Forms.Button
    Friend WithEvents btnreleasemark As System.Windows.Forms.Button
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents cmbclass As System.Windows.Forms.ComboBox
    Friend WithEvents txtdate As System.Windows.Forms.TextBox
    Friend WithEvents txttime As System.Windows.Forms.TextBox
    Friend WithEvents Label39 As System.Windows.Forms.Label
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
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtflightid As System.Windows.Forms.TextBox
    Friend WithEvents TimerUpdateFlightStats As System.Windows.Forms.Timer
    Friend WithEvents TimerDateTimeToday As System.Windows.Forms.Timer
    Friend WithEvents dgvtkt As System.Windows.Forms.DataGridView
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents Panel11 As System.Windows.Forms.Panel
    Friend WithEvents Panel12 As System.Windows.Forms.Panel
    Friend WithEvents Panel13 As System.Windows.Forms.Panel
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents txtsearch As System.Windows.Forms.TextBox
    Friend WithEvents btnsearch As System.Windows.Forms.Button
    Friend WithEvents picnotfound As System.Windows.Forms.PictureBox
    Friend WithEvents picfound As System.Windows.Forms.PictureBox
    Friend WithEvents btnrefresh As System.Windows.Forms.Button
    Friend WithEvents btnpassinfo As System.Windows.Forms.Button
    Friend WithEvents btnnew As System.Windows.Forms.Button
    Friend WithEvents PrintTicket As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog_Ticket As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents txtresult As System.Windows.Forms.TextBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtprintid As System.Windows.Forms.TextBox
End Class
