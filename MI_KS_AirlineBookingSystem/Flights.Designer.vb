<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Flights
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
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnflights = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtresult = New System.Windows.Forms.TextBox()
        Me.txtdesid = New System.Windows.Forms.TextBox()
        Me.txtsorid = New System.Windows.Forms.TextBox()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.cmbarrtime = New System.Windows.Forms.ComboBox()
        Me.cmbdeptime = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.dtparrival = New System.Windows.Forms.DateTimePicker()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.dtpdepart = New System.Windows.Forms.DateTimePicker()
        Me.txtdistance = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.cmbdes = New System.Windows.Forms.ComboBox()
        Me.cmborigin = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.txtmaxec = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtmaxbc = New System.Windows.Forms.TextBox()
        Me.cmbplane = New System.Windows.Forms.ComboBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.txtflightid = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dgvflightsets = New System.Windows.Forms.DataGridView()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.btnrefresh = New System.Windows.Forms.Button()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.cmbflhtstats = New System.Windows.Forms.ComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtecprice = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtbcprice = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtecseats = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtbcseats = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.btnflights, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.dgvflightsets, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel8.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Goldenrod
        Me.Panel1.Controls.Add(Me.Panel7)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(852, 74)
        Me.Panel1.TabIndex = 0
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.DarkSlateBlue
        Me.Panel7.Controls.Add(Me.btnsearch)
        Me.Panel7.Controls.Add(Me.Label6)
        Me.Panel7.Controls.Add(Me.txtsearch)
        Me.Panel7.Location = New System.Drawing.Point(590, 7)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(249, 59)
        Me.Panel7.TabIndex = 33
        '
        'btnsearch
        '
        Me.btnsearch.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.search
        Me.btnsearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnsearch.Location = New System.Drawing.Point(208, 20)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(20, 20)
        Me.btnsearch.TabIndex = 29
        Me.btnsearch.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(13, 22)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(53, 16)
        Me.Label6.TabIndex = 32
        Me.Label6.Text = "Search"
        '
        'txtsearch
        '
        Me.txtsearch.Location = New System.Drawing.Point(72, 20)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(126, 20)
        Me.txtsearch.TabIndex = 10
        Me.txtsearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Maroon
        Me.Panel2.Controls.Add(Me.btnflights)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Location = New System.Drawing.Point(11, 7)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(573, 59)
        Me.Panel2.TabIndex = 0
        '
        'btnflights
        '
        Me.btnflights.BackColor = System.Drawing.Color.Transparent
        Me.btnflights.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnflights.Image = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.travel
        Me.btnflights.Location = New System.Drawing.Point(13, 7)
        Me.btnflights.Name = "btnflights"
        Me.btnflights.Size = New System.Drawing.Size(45, 45)
        Me.btnflights.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnflights.TabIndex = 28
        Me.btnflights.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(71, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(263, 38)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "FLIGHT SETTINGS"
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Indigo
        Me.Panel3.Controls.Add(Me.txtresult)
        Me.Panel3.Controls.Add(Me.txtdesid)
        Me.Panel3.Controls.Add(Me.txtsorid)
        Me.Panel3.Controls.Add(Me.Panel6)
        Me.Panel3.Controls.Add(Me.cmbdes)
        Me.Panel3.Controls.Add(Me.cmborigin)
        Me.Panel3.Controls.Add(Me.Label8)
        Me.Panel3.Controls.Add(Me.Label7)
        Me.Panel3.Controls.Add(Me.Panel5)
        Me.Panel3.Location = New System.Drawing.Point(12, 95)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(391, 410)
        Me.Panel3.TabIndex = 1
        '
        'txtresult
        '
        Me.txtresult.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtresult.Location = New System.Drawing.Point(256, 19)
        Me.txtresult.Name = "txtresult"
        Me.txtresult.Size = New System.Drawing.Size(33, 22)
        Me.txtresult.TabIndex = 33
        '
        'txtdesid
        '
        Me.txtdesid.Location = New System.Drawing.Point(283, 136)
        Me.txtdesid.Name = "txtdesid"
        Me.txtdesid.ReadOnly = True
        Me.txtdesid.Size = New System.Drawing.Size(77, 20)
        Me.txtdesid.TabIndex = 32
        '
        'txtsorid
        '
        Me.txtsorid.Location = New System.Drawing.Point(85, 136)
        Me.txtsorid.Name = "txtsorid"
        Me.txtsorid.ReadOnly = True
        Me.txtsorid.Size = New System.Drawing.Size(86, 20)
        Me.txtsorid.TabIndex = 31
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.PowderBlue
        Me.Panel6.Controls.Add(Me.cmbarrtime)
        Me.Panel6.Controls.Add(Me.cmbdeptime)
        Me.Panel6.Controls.Add(Me.Label13)
        Me.Panel6.Controls.Add(Me.dtparrival)
        Me.Panel6.Controls.Add(Me.Label12)
        Me.Panel6.Controls.Add(Me.Label11)
        Me.Panel6.Controls.Add(Me.Label10)
        Me.Panel6.Controls.Add(Me.dtpdepart)
        Me.Panel6.Controls.Add(Me.txtdistance)
        Me.Panel6.Controls.Add(Me.Label9)
        Me.Panel6.Location = New System.Drawing.Point(11, 199)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(367, 198)
        Me.Panel6.TabIndex = 3
        '
        'cmbarrtime
        '
        Me.cmbarrtime.FormattingEnabled = True
        Me.cmbarrtime.Items.AddRange(New Object() {"Select", "12:00 AM", "1:00 AM", "2:00 AM", "3:00 AM", "4:00 AM", "5:00 AM", "6:00 AM", "7:00 AM", "8:00 AM", "9:00 AM", "10:00 AM", "11:00 AM", "12:00 PM", "1:00 PM", "2:00 PM", "3:00 PM", "4:00 PM", "5:00 PM", "6:00 PM", "7:00 PM", "8:00 PM", "9:00 PM", "10:00 PM", "11:00 PM"})
        Me.cmbarrtime.Location = New System.Drawing.Point(200, 159)
        Me.cmbarrtime.Name = "cmbarrtime"
        Me.cmbarrtime.Size = New System.Drawing.Size(128, 21)
        Me.cmbarrtime.TabIndex = 53
        Me.cmbarrtime.Text = "Select"
        '
        'cmbdeptime
        '
        Me.cmbdeptime.FormattingEnabled = True
        Me.cmbdeptime.Items.AddRange(New Object() {"Select", "12:00 AM", "1:00 AM", "2:00 AM", "3:00 AM", "4:00 AM", "5:00 AM", "6:00 AM", "7:00 AM", "8:00 AM", "9:00 AM", "10:00 AM", "11:00 AM", "12:00 PM", "1:00 PM", "2:00 PM", "3:00 PM", "4:00 PM", "5:00 PM", "6:00 PM", "7:00 PM", "8:00 PM", "9:00 PM", "10:00 PM", "11:00 PM"})
        Me.cmbdeptime.Location = New System.Drawing.Point(32, 159)
        Me.cmbdeptime.Name = "cmbdeptime"
        Me.cmbdeptime.Size = New System.Drawing.Size(128, 21)
        Me.cmbdeptime.TabIndex = 52
        Me.cmbdeptime.Text = "Select"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(197, 135)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(91, 15)
        Me.Label13.TabIndex = 40
        Me.Label13.Text = "Set Arrival Time:"
        '
        'dtparrival
        '
        Me.dtparrival.CustomFormat = ""
        Me.dtparrival.Location = New System.Drawing.Point(212, 98)
        Me.dtparrival.MinDate = New Date(2023, 1, 2, 0, 0, 0, 0)
        Me.dtparrival.Name = "dtparrival"
        Me.dtparrival.Size = New System.Drawing.Size(127, 20)
        Me.dtparrival.TabIndex = 38
        Me.dtparrival.Value = New Date(2023, 1, 2, 0, 0, 0, 0)
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(29, 135)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(106, 15)
        Me.Label12.TabIndex = 37
        Me.Label12.Text = "Set Depature Time:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(29, 98)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(177, 15)
        Me.Label11.TabIndex = 36
        Me.Label11.Text = "Set Arrival Date (DD/MM/YYYY):"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(12, 57)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(196, 15)
        Me.Label10.TabIndex = 35
        Me.Label10.Text = "Set Departure Date (DD/MM/YYYY):"
        '
        'dtpdepart
        '
        Me.dtpdepart.CustomFormat = ""
        Me.dtpdepart.Location = New System.Drawing.Point(212, 55)
        Me.dtpdepart.MinDate = New Date(2023, 1, 1, 0, 0, 0, 0)
        Me.dtpdepart.Name = "dtpdepart"
        Me.dtpdepart.Size = New System.Drawing.Size(127, 20)
        Me.dtpdepart.TabIndex = 34
        Me.dtpdepart.Value = New Date(2023, 1, 1, 0, 0, 0, 0)
        '
        'txtdistance
        '
        Me.txtdistance.Location = New System.Drawing.Point(212, 17)
        Me.txtdistance.Name = "txtdistance"
        Me.txtdistance.Size = New System.Drawing.Size(84, 20)
        Me.txtdistance.TabIndex = 33
        Me.txtdistance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(71, 19)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(135, 15)
        Me.Label9.TabIndex = 32
        Me.Label9.Text = "Set Flight Distance (Km):"
        '
        'cmbdes
        '
        Me.cmbdes.FormattingEnabled = True
        Me.cmbdes.Items.AddRange(New Object() {"Select Destination"})
        Me.cmbdes.Location = New System.Drawing.Point(204, 162)
        Me.cmbdes.Name = "cmbdes"
        Me.cmbdes.Size = New System.Drawing.Size(156, 21)
        Me.cmbdes.TabIndex = 30
        Me.cmbdes.Text = "Select Destination"
        '
        'cmborigin
        '
        Me.cmborigin.FormattingEnabled = True
        Me.cmborigin.Items.AddRange(New Object() {"Select Origin"})
        Me.cmborigin.Location = New System.Drawing.Point(24, 162)
        Me.cmborigin.Name = "cmborigin"
        Me.cmborigin.Size = New System.Drawing.Size(147, 21)
        Me.cmborigin.TabIndex = 29
        Me.cmborigin.Text = "Select Origin"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(201, 139)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(84, 16)
        Me.Label8.TabIndex = 28
        Me.Label8.Text = "Destination:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(26, 138)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(53, 16)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "Origin:"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.White
        Me.Panel5.Controls.Add(Me.txtmaxec)
        Me.Panel5.Controls.Add(Me.Label5)
        Me.Panel5.Controls.Add(Me.Label4)
        Me.Panel5.Controls.Add(Me.Label3)
        Me.Panel5.Controls.Add(Me.txtmaxbc)
        Me.Panel5.Controls.Add(Me.cmbplane)
        Me.Panel5.Location = New System.Drawing.Point(0, 59)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(391, 61)
        Me.Panel5.TabIndex = 27
        '
        'txtmaxec
        '
        Me.txtmaxec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmaxec.Location = New System.Drawing.Point(291, 34)
        Me.txtmaxec.Name = "txtmaxec"
        Me.txtmaxec.ReadOnly = True
        Me.txtmaxec.Size = New System.Drawing.Size(48, 20)
        Me.txtmaxec.TabIndex = 31
        Me.txtmaxec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(229, 37)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(56, 15)
        Me.Label5.TabIndex = 30
        Me.Label5.Text = "Max ECS:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(228, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 15)
        Me.Label4.TabIndex = 29
        Me.Label4.Text = "Max BCS:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(18, 24)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Plane:"
        '
        'txtmaxbc
        '
        Me.txtmaxbc.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmaxbc.Location = New System.Drawing.Point(291, 8)
        Me.txtmaxbc.Name = "txtmaxbc"
        Me.txtmaxbc.ReadOnly = True
        Me.txtmaxbc.Size = New System.Drawing.Size(48, 20)
        Me.txtmaxbc.TabIndex = 2
        Me.txtmaxbc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cmbplane
        '
        Me.cmbplane.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbplane.FormattingEnabled = True
        Me.cmbplane.Items.AddRange(New Object() {"Select Plane"})
        Me.cmbplane.Location = New System.Drawing.Point(74, 19)
        Me.cmbplane.Name = "cmbplane"
        Me.cmbplane.Size = New System.Drawing.Size(145, 25)
        Me.cmbplane.TabIndex = 28
        Me.cmbplane.Text = "Select Plane"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Crimson
        Me.Panel4.Controls.Add(Me.txtflightid)
        Me.Panel4.Controls.Add(Me.Label2)
        Me.Panel4.Location = New System.Drawing.Point(12, 108)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(250, 34)
        Me.Panel4.TabIndex = 26
        '
        'txtflightid
        '
        Me.txtflightid.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtflightid.Location = New System.Drawing.Point(85, 6)
        Me.txtflightid.Name = "txtflightid"
        Me.txtflightid.ReadOnly = True
        Me.txtflightid.Size = New System.Drawing.Size(149, 22)
        Me.txtflightid.TabIndex = 0
        Me.txtflightid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(15, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(64, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Flight ID:"
        '
        'dgvflightsets
        '
        Me.dgvflightsets.BackgroundColor = System.Drawing.Color.SeaShell
        Me.dgvflightsets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvflightsets.Location = New System.Drawing.Point(410, 95)
        Me.dgvflightsets.Name = "dgvflightsets"
        Me.dgvflightsets.ReadOnly = True
        Me.dgvflightsets.Size = New System.Drawing.Size(454, 264)
        Me.dgvflightsets.TabIndex = 2
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel8.Controls.Add(Me.btnrefresh)
        Me.Panel8.Controls.Add(Me.btnupdate)
        Me.Panel8.Controls.Add(Me.btnsave)
        Me.Panel8.Location = New System.Drawing.Point(806, 365)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(58, 140)
        Me.Panel8.TabIndex = 27
        '
        'btnrefresh
        '
        Me.btnrefresh.BackColor = System.Drawing.Color.SkyBlue
        Me.btnrefresh.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.refresh
        Me.btnrefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnrefresh.Location = New System.Drawing.Point(11, 95)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(35, 35)
        Me.btnrefresh.TabIndex = 29
        Me.btnrefresh.UseVisualStyleBackColor = False
        '
        'btnupdate
        '
        Me.btnupdate.BackColor = System.Drawing.Color.SkyBlue
        Me.btnupdate.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.edit
        Me.btnupdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnupdate.Location = New System.Drawing.Point(11, 51)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(35, 35)
        Me.btnupdate.TabIndex = 29
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.SkyBlue
        Me.btnsave.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.add
        Me.btnsave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnsave.Location = New System.Drawing.Point(11, 9)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(35, 35)
        Me.btnsave.TabIndex = 31
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'Panel9
        '
        Me.Panel9.BackColor = System.Drawing.Color.Indigo
        Me.Panel9.Controls.Add(Me.cmbflhtstats)
        Me.Panel9.Controls.Add(Me.Label20)
        Me.Panel9.Controls.Add(Me.txtecprice)
        Me.Panel9.Controls.Add(Me.Label19)
        Me.Panel9.Controls.Add(Me.txtbcprice)
        Me.Panel9.Controls.Add(Me.Label18)
        Me.Panel9.Controls.Add(Me.Label17)
        Me.Panel9.Controls.Add(Me.txtecseats)
        Me.Panel9.Controls.Add(Me.Label16)
        Me.Panel9.Controls.Add(Me.Label15)
        Me.Panel9.Controls.Add(Me.txtbcseats)
        Me.Panel9.Controls.Add(Me.Label14)
        Me.Panel9.Location = New System.Drawing.Point(410, 365)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Size = New System.Drawing.Size(390, 140)
        Me.Panel9.TabIndex = 28
        '
        'cmbflhtstats
        '
        Me.cmbflhtstats.FormattingEnabled = True
        Me.cmbflhtstats.Items.AddRange(New Object() {"Select", "SCHEDULED", "DEPARTED", "IN FLIGHT", "ARRIVED", "DELAYED", "CANCELLED", "DIVERTED", "ON TIME", "EARLY", "LANDED"})
        Me.cmbflhtstats.Location = New System.Drawing.Point(169, 96)
        Me.cmbflhtstats.Name = "cmbflhtstats"
        Me.cmbflhtstats.Size = New System.Drawing.Size(127, 21)
        Me.cmbflhtstats.TabIndex = 31
        Me.cmbflhtstats.Text = "Select"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.White
        Me.Label20.Location = New System.Drawing.Point(49, 99)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(102, 16)
        Me.Label20.TabIndex = 51
        Me.Label20.Text = "FLIGHT STATUS:"
        '
        'txtecprice
        '
        Me.txtecprice.Location = New System.Drawing.Point(319, 52)
        Me.txtecprice.Name = "txtecprice"
        Me.txtecprice.Size = New System.Drawing.Size(50, 20)
        Me.txtecprice.TabIndex = 50
        Me.txtecprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.White
        Me.Label19.Location = New System.Drawing.Point(278, 54)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(35, 16)
        Me.Label19.TabIndex = 49
        Me.Label19.Text = "(EC)"
        '
        'txtbcprice
        '
        Me.txtbcprice.Location = New System.Drawing.Point(208, 53)
        Me.txtbcprice.Name = "txtbcprice"
        Me.txtbcprice.Size = New System.Drawing.Size(50, 20)
        Me.txtbcprice.TabIndex = 48
        Me.txtbcprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.White
        Me.Label18.Location = New System.Drawing.Point(166, 53)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(36, 16)
        Me.Label18.TabIndex = 47
        Me.Label18.Text = "(BC)"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(71, 53)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(80, 16)
        Me.Label17.TabIndex = 46
        Me.Label17.Text = "Set Pricing:"
        '
        'txtecseats
        '
        Me.txtecseats.Location = New System.Drawing.Point(319, 16)
        Me.txtecseats.Name = "txtecseats"
        Me.txtecseats.Size = New System.Drawing.Size(50, 20)
        Me.txtecseats.TabIndex = 45
        Me.txtecseats.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.White
        Me.Label16.Location = New System.Drawing.Point(278, 17)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(35, 16)
        Me.Label16.TabIndex = 44
        Me.Label16.Text = "(EC)"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.White
        Me.Label15.Location = New System.Drawing.Point(166, 16)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(36, 16)
        Me.Label15.TabIndex = 43
        Me.Label15.Text = "(BC)"
        '
        'txtbcseats
        '
        Me.txtbcseats.Location = New System.Drawing.Point(208, 15)
        Me.txtbcseats.Name = "txtbcseats"
        Me.txtbcseats.Size = New System.Drawing.Size(50, 20)
        Me.txtbcseats.TabIndex = 42
        Me.txtbcseats.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Century Gothic", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(14, 17)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(137, 16)
        Me.Label14.TabIndex = 31
        Me.Label14.Text = "Set Available Seats:"
        '
        'Flights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.MainMenuSideBG
        Me.ClientSize = New System.Drawing.Size(876, 516)
        Me.Controls.Add(Me.Panel9)
        Me.Controls.Add(Me.Panel8)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.dgvflightsets)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "Flights"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MI_KS-AirlineBookingSystem (Flights)"
        Me.Panel1.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.btnflights, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.dgvflightsets, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel8.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.Panel9.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnflights As System.Windows.Forms.PictureBox
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents dgvflightsets As System.Windows.Forms.DataGridView
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents txtflightid As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents txtmaxec As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtmaxbc As System.Windows.Forms.TextBox
    Friend WithEvents cmbplane As System.Windows.Forms.ComboBox
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents txtsearch As System.Windows.Forms.TextBox
    Friend WithEvents btnsearch As System.Windows.Forms.Button
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmbdes As System.Windows.Forms.ComboBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents dtparrival As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents dtpdepart As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtdistance As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents Panel9 As System.Windows.Forms.Panel
    Friend WithEvents cmbflhtstats As System.Windows.Forms.ComboBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtecprice As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtbcprice As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtecseats As System.Windows.Forms.TextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtbcseats As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents cmbarrtime As System.Windows.Forms.ComboBox
    Friend WithEvents cmbdeptime As System.Windows.Forms.ComboBox
    Friend WithEvents btnsave As System.Windows.Forms.Button
    Friend WithEvents btnupdate As System.Windows.Forms.Button
    Friend WithEvents btnrefresh As System.Windows.Forms.Button
    Friend WithEvents txtdesid As System.Windows.Forms.TextBox
    Friend WithEvents txtsorid As System.Windows.Forms.TextBox
    Friend WithEvents cmborigin As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtresult As System.Windows.Forms.TextBox
End Class
