Public Class TicketStatusForm

    Sub reload()
        lbltktid.Text = "TN: TKT000001"
        lbltktid2.Text = "TN: TKT000001"
        lblclass.Text = "BUSINESS CLASS"
        lblclass2.Text = "BUSINESS CLASS"
        lname.Clear()
        mname.Clear()
        fname.Clear()
        extname.Clear()
        txtresult.Clear()
        txtpassname.Clear()
        txtpassname2.Clear()
        txtflightid.Clear()
        txtflightid2.Clear()
        txtdepdate.Clear()
        txtdepdate2.Clear()
        txtdes.Clear()
        txtdes2.Clear()
        txtsource.Clear()
        txtsource2.Clear()
        txtdeptime.Clear()
        txtdeptime2.Clear()
        txtflightstats.Clear()
        txttktstats.Clear()

    End Sub


    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        reload()
        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Ticket ID")
        Else
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tbltktinfo LEFT JOIN tblpassenger ON tbltktinfo.TKT_ID = tblpassenger.TKT_ID " & _
                "LEFT JOIN tblflight ON tbltktinfo.FLHT_ID = tblflight.FLHT_ID LEFT JOIN tblsources ON tblflight.SOR_ID = tblsources.SOR_ID " & _
                "LEFT JOIN tbldestination ON tblflight.DES_ID = tbldestination.DES_ID WHERE tbltktinfo.TKT_ID = '" & txtsearch.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "TicketPrintList2")


                'bind id result
                txtresult.DataBindings.Add("Text", records, "TicketPrintList2.TKT_ID")
                'clear bind
                txtresult.DataBindings.Clear()

                If txtresult.Text = "" Then
                    MsgBox("No Ticket Found or Passenger Record Missing")
                    reload()


                Else
                    txtresult.Clear()


                    lblclass.DataBindings.Add("Text", records, "TicketPrintList2.Tkt_Seat_Class")
                    lblclass.DataBindings.Clear()

                    lblclass2.DataBindings.Add("Text", records, "TicketPrintList2.Tkt_Seat_Class")
                    lblclass2.DataBindings.Clear()

                    lbltktid.DataBindings.Add("Text", records, "TicketPrintList2.TKT_ID")
                    lbltktid.DataBindings.Clear()

                    lname.DataBindings.Add("Text", records, "TicketPrintList2.Pnr_LName")
                    lname.DataBindings.Clear()

                    fname.DataBindings.Add("Text", records, "TicketPrintList2.Pnr_FName")
                    fname.DataBindings.Clear()

                    mname.DataBindings.Add("Text", records, "TicketPrintList2.Pnr_MName")
                    mname.DataBindings.Clear()

                    extname.DataBindings.Add("Text", records, "TicketPrintList2.Pnr_ExtName")
                    extname.DataBindings.Clear()

                    txtpassname.Text = fname.Text + " " + mname.Text + " " + lname.Text + " " + extname.Text
                    txtpassname2.Text = fname.Text + " " + mname.Text + " " + lname.Text + " " + extname.Text

                    txtflightid.DataBindings.Add("Text", records, "TicketPrintList2.FLHT_ID")
                    txtflightid.DataBindings.Clear()

                    txtflightid2.DataBindings.Add("Text", records, "TicketPrintList2.FLHT_ID")
                    txtflightid2.DataBindings.Clear()

                    txtsource.DataBindings.Add("Text", records, "TicketPrintList2.Sor_Name")
                    txtsource.DataBindings.Clear()

                    txtsource2.DataBindings.Add("Text", records, "TicketPrintList2.Sor_Name")
                    txtsource2.DataBindings.Clear()

                    txtdes.DataBindings.Add("Text", records, "TicketPrintList2.Des_Name")
                    txtdes.DataBindings.Clear()

                    txtdes2.DataBindings.Add("Text", records, "TicketPrintList2.Des_Name")
                    txtdes2.DataBindings.Clear()

                    txtdepdate.DataBindings.Add("Text", records, "TicketPrintList2.Flht_Departure_Date")
                    txtdepdate.DataBindings.Clear()

                    txtdepdate2.DataBindings.Add("Text", records, "TicketPrintList2.Flht_Departure_Date")
                    txtdepdate2.DataBindings.Clear()

                    txtdeptime.DataBindings.Add("Text", records, "TicketPrintList2.Flht_Departure_Time")
                    txtdeptime.DataBindings.Clear()

                    txtdeptime2.DataBindings.Add("Text", records, "TicketPrintList2.Flht_Departure_Time")
                    txtdeptime2.DataBindings.Clear()

                    txtflightstats.DataBindings.Add("Text", records, "TicketPrintList2.Flht_Status")
                    txtflightstats.DataBindings.Clear()

                    txttktstats.DataBindings.Add("Text", records, "TicketPrintList2.Tkt_ReleaseCancel_Status")
                    txttktstats.DataBindings.Clear()

                    'bind id result
                    txtresult.DataBindings.Add("Text", records, "TicketPrintList2.TKT_ID")
                    'clear bind
                    txtresult.DataBindings.Clear()

                End If

                conn.Close()
            Catch ex As Exception
                MsgBox(ex.ToString)
                'MsgBox("Error Print: No Ticket Found or Passenger Record Missing")
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        reload()
        txtsearch.Clear()
    End Sub

    Private Sub TicketStatusForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lname.Visible = False
        mname.Visible = False
        extname.Visible = False
        fname.Visible = False
        txtresult.Visible = False
    End Sub


End Class