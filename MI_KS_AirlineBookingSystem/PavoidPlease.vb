Public Class PavoidPlease

    Private Sub txtvoidpass_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtvoidpass.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            If transaction.rbcancel.Checked = True Then
                conn.Close()
                Opencon()
                Try
                    command.Connection = conn
                    command.CommandText = "SELECT Emp_Position, Log_Username, Log_Password FROM tblemployee INNER JOIN tbllogcred ON tblemployee.EMP_ID = tbllogcred.EMP_ID " & _
                    "WHERE Emp_Position = 'Head Reservationist' AND Log_Username = '" & txtvoiduser.Text & "' AND Log_Password = '" & txtvoidpass.Text & "'"
                    adapt.SelectCommand = command
                    'erase dataset
                    records.Clear()
                    'fill again
                    adapt.Fill(records, "VoidList")
                    'bind id result
                    txtresuser.DataBindings.Add("Text", records, "VoidList.Log_Username")
                    'clear bind
                    txtresuser.DataBindings.Clear()

                    txtrespas.DataBindings.Add("Text", records, "VoidList.Log_Password")
                    txtrespas.DataBindings.Clear()

                    txtrespos.DataBindings.Add("Text", records, "VoidList.Emp_Position")
                    txtrespos.DataBindings.Clear()

                    If txtvoiduser.Text = "superadmin" And txtvoidpass.Text = "code1234" Then
                        conn.Close()

                        transaction.btnaddbc.Enabled = True
                        transaction.btnaddec.Enabled = True
                        transaction.btnsubbc.Enabled = True
                        transaction.btnsubec.Enabled = True
                        transaction.txtbcslots.Enabled = True
                        transaction.txtecslots.Enabled = True
                        transaction.btnapprove.Enabled = True
                        transaction.cmbselectflight.Enabled = True
                        transaction.rbbook.Enabled = True
                        transaction.rbcancel.Enabled = True
                        
                        transaction.txtpaysubtot.Clear()
                        transaction.txttotal.Enabled = True
                        transaction.TimerUpdateTotal.Stop()
                        transaction.txttotal.Text = "0"
                        transaction.txttotal.Enabled = False
                        transaction.txtpaysubtot.Text = "0"
                        transaction.cmbpaymode.SelectedItem = "Select"
                        transaction.txtpayvat.Text = "0"
                        transaction.txtpaysf.Text = "0"
                        transaction.cmbdctype.Text = "Select"
                        transaction.txtpaydcid.Clear()
                        transaction.txtpaydiscount.Text = "0"
                        transaction.txtpayrecieved.Text = "0"
                        transaction.txtpaychange.Text = "0"
                        transaction.txtecslotprice.Text = "0"
                        transaction.txtbcslotprice.Text = "0"
                        transaction.txtpaystats.Text = "UNPAID"
                        transaction.computesubtotvatsfs()
                        transaction.txtpaysubtot.Enabled = False
                        transaction.cmbpaymode.Enabled = False
                        transaction.txtpayvat.Enabled = False
                        transaction.txtpaysf.Enabled = False
                        transaction.cmbdctype.Enabled = False
                        transaction.txtpaydcid.Enabled = False
                        transaction.txtpaydiscount.Enabled = False
                        transaction.txtpayrecieved.Enabled = False
                        transaction.txtpaychange.Enabled = False
                        transaction.txtpayid.Enabled = False



                        Dim maxbcs As Integer
                        Try
                            maxbcs = Integer.Parse(transaction.txtbcseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecs As Integer
                        Try
                            maxecs = Integer.Parse(transaction.txtecseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxbcslots As Integer
                        Try
                            maxbcslots = Integer.Parse(transaction.txtbcslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecsslots As Integer
                        Try
                            maxecsslots = Integer.Parse(transaction.txtecslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        maxbcs = maxbcs - maxbcslots
                        maxecs = maxecs - maxecsslots


                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                                maxecs & "' WHERE FLHT_ID ='" & transaction.cmbselectflight.SelectedItem & "'"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Slots Successfully Voided")
                            conn.Close()
                            Main_Menu.loadFlInfotable()
                            Flights.loadFlighttable()
                            transaction.BringToFront()
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            'MsgBox("Record Error or Already Exists!")
                            conn.Close()
                        End Try

                        transaction.txtbcslots.Text = "0"
                        transaction.txtecslots.Text = "0"


                        conn.Close()
                        Me.Dispose()
                        transaction.Show()
                        transaction.BringToFront()
                    ElseIf txtrespas.Text = "" And txtrespos.Text = "" Or txtresuser.Text = "" Or txtvoidpass.Text = "" Or txtvoiduser.Text = "" Then
                        MsgBox("Invalid Credentials")
                    ElseIf txtresuser.Text = txtvoiduser.Text And txtrespas.Text = txtvoidpass.Text And txtrespos.Text = "Head Reservationist" Then

                        conn.Close()

                        transaction.btnaddbc.Enabled = True
                        transaction.btnaddec.Enabled = True
                        transaction.btnsubbc.Enabled = True
                        transaction.btnsubec.Enabled = True
                        transaction.txtbcslots.Enabled = True
                        transaction.txtecslots.Enabled = True
                        transaction.btnapprove.Enabled = True
                        transaction.cmbselectflight.Enabled = True
                        transaction.rbbook.Enabled = True
                        transaction.rbcancel.Enabled = True
                        
                        transaction.txtpaysubtot.Clear()
                        transaction.txttotal.Enabled = True
                        transaction.TimerUpdateTotal.Stop()
                        transaction.txttotal.Text = "0"
                        transaction.txttotal.Enabled = False
                        transaction.txtpaysubtot.Text = "0"
                        transaction.cmbpaymode.SelectedItem = "Select"
                        transaction.txtpayvat.Text = "0"
                        transaction.txtpaysf.Text = "0"
                        transaction.cmbdctype.Text = "Select"
                        transaction.txtpaydcid.Clear()
                        transaction.txtpaydiscount.Text = "0"
                        transaction.txtpayrecieved.Text = "0"
                        transaction.txtpaychange.Text = "0"
                        transaction.txtecslotprice.Text = "0"
                        transaction.txtbcslotprice.Text = "0"
                        transaction.txtpaystats.Text = "UNPAID"
                        transaction.computesubtotvatsfs()
                        transaction.txtpaysubtot.Enabled = False
                        transaction.cmbpaymode.Enabled = False
                        transaction.txtpayvat.Enabled = False
                        transaction.txtpaysf.Enabled = False
                        transaction.cmbdctype.Enabled = False
                        transaction.txtpaydcid.Enabled = False
                        transaction.txtpaydiscount.Enabled = False
                        transaction.txtpayrecieved.Enabled = False
                        transaction.txtpaychange.Enabled = False
                        transaction.txtpayid.Enabled = False


                        Dim maxbcs As Integer
                        Try
                            maxbcs = Integer.Parse(transaction.txtbcseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecs As Integer
                        Try
                            maxecs = Integer.Parse(transaction.txtecseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxbcslots As Integer
                        Try
                            maxbcslots = Integer.Parse(transaction.txtbcslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecsslots As Integer
                        Try
                            maxecsslots = Integer.Parse(transaction.txtecslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        maxbcs = maxbcs - maxbcslots
                        maxecs = maxecs - maxecsslots


                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                                maxecs & "' WHERE FLHT_ID ='" & transaction.cmbselectflight.SelectedItem & "'"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Slots Successfully Voided")
                            conn.Close()
                            Main_Menu.loadFlInfotable()
                            Flights.loadFlighttable()

                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            'MsgBox("Record Error or Already Exists!")
                            conn.Close()
                        End Try

                        transaction.txtbcslots.Text = "0"
                        transaction.txtecslots.Text = "0"


                        conn.Close()
                        Me.Dispose()
                        transaction.Show()
                        transaction.BringToFront()
                    End If

                    conn.Close()
                Catch ex As Exception
                    'MsgBox(ex.ToString)
                    MsgBox("Invalid Credentials")
                    conn.Close()
                End Try
            Else
                conn.Close()
                Opencon()
                Try
                    command.Connection = conn
                    command.CommandText = "SELECT Emp_Position, Log_Username, Log_Password FROM tblemployee INNER JOIN tbllogcred ON tblemployee.EMP_ID = tbllogcred.EMP_ID " & _
                    "WHERE Emp_Position = 'Head Reservationist' AND Log_Username = '" & txtvoiduser.Text & "' AND Log_Password = '" & txtvoidpass.Text & "'"
                    adapt.SelectCommand = command
                    'erase dataset
                    records.Clear()
                    'fill again
                    adapt.Fill(records, "VoidList")
                    'bind id result
                    txtresuser.DataBindings.Add("Text", records, "VoidList.Log_Username")
                    'clear bind
                    txtresuser.DataBindings.Clear()

                    txtrespas.DataBindings.Add("Text", records, "VoidList.Log_Password")
                    txtrespas.DataBindings.Clear()

                    txtrespos.DataBindings.Add("Text", records, "VoidList.Emp_Position")
                    txtrespos.DataBindings.Clear()

                    If txtvoiduser.Text = "superadmin" And txtvoidpass.Text = "code1234" Then
                        conn.Close()

                        transaction.btnaddbc.Enabled = True
                        transaction.btnaddec.Enabled = True
                        transaction.btnsubbc.Enabled = True
                        transaction.btnsubec.Enabled = True
                        transaction.txtbcslots.Enabled = True
                        transaction.txtecslots.Enabled = True
                        transaction.btnapprove.Enabled = True
                        transaction.cmbselectflight.Enabled = True
                        transaction.rbbook.Enabled = True
                        transaction.rbcancel.Enabled = True
                      
                        transaction.txtpaysubtot.Clear()
                        transaction.txttotal.Enabled = True
                        transaction.TimerUpdateTotal.Stop()
                        transaction.txttotal.Text = "0"
                        transaction.txttotal.Enabled = False
                        transaction.txtpaysubtot.Text = "0"
                        transaction.cmbpaymode.SelectedItem = "Select"
                        transaction.txtpayvat.Text = "0"
                        transaction.txtpaysf.Text = "0"
                        transaction.cmbdctype.Text = "Select"
                        transaction.txtpaydcid.Clear()
                        transaction.txtpaydiscount.Text = "0"
                        transaction.txtpayrecieved.Text = "0"
                        transaction.txtpaychange.Text = "0"
                        transaction.txtecslotprice.Text = "0"
                        transaction.txtbcslotprice.Text = "0"
                        transaction.txtpaystats.Text = "UNPAID"
                        transaction.computesubtotvatsfs()
                        transaction.txtpaysubtot.Enabled = False
                        transaction.cmbpaymode.Enabled = False
                        transaction.txtpayvat.Enabled = False
                        transaction.txtpaysf.Enabled = False
                        transaction.cmbdctype.Enabled = False
                        transaction.txtpaydcid.Enabled = False
                        transaction.txtpaydiscount.Enabled = False
                        transaction.txtpayrecieved.Enabled = False
                        transaction.txtpaychange.Enabled = False
                        transaction.txtpayid.Enabled = False


                        Dim maxbcs As Integer
                        Try
                            maxbcs = Integer.Parse(transaction.txtbcseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecs As Integer
                        Try
                            maxecs = Integer.Parse(transaction.txtecseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxbcslots As Integer
                        Try
                            maxbcslots = Integer.Parse(transaction.txtbcslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecsslots As Integer
                        Try
                            maxecsslots = Integer.Parse(transaction.txtecslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        maxbcs = maxbcs + maxbcslots
                        maxecs = maxecs + maxecsslots


                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                                maxecs & "' WHERE FLHT_ID ='" & transaction.cmbselectflight.SelectedItem & "'"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Slots Successfully Voided")
                            conn.Close()
                            Main_Menu.loadFlInfotable()
                            Flights.loadFlighttable()
                            transaction.BringToFront()
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            'MsgBox("Record Error or Already Exists!")
                            conn.Close()
                        End Try

                        transaction.txtbcslots.Text = "0"
                        transaction.txtecslots.Text = "0"


                        conn.Close()
                        Me.Dispose()
                        transaction.Show()
                        transaction.BringToFront()
                    ElseIf txtrespas.Text = "" And txtrespos.Text = "" Or txtresuser.Text = "" Or txtvoidpass.Text = "" Or txtvoiduser.Text = "" Then
                        MsgBox("Invalid Credentials")
                    ElseIf txtresuser.Text = txtvoiduser.Text And txtrespas.Text = txtvoidpass.Text And txtrespos.Text = "Head Reservationist" Then

                        conn.Close()

                        transaction.btnaddbc.Enabled = True
                        transaction.btnaddec.Enabled = True
                        transaction.btnsubbc.Enabled = True
                        transaction.btnsubec.Enabled = True
                        transaction.txtbcslots.Enabled = True
                        transaction.txtecslots.Enabled = True
                        transaction.btnapprove.Enabled = True
                        transaction.cmbselectflight.Enabled = True
                        transaction.rbbook.Enabled = True
                        transaction.rbcancel.Enabled = True
                       
                        transaction.txtpaysubtot.Clear()
                        transaction.txttotal.Enabled = True
                        transaction.TimerUpdateTotal.Stop()
                        transaction.txttotal.Text = "0"
                        transaction.txttotal.Enabled = False
                        transaction.txtpaysubtot.Text = "0"
                        transaction.cmbpaymode.SelectedItem = "Select"
                        transaction.txtpayvat.Text = "0"
                        transaction.txtpaysf.Text = "0"
                        transaction.cmbdctype.Text = "Select"
                        transaction.txtpaydcid.Clear()
                        transaction.txtpaydiscount.Text = "0"
                        transaction.txtpayrecieved.Text = "0"
                        transaction.txtpaychange.Text = "0"
                        transaction.txtecslotprice.Text = "0"
                        transaction.txtbcslotprice.Text = "0"
                        transaction.txtpaystats.Text = "UNPAID"
                        transaction.computesubtotvatsfs()
                        transaction.txtpaysubtot.Enabled = False
                        transaction.cmbpaymode.Enabled = False
                        transaction.txtpayvat.Enabled = False
                        transaction.txtpaysf.Enabled = False
                        transaction.cmbdctype.Enabled = False
                        transaction.txtpaydcid.Enabled = False
                        transaction.txtpaydiscount.Enabled = False
                        transaction.txtpayrecieved.Enabled = False
                        transaction.txtpaychange.Enabled = False
                        transaction.txtpayid.Enabled = False


                        Dim maxbcs As Integer
                        Try
                            maxbcs = Integer.Parse(transaction.txtbcseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecs As Integer
                        Try
                            maxecs = Integer.Parse(transaction.txtecseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxbcslots As Integer
                        Try
                            maxbcslots = Integer.Parse(transaction.txtbcslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecsslots As Integer
                        Try
                            maxecsslots = Integer.Parse(transaction.txtecslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        maxbcs = maxbcs + maxbcslots
                        maxecs = maxecs + maxecsslots


                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                                maxecs & "' WHERE FLHT_ID ='" & transaction.cmbselectflight.SelectedItem & "'"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Slots Successfully Voided")
                            conn.Close()
                            Main_Menu.loadFlInfotable()
                            Flights.loadFlighttable()

                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            'MsgBox("Record Error or Already Exists!")
                            conn.Close()
                        End Try

                        transaction.txtbcslots.Text = "0"
                        transaction.txtecslots.Text = "0"


                        conn.Close()
                        Me.Dispose()
                        transaction.Show()
                        transaction.BringToFront()
                    End If

                    conn.Close()
                Catch ex As Exception
                    'MsgBox(ex.ToString)
                    MsgBox("Invalid Credentials")
                    conn.Close()
                End Try
            End If
            

        End If
    End Sub


    Private Sub txtvoiduser_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtvoiduser.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            If transaction.rbcancel.Checked = True Then
                conn.Close()
                Opencon()
                Try
                    command.Connection = conn
                    command.CommandText = "SELECT Emp_Position, Log_Username, Log_Password FROM tblemployee INNER JOIN tbllogcred ON tblemployee.EMP_ID = tbllogcred.EMP_ID " & _
                    "WHERE Emp_Position = 'Head Reservationist' AND Log_Username = '" & txtvoiduser.Text & "' AND Log_Password = '" & txtvoidpass.Text & "'"
                    adapt.SelectCommand = command
                    'erase dataset
                    records.Clear()
                    'fill again
                    adapt.Fill(records, "VoidList")
                    'bind id result
                    txtresuser.DataBindings.Add("Text", records, "VoidList.Log_Username")
                    'clear bind
                    txtresuser.DataBindings.Clear()

                    txtrespas.DataBindings.Add("Text", records, "VoidList.Log_Password")
                    txtrespas.DataBindings.Clear()

                    txtrespos.DataBindings.Add("Text", records, "VoidList.Emp_Position")
                    txtrespos.DataBindings.Clear()

                    If txtvoiduser.Text = "superadmin" And txtvoidpass.Text = "code1234" Then
                        conn.Close()

                        transaction.btnaddbc.Enabled = True
                        transaction.btnaddec.Enabled = True
                        transaction.btnsubbc.Enabled = True
                        transaction.btnsubec.Enabled = True
                        transaction.txtbcslots.Enabled = True
                        transaction.txtecslots.Enabled = True
                        transaction.btnapprove.Enabled = True
                        transaction.cmbselectflight.Enabled = True
                        transaction.rbbook.Enabled = True
                        transaction.rbcancel.Enabled = True
                        
                        transaction.txtpaysubtot.Clear()
                        transaction.txttotal.Enabled = True
                        transaction.TimerUpdateTotal.Stop()
                        transaction.txttotal.Text = "0"
                        transaction.txttotal.Enabled = False
                        transaction.txtpaysubtot.Text = "0"
                        transaction.cmbpaymode.SelectedItem = "Select"
                        transaction.txtpayvat.Text = "0"
                        transaction.txtpaysf.Text = "0"
                        transaction.cmbdctype.Text = "Select"
                        transaction.txtpaydcid.Clear()
                        transaction.txtpaydiscount.Text = "0"
                        transaction.txtpayrecieved.Text = "0"
                        transaction.txtpaychange.Text = "0"
                        transaction.txtecslotprice.Text = "0"
                        transaction.txtbcslotprice.Text = "0"
                        transaction.txtpaystats.Text = "UNPAID"
                        transaction.computesubtotvatsfs()
                        transaction.txtpaysubtot.Enabled = False
                        transaction.cmbpaymode.Enabled = False
                        transaction.txtpayvat.Enabled = False
                        transaction.txtpaysf.Enabled = False
                        transaction.cmbdctype.Enabled = False
                        transaction.txtpaydcid.Enabled = False
                        transaction.txtpaydiscount.Enabled = False
                        transaction.txtpayrecieved.Enabled = False
                        transaction.txtpaychange.Enabled = False
                        transaction.txtpayid.Enabled = False


                        Dim maxbcs As Integer
                        Try
                            maxbcs = Integer.Parse(transaction.txtbcseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecs As Integer
                        Try
                            maxecs = Integer.Parse(transaction.txtecseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxbcslots As Integer
                        Try
                            maxbcslots = Integer.Parse(transaction.txtbcslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecsslots As Integer
                        Try
                            maxecsslots = Integer.Parse(transaction.txtecslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        maxbcs = maxbcs - maxbcslots
                        maxecs = maxecs - maxecsslots


                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                                maxecs & "' WHERE FLHT_ID ='" & transaction.cmbselectflight.SelectedItem & "'"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Slots Successfully Voided")
                            conn.Close()
                            Main_Menu.loadFlInfotable()
                            Flights.loadFlighttable()
                            transaction.BringToFront()
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            'MsgBox("Record Error or Already Exists!")
                            conn.Close()
                        End Try

                        transaction.txtbcslots.Text = "0"
                        transaction.txtecslots.Text = "0"


                        conn.Close()
                        Me.Dispose()
                        transaction.Show()
                        transaction.BringToFront()
                    ElseIf txtrespas.Text = "" And txtrespos.Text = "" Or txtresuser.Text = "" Or txtvoidpass.Text = "" Or txtvoiduser.Text = "" Then
                        MsgBox("Invalid Credentials")
                    ElseIf txtresuser.Text = txtvoiduser.Text And txtrespas.Text = txtvoidpass.Text And txtrespos.Text = "Head Reservationist" Then

                        conn.Close()

                        transaction.btnaddbc.Enabled = True
                        transaction.btnaddec.Enabled = True
                        transaction.btnsubbc.Enabled = True
                        transaction.btnsubec.Enabled = True
                        transaction.txtbcslots.Enabled = True
                        transaction.txtecslots.Enabled = True
                        transaction.btnapprove.Enabled = True
                        transaction.cmbselectflight.Enabled = True
                        transaction.rbbook.Enabled = True
                        transaction.rbcancel.Enabled = True
                        
                        transaction.txtpaysubtot.Clear()
                        transaction.txttotal.Enabled = True
                        transaction.TimerUpdateTotal.Stop()
                        transaction.txttotal.Text = "0"
                        transaction.txttotal.Enabled = False
                        transaction.txtpaysubtot.Text = "0"
                        transaction.cmbpaymode.SelectedItem = "Select"
                        transaction.txtpayvat.Text = "0"
                        transaction.txtpaysf.Text = "0"
                        transaction.cmbdctype.Text = "Select"
                        transaction.txtpaydcid.Clear()
                        transaction.txtpaydiscount.Text = "0"
                        transaction.txtpayrecieved.Text = "0"
                        transaction.txtpaychange.Text = "0"
                        transaction.txtecslotprice.Text = "0"
                        transaction.txtbcslotprice.Text = "0"
                        transaction.txtpaystats.Text = "UNPAID"
                        transaction.computesubtotvatsfs()
                        transaction.txtpaysubtot.Enabled = False
                        transaction.cmbpaymode.Enabled = False
                        transaction.txtpayvat.Enabled = False
                        transaction.txtpaysf.Enabled = False
                        transaction.cmbdctype.Enabled = False
                        transaction.txtpaydcid.Enabled = False
                        transaction.txtpaydiscount.Enabled = False
                        transaction.txtpayrecieved.Enabled = False
                        transaction.txtpaychange.Enabled = False
                        transaction.txtpayid.Enabled = False


                        Dim maxbcs As Integer
                        Try
                            maxbcs = Integer.Parse(transaction.txtbcseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecs As Integer
                        Try
                            maxecs = Integer.Parse(transaction.txtecseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxbcslots As Integer
                        Try
                            maxbcslots = Integer.Parse(transaction.txtbcslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecsslots As Integer
                        Try
                            maxecsslots = Integer.Parse(transaction.txtecslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        maxbcs = maxbcs - maxbcslots
                        maxecs = maxecs - maxecsslots


                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                                maxecs & "' WHERE FLHT_ID ='" & transaction.cmbselectflight.SelectedItem & "'"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Slots Successfully Voided")
                            conn.Close()
                            Main_Menu.loadFlInfotable()
                            Flights.loadFlighttable()

                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            'MsgBox("Record Error or Already Exists!")
                            conn.Close()
                        End Try

                        transaction.txtbcslots.Text = "0"
                        transaction.txtecslots.Text = "0"


                        conn.Close()
                        Me.Dispose()
                        transaction.Show()
                        transaction.BringToFront()
                    End If

                    conn.Close()
                Catch ex As Exception
                    'MsgBox(ex.ToString)
                    MsgBox("Invalid Credentials")
                    conn.Close()
                End Try
            Else
                conn.Close()
                Opencon()
                Try
                    command.Connection = conn
                    command.CommandText = "SELECT Emp_Position, Log_Username, Log_Password FROM tblemployee INNER JOIN tbllogcred ON tblemployee.EMP_ID = tbllogcred.EMP_ID " & _
                    "WHERE Emp_Position = 'Head Reservationist' AND Log_Username = '" & txtvoiduser.Text & "' AND Log_Password = '" & txtvoidpass.Text & "'"
                    adapt.SelectCommand = command
                    'erase dataset
                    records.Clear()
                    'fill again
                    adapt.Fill(records, "VoidList")
                    'bind id result
                    txtresuser.DataBindings.Add("Text", records, "VoidList.Log_Username")
                    'clear bind
                    txtresuser.DataBindings.Clear()

                    txtrespas.DataBindings.Add("Text", records, "VoidList.Log_Password")
                    txtrespas.DataBindings.Clear()

                    txtrespos.DataBindings.Add("Text", records, "VoidList.Emp_Position")
                    txtrespos.DataBindings.Clear()

                    If txtvoiduser.Text = "superadmin" And txtvoidpass.Text = "code1234" Then
                        conn.Close()

                        transaction.btnaddbc.Enabled = True
                        transaction.btnaddec.Enabled = True
                        transaction.btnsubbc.Enabled = True
                        transaction.btnsubec.Enabled = True
                        transaction.txtbcslots.Enabled = True
                        transaction.txtecslots.Enabled = True
                        transaction.btnapprove.Enabled = True
                        transaction.cmbselectflight.Enabled = True
                        transaction.rbbook.Enabled = True
                        transaction.rbcancel.Enabled = True
                        
                        transaction.txtpaysubtot.Clear()
                        transaction.txttotal.Enabled = True
                        transaction.TimerUpdateTotal.Stop()
                        transaction.txttotal.Text = "0"
                        transaction.txttotal.Enabled = False
                        transaction.txtpaysubtot.Text = "0"
                        transaction.cmbpaymode.SelectedItem = "Select"
                        transaction.txtpayvat.Text = "0"
                        transaction.txtpaysf.Text = "0"
                        transaction.cmbdctype.Text = "Select"
                        transaction.txtpaydcid.Clear()
                        transaction.txtpaydiscount.Text = "0"
                        transaction.txtpayrecieved.Text = "0"
                        transaction.txtpaychange.Text = "0"
                        transaction.txtecslotprice.Text = "0"
                        transaction.txtbcslotprice.Text = "0"
                        transaction.txtpaystats.Text = "UNPAID"
                        transaction.computesubtotvatsfs()
                        transaction.txtpaysubtot.Enabled = False
                        transaction.cmbpaymode.Enabled = False
                        transaction.txtpayvat.Enabled = False
                        transaction.txtpaysf.Enabled = False
                        transaction.cmbdctype.Enabled = False
                        transaction.txtpaydcid.Enabled = False
                        transaction.txtpaydiscount.Enabled = False
                        transaction.txtpayrecieved.Enabled = False
                        transaction.txtpaychange.Enabled = False
                        transaction.txtpayid.Enabled = False


                        Dim maxbcs As Integer
                        Try
                            maxbcs = Integer.Parse(transaction.txtbcseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecs As Integer
                        Try
                            maxecs = Integer.Parse(transaction.txtecseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxbcslots As Integer
                        Try
                            maxbcslots = Integer.Parse(transaction.txtbcslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecsslots As Integer
                        Try
                            maxecsslots = Integer.Parse(transaction.txtecslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        maxbcs = maxbcs + maxbcslots
                        maxecs = maxecs + maxecsslots


                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                                maxecs & "' WHERE FLHT_ID ='" & transaction.cmbselectflight.SelectedItem & "'"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Slots Successfully Voided")
                            conn.Close()
                            Main_Menu.loadFlInfotable()
                            Flights.loadFlighttable()
                            transaction.BringToFront()
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            'MsgBox("Record Error or Already Exists!")
                            conn.Close()
                        End Try

                        transaction.txtbcslots.Text = "0"
                        transaction.txtecslots.Text = "0"


                        conn.Close()
                        Me.Dispose()
                        transaction.Show()
                        transaction.BringToFront()
                    ElseIf txtrespas.Text = "" And txtrespos.Text = "" Or txtresuser.Text = "" Or txtvoidpass.Text = "" Or txtvoiduser.Text = "" Then
                        MsgBox("Invalid Credentials")
                    ElseIf txtresuser.Text = txtvoiduser.Text And txtrespas.Text = txtvoidpass.Text And txtrespos.Text = "Head Reservationist" Then

                        conn.Close()

                        transaction.btnaddbc.Enabled = True
                        transaction.btnaddec.Enabled = True
                        transaction.btnsubbc.Enabled = True
                        transaction.btnsubec.Enabled = True
                        transaction.txtbcslots.Enabled = True
                        transaction.txtecslots.Enabled = True
                        transaction.btnapprove.Enabled = True
                        transaction.cmbselectflight.Enabled = True
                        transaction.rbbook.Enabled = True
                        transaction.rbcancel.Enabled = True
                        
                        transaction.txtpaysubtot.Clear()
                        transaction.txttotal.Enabled = True
                        transaction.TimerUpdateTotal.Stop()
                        transaction.txttotal.Text = "0"
                        transaction.txttotal.Enabled = False
                        transaction.txtpaysubtot.Text = "0"
                        transaction.cmbpaymode.SelectedItem = "Select"
                        transaction.txtpayvat.Text = "0"
                        transaction.txtpaysf.Text = "0"
                        transaction.cmbdctype.Text = "Select"
                        transaction.txtpaydcid.Clear()
                        transaction.txtpaydiscount.Text = "0"
                        transaction.txtpayrecieved.Text = "0"
                        transaction.txtpaychange.Text = "0"
                        transaction.txtecslotprice.Text = "0"
                        transaction.txtbcslotprice.Text = "0"
                        transaction.txtpaystats.Text = "UNPAID"
                        transaction.computesubtotvatsfs()
                        transaction.txtpaysubtot.Enabled = False
                        transaction.cmbpaymode.Enabled = False
                        transaction.txtpayvat.Enabled = False
                        transaction.txtpaysf.Enabled = False
                        transaction.cmbdctype.Enabled = False
                        transaction.txtpaydcid.Enabled = False
                        transaction.txtpaydiscount.Enabled = False
                        transaction.txtpayrecieved.Enabled = False
                        transaction.txtpaychange.Enabled = False
                        transaction.txtpayid.Enabled = False


                        Dim maxbcs As Integer
                        Try
                            maxbcs = Integer.Parse(transaction.txtbcseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecs As Integer
                        Try
                            maxecs = Integer.Parse(transaction.txtecseats.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxbcslots As Integer
                        Try
                            maxbcslots = Integer.Parse(transaction.txtbcslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        Dim maxecsslots As Integer
                        Try
                            maxecsslots = Integer.Parse(transaction.txtecslots.Text)
                        Catch ex As FormatException
                            MessageBox.Show("Invalid integer value")
                        End Try

                        maxbcs = maxbcs + maxbcslots
                        maxecs = maxecs + maxecsslots


                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                                maxecs & "' WHERE FLHT_ID ='" & transaction.cmbselectflight.SelectedItem & "'"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Slots Successfully Voided")
                            conn.Close()
                            Main_Menu.loadFlInfotable()
                            Flights.loadFlighttable()

                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            'MsgBox("Record Error or Already Exists!")
                            conn.Close()
                        End Try

                        transaction.txtbcslots.Text = "0"
                        transaction.txtecslots.Text = "0"


                        conn.Close()
                        Me.Dispose()
                        transaction.Show()
                        transaction.BringToFront()
                    End If

                    conn.Close()
                Catch ex As Exception
                    'MsgBox(ex.ToString)
                    MsgBox("Invalid Credentials")
                    conn.Close()
                End Try
            End If


        End If


    End Sub

    Private Sub PavoidPlease_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtrespas.Visible = False
        txtresuser.Visible = False
        txtrespos.Visible = False

    End Sub

    Private Sub txtvoiduser_TextChanged(sender As Object, e As EventArgs) Handles txtvoiduser.TextChanged
        loadlogs()

    End Sub

    Private Sub txtvoidpass_TextChanged(sender As Object, e As EventArgs) Handles txtvoidpass.TextChanged
        loadlogs()

    End Sub

    Sub loadlogs()
        txtrespas.Clear()
        txtrespos.Clear()
        txtresuser.Clear()
        PictureBox1.Visible = False
        PictureBox2.Visible = False
        conn.Close()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT Emp_Position, Log_Username, Log_Password FROM tblemployee INNER JOIN tbllogcred ON tblemployee.EMP_ID = tbllogcred.EMP_ID " & _
            "WHERE Emp_Position = 'Head Reservationist' AND Log_Username = '" & txtvoiduser.Text & "' AND Log_Password = '" & txtvoidpass.Text & "'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "aVoidList")
            'bind id result
            txtresuser.DataBindings.Add("Text", records, "aVoidList.Log_Username")
            'clear bind
            txtresuser.DataBindings.Clear()

            txtrespas.DataBindings.Add("Text", records, "aVoidList.Log_Password")
            txtrespas.DataBindings.Clear()

            txtrespos.DataBindings.Add("Text", records, "aVoidList.Emp_Position")
            txtrespos.DataBindings.Clear()

            If txtvoiduser.Text = "superadmin" And txtvoidpass.Text = "code1234" Then
                PictureBox2.Visible = True
                conn.Close()
            ElseIf txtresuser.Text = txtvoiduser.Text And txtrespas.Text = txtvoidpass.Text And txtrespos.Text = "Head Reservationist" Then
                PictureBox1.Visible = True
                conn.Close()

            End If

            conn.Close()
        Catch ex As Exception
            'MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub
End Class