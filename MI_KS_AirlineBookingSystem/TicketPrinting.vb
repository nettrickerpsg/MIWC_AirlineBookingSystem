Imports System.Drawing.Printing

Public Class TicketPrinting

    Private Sub TicketPrinting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        updateticketstats()
        TimerDateTimeToday.Start()
        autotktID()
        loadtkttable()
        TimerUpdateFlightStats.Start()
        txtresult.Visible = False
        cmbclass.DropDownStyle = ComboBoxStyle.DropDownList


    End Sub

    Sub reload()
        autotktID()
        cmbclass.SelectedItem = "Select"
        txtresult.Clear
        previewDialog.Hide()
        TicketPreview.Hide()
        btnreleasemark.Enabled = True
        cmbclass.Enabled = True
        txtprintid.Clear()


    End Sub

    Public Sub autotktID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(TKT_ID) FROM tbltktinfo"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "maxtktList")

            Dim maxEmpId As Long = 0
            If records.Tables("maxtktList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("maxtktList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("maxtktList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txttktid.Text = "TKT000001"
            Else
                txttktid.Text = "TKT" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub


    Sub loadtkttable()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT * FROM tbltktinfo"
            adapt.SelectCommand = command
            tbltkt.Clear()
            adapt.Fill(tbltkt)
            dgvtkt.DataSource = tbltkt
            conn.Close()
            Passengers.updatetkt()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub txttransid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txttransid.KeyPress
        updateticketstats()
    End Sub




    Private Sub txttransid_TextChanged(sender As Object, e As EventArgs) Handles txttransid.TextChanged
        updateticketstats()
    End Sub

    Sub updateticketstats()
        txtforbc.Text = "0"
        txtforec.Text = "0"
        txtrelbc.Text = "0"
        txtrelec.Text = "0"
        txtflightid.Clear()
        conn.Close()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tbltransaction LEFT JOIN tblpayment ON tbltransaction.TRN_ID = tblpayment.TRN_ID " & _
            "WHERE tbltransaction.TRN_ID='" & txttransid.Text & "' AND Pay_Purpose = 'Buy Ticket'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "TKTINFOList")


            'bind id result
            txtforbc.DataBindings.Add("Text", records, "TKTINFOList.Pay_BC_Count")
            'clear bind
            txtforbc.DataBindings.Clear()

            'bind id result
            txtforec.DataBindings.Add("Text", records, "TKTINFOList.Pay_EC_Count")
            'clear bind
            txtforec.DataBindings.Clear()

            'bind id result
            txtrelbc.DataBindings.Add("Text", records, "TKTINFOList.Tkts_BC_Released")
            'clear bind
            txtrelbc.DataBindings.Clear()

            'bind id result
            txtrelec.DataBindings.Add("Text", records, "TKTINFOList.Tkts_EC_Released")
            'clear bind
            txtrelec.DataBindings.Clear()

            'bind id result
            txtflightid.DataBindings.Add("Text", records, "TKTINFOList.FLHT_ID")
            'clear bind
            txtflightid.DataBindings.Clear()


            If txtforbc.Text = "0" And txtforec.Text = "0" And txtrelbc.Text = "0" And txtrelec.Text = "0" And txtflightid.Text = "" Then
                picnotfound.Visible = True
                picfound.Visible = False
            Else
                picnotfound.Visible = False
                picfound.Visible = True
            End If
            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            'MsgBox("Error Input")
            txttransid.Clear()
            txtforbc.Clear()
            txtforec.Clear()
            txtrelbc.Clear()
            txtrelec.Clear()
            conn.Close()
        End Try
    End Sub



    Private Sub txtflightid_TextChanged(sender As Object, e As EventArgs) Handles txtflightid.TextChanged
        TimerUpdateFlightStats.Start()
    End Sub

    Private Sub TimerDateTimeToday_Tick(sender As Object, e As EventArgs) Handles TimerDateTimeToday.Tick
        txtdate.Text = Format(Now, "dd/MM/yyyy")
        txttime.Text = Format(Now, "h:mm:ss tt")
    End Sub

    Private Sub TimerUpdateFlightStats_Tick(sender As Object, e As EventArgs) Handles TimerUpdateFlightStats.Tick
        conn.Close()
        records.Clear()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tblflight INNER JOIN tblsources ON tblflight.SOR_ID = tblsources.SOR_ID " & _
            "INNER JOIN tbldestination ON tblflight.DES_ID = tbldestination.DES_ID WHERE FLHT_ID = '" & txtflightid.Text & "'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "tkttransflightList")


            'bind id result
            txtplaneid.DataBindings.Add("Text", records, "tkttransflightList.PLN_ID")
            'clear bind
            txtplaneid.DataBindings.Clear()

            txtorig.DataBindings.Add("Text", records, "tkttransflightList.Sor_Name")
            txtorig.DataBindings.Clear()

            txtdes.DataBindings.Add("Text", records, "tkttransflightList.Des_Name")
            txtdes.DataBindings.Clear()

            txtdepdate.DataBindings.Add("Text", records, "tkttransflightList.Flht_Departure_Date")
            txtdepdate.DataBindings.Clear()

            txtdeptime.DataBindings.Add("Text", records, "tkttransflightList.Flht_Departure_Time")
            txtdeptime.DataBindings.Clear()

            txtarrdate.DataBindings.Add("Text", records, "tkttransflightList.Flht_Arrival_Date")
            txtarrdate.DataBindings.Clear()

            txtarrtime.DataBindings.Add("Text", records, "tkttransflightList.Flht_Arrival_Time")
            txtarrtime.DataBindings.Clear()


            txtflightstats.DataBindings.Add("Text", records, "tkttransflightList.Flht_Status")
            txtflightstats.DataBindings.Clear()


            conn.Close()
        Catch ex As Exception
            'MsgBox(ex.ToString)
            MsgBox("Flight Record Not Found")
            conn.Close()
        End Try
    End Sub


    Private Sub btnreleasemark_Click(sender As Object, e As EventArgs) Handles btnreleasemark.Click
        If txttransid.Text = "TRN000000" Then
            MsgBox("Error: Enter Valid Transaction ID")
        ElseIf cmbclass.SelectedItem = "Select" Then
            MsgBox("Error: Please Select Ticket Seat Class")
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then

                'parse Rel BC
                Dim relbc As Integer
                Try
                    relbc = Integer.Parse(txtrelbc.Text)
                Catch ex As FormatException
                End Try

                'parse Rel EC
                Dim relec As Integer
                Try
                    relec = Integer.Parse(txtrelec.Text)
                Catch ex As FormatException
                End Try

                If txtflightstats.Text = "SCHEDULED" Or txtflightstats.Text = "DELAYED" Then
                    If tktclass = "BUSINESS CLASS" Then
                        If txtforbc.Text <> relbc Then
                            relbc = relbc + 1
                            txtrelbc.Text = relbc
                            'Open Connection
                            Opencon()
                            Try
                                command.Connection = conn
                                'command/query
                                command.CommandText = "UPDATE tbltransaction SET Tkts_BC_Released = '" & txtrelbc.Text & "', Tkts_EC_Released = '" &
                                    txtrelec.Text & "' WHERE TRN_ID ='" & txttransid.Text & "'"
                                'execute query and non query
                                command.ExecuteNonQuery()
                                conn.Close()


                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                'MsgBox("Record Error or Already Exists!")
                                conn.Close()
                            End Try

                            Opencon()
                            Try
                                command.Connection = conn
                                'command/query
                                command.CommandText = "INSERT INTO tbltktinfo VALUES ('" & txttktid.Text & "', '" & txtdate.Text & "', '" &
                                    txttime.Text & "', 'N/A', 'N/A', '" & txtflightid.Text & "', '" & tktclass & "', '" & txttransid.Text & "', 'RELEASED', 'N/A')"
                                'execute query and non query
                                command.ExecuteNonQuery()
                                MsgBox("Ticket Successfully Released")
                                btnreleasemark.Enabled = False
                                cmbclass.Enabled = False

                                conn.Close()
                                'Clear 

                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                'MsgBox("Record Error or Already Exists!")
                                conn.Close()
                            End Try


                            loadtkttable()
                            transaction.loadtrntable()
                            TicketCancellation.loadtktcanceltable()

                        Else
                            MsgBox("Error: All Tickets Released")
                        End If
                    End If
                Else
                    MsgBox("Error: Ticket Releasing Ended")
                End If


                If txtflightstats.Text = "SCHEDULED" Or txtflightstats.Text = "DELAYED" Then
                    If tktclass = "ECONOMY CLASS" Then
                        If txtforec.Text <> relec Then
                            relec = relec + 1
                            txtrelec.Text = relec
                            'Open Connection
                            Opencon()
                            Try
                                command.Connection = conn
                                'command/query
                                command.CommandText = "UPDATE tbltransaction SET Tkts_BC_Released = '" & txtrelbc.Text & "', Tkts_EC_Released = '" &
                                    txtrelec.Text & "' WHERE TRN_ID ='" & txttransid.Text & "'"
                                'execute query and non query
                                command.ExecuteNonQuery()

                                conn.Close()

                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                'MsgBox("Record Error or Already Exists!")
                                conn.Close()
                            End Try

                            Opencon()
                            Try
                                command.Connection = conn
                                'command/query
                                command.CommandText = "INSERT INTO tbltktinfo VALUES ('" & txttktid.Text & "', '" & txtdate.Text & "', '" &
                                    txttime.Text & "', 'N/A', 'N/A', '" & txtflightid.Text & "', '" & tktclass & "', '" & txttransid.Text & "', 'RELEASED', 'N/A')"
                                'execute query and non query
                                command.ExecuteNonQuery()
                                MsgBox("Ticket Successfully Released")
                                btnreleasemark.Enabled = False
                                cmbclass.Enabled = False

                                conn.Close()
                                'Clear 

                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                'MsgBox("Record Error or Already Exists!")
                                conn.Close()
                            End Try


                            loadtkttable()
                            transaction.loadtrntable()
                            TicketCancellation.loadtktcanceltable()


                        Else
                            MsgBox("Error: All Tickets Released")
                        End If
                    End If
                Else
                    MsgBox("Error: Ticket Releasing Ended")
                End If



            End If
        End If


    End Sub

    Dim tktclass As String
    Private Sub cmbclass_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbclass.SelectedIndexChanged
        If cmbclass.SelectedItem = "Select" Then
            btnreleasemark.Enabled = False
            tktclass = "UNDEFINED CLASS"
        ElseIf cmbclass.SelectedItem = "BUSINESS CLASS" Then
            btnreleasemark.Enabled = True
            tktclass = "BUSINESS CLASS"
        ElseIf cmbclass.SelectedItem = "ECONOMY CLASS" Then
            btnreleasemark.Enabled = True
            tktclass = "ECONOMY CLASS"
        End If
    End Sub



    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Transaction ID")
        Else
            Opencon()
            Try

                Try
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tbltktinfo WHERE TKT_ID ='" & txtsearch.Text & "'"
                    adapt.SelectCommand = command
                    tbltkt.Clear()
                    adapt.Fill(tbltkt)
                    dgvtkt.DataSource = tbltkt

                Catch ex As Exception
                    MsgBox(ex.ToString)
                    conn.Close()
                End Try

                conn.Close()
            Catch ex As Exception
                'MsgBox(ex.ToString)
                MsgBox("Record Not Found")
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        loadtkttable()
        txtsearch.Clear()
    End Sub

    Private Sub btnpassinfo_Click(sender As Object, e As EventArgs) Handles btnpassinfo.Click
        Passengers.BringToFront()
        Passengers.ShowDialog()
        
    End Sub

    Private bitmap As Bitmap
    Private previewDialog As New PrintPreviewDialog()

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tbltktinfo LEFT JOIN tblpassenger ON tbltktinfo.TKT_ID = tblpassenger.TKT_ID " & _
            "LEFT JOIN tblflight ON tbltktinfo.FLHT_ID = tblflight.FLHT_ID LEFT JOIN tblsources ON tblflight.SOR_ID = tblsources.SOR_ID " & _
            "LEFT JOIN tbldestination ON tblflight.DES_ID = tbldestination.DES_ID WHERE tbltktinfo.TKT_ID = '" & txtprintid.Text & "'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "TicketPrintList")


            'bind id result
            txtresult.DataBindings.Add("Text", records, "TicketPrintList.TKT_ID")
            'clear bind
            txtresult.DataBindings.Clear()

            If txtresult.Text = "" Then
                MsgBox("Error Printing: No Ticket Found")
            Else
                txtresult.Clear()

                TicketPreview.Show()
                TicketPreview.lblclass.DataBindings.Add("Text", records, "TicketPrintList.Tkt_Seat_Class")
                TicketPreview.lblclass.DataBindings.Clear()

                TicketPreview.lblclass2.DataBindings.Add("Text", records, "TicketPrintList.Tkt_Seat_Class")
                TicketPreview.lblclass2.DataBindings.Clear()

                TicketPreview.lbltktid.DataBindings.Add("Text", records, "TicketPrintList.TKT_ID")
                TicketPreview.lbltktid.DataBindings.Clear()

                TicketPreview.lbltktid2.DataBindings.Add("Text", records, "TicketPrintList.TKT_ID")
                TicketPreview.lbltktid2.DataBindings.Clear()

                TicketPreview.lname.DataBindings.Add("Text", records, "TicketPrintList.Pnr_LName")
                TicketPreview.lname.DataBindings.Clear()

                TicketPreview.fname.DataBindings.Add("Text", records, "TicketPrintList.Pnr_FName")
                TicketPreview.fname.DataBindings.Clear()

                TicketPreview.mname.DataBindings.Add("Text", records, "TicketPrintList.Pnr_MName")
                TicketPreview.mname.DataBindings.Clear()

                TicketPreview.extname.DataBindings.Add("Text", records, "TicketPrintList.Pnr_ExtName")
                TicketPreview.extname.DataBindings.Clear()

                TicketPreview.txtpassname.Text = TicketPreview.fname.Text + " " + TicketPreview.mname.Text + " " + TicketPreview.lname.Text + " " + TicketPreview.extname.Text
                TicketPreview.txtpassname2.Text = TicketPreview.fname.Text + " " + TicketPreview.mname.Text + " " + TicketPreview.lname.Text + " " + TicketPreview.extname.Text

               

                TicketPreview.txtflightid.DataBindings.Add("Text", records, "TicketPrintList.FLHT_ID")
                TicketPreview.txtflightid.DataBindings.Clear()

                TicketPreview.txtflightid2.DataBindings.Add("Text", records, "TicketPrintList.FLHT_ID")
                TicketPreview.txtflightid2.DataBindings.Clear()

                TicketPreview.txtsource.DataBindings.Add("Text", records, "TicketPrintList.Sor_Name")
                TicketPreview.txtsource.DataBindings.Clear()

                TicketPreview.txtsource2.DataBindings.Add("Text", records, "TicketPrintList.Sor_Name")
                TicketPreview.txtsource2.DataBindings.Clear()

                TicketPreview.txtdes.DataBindings.Add("Text", records, "TicketPrintList.Des_Name")
                TicketPreview.txtdes.DataBindings.Clear()

                TicketPreview.txtdes2.DataBindings.Add("Text", records, "TicketPrintList.Des_Name")
                TicketPreview.txtdes2.DataBindings.Clear()

                TicketPreview.txtdepdate.DataBindings.Add("Text", records, "TicketPrintList.Flht_Departure_Date")
                TicketPreview.txtdepdate.DataBindings.Clear()

                TicketPreview.txtdepdate2.DataBindings.Add("Text", records, "TicketPrintList.Flht_Departure_Date")
                TicketPreview.txtdepdate2.DataBindings.Clear()

                TicketPreview.txtdeptime.DataBindings.Add("Text", records, "TicketPrintList.Flht_Departure_Time")
                TicketPreview.txtdeptime.DataBindings.Clear()

                TicketPreview.txtdeptime2.DataBindings.Add("Text", records, "TicketPrintList.Flht_Departure_Time")
                TicketPreview.txtdeptime2.DataBindings.Clear()

                'bind id result
                txtresult.DataBindings.Add("Text", records, "TicketPrintList.TKT_ID")
                'clear bind
                txtresult.DataBindings.Clear()


                If TicketPreview.Ticket_Panel IsNot Nothing Then
                    TicketPreview.Ticket_Panel.Refresh()
                    bitmap = New Bitmap(TicketPreview.Ticket_Panel.Width, TicketPreview.Ticket_Panel.Height)
                    PrintPanel(TicketPreview.Ticket_Panel)
                    previewDialog.ShowDialog()
                Else
                    MessageBox.Show("Ticket preview panel not found.")
                End If

            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            'MsgBox("Error Print: No Ticket Found or Passenger Record Misswing")
            conn.Close()
        End Try

    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        reload()
    End Sub


    Private Sub PrintPanel(ByVal Ticket_Panel As Panel)
        If Ticket_Panel IsNot Nothing Then
            For Each control As Control In Ticket_Panel.Controls
                control.Update()
            Next


            bitmap = New Bitmap(TicketPreview.Ticket_Panel.Width, TicketPreview.Ticket_Panel.Height)
            TicketPreview.Ticket_Panel.DrawToBitmap(bitmap, New Rectangle(0, 0, Ticket_Panel.Width, Ticket_Panel.Height))
            Dim printDocument As New PrintDocument()
            AddHandler printDocument.PrintPage, AddressOf PrintPage
            previewDialog.Document = printDocument
            printDocument.DefaultPageSettings.PaperSize = New PaperSize("Custom", 680, 240)
        Else
            MessageBox.Show("Ticket panel not found.")
        End If
    End Sub

    Private Sub PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs)
        e.Graphics.DrawImage(bitmap, 0, 0)
        e.Graphics.PageUnit = GraphicsUnit.Pixel
        e.HasMorePages = False
    End Sub


    Private Sub TicketPrinting_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to close this window?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
            transaction.BringToFront()
        End If
    End Sub
End Class