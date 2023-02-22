
Public Class Main_Menu



    Private Sub Main_Menu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Opencon()
        'MsgBox("Connected!")
        conn.Close()
        txtempid.Visible = False
        txtpos.Visible = False

        loadFlInfotable()

        menutoggle.Visible = False


    End Sub

    'table load function
    Sub loadFlInfotable()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT Flht_Status AS STATUS, FLHT_ID AS Flight_ID, Sor_Name AS Origin, Des_Name AS Destination," & _
            "Pln_Name AS Plane, Flht_Distance AS Distance, Flht_Departure_Date AS Depature_Date," & _
            "Flht_Arrival_Date AS Arrival_Date, Flht_Departure_Time AS Departure_Time, " & _
            "Flht_Arrival_Time AS Arrival_Time, Flht_Business_Class_Avlbl_Seats AS Business_Seats, " & _
            "Flht_Economy_Class_Avlbl_Seats AS Economy_Seats, Flht_Business_Class_Price AS BC_Price, " & _
            "Flht_Economy_Class_Price AS EC_Price FROM tblflight  " & _
            "INNER JOIN tblsources ON tblflight.SOR_ID = tblsources.SOR_ID " & _
            "INNER JOIN tbldestination ON tblflight.DES_ID = tbldestination.DES_ID " & _
            "INNER JOIN tblplane ON tblflight.PLN_ID = tblplane.PLN_ID"
            adapt.SelectCommand = command
            flhttable.Clear()
            adapt.Fill(flhttable)
            dgvhomeflightinfo.DataSource = flhttable
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub


    Private Sub btnsources_Click(sender As Object, e As EventArgs) Handles btnsources.Click
        Sources.Show()
        Sources.BringToFront()

    End Sub

    Private Sub btnflights_Click(sender As Object, e As EventArgs) Handles btnflights.Click
        Flights.Show()
        Flights.BringToFront()

    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT Flht_Status AS STATUS, FLHT_ID AS Flight_ID, Sor_Name AS Origin, Des_Name AS Destination," & _
            "Pln_Name AS Plane, Flht_Distance AS Distance, Flht_Departure_Date AS Depature_Date," & _
            "Flht_Arrival_Date AS Arrival_Date, Flht_Departure_Time AS Departure_Time, " & _
            "Flht_Arrival_Time AS Arrival_Time, Flht_Business_Class_Avlbl_Seats AS Business_Seats, " & _
            "Flht_Economy_Class_Avlbl_Seats AS Economy_Seats, Flht_Business_Class_Price AS BC_Price, " & _
            "Flht_Economy_Class_Price AS EC_Price FROM tblflight  " & _
            "INNER JOIN tblsources ON tblflight.SOR_ID = tblsources.SOR_ID " & _
            "INNER JOIN tbldestination ON tblflight.DES_ID = tbldestination.DES_ID " & _
            "INNER JOIN tblplane ON tblflight.PLN_ID = tblplane.PLN_ID WHERE Des_Name = '" & txtsearch.Text & "' "
            adapt.SelectCommand = command
            flhttable.Clear()
            adapt.Fill(flhttable)
            dgvhomeflightinfo.DataSource = flhttable
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        txtsearch.Clear()
        loadFlInfotable()
    End Sub

    Private Sub dgvhomeflightinfo_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgvhomeflightinfo.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub btndestination_Click(sender As Object, e As EventArgs) Handles btndestination.Click
        Destination.Show()
        Destination.BringToFront()

    End Sub

    Private Sub btnplanes_Click(sender As Object, e As EventArgs) Handles btnplanes.Click
        Planes.Show()
        Planes.BringToFront()

    End Sub


    Private Sub btnlogout_Click(sender As Object, e As EventArgs) Handles btnlogout.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Me.Dispose()
            Destination.Dispose()
            Sources.Dispose()
            Planes.Dispose()
            Flights.Dispose()
            transaction.Dispose()
            BuyTicket.Dispose()
            PavoidPlease.Dispose()
            TicketPrinting.Dispose()
            TicketCancellation.Dispose()
            TicketPreview.Close()
            TicketStatusForm.Close()
            SALESReporting.Dispose()
            reporting.Dispose()
            AboutUs.Dispose()
            Passengers.Dispose()
            ChooseReport.Dispose()
            PaymentRecords.Dispose()
            Login.Show()
        Else
            
        End If
    End Sub

    Private Sub Main_Menu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        
        If result = DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
            Destination.Dispose()
            Sources.Dispose()
            Planes.Dispose()
            Flights.Dispose()
            transaction.Dispose()
            BuyTicket.Dispose()
            PavoidPlease.Dispose()
            TicketPrinting.Dispose()
            TicketCancellation.Dispose()
            TicketPreview.Close()
            TicketStatusForm.Close()
            SALESReporting.Dispose()
            reporting.Dispose()
            AboutUs.Dispose()
            Passengers.Dispose()
            ChooseReport.Dispose()
            PaymentRecords.Dispose()
            Login.Show()
        End If

        
    End Sub

    Private Sub lblflight_Click(sender As Object, e As EventArgs) Handles lblflight.Click
        Flights.Show()
        Flights.BringToFront()

    End Sub

    Private Sub lblorigins_Click(sender As Object, e As EventArgs) Handles lblorigins.Click
        Sources.Show()
        Sources.BringToFront()

    End Sub

    Private Sub lbldes_Click(sender As Object, e As EventArgs) Handles lbldes.Click
        Destination.Show()
        Destination.BringToFront()

    End Sub

    Private Sub lblplanes_Click(sender As Object, e As EventArgs) Handles lblplanes.Click
        Planes.Show()
        Planes.BringToFront()
    End Sub

    Private Sub panelbuytkt_Click(sender As Object, e As EventArgs) Handles panelbuytkt.Click
        BuyTicket.Show()
        BuyTicket.BringToFront()
    End Sub

    'menu hover


    Private Sub panelbuytkt_MouseHover(sender As Object, e As EventArgs) Handles panelbuytkt.MouseHover
        panelbuytkt.Location = New Point(panelbuytkt.Location.X - 10, panelbuytkt.Location.Y)

    End Sub

    Private Sub panelbuytkt_MouseLeave(sender As Object, e As EventArgs) Handles panelbuytkt.MouseLeave

        panelbuytkt.Location = New Point(panelbuytkt.Location.X = 0, panelbuytkt.Location.Y)
    End Sub

    Private Sub panelflights_Click(sender As Object, e As EventArgs) Handles panelflights.Click
        Flights.Show()
        Flights.BringToFront()
    End Sub

    Private Sub panelflights_MouseHover(sender As Object, e As EventArgs) Handles panelflights.MouseHover
        panelflights.Location = New Point(panelflights.Location.X - 10, panelflights.Location.Y)
    End Sub


    Private Sub panelflights_MouseLeave(sender As Object, e As EventArgs) Handles panelflights.MouseLeave
        panelflights.Location = New Point(panelflights.Location.X = 0, panelflights.Location.Y)
    End Sub

    Private Sub panalorigins_Click(sender As Object, e As EventArgs) Handles panalorigins.Click
        Sources.Show()
        Sources.BringToFront()
    End Sub

    Private Sub panalorigins_MouseHover(sender As Object, e As EventArgs) Handles panalorigins.MouseHover
        panalorigins.Location = New Point(panalorigins.Location.X - 10, panalorigins.Location.Y)
    End Sub

    Private Sub panalorigins_MouseLeave(sender As Object, e As EventArgs) Handles panalorigins.MouseLeave
        panalorigins.Location = New Point(panalorigins.Location.X = 0, panalorigins.Location.Y)
    End Sub

    Private Sub paneldes_Click(sender As Object, e As EventArgs) Handles paneldes.Click
        Destination.Show()
        Destination.BringToFront()
    End Sub

    Private Sub paneldes_MouseHover(sender As Object, e As EventArgs) Handles paneldes.MouseHover
        paneldes.Location = New Point(paneldes.Location.X - 10, paneldes.Location.Y)
    End Sub

    Private Sub paneldes_MouseLeave(sender As Object, e As EventArgs) Handles paneldes.MouseLeave
        paneldes.Location = New Point(paneldes.Location.X = 0, paneldes.Location.Y)
    End Sub

    Private Sub panelplanes_Click(sender As Object, e As EventArgs) Handles panelplanes.Click
        Planes.Show()
        Planes.BringToFront()
    End Sub

    Private Sub panelplanes_MouseHover(sender As Object, e As EventArgs) Handles panelplanes.MouseHover
        panelplanes.Location = New Point(panelplanes.Location.X - 10, panelplanes.Location.Y)
    End Sub

    Private Sub panelplanes_MouseLeave(sender As Object, e As EventArgs) Handles panelplanes.MouseLeave
        panelplanes.Location = New Point(panelplanes.Location.X = 0, panelplanes.Location.Y)
    End Sub

    Private Sub panelreports_Click(sender As Object, e As EventArgs) Handles panelreports.Click
        ChooseReport.Show()
        ChooseReport.BringToFront()
    End Sub

    Private Sub panelreports_MouseHover(sender As Object, e As EventArgs) Handles panelreports.MouseHover
        panelreports.Location = New Point(panelreports.Location.X - 10, panelreports.Location.Y)
    End Sub

    Private Sub panelreports_MouseLeave(sender As Object, e As EventArgs) Handles panelreports.MouseLeave
        panelreports.Location = New Point(panelreports.Location.X = 0, panelreports.Location.Y)
    End Sub

    Private Sub paneltkt_Click(sender As Object, e As EventArgs) Handles paneltkt.Click
        TicketStatusForm.Show()
        TicketStatusForm.BringToFront()
    End Sub

    Private Sub paneltkt_MouseHover(sender As Object, e As EventArgs) Handles paneltkt.MouseHover
        paneltkt.Location = New Point(paneltkt.Location.X - 10, paneltkt.Location.Y)
    End Sub

    Private Sub paneltkt_MouseLeave(sender As Object, e As EventArgs) Handles paneltkt.MouseLeave
        paneltkt.Location = New Point(paneltkt.Location.X = 0, paneltkt.Location.Y)
    End Sub

    Private Sub txtsearch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtsearch.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT Flht_Status AS STATUS, FLHT_ID AS Flight_ID, Sor_Name AS Origin, Des_Name AS Destination," & _
                "Pln_Name AS Plane, Flht_Distance AS Distance, Flht_Departure_Date AS Depature_Date," & _
                "Flht_Arrival_Date AS Arrival_Date, Flht_Departure_Time AS Departure_Time, " & _
                "Flht_Arrival_Time AS Arrival_Time, Flht_Business_Class_Avlbl_Seats AS Business_Seats, " & _
                "Flht_Economy_Class_Avlbl_Seats AS Economy_Seats, Flht_Business_Class_Price AS BC_Price, " & _
                "Flht_Economy_Class_Price AS EC_Price FROM tblflight  " & _
                "INNER JOIN tblsources ON tblflight.SOR_ID = tblsources.SOR_ID " & _
                "INNER JOIN tbldestination ON tblflight.DES_ID = tbldestination.DES_ID " & _
                "INNER JOIN tblplane ON tblflight.PLN_ID = tblplane.PLN_ID WHERE Des_Name = '" & txtsearch.Text & "' "
                adapt.SelectCommand = command
                flhttable.Clear()
                adapt.Fill(flhttable)
                dgvhomeflightinfo.DataSource = flhttable
                conn.Close()

            Catch ex As Exception
                MsgBox(ex.ToString)
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btntickets_Click(sender As Object, e As EventArgs) Handles btntickets.Click
        BuyTicket.Show()
        BuyTicket.BringToFront()
    End Sub

    Private Sub lblbuytkt_Click(sender As Object, e As EventArgs) Handles lblbuytkt.Click
        BuyTicket.Show()
        BuyTicket.BringToFront()
    End Sub


    Private Sub lblsignout_Click(sender As Object, e As EventArgs) Handles lblsignout.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Me.Dispose()
            Destination.Dispose()
            Sources.Dispose()
            Planes.Dispose()
            Flights.Dispose()
            transaction.Dispose()
            BuyTicket.Dispose()
            PavoidPlease.Dispose()
            TicketPrinting.Dispose()
            TicketCancellation.Dispose()
            TicketPreview.Close()
            TicketStatusForm.Close()
            SALESReporting.Dispose()
            reporting.Dispose()
            AboutUs.Dispose()
            Passengers.Dispose()
            ChooseReport.Dispose()
            PaymentRecords.Dispose()
            Login.Show()
        Else

        End If
    End Sub

    Private Sub menutoggle_Click(sender As Object, e As EventArgs) Handles menutoggle.Click
        bgpanelimage.Location = New Point(bgpanelimage.Location.X + 150, bgpanelimage.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width - 200, bgpanelimage.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X + 150, paneltop.Location.Y)
        paneltop.Size = New Size(paneltop.Size.Width - 200, paneltop.Size.Height)
        lbltitleairline.Visible = False
        lbltitleairline.Location = New Point(378, 15)
        lbltitleairline.Visible = True

        picmore.Visible = False
        picmore.Location = New Point(610, 15)
        picmore.Visible = True

        btnrefresh.Location = New Point(553, 9)

        btnsearch.Location = New Point(520, 9)

        txtsearch.Location = New Point(390, 10)

        lblsearch.Location = New Point(291, 14)

        panelflight.Location = New Point(panelflight.Location.X + 150, panelflight.Location.Y)
        panelflight.Size = New Size(panelflight.Size.Width - 155, panelflight.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width - 155, panelflighttitle.Size.Height)
        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width - 155, dgvhomeflightinfo.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X + 150, panellbot.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width - 155, panellbot.Size.Height)

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width - 155, panelbotmargin.Size.Height)
        aboutusinfo.Visible = False
        aboutusinfo.Location = New Point(601, 6)
        aboutusinfo.Visible = True
        buytktpictoggle.Visible = False
        flightpictoggle.Visible = False
        originsmenutoggle.Visible = False
        destoggle.Visible = False
        planestoggle.Visible = False
        reportstoggle.Visible = False
        tktstatstoggle.Visible = False

        menutoggle.Visible = False
        signouttitle.Visible = True
        panelmenutitle.Visible = True
        panelbuytkt.Visible = True
        panelflights.Visible = True
        panalorigins.Visible = True
        paneldes.Visible = True
        panelplanes.Visible = True
        panelreports.Visible = True
        paneltkt.Visible = True
        panelbuytkt.Location = New Point(panelbuytkt.Location.X + 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X + 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X + 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X + 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X + 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X + 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X + 200, paneltkt.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X + 200, panelmenutitle.Location.Y)
        signouttitle.Location = New Point(signouttitle.Location.X + 200, signouttitle.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X + 130, panelbacking.Location.Y)
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        timeranimation.Start()



    End Sub

    Private Sub timeranimation_Tick(sender As Object, e As EventArgs) Handles timeranimation.Tick

        buytktpictoggle.Visible = True
        flightpictoggle.Visible = True
        originsmenutoggle.Visible = True
        destoggle.Visible = True
        planestoggle.Visible = True
        reportstoggle.Visible = True
        tktstatstoggle.Visible = True

        signouttitle.Visible = False
        panelmenutitle.Visible = False
        panelbuytkt.Visible = False
        panelflights.Visible = False
        panalorigins.Visible = False
        paneldes.Visible = False
        panelplanes.Visible = False
        panelreports.Visible = False
        paneltkt.Visible = False


        signouttitle.Location = New Point(signouttitle.Location.X - 200, signouttitle.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X - 200, panelmenutitle.Location.Y)
        panelbuytkt.Location = New Point(panelbuytkt.Location.X - 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X - 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X - 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X - 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X - 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X - 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X - 200, paneltkt.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X - 130, panelbacking.Location.Y)
        menutoggle.Visible = True

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width + 155, panelbotmargin.Size.Height)
        aboutusinfo.Location = New Point(aboutusinfo.Location.X + 73, aboutusinfo.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width + 155, panellbot.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X - 150, panellbot.Location.Y)


        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width + 155, dgvhomeflightinfo.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width + 155, panelflighttitle.Size.Height)
        panelflight.Size = New Size(panelflight.Size.Width + 155, panelflight.Size.Height)
        panelflight.Location = New Point(panelflight.Location.X - 150, panelflight.Location.Y)
        btnrefresh.Location = New Point(btnrefresh.Location.X + 150, btnrefresh.Location.Y)
        btnsearch.Location = New Point(btnsearch.Location.X + 150, btnsearch.Location.Y)
        txtsearch.Location = New Point(txtsearch.Location.X + 150, txtsearch.Location.Y)
        lblsearch.Location = New Point(lblsearch.Location.X + 150, lblsearch.Location.Y)

        paneltop.Size = New Size(paneltop.Size.Width + 200, paneltop.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X - 150, paneltop.Location.Y)

        picmore.Location = New Point(picmore.Location.X + 50, picmore.Location.Y)
        lbltitleairline.Location = New Point(lbltitleairline.Location.X + 150, lbltitleairline.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width + 200, bgpanelimage.Size.Height)
        bgpanelimage.Location = New Point(bgpanelimage.Location.X - 150, bgpanelimage.Location.Y)
        timeranimation.Stop()
    End Sub


    Private Sub buytktpictoggle_Click(sender As Object, e As EventArgs) Handles buytktpictoggle.Click
        bgpanelimage.Location = New Point(bgpanelimage.Location.X + 150, bgpanelimage.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width - 200, bgpanelimage.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X + 150, paneltop.Location.Y)
        paneltop.Size = New Size(paneltop.Size.Width - 200, paneltop.Size.Height)
        lbltitleairline.Visible = False
        lbltitleairline.Location = New Point(378, 15)
        lbltitleairline.Visible = True

        picmore.Visible = False
        picmore.Location = New Point(610, 15)
        picmore.Visible = True

        btnrefresh.Location = New Point(553, 9)

        btnsearch.Location = New Point(520, 9)

        txtsearch.Location = New Point(390, 10)

        lblsearch.Location = New Point(291, 14)

        panelflight.Location = New Point(panelflight.Location.X + 150, panelflight.Location.Y)
        panelflight.Size = New Size(panelflight.Size.Width - 155, panelflight.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width - 155, panelflighttitle.Size.Height)
        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width - 155, dgvhomeflightinfo.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X + 150, panellbot.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width - 155, panellbot.Size.Height)

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width - 155, panelbotmargin.Size.Height)
        aboutusinfo.Visible = False
        aboutusinfo.Location = New Point(601, 6)
        aboutusinfo.Visible = True
        buytktpictoggle.Visible = False
        flightpictoggle.Visible = False
        originsmenutoggle.Visible = False
        destoggle.Visible = False
        planestoggle.Visible = False
        reportstoggle.Visible = False
        tktstatstoggle.Visible = False

        menutoggle.Visible = False
        signouttitle.Visible = True
        panelmenutitle.Visible = True
        panelbuytkt.Visible = True
        panelflights.Visible = True
        panalorigins.Visible = True
        paneldes.Visible = True
        panelplanes.Visible = True
        panelreports.Visible = True
        paneltkt.Visible = True
        panelbuytkt.Location = New Point(panelbuytkt.Location.X + 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X + 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X + 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X + 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X + 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X + 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X + 200, paneltkt.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X + 200, panelmenutitle.Location.Y)
        signouttitle.Location = New Point(signouttitle.Location.X + 200, signouttitle.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X + 130, panelbacking.Location.Y)
    End Sub

    Private Sub flightpictoggle_Click(sender As Object, e As EventArgs) Handles flightpictoggle.Click
        bgpanelimage.Location = New Point(bgpanelimage.Location.X + 150, bgpanelimage.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width - 200, bgpanelimage.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X + 150, paneltop.Location.Y)
        paneltop.Size = New Size(paneltop.Size.Width - 200, paneltop.Size.Height)
        lbltitleairline.Visible = False
        lbltitleairline.Location = New Point(378, 15)
        lbltitleairline.Visible = True

        picmore.Visible = False
        picmore.Location = New Point(610, 15)
        picmore.Visible = True

        btnrefresh.Location = New Point(553, 9)

        btnsearch.Location = New Point(520, 9)

        txtsearch.Location = New Point(390, 10)

        lblsearch.Location = New Point(291, 14)

        panelflight.Location = New Point(panelflight.Location.X + 150, panelflight.Location.Y)
        panelflight.Size = New Size(panelflight.Size.Width - 155, panelflight.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width - 155, panelflighttitle.Size.Height)
        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width - 155, dgvhomeflightinfo.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X + 150, panellbot.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width - 155, panellbot.Size.Height)

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width - 155, panelbotmargin.Size.Height)
        aboutusinfo.Visible = False
        aboutusinfo.Location = New Point(601, 6)
        aboutusinfo.Visible = True
        buytktpictoggle.Visible = False
        flightpictoggle.Visible = False
        originsmenutoggle.Visible = False
        destoggle.Visible = False
        planestoggle.Visible = False
        reportstoggle.Visible = False
        tktstatstoggle.Visible = False

        menutoggle.Visible = False
        signouttitle.Visible = True
        panelmenutitle.Visible = True
        panelbuytkt.Visible = True
        panelflights.Visible = True
        panalorigins.Visible = True
        paneldes.Visible = True
        panelplanes.Visible = True
        panelreports.Visible = True
        paneltkt.Visible = True
        panelbuytkt.Location = New Point(panelbuytkt.Location.X + 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X + 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X + 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X + 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X + 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X + 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X + 200, paneltkt.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X + 200, panelmenutitle.Location.Y)
        signouttitle.Location = New Point(signouttitle.Location.X + 200, signouttitle.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X + 130, panelbacking.Location.Y)
    End Sub

    Private Sub originsmenutoggle_Click(sender As Object, e As EventArgs) Handles originsmenutoggle.Click
        bgpanelimage.Location = New Point(bgpanelimage.Location.X + 150, bgpanelimage.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width - 200, bgpanelimage.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X + 150, paneltop.Location.Y)
        paneltop.Size = New Size(paneltop.Size.Width - 200, paneltop.Size.Height)
        lbltitleairline.Visible = False
        lbltitleairline.Location = New Point(378, 15)
        lbltitleairline.Visible = True

        picmore.Visible = False
        picmore.Location = New Point(610, 15)
        picmore.Visible = True

        btnrefresh.Location = New Point(553, 9)

        btnsearch.Location = New Point(520, 9)

        txtsearch.Location = New Point(390, 10)

        lblsearch.Location = New Point(291, 14)

        panelflight.Location = New Point(panelflight.Location.X + 150, panelflight.Location.Y)
        panelflight.Size = New Size(panelflight.Size.Width - 155, panelflight.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width - 155, panelflighttitle.Size.Height)
        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width - 155, dgvhomeflightinfo.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X + 150, panellbot.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width - 155, panellbot.Size.Height)

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width - 155, panelbotmargin.Size.Height)
        aboutusinfo.Visible = False
        aboutusinfo.Location = New Point(601, 6)
        aboutusinfo.Visible = True
        buytktpictoggle.Visible = False
        flightpictoggle.Visible = False
        originsmenutoggle.Visible = False
        destoggle.Visible = False
        planestoggle.Visible = False
        reportstoggle.Visible = False
        tktstatstoggle.Visible = False

        menutoggle.Visible = False
        signouttitle.Visible = True
        panelmenutitle.Visible = True
        panelbuytkt.Visible = True
        panelflights.Visible = True
        panalorigins.Visible = True
        paneldes.Visible = True
        panelplanes.Visible = True
        panelreports.Visible = True
        paneltkt.Visible = True
        panelbuytkt.Location = New Point(panelbuytkt.Location.X + 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X + 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X + 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X + 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X + 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X + 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X + 200, paneltkt.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X + 200, panelmenutitle.Location.Y)
        signouttitle.Location = New Point(signouttitle.Location.X + 200, signouttitle.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X + 130, panelbacking.Location.Y)
    End Sub

    Private Sub destoggle_Click(sender As Object, e As EventArgs) Handles destoggle.Click
        bgpanelimage.Location = New Point(bgpanelimage.Location.X + 150, bgpanelimage.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width - 200, bgpanelimage.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X + 150, paneltop.Location.Y)
        paneltop.Size = New Size(paneltop.Size.Width - 200, paneltop.Size.Height)
        lbltitleairline.Visible = False
        lbltitleairline.Location = New Point(378, 15)
        lbltitleairline.Visible = True

        picmore.Visible = False
        picmore.Location = New Point(610, 15)
        picmore.Visible = True

        btnrefresh.Location = New Point(553, 9)

        btnsearch.Location = New Point(520, 9)

        txtsearch.Location = New Point(390, 10)

        lblsearch.Location = New Point(291, 14)

        panelflight.Location = New Point(panelflight.Location.X + 150, panelflight.Location.Y)
        panelflight.Size = New Size(panelflight.Size.Width - 155, panelflight.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width - 155, panelflighttitle.Size.Height)
        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width - 155, dgvhomeflightinfo.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X + 150, panellbot.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width - 155, panellbot.Size.Height)

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width - 155, panelbotmargin.Size.Height)
        aboutusinfo.Visible = False
        aboutusinfo.Location = New Point(601, 6)
        aboutusinfo.Visible = True
        buytktpictoggle.Visible = False
        flightpictoggle.Visible = False
        originsmenutoggle.Visible = False
        destoggle.Visible = False
        planestoggle.Visible = False
        reportstoggle.Visible = False
        tktstatstoggle.Visible = False

        menutoggle.Visible = False
        signouttitle.Visible = True
        panelmenutitle.Visible = True
        panelbuytkt.Visible = True
        panelflights.Visible = True
        panalorigins.Visible = True
        paneldes.Visible = True
        panelplanes.Visible = True
        panelreports.Visible = True
        paneltkt.Visible = True
        panelbuytkt.Location = New Point(panelbuytkt.Location.X + 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X + 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X + 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X + 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X + 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X + 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X + 200, paneltkt.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X + 200, panelmenutitle.Location.Y)
        signouttitle.Location = New Point(signouttitle.Location.X + 200, signouttitle.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X + 130, panelbacking.Location.Y)
    End Sub

    Private Sub planestoggle_Click(sender As Object, e As EventArgs) Handles planestoggle.Click
        bgpanelimage.Location = New Point(bgpanelimage.Location.X + 150, bgpanelimage.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width - 200, bgpanelimage.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X + 150, paneltop.Location.Y)
        paneltop.Size = New Size(paneltop.Size.Width - 200, paneltop.Size.Height)
        lbltitleairline.Visible = False
        lbltitleairline.Location = New Point(378, 15)
        lbltitleairline.Visible = True

        picmore.Visible = False
        picmore.Location = New Point(610, 15)
        picmore.Visible = True

        btnrefresh.Location = New Point(553, 9)

        btnsearch.Location = New Point(520, 9)

        txtsearch.Location = New Point(390, 10)

        lblsearch.Location = New Point(291, 14)

        panelflight.Location = New Point(panelflight.Location.X + 150, panelflight.Location.Y)
        panelflight.Size = New Size(panelflight.Size.Width - 155, panelflight.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width - 155, panelflighttitle.Size.Height)
        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width - 155, dgvhomeflightinfo.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X + 150, panellbot.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width - 155, panellbot.Size.Height)

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width - 155, panelbotmargin.Size.Height)
        aboutusinfo.Visible = False
        aboutusinfo.Location = New Point(601, 6)
        aboutusinfo.Visible = True
        buytktpictoggle.Visible = False
        flightpictoggle.Visible = False
        originsmenutoggle.Visible = False
        destoggle.Visible = False
        planestoggle.Visible = False
        reportstoggle.Visible = False
        tktstatstoggle.Visible = False

        menutoggle.Visible = False
        signouttitle.Visible = True
        panelmenutitle.Visible = True
        panelbuytkt.Visible = True
        panelflights.Visible = True
        panalorigins.Visible = True
        paneldes.Visible = True
        panelplanes.Visible = True
        panelreports.Visible = True
        paneltkt.Visible = True
        panelbuytkt.Location = New Point(panelbuytkt.Location.X + 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X + 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X + 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X + 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X + 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X + 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X + 200, paneltkt.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X + 200, panelmenutitle.Location.Y)
        signouttitle.Location = New Point(signouttitle.Location.X + 200, signouttitle.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X + 130, panelbacking.Location.Y)
    End Sub

    Private Sub reportstoggle_Click(sender As Object, e As EventArgs) Handles reportstoggle.Click
        bgpanelimage.Location = New Point(bgpanelimage.Location.X + 150, bgpanelimage.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width - 200, bgpanelimage.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X + 150, paneltop.Location.Y)
        paneltop.Size = New Size(paneltop.Size.Width - 200, paneltop.Size.Height)
        lbltitleairline.Visible = False
        lbltitleairline.Location = New Point(378, 15)
        lbltitleairline.Visible = True

        picmore.Visible = False
        picmore.Location = New Point(610, 15)
        picmore.Visible = True

        btnrefresh.Location = New Point(553, 9)

        btnsearch.Location = New Point(520, 9)

        txtsearch.Location = New Point(390, 10)

        lblsearch.Location = New Point(291, 14)

        panelflight.Location = New Point(panelflight.Location.X + 150, panelflight.Location.Y)
        panelflight.Size = New Size(panelflight.Size.Width - 155, panelflight.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width - 155, panelflighttitle.Size.Height)
        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width - 155, dgvhomeflightinfo.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X + 150, panellbot.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width - 155, panellbot.Size.Height)

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width - 155, panelbotmargin.Size.Height)
        aboutusinfo.Visible = False
        aboutusinfo.Location = New Point(601, 6)
        aboutusinfo.Visible = True
        buytktpictoggle.Visible = False
        flightpictoggle.Visible = False
        originsmenutoggle.Visible = False
        destoggle.Visible = False
        planestoggle.Visible = False
        reportstoggle.Visible = False
        tktstatstoggle.Visible = False

        menutoggle.Visible = False
        signouttitle.Visible = True
        panelmenutitle.Visible = True
        panelbuytkt.Visible = True
        panelflights.Visible = True
        panalorigins.Visible = True
        paneldes.Visible = True
        panelplanes.Visible = True
        panelreports.Visible = True
        paneltkt.Visible = True
        panelbuytkt.Location = New Point(panelbuytkt.Location.X + 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X + 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X + 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X + 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X + 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X + 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X + 200, paneltkt.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X + 200, panelmenutitle.Location.Y)
        signouttitle.Location = New Point(signouttitle.Location.X + 200, signouttitle.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X + 130, panelbacking.Location.Y)
    End Sub

    Private Sub tktstatstoggle_Click(sender As Object, e As EventArgs) Handles tktstatstoggle.Click
        bgpanelimage.Location = New Point(bgpanelimage.Location.X + 150, bgpanelimage.Location.Y)
        bgpanelimage.Size = New Size(bgpanelimage.Size.Width - 200, bgpanelimage.Size.Height)
        paneltop.Location = New Point(paneltop.Location.X + 150, paneltop.Location.Y)
        paneltop.Size = New Size(paneltop.Size.Width - 200, paneltop.Size.Height)
        lbltitleairline.Visible = False
        lbltitleairline.Location = New Point(378, 15)
        lbltitleairline.Visible = True

        picmore.Visible = False
        picmore.Location = New Point(610, 15)
        picmore.Visible = True

        btnrefresh.Location = New Point(553, 9)

        btnsearch.Location = New Point(520, 9)

        txtsearch.Location = New Point(390, 10)

        lblsearch.Location = New Point(291, 14)

        panelflight.Location = New Point(panelflight.Location.X + 150, panelflight.Location.Y)
        panelflight.Size = New Size(panelflight.Size.Width - 155, panelflight.Size.Height)
        panelflighttitle.Size = New Size(panelflighttitle.Size.Width - 155, panelflighttitle.Size.Height)
        dgvhomeflightinfo.Size = New Size(dgvhomeflightinfo.Size.Width - 155, dgvhomeflightinfo.Size.Height)
        panellbot.Location = New Point(panellbot.Location.X + 150, panellbot.Location.Y)
        panellbot.Size = New Size(panellbot.Size.Width - 155, panellbot.Size.Height)

        panelbotmargin.Size = New Size(panelbotmargin.Size.Width - 155, panelbotmargin.Size.Height)
        aboutusinfo.Visible = False
        aboutusinfo.Location = New Point(601, 6)
        aboutusinfo.Visible = True
        buytktpictoggle.Visible = False
        flightpictoggle.Visible = False
        originsmenutoggle.Visible = False
        destoggle.Visible = False
        planestoggle.Visible = False
        reportstoggle.Visible = False
        tktstatstoggle.Visible = False

        menutoggle.Visible = False
        signouttitle.Visible = True
        panelmenutitle.Visible = True
        panelbuytkt.Visible = True
        panelflights.Visible = True
        panalorigins.Visible = True
        paneldes.Visible = True
        panelplanes.Visible = True
        panelreports.Visible = True
        paneltkt.Visible = True
        panelbuytkt.Location = New Point(panelbuytkt.Location.X + 200, panelbuytkt.Location.Y)
        panelflights.Location = New Point(panelflights.Location.X + 200, panelflights.Location.Y)
        panalorigins.Location = New Point(panalorigins.Location.X + 200, panalorigins.Location.Y)
        paneldes.Location = New Point(paneldes.Location.X + 200, paneldes.Location.Y)
        panelplanes.Location = New Point(panelplanes.Location.X + 200, panelplanes.Location.Y)
        panelreports.Location = New Point(panelreports.Location.X + 200, panelreports.Location.Y)
        paneltkt.Location = New Point(paneltkt.Location.X + 200, paneltkt.Location.Y)
        panelmenutitle.Location = New Point(panelmenutitle.Location.X + 200, panelmenutitle.Location.Y)
        signouttitle.Location = New Point(signouttitle.Location.X + 200, signouttitle.Location.Y)
        panelbacking.Location = New Point(panelbacking.Location.X + 130, panelbacking.Location.Y)
    End Sub


    Private Sub lbltktstats_Click(sender As Object, e As EventArgs) Handles lbltktstats.Click
        TicketStatusForm.Show()
        TicketStatusForm.BringToFront()
    End Sub

    Private Sub btnstatus_Click(sender As Object, e As EventArgs) Handles btnstatus.Click
        TicketStatusForm.Show()
        TicketStatusForm.BringToFront()
    End Sub


    Private Sub picmore_Click(sender As Object, e As EventArgs) Handles picmore.Click
        More.Show()
        More.BringToFront()
    End Sub

    

    Private Sub btnreports_Click(sender As Object, e As EventArgs) Handles btnreports.Click
        ChooseReport.Show()
        ChooseReport.BringToFront()
    End Sub

    Private Sub lblreports_Click(sender As Object, e As EventArgs) Handles lblreports.Click
        ChooseReport.Show()
        ChooseReport.BringToFront()
    End Sub

    
    Private Sub panelreports_Paint(sender As Object, e As PaintEventArgs) Handles panelreports.Paint

    End Sub

    Private Sub aboutusinfo_Click(sender As Object, e As EventArgs) Handles aboutusinfo.Click
        AboutUs.Show()
        AboutUs.BringToFront()
    End Sub
End Class
