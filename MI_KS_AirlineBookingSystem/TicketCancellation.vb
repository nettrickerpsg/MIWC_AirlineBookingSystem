Public Class TicketCancellation

    Private Sub TicketCancellation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        updatecancelticketstats()
        loadtktcanceltable()
        Timercancelnow.Start()
        timerupdateliveflight.Start()
    End Sub

    Sub updatecancelticketstats()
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
             "WHERE tbltransaction.TRN_ID='" & txttransid.Text & "' AND Pay_Purpose = 'Cancel Ticket'"
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "TKTINFOCancelList")


            'bind id result
            txtforbc.DataBindings.Add("Text", records, "TKTINFOCancelList.Pay_BC_Count")
            'clear bind
            txtforbc.DataBindings.Clear()

            'bind id result
            txtforec.DataBindings.Add("Text", records, "TKTINFOCancelList.Pay_EC_Count")
            'clear bind
            txtforec.DataBindings.Clear()

            'bind id result
            txtrelbc.DataBindings.Add("Text", records, "TKTINFOCancelList.Tkts_BC_Cancelled")
            'clear bind
            txtrelbc.DataBindings.Clear()

            'bind id result
            txtrelec.DataBindings.Add("Text", records, "TKTINFOCancelList.Tkts_EC_Cancelled")
            'clear bind
            txtrelec.DataBindings.Clear()

            'bind id result
            txtflightid.DataBindings.Add("Text", records, "TKTINFOCancelList.FLHT_ID")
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
            'MsgBox(ex.ToString)
            MsgBox("Error Input")
            txttransid.Clear()
            txtforbc.Clear()
            txtforec.Clear()
            txtrelbc.Clear()
            txtrelec.Clear()
            conn.Close()
        End Try
    End Sub

    Private Sub txttransid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txttransid.KeyPress
        updatecancelticketstats()
    End Sub

    Private Sub txttransid_TextChanged(sender As Object, e As EventArgs) Handles txttransid.TextChanged
        updatecancelticketstats()
    End Sub


    Sub loadtktcanceltable()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT * FROM tbltktinfo"
            adapt.SelectCommand = command
            tktcancellation.Clear()
            adapt.Fill(tktcancellation)
            dgvtktcancel.DataSource = tktcancellation
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub Timercancelnow_Tick(sender As Object, e As EventArgs) Handles Timercancelnow.Tick
        txtdate.Text = Format(Now, "dd/MM/yyyy")
        txttime.Text = Format(Now, "h:mm:ss tt")
    End Sub

    Private Sub txtflightid_TextChanged(sender As Object, e As EventArgs) Handles txtflightid.TextChanged
        timerupdateliveflight.Start()
    End Sub

    Private Sub timerupdateliveflight_Tick(sender As Object, e As EventArgs) Handles timerupdateliveflight.Tick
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
            adapt.Fill(records, "canceltktList")


            'bind id result
            txtplaneid.DataBindings.Add("Text", records, "canceltktList.PLN_ID")
            'clear bind
            txtplaneid.DataBindings.Clear()

            txtorig.DataBindings.Add("Text", records, "canceltktList.Sor_Name")
            txtorig.DataBindings.Clear()

            txtdes.DataBindings.Add("Text", records, "canceltktList.Des_Name")
            txtdes.DataBindings.Clear()

            txtdepdate.DataBindings.Add("Text", records, "canceltktList.Flht_Departure_Date")
            txtdepdate.DataBindings.Clear()

            txtdeptime.DataBindings.Add("Text", records, "canceltktList.Flht_Departure_Time")
            txtdeptime.DataBindings.Clear()

            txtarrdate.DataBindings.Add("Text", records, "canceltktList.Flht_Arrival_Date")
            txtarrdate.DataBindings.Clear()

            txtarrtime.DataBindings.Add("Text", records, "canceltktList.Flht_Arrival_Time")
            txtarrtime.DataBindings.Clear()


            txtflightstats.DataBindings.Add("Text", records, "canceltktList.Flht_Status")
            txtflightstats.DataBindings.Clear()


            conn.Close()
        Catch ex As Exception
            'MsgBox(ex.ToString)
            MsgBox("Flight Record Not Found")
            conn.Close()
        End Try
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        loadtktcanceltable()
        txtsearch.Clear()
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
                    tktcancellation.Clear()
                    adapt.Fill(tktcancellation)
                    dgvtktcancel.DataSource = tktcancellation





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


    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        If picnotfound.Visible = True Then
            MsgBox("Enter Valid Transaction ID")
        ElseIf tktflighid.Text <> txtflightid.Text Then
            MsgBox("Ticket Flight ID Not Matched")
        ElseIf txttktstats.Text = "CANCELLED" Then
            MsgBox("Ticket Already Cancelled")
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
                    If txttktclass.Text = "BUSINESS CLASS" Then
                        txttktstats.Text = "CANCELLED"
                        If txtforbc.Text <> relbc Then
                            relbc = relbc + 1
                            txtrelbc.Text = relbc
                            'Open Connection
                            Opencon()
                            Try
                                command.Connection = conn
                                'command/query
                                command.CommandText = "UPDATE tbltransaction SET Tkts_BC_Cancelled = '" & txtrelbc.Text & "', Tkts_EC_Cancelled = '" &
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
                                command.CommandText = "UPDATE tbltktinfo SET Tkt_DateCancelled = '" & txtdate.Text & "', Tkt_TimeCancelled = '" & txttime.Text & "', Tkt_ReleaseCancel_Status = '" &
                                    txttktstats.Text & "', Tkt_Cancellation_Trn_ID = '" & txttransid.Text & "' WHERE TKT_ID ='" & tktid.Text & "'"
                                'execute query and non query
                                command.ExecuteNonQuery()
                                MsgBox("Ticket Successfully Cancelled")
                                conn.Close()
                                'Clear 

                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                'MsgBox("Record Error or Already Exists!")
                                conn.Close()
                            End Try



                            Try
                                command.Connection = conn
                                command.CommandText = "SELECT * FROM tbltktinfo WHERE TKT_ID ='" & tktid.Text & "'"
                                adapt.SelectCommand = command
                                tktcancellation.Clear()
                                adapt.Fill(tktcancellation)
                                dgvtktcancel.DataSource = tktcancellation


                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                conn.Close()


                            End Try
                            transaction.loadtrntable()
                            TicketPrinting.loadtkttable()

                        Else
                            MsgBox("Ticket Cancellation Error")
                        End If
                    End If
                Else
                    MsgBox("Error: Ticket Cancellation Ended")
                End If


                If txtflightstats.Text = "SCHEDULED" Or txtflightstats.Text = "DELAYED" Then
                    If txttktclass.Text = "ECONOMY CLASS" Then
                        txttktstats.Text = "CANCELLED"
                        If txtforec.Text <> relec Then
                            relec = relec + 1
                            txtrelec.Text = relec
                            'Open Connection
                            Opencon()
                            Try
                                command.Connection = conn
                                'command/query
                                command.CommandText = "UPDATE tbltransaction SET Tkts_BC_Cancelled = '" & txtrelbc.Text & "', Tkts_EC_Cancelled = '" &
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
                                command.CommandText = "UPDATE tbltktinfo SET Tkt_DateCancelled = '" & txtdate.Text & "', Tkt_TimeCancelled = '" & txttime.Text & "', Tkt_ReleaseCancel_Status = '" &
                                    txttktstats.Text & "', Tkt_Cancellation_Trn_ID = '" & txttransid.Text & "' WHERE TKT_ID ='" & tktid.Text & "'"
                                'execute query and non query
                                command.ExecuteNonQuery()
                                MsgBox("Ticket Successfully Cancelled")
                                conn.Close()
                                'Clear 

                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                'MsgBox("Record Error or Already Exists!")
                                conn.Close()
                            End Try



                            Try
                                command.Connection = conn
                                command.CommandText = "SELECT * FROM tbltktinfo WHERE TKT_ID ='" & tktid.Text & "'"
                                adapt.SelectCommand = command
                                tktcancellation.Clear()
                                adapt.Fill(tktcancellation)
                                dgvtktcancel.DataSource = tktcancellation


                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                conn.Close()
                            End Try

                            transaction.loadtrntable()
                            TicketPrinting.loadtkttable()


                        Else
                            MsgBox("Ticket Cancellation Error")
                        End If
                    End If
                Else
                    MsgBox("Error: Ticket Releasing Ended")
                End If




            End If
        End If

        
    End Sub

    Private Sub dgvtktcancel_DoubleClick(sender As Object, e As EventArgs) Handles dgvtktcancel.DoubleClick

        tktid.Text = dgvtktcancel.Item("TKT_ID", dgvtktcancel.CurrentRow.Index).Value
        txttktclass.Text = dgvtktcancel.Item("Tkt_Seat_Class", dgvtktcancel.CurrentRow.Index).Value
        txttktstats.Text = dgvtktcancel.Item("Tkt_ReleaseCancel_Status", dgvtktcancel.CurrentRow.Index).Value
        tktflighid.Text = dgvtktcancel.Item("FLHT_ID", dgvtktcancel.CurrentRow.Index).Value

    End Sub

    
    Private Sub TicketCancellation_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to close this window?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
            transaction.BringToFront()
        End If
    End Sub
End Class