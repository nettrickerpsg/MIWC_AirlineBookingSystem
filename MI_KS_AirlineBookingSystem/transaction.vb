Public Class transaction

    Dim purpose As String


    Private Sub transaction_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        autotrnID()
        autopayID()
        loadtrntable()
        txtlname.Visible = False
        txtfname.Visible = False
        txtmname.Visible = False
        txtext.Visible = False
        cmbselectflight.DropDownStyle = ComboBoxStyle.DropDownList
        cmbpaymode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbdctype.DropDownStyle = ComboBoxStyle.DropDownList
        txtempid.Text = Main_Menu.txtempid.Text
        lbltranspos.Text = Main_Menu.txtpos.Text
        'column size
        dgvpay.ColumnHeadersHeight = 30
        For Each column As DataGridViewColumn In dgvpay.Columns
            column.Width = 150
        Next

        reloadavailableflights()

    End Sub

    

    Sub reloadall()
        btnaddbc.Enabled = True
        btnaddec.Enabled = True
        btnsubbc.Enabled = True
        btnsubec.Enabled = True
        txtbcslots.Enabled = True
        txtecslots.Enabled = True
        btnapprove.Enabled = True
        cmbselectflight.Enabled = True
        rbbook.Enabled = True
        rbcancel.Enabled = True
        rbbook.Checked = False
        rbcancel.Checked = False
        txtpaysubtot.Clear()
        txttotal.Enabled = True
        TimerUpdateTotal.Stop()
        txttotal.Text = "0"
        txttotal.Enabled = False
        txtpaysubtot.Text = "0"
        cmbpaymode.SelectedItem = "Select"
        txtpayvat.Text = "0"
        txtpaysf.Text = "0"
        cmbdctype.Text = "Select"
        txtpaydcid.Clear()
        txtpaydiscount.Text = "0"
        txtpayrecieved.Text = "0"
        txtpaychange.Text = "0"
        cmbselectflight.SelectedItem = "Select"
        txtbcslots.Text = "0"
        txtecslots.Text = "0"
        txtecslotprice.Text = "0"
        txtbcslotprice.Text = "0"
        txtpaystats.Text = "UNPAID"
        computesubtotvatsfs()
        txtpaysubtot.Enabled = False
        cmbpaymode.Enabled = False
        txtpayvat.Enabled = False
        txtpaysf.Enabled = False
        cmbdctype.Enabled = False
        txtpaydcid.Enabled = False
        txtpaydiscount.Enabled = False
        txtpayrecieved.Enabled = False
        txtpaychange.Enabled = False
        txtpayid.Enabled = False
        txtcusid.Enabled = True
        reload()

    End Sub

    Sub reload()
        txttrnid.Clear()
        autotrnID()
        autopayID()
        txtcusid.Text = "CUS000000"
        txtnameres.Clear()
        txtphoneres.Clear()
        txtlname.Clear()
        txtfname.Clear()
        txtmname.Clear()
        txtext.Clear()
        reloadflight()
    End Sub




    Public Sub autotrnID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(TRN_ID) FROM tbltransaction"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "trnList")

            Dim maxEmpId As Long = 0
            If records.Tables("trnList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("trnList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("trnList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txttrnid.Text = "TRN000001"
            Else
                txttrnid.Text = "TRN" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Public Sub autopayID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(PAY_ID) FROM tblpayment"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "payList")

            Dim maxEmpId As Long = 0
            If records.Tables("payList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("payList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("payList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtpayid.Text = "PAY000001"
            Else
                txtpayid.Text = "PAY" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub


    Sub loadtrntable()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT * FROM tbltransaction"
            adapt.SelectCommand = command
            tbltrn.Clear()
            adapt.Fill(tbltrn)
            dgvpay.DataSource = tbltrn
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub txtcusid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcusid.KeyPress
        If rbbook.Checked = False And rbcancel.Checked = False Then
            MsgBox("Select Purpose")

        Else
            updatedcusinfo()
        End If

    End Sub

    Private Sub txtcusid_TextChanged(sender As Object, e As EventArgs) Handles txtcusid.TextChanged
        
        updatedcusinfo()
    End Sub

    Sub updatedcusinfo()

        txtnameres.Clear()
        txtphoneres.Clear()
        txtlname.Clear()
        txtfname.Clear()
        txtmname.Clear()
        txtext.Clear()
        conn.Close()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tblcustomer WHERE CUS_ID='" & txtcusid.Text & "'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "CUSINFOList")


            'bind id result
            txtfname.DataBindings.Add("Text", records, "CUSINFOList.Cus_FName")
            'clear bind
            txtfname.DataBindings.Clear()

            'bind id result
            txtmname.DataBindings.Add("Text", records, "CUSINFOList.Cus_MName")
            'clear bind
            txtmname.DataBindings.Clear()

            'bind id result
            txtlname.DataBindings.Add("Text", records, "CUSINFOList.Cus_LName")
            'clear bind
            txtlname.DataBindings.Clear()

            'bind id result
            txtext.DataBindings.Add("Text", records, "CUSINFOList.Cus_ExtName")
            'clear bind
            txtext.DataBindings.Clear()

            'bind id result
            txtphoneres.DataBindings.Add("Text", records, "CUSINFOList.Cus_Phone")
            'clear bind
            txtphoneres.DataBindings.Clear()

            txtnameres.Text = txtfname.Text + " " + txtmname.Text + " " + txtlname.Text + " " + txtext.Text


            conn.Close()
        Catch ex As Exception
            'MsgBox(ex.ToString)
            MsgBox("Error Input")
            txtcusid.Clear()
            txtnameres.Clear()
            txtphoneres.Clear()
            txtlname.Clear()
            txtfname.Clear()
            txtmname.Clear()
            txtext.Clear()
            conn.Close()
        End Try
    End Sub

    Private Sub cmbselectflight_Click(sender As Object, e As EventArgs) Handles cmbselectflight.Click
        reloadavailableflights()
    End Sub

    Private Sub cmbselectflight_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbselectflight.SelectedValueChanged
        If rbbook.Checked = False And rbcancel.Checked = False Then
            MsgBox("Select Purpose")
        

        ElseIf cmbselectflight.SelectedItem = "Select" Then
            TimerLiveFlightUpdates.Stop()
            reloadflight()
            txtecslots.Text = "0"
            txtbcslots.Text = "0"
            txtecslotprice.Text = "0"
            txtbcslotprice.Text = "0"
        Else
            TimerLiveFlightUpdates.Start()
        End If


    End Sub

    Sub reloadflight()
        txtplaneid.Clear()
        txtorig.Clear()
        txtdes.Clear()
        txtdepdate.Clear()
        txtdeptime.Clear()
        txtarrdate.Clear()
        txtarrtime.Clear()
        txtbcseats.Text = "0"
        txtecseats.Text = "0"
        txtbcprice.Text = "0"
        txtecprice.Text = "0"
        
        txtflightstats.Clear()
    End Sub

    Private Sub TimerLiveFlightUpdates_Tick(sender As Object, e As EventArgs) Handles TimerLiveFlightUpdates.Tick
        conn.Close()
        reloadflight()
        records.Clear()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tblflight INNER JOIN tblsources ON tblflight.SOR_ID = tblsources.SOR_ID " & _
            "INNER JOIN tbldestination ON tblflight.DES_ID = tbldestination.DES_ID WHERE FLHT_ID = '" & cmbselectflight.SelectedItem & "'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "transflightList")


            'bind id result
            txtplaneid.DataBindings.Add("Text", records, "transflightList.PLN_ID")
            'clear bind
            txtplaneid.DataBindings.Clear()

            txtorig.DataBindings.Add("Text", records, "transflightList.Sor_Name")
            txtorig.DataBindings.Clear()

            txtdes.DataBindings.Add("Text", records, "transflightList.Des_Name")
            txtdes.DataBindings.Clear()

            txtdepdate.DataBindings.Add("Text", records, "transflightList.Flht_Departure_Date")
            txtdepdate.DataBindings.Clear()

            txtdeptime.DataBindings.Add("Text", records, "transflightList.Flht_Departure_Time")
            txtdeptime.DataBindings.Clear()

            txtarrdate.DataBindings.Add("Text", records, "transflightList.Flht_Arrival_Date")
            txtarrdate.DataBindings.Clear()

            txtarrtime.DataBindings.Add("Text", records, "transflightList.Flht_Arrival_Time")
            txtarrtime.DataBindings.Clear()

            txtbcseats.DataBindings.Add("Text", records, "transflightList.Flht_Business_Class_Avlbl_Seats")
            txtbcseats.DataBindings.Clear()

            txtecseats.DataBindings.Add("Text", records, "transflightList.Flht_Economy_Class_Avlbl_Seats")
            txtecseats.DataBindings.Clear()

            txtbcprice.DataBindings.Add("Text", records, "transflightList.Flht_Business_Class_Price")
            txtbcprice.DataBindings.Clear()

            txtecprice.DataBindings.Add("Text", records, "transflightList.Flht_Economy_Class_Price")
            txtecprice.DataBindings.Clear()

            txtflightstats.DataBindings.Add("Text", records, "transflightList.Flht_Status")
            txtflightstats.DataBindings.Clear()

          
            conn.Close()
        Catch ex As Exception
            'MsgBox(ex.ToString)
            MsgBox("Flight Record Not Found")
            conn.Close()
        End Try
    End Sub

    Sub reloadavailableflights()
        Try
            cmbselectflight.Items.Clear()
            cmbselectflight.Items.Add("Select")
            cmbselectflight.SelectedItem = "Select"
            command.Connection = conn
            command.CommandText = "SELECT * FROM tblflight WHERE Flht_Status ='SCHEDULED' OR 'DELAYED'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "flightupsdatesList")


            For Each row As DataRow In records.Tables("flightupsdatesList").Rows
                cmbselectflight.Items.Add(row("FLHT_ID"))
            Next

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Dim bcslots As Integer

    Private Sub txtbcslots_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtbcslots.KeyPress
        If rbcancel.Checked = True Then
            If cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight First")
                e.Handled = True
            Else
                Dim maxbcs As Integer

                Try
                    maxbcs = Integer.Parse(txtbcseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
                    e.Handled = True
                    txtbcslots.Clear()
                    maxbcs = 0
                    MsgBox("Error: Digit Inputs Only!")

                End If
                
            End If
        Else
            If cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight First")
                e.Handled = True
            Else
                Dim maxbcs As Integer

                Try
                    maxbcs = Integer.Parse(txtbcseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
                    e.Handled = True
                    txtbcslots.Clear()
                    maxbcs = 0
                    MsgBox("Error: Digit Inputs Only!")

                End If
                If Val(txtbcslots.Text & e.KeyChar) > maxbcs Then
                    e.Handled = True
                    txtbcslots.Clear()
                    maxbcs = 0
                    MsgBox("Flight Max BC Seats Exceeds")

                End If
            End If
        End If

        
    End Sub



    Dim bcprice As Double
    Private Sub txtbcslots_TextChanged(sender As Object, e As EventArgs) Handles txtbcslots.TextChanged
        If rbcancel.Checked = True Then
            bcprice = 0
            txtbcslotprice.Text = 0

            If txtbcslots.Text = "" Then
                txtbcslots.Text = 0
                bcprice = 0
                txtbcslotprice.Text = 0
            ElseIf txtbcslots.Text = "0" Then
                txtbcslots.Text = 0
                bcprice = 0
                txtbcslotprice.Text = 0
            Else
                bcslots = 0
                bcslots = Integer.Parse(txtbcslots.Text)

                Dim maxbcs As Integer

                Try
                    maxbcs = Integer.Parse(txtbcseats.Text)
                Catch ex As FormatException
                    'MessageBox.Show("Invalid integer value")
                End Try



                Dim bcunitprice As Double

                Try
                    bcunitprice = Double.Parse(txtbcprice.Text)
                    bcprice = bcunitprice * bcslots

                    txtbcslotprice.Text = bcprice
                Catch ex As FormatException
                    'MessageBox.Show("Invalid integer value")

                End Try
            End If
        Else
            bcprice = 0
            txtbcslotprice.Text = 0

            If txtbcslots.Text = "" Then
                txtbcslots.Text = 0
                bcprice = 0
                txtbcslotprice.Text = 0
            ElseIf txtbcslots.Text = "0" Then
                txtbcslots.Text = 0
                bcprice = 0
                txtbcslotprice.Text = 0
            Else
                bcslots = 0
                bcslots = Integer.Parse(txtbcslots.Text)

                Dim maxbcs As Integer

                Try
                    maxbcs = Integer.Parse(txtbcseats.Text)
                Catch ex As FormatException
                    'MessageBox.Show("Invalid integer value")
                End Try

                If Val(txtbcslots.Text) > maxbcs Then
                    txtbcslots.Text = "0"
                    maxbcs = 0
                    MsgBox("Flight Max BC Seats Exceeds")

                End If

                Dim bcunitprice As Double

                Try
                    bcunitprice = Double.Parse(txtbcprice.Text)
                    bcprice = bcunitprice * bcslots

                    txtbcslotprice.Text = bcprice
                Catch ex As FormatException
                    'MessageBox.Show("Invalid integer value")

                End Try
            End If
        End If
        



    End Sub
    Dim ecslots As Integer

    Private Sub txtecslots_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtecslots.KeyPress
        If rbcancel.Checked = True Then
            If cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight First")
                e.Handled = True
            Else
                Dim maxecs As Integer

                Try
                    maxecs = Integer.Parse(txtecseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
                    e.Handled = True
                    txtecslots.Clear()
                    maxecs = 0
                    MsgBox("Error: Digit Inputs Only!")

                End If
                

            End If
        Else
            If cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight First")
                e.Handled = True
            Else
                Dim maxecs As Integer

                Try
                    maxecs = Integer.Parse(txtecseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
                    e.Handled = True
                    txtecslots.Clear()
                    maxecs = 0
                    MsgBox("Error: Digit Inputs Only!")

                End If
                If Val(txtecslots.Text & e.KeyChar) > maxecs Then
                    e.Handled = True
                    txtecslots.Clear()
                    maxecs = 0
                    MsgBox("Flight Max EC Seats Exceeds")

                End If

            End If
        End If

        
    End Sub

    Dim ecprice As Double
    Private Sub txtecslots_TextChanged(sender As Object, e As EventArgs) Handles txtecslots.TextChanged
        If rbcancel.Checked = True Then
            txtecslotprice.Text = 0
            ecprice = 0
            If txtecslots.Text = "" Then
                txtecslots.Text = 0
                txtecslotprice.Text = 0
                ecprice = 0
            ElseIf txtecslots.Text = "0" Then
                txtecslots.Text = 0
                txtecslotprice.Text = 0
                ecprice = 0

            Else
                ecslots = 0
                ecslots = Integer.Parse(txtecslots.Text)

                Dim maxecs As Integer

                Try
                    maxecs = Integer.Parse(txtecseats.Text)
                Catch ex As FormatException
                    ' MessageBox.Show("Invalid integer value")
                End Try

                

                Dim ecunitprice As Double

                Try
                    ecunitprice = Double.Parse(txtecprice.Text)
                    ecprice = ecunitprice * ecslots

                    txtecslotprice.Text = ecprice
                Catch ex As FormatException
                    'MessageBox.Show("Invalid integer value")

                End Try
            End If
        Else
            txtecslotprice.Text = 0
            ecprice = 0
            If txtecslots.Text = "" Then
                txtecslots.Text = 0
                txtecslotprice.Text = 0
                ecprice = 0
            ElseIf txtecslots.Text = "0" Then
                txtecslots.Text = 0
                txtecslotprice.Text = 0
                ecprice = 0

            Else
                ecslots = 0
                ecslots = Integer.Parse(txtecslots.Text)

                Dim maxecs As Integer

                Try
                    maxecs = Integer.Parse(txtecseats.Text)
                Catch ex As FormatException
                    ' MessageBox.Show("Invalid integer value")
                End Try

                If Val(txtecslots.Text) > maxecs Then

                    txtecslots.Text = 0
                    maxecs = 0
                    MsgBox("Flight Max EC Seats Exceeds")
                End If

                Dim ecunitprice As Double

                Try
                    ecunitprice = Double.Parse(txtecprice.Text)
                    ecprice = ecunitprice * ecslots

                    txtecslotprice.Text = ecprice
                Catch ex As FormatException
                    'MessageBox.Show("Invalid integer value")

                End Try
            End If
        End If
        




    End Sub

    Private Sub btnaddbc_Click(sender As Object, e As EventArgs) Handles btnaddbc.Click
        If rbcancel.Checked = True Then
            Dim addbc As Integer

            If cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight First")

            Else

                Dim maxbcs As Integer

                Try
                    maxbcs = Integer.Parse(txtbcseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                


                    Try
                        addbc = Integer.Parse(txtbcslots.Text)
                    Catch ex As FormatException
                        MessageBox.Show("Invalid integer value")
                    End Try

                    addbc = addbc + 1

                    txtbcslots.Text = addbc


            End If
        Else
            Dim addbc As Integer

            If cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight First")

            Else

                Dim maxbcs As Integer

                Try
                    maxbcs = Integer.Parse(txtbcseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                If Val(txtbcslots.Text) >= maxbcs Then

                    txtbcslots.Text = 0
                    maxbcs = 0
                    addbc = 0
                    MsgBox("Flight Max BC Seats Exceeds")

                Else


                    Try
                        addbc = Integer.Parse(txtbcslots.Text)
                    Catch ex As FormatException
                        MessageBox.Show("Invalid integer value")
                    End Try

                    addbc = addbc + 1

                    txtbcslots.Text = addbc
                End If

            End If
        End If
       

    End Sub

    Private Sub btnaddec_Click(sender As Object, e As EventArgs) Handles btnaddec.Click
        If rbcancel.Checked = True Then
            Dim addec As Integer

            If cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight First")

            Else

                Dim maxecs As Integer

                Try
                    maxecs = Integer.Parse(txtecseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                


                    Try
                        addec = Integer.Parse(txtecslots.Text)
                    Catch ex As FormatException
                        MessageBox.Show("Invalid integer value")
                    End Try

                    addec = addec + 1

                    txtecslots.Text = addec

            End If
        Else
            Dim addec As Integer

            If cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight First")

            Else

                Dim maxecs As Integer

                Try
                    maxecs = Integer.Parse(txtecseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                If Val(txtecslots.Text) >= maxecs Then

                    txtecslots.Text = 0
                    maxecs = 0
                    addec = 0
                    MsgBox("Flight Max EC Seats Exceeds")

                Else


                    Try
                        addec = Integer.Parse(txtecslots.Text)
                    Catch ex As FormatException
                        MessageBox.Show("Invalid integer value")
                    End Try

                    addec = addec + 1

                    txtecslots.Text = addec

                End If
            End If
        End If
       
    End Sub

    Private Sub btnsubbc_Click(sender As Object, e As EventArgs) Handles btnsubbc.Click
        If cmbselectflight.SelectedItem = "Select" Then
            MsgBox("Select Flight First")

        Else

            Dim maxecs As Integer
            Dim subbc As Integer

            

            If txtbcslots.Text = "0" Then

                txtbcslots.Text = 0
                maxecs = 0
                subbc = 0
                MsgBox("Min BC Seats Exceeds")
            Else


                Try
                    subbc = Integer.Parse(txtbcslots.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                subbc = subbc - 1

                txtbcslots.Text = subbc
            End If

        End If
    End Sub

    Private Sub btnsubec_Click(sender As Object, e As EventArgs) Handles btnsubec.Click
        If cmbselectflight.SelectedItem = "Select" Then
            MsgBox("Select Flight First")

        Else

            Dim maxecs As Integer
            Dim subec As Integer
        

            If txtecslots.Text = "0" Then

                txtecslots.Text = 0
                maxecs = 0
                subec = 0
                MsgBox("Min EC Seats Exceeds")

            Else
                Try
                    subec = Integer.Parse(txtecslots.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                subec = subec - 1

                txtecslots.Text = subec

            End If
        End If
    End Sub



    Private Sub btnapprove_Click(sender As Object, e As EventArgs) Handles btnapprove.Click
        If rbcancel.Checked = True Then
            If rbbook.Checked = False And rbcancel.Checked = False Then
                MsgBox("Select Purpose")
            ElseIf cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight")
            ElseIf txtbcslots.Text = "0" And txtecslots.Text = "0" Then
                MsgBox("Select Seats")
            ElseIf txtbcslots.Text <> "0" Or txtecslots.Text <> "0" Then
                btnaddbc.Enabled = False
                btnaddec.Enabled = False
                btnsubbc.Enabled = False
                btnsubec.Enabled = False
                txtbcslots.Enabled = False
                txtecslots.Enabled = False
                btnapprove.Enabled = False
                txttotal.Enabled = True
                TimerUpdateTotal.Start()
                cmbselectflight.Enabled = False
                If rbcancel.Checked = True Then
                    txtpaysubtot.Enabled = True
                    cmbpaymode.Enabled = True
                    txtpayvat.Enabled = True
                    txtpaysf.Enabled = True
                    txtpayrecieved.Enabled = True
                    txtpaychange.Enabled = True
                    txtpayid.Enabled = True
                Else
                    txtpaysubtot.Enabled = True
                    cmbpaymode.Enabled = True
                    txtpayvat.Enabled = True
                    txtpaysf.Enabled = True
                    cmbdctype.Enabled = True
                    txtpaydcid.Enabled = True
                    txtpaydiscount.Enabled = True
                    txtpayrecieved.Enabled = True
                    txtpaychange.Enabled = True
                    txtpayid.Enabled = True
                End If

                rbbook.Enabled = False
                rbcancel.Enabled = False


                Dim maxbcs As Integer
                Try
                    maxbcs = Integer.Parse(txtbcseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                Dim maxecs As Integer

                Try
                    maxecs = Integer.Parse(txtecseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                maxbcs = maxbcs + bcslots
                maxecs = maxecs + ecslots

                computesubtotvatsfs()

                'Open Connection
                Opencon()
                Try
                    command.Connection = conn
                    'command/query
                    command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                        maxecs & "' WHERE FLHT_ID ='" & cmbselectflight.SelectedItem & "'"
                    'execute query and non query
                    command.ExecuteNonQuery()
                    MsgBox("Slots Successfully Approved")
                    conn.Close()
                    Main_Menu.loadFlInfotable()
                    Flights.loadFlighttable()



                Catch ex As Exception
                    MsgBox(ex.ToString)
                    'MsgBox("Record Error or Already Exists!")
                    conn.Close()
                End Try
            Else
                MsgBox("System Error")
            End If

        Else
            If rbbook.Checked = False And rbcancel.Checked = False Then
                MsgBox("Select Purpose")
            ElseIf cmbselectflight.SelectedItem = "Select" Then
                MsgBox("Select Flight")
            ElseIf txtbcslots.Text = "0" And txtecslots.Text = "0" Then
                MsgBox("Select Seats")
            ElseIf txtbcslots.Text <> "0" Or txtecslots.Text <> "0" Then
                btnaddbc.Enabled = False
                btnaddec.Enabled = False
                btnsubbc.Enabled = False
                btnsubec.Enabled = False
                txtbcslots.Enabled = False
                txtecslots.Enabled = False
                btnapprove.Enabled = False
                txttotal.Enabled = True
                TimerUpdateTotal.Start()
                cmbselectflight.Enabled = False
                If rbcancel.Checked = True Then
                    txtpaysubtot.Enabled = True
                    cmbpaymode.Enabled = True
                    txtpayvat.Enabled = True
                    txtpaysf.Enabled = True
                    txtpayrecieved.Enabled = True
                    txtpaychange.Enabled = True
                    txtpayid.Enabled = True
                Else
                    txtpaysubtot.Enabled = True
                    cmbpaymode.Enabled = True
                    txtpayvat.Enabled = True
                    txtpaysf.Enabled = True
                    cmbdctype.Enabled = True
                    txtpaydcid.Enabled = True
                    txtpaydiscount.Enabled = True
                    txtpayrecieved.Enabled = True
                    txtpaychange.Enabled = True
                    txtpayid.Enabled = True
                End If

                rbbook.Enabled = False
                rbcancel.Enabled = False


                Dim maxbcs As Integer
                Try
                    maxbcs = Integer.Parse(txtbcseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                Dim maxecs As Integer

                Try
                    maxecs = Integer.Parse(txtecseats.Text)
                Catch ex As FormatException
                    MessageBox.Show("Invalid integer value")
                End Try

                maxbcs = maxbcs - bcslots
                maxecs = maxecs - ecslots

                computesubtotvatsfs()

                'Open Connection
                Opencon()
                Try
                    command.Connection = conn
                    'command/query
                    command.CommandText = "UPDATE tblflight SET Flht_Business_Class_Avlbl_Seats = '" & maxbcs & "', Flht_Economy_Class_Avlbl_Seats = '" &
                        maxecs & "' WHERE FLHT_ID ='" & cmbselectflight.SelectedItem & "'"
                    'execute query and non query
                    command.ExecuteNonQuery()
                    MsgBox("Slots Successfully Approved")
                    conn.Close()
                    Main_Menu.loadFlInfotable()
                    Flights.loadFlighttable()



                Catch ex As Exception
                    MsgBox(ex.ToString)
                    'MsgBox("Record Error or Already Exists!")
                    conn.Close()
                End Try
            Else
                MsgBox("System Error")
            End If

        End If



        

    End Sub
    Dim subtotal As Double
    Dim vat As Double
    Dim sf As Double
    Sub computesubtotvatsfs()
        Dim bcprice As Double
        Dim ecprice As Double
        Dim subtotal As Double
        If rbcancel.Checked = True Then
            Try
                bcprice = Double.Parse(txtbcslotprice.Text)
            Catch ex As FormatException
                MessageBox.Show("Invalid integer value")
            End Try

            Try
                ecprice = Double.Parse(txtecslotprice.Text)
            Catch ex As FormatException
                MessageBox.Show("Invalid integer value")
            End Try

            subtotal = bcprice + ecprice
            txtpaysubtot.Text = "-" + (subtotal.ToString)

            vat = subtotal * 0.03
            sf = subtotal * 0.02

            txtpayvat.Text = vat
            txtpaysf.Text = sf
        Else
            Try
                bcprice = Double.Parse(txtbcslotprice.Text)
            Catch ex As FormatException
                MessageBox.Show("Invalid integer value")
            End Try

            Try
                ecprice = Double.Parse(txtecslotprice.Text)
            Catch ex As FormatException
                MessageBox.Show("Invalid integer value")
            End Try

            subtotal = bcprice + ecprice
            txtpaysubtot.Text = subtotal

            vat = subtotal * 0.03
            sf = subtotal * 0.02

            txtpayvat.Text = vat
            txtpaysf.Text = sf
        End If


        



    End Sub

    Private Sub btnvoid_Click(sender As Object, e As EventArgs) Handles btnvoid.Click
        If btnapprove.Enabled = True Then
            MsgBox("Slots Not Yet Approved: No Slots To Void")
        Else
            PavoidPlease.Show()
        End If


    End Sub

    Private Sub rbbook_CheckedChanged(sender As Object, e As EventArgs) Handles rbbook.CheckedChanged
        If rbbook.Checked = True Then
            btnaddbc.Enabled = True
            btnaddec.Enabled = True
            btnsubbc.Enabled = True
            btnsubec.Enabled = True
            txtbcslots.Enabled = True
            txtecslots.Enabled = True
            btnapprove.Enabled = True
            cmbselectflight.Enabled = True
            rbbook.Enabled = True
            rbcancel.Enabled = True
            rbcancel.Checked = False
            txtpaysubtot.Clear()
            txttotal.Enabled = True
            TimerUpdateTotal.Stop()
            txttotal.Text = "0"
            txttotal.Enabled = False
            txtpaysubtot.Text = "0"
            cmbpaymode.SelectedItem = "Select"
            txtpayvat.Text = "0"
            txtpaysf.Text = "0"
            cmbdctype.Text = "Select"
            txtpaydcid.Clear()
            txtpaydiscount.Text = "0"
            txtpayrecieved.Text = "0"
            txtpaychange.Text = "0"
            cmbselectflight.SelectedItem = "Select"
            txtbcslots.Text = "0"
            txtecslots.Text = "0"
            txtecslotprice.Text = "0"
            txtbcslotprice.Text = "0"
            txtpaystats.Text = "UNPAID"
            computesubtotvatsfs()
            txtpaysubtot.Enabled = False
            cmbpaymode.Enabled = False
            txtpayvat.Enabled = False
            txtpaysf.Enabled = False
            cmbdctype.Enabled = False
            txtpaydcid.Enabled = False
            txtpaydiscount.Enabled = False
            txtpayrecieved.Enabled = False
            txtpaychange.Enabled = False
            txtpayid.Enabled = False
            txtcusid.Enabled = True
            reload()
            purpose = "Buy Ticket"

        End If
    End Sub

    Private Sub rbcancel_CheckedChanged(sender As Object, e As EventArgs) Handles rbcancel.CheckedChanged
        If rbcancel.Checked = True Then
            btnaddbc.Enabled = True
            btnaddec.Enabled = True
            btnsubbc.Enabled = True
            btnsubec.Enabled = True
            txtbcslots.Enabled = True
            txtecslots.Enabled = True
            btnapprove.Enabled = True
            cmbselectflight.Enabled = True
            rbbook.Enabled = True
            rbcancel.Enabled = True
            rbbook.Checked = False

            txtpaysubtot.Clear()
            txttotal.Enabled = True
            TimerUpdateTotal.Stop()
            txttotal.Text = "0"
            txttotal.Enabled = False
            txtpaysubtot.Text = "0"
            cmbpaymode.SelectedItem = "Select"
            txtpayvat.Text = "0"
            txtpaysf.Text = "0"
            cmbdctype.Text = "Select"
            txtpaydcid.Clear()
            txtpaydiscount.Text = "0"
            txtpayrecieved.Text = "0"
            txtpaychange.Text = "0"
            cmbselectflight.SelectedItem = "Select"
            txtbcslots.Text = "0"
            txtecslots.Text = "0"
            txtecslotprice.Text = "0"
            txtbcslotprice.Text = "0"
            txtpaystats.Text = "UNPAID"
            computesubtotvatsfs()
            txtpaysubtot.Enabled = False
            cmbpaymode.Enabled = False
            txtpayvat.Enabled = False
            txtpaysf.Enabled = False
            cmbdctype.Enabled = False
            txtpaydcid.Enabled = False
            txtpaydiscount.Enabled = False
            txtpayrecieved.Enabled = False
            txtpaychange.Enabled = False
            txtpayid.Enabled = False
            txtcusid.Enabled = True
            reload()
            purpose = "Cancel Ticket"

        Else

        End If
    End Sub


    Private Sub txtpaystats_TextChanged(sender As Object, e As EventArgs) Handles txtpaystats.TextChanged
        If txtpaystats.Text = "UNPAID" Then
            btnvoid.Enabled = True
            btnreciept.Enabled = False
            btntkt.Enabled = False
        ElseIf txtpaystats.Text = "PAID(Ticket For Print)" Then
            btnvoid.Enabled = False
            btnreciept.Enabled = True
            btntkt.Enabled = True
        ElseIf txtpaystats.Text = "PAID(Ticket For Cancellation)" Then
            btnvoid.Enabled = False
            btnreciept.Enabled = True
            btntkt.Enabled = True
        End If
    End Sub
    Dim dc As Double = 0

    Private Sub cmbdctype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbdctype.SelectedIndexChanged
        dc = 0
        Dim dcsub As Double
        Try
            dcsub = Double.Parse(txtpaysubtot.Text)
        Catch ex As FormatException
            'MessageBox.Show("Invalid integer value")
        End Try

        If cmbdctype.SelectedItem = "Select" Then
            dc = 0
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "EARLY BIRD" Then
            dc = dcsub * 0.15
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "STUDENT" Then
            dc = dcsub * 0.05
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "SENIOR CITIZEN" Then
            dc = dcsub * 0.07
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "MILITARY" Then
            dc = dcsub * 0.1
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "LOYALTY" Then
            dc = dcsub * 0.03
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "LAST-MINUTE" Then
            dc = dcsub * 0.12
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "VOUCHER 100" Then
            dc = 100
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "VOUCHER 500" Then
            dc = 500
            txtpaydiscount.Text = dc
        ElseIf cmbdctype.SelectedItem = "VOUCHER 1000" Then
            dc = 1000
            txtpaydiscount.Text = dc

        End If

    End Sub
    Dim payrec As Double

    Private Sub txtpayrecieved_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtpayrecieved.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
            txtpayrecieved.Text = "0"
            MsgBox("Error: Digit Inputs Only!")

        End If
    End Sub
    Private Sub txtpayrecieved_TextChanged(sender As Object, e As EventArgs) Handles txtpayrecieved.TextChanged
        TimerUpdateTotal.Start()
       


    End Sub
    Dim total As Double
    Private Sub TimerUpdateTotal_Tick(sender As Object, e As EventArgs) Handles TimerUpdateTotal.Tick
        If rbcancel.Checked = True Then
            Dim totsub As Double
            Try
                totsub = Double.Parse(txtpaysubtot.Text)
            Catch ex As FormatException
                MessageBox.Show("Invalid integer value")
            End Try


            total = vat + sf
            txttotal.Text = total


            payrec = 0
            Dim pay As Double
            Try
                pay = Double.Parse(txtpayrecieved.Text)
            Catch ex As FormatException

            End Try
            payrec = pay

            Dim tott As Double
            Try
                tott = Double.Parse(txttotal.Text)
            Catch ex As FormatException

            End Try

            If payrec <> 0 And payrec >= tott Then
                btnpay.Enabled = True
            Else
                btnpay.Enabled = False

            End If
        Else
            Dim totsub As Double
            Try
                totsub = Double.Parse(txtpaysubtot.Text)
            Catch ex As FormatException
                MessageBox.Show("Invalid integer value")
            End Try


            total = (totsub + vat + sf) - dc
            txttotal.Text = total


            payrec = 0
            Dim pay As Double
            Try
                pay = Double.Parse(txtpayrecieved.Text)
            Catch ex As FormatException

            End Try
            payrec = pay

            Dim tott As Double
            Try
                tott = Double.Parse(txttotal.Text)
            Catch ex As FormatException

            End Try

            If payrec <> 0 And payrec >= tott Then
                btnpay.Enabled = True
            Else
                btnpay.Enabled = False

            End If
        End If

        
    End Sub

    Private Sub btnpay_Click(sender As Object, e As EventArgs) Handles btnpay.Click
       
        If txtcusid.Text = "" Then
            MsgBox("Enter Customer ID First")
        ElseIf txtnameres.Text = "" Then
            MsgBox("Customer Name Missing")
        ElseIf txtphoneres.Text = "" Then
            MsgBox("Customer Phone Number Missing")
        ElseIf cmbpaymode.SelectedItem = "Select" Then
            MsgBox("Select Payment Mode First")
        ElseIf cmbdctype.SelectedItem <> "Select" And txtpaydcid.Text = "0" Then
            MsgBox("Enter Discount Number/ID/Reference")
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then

                Dim paypayrec As Double
                Try
                    paypayrec = Double.Parse(txtpayrecieved.Text)
                Catch ex As FormatException

                End Try

                Dim paytot As Double
                Try
                    paytot = Double.Parse(txttotal.Text)
                Catch ex As FormatException

                End Try

                Dim change As Double

                change = paypayrec - paytot

                txtpaychange.Text = change

                If rbbook.Checked = True Then
                    txtpaystats.Text = "PAID(Ticket For Print)"
                ElseIf rbcancel.Checked = True Then
                    txtpaystats.Text = "PAID(Ticket For Cancellation)"
                End If

                cmbpaymode.Enabled = False
                cmbdctype.Enabled = False
                txtpaydcid.Enabled = False
                txtpaydiscount.Enabled = False
                txtpayrecieved.Enabled = False
                txtcusid.Enabled = False
                TimerUpdateTotal.Stop()
                btnpay.Enabled = False

                'Open Connection
                Opencon()
                Try
                    command.Connection = conn
                    'command/query
                    command.CommandText = "INSERT INTO tbltransaction VALUES  ('" & txttrnid.Text & "', '" & txtdate.Text & "', '" &
                        txttime.Text & "', '" & txtcusid.Text & "' , '" & cmbselectflight.SelectedItem & "', '" & purpose & "', '" &
                        txtbcslots.Text & "', '" & txtecslots.Text & "', '" & txtempid.Text & "', '0', '0', '0', '0')"
                    'execute query and non query
                    command.ExecuteNonQuery()
                    conn.Close()
                    Opencon()
                    Try
                        command.Connection = conn
                        'command/query
                        command.CommandText = "INSERT INTO tblpayment VALUES  ('" & txtpayid.Text & "', '" & txttrnid.Text & "','" & cmbpaymode.SelectedItem & "',  '" & txtpaysubtot.Text & "', '" &
                            txtpayvat.Text & "', '" & txtpaysf.Text & "', '" & cmbdctype.SelectedItem & "', '" & txtpaydcid.Text & "', '" & txtpaydiscount.Text & "', '" &
                            txttotal.Text & "', '" & txtpayrecieved.Text & "', '" & txtpaychange.Text & "', '" & txtpaystats.Text & "')"
                        'execute query and non query
                        command.ExecuteNonQuery()
                        MsgBox("Successful Payment")
                        conn.Close()
                        '  loadpaytable()
                    Catch ex As Exception
                        MsgBox(ex.ToString)
                        MsgBox("Payment Error!")
                        conn.Close()
                    End Try

                    loadtrntable()

                    'Clear 

                Catch ex As Exception
                    MsgBox(ex.ToString)
                    MsgBox("Payment Error!")
                    conn.Close()
                End Try



            End If
        End If
    End Sub

    Private Sub txtpaydcid_TextChanged(sender As Object, e As EventArgs) Handles txtpaydcid.TextChanged
        If txtpaydcid.Text = "" Then
            txtpaydcid.Text = "0"
        End If
    End Sub



    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        If btnapprove.Enabled = False And btntkt.Enabled = False Then
            Dim result As DialogResult = MessageBox.Show("Seats are already approved." & vbCrLf & "Are you sure you want to close this window?" &
                                                         vbCrLf & "" & vbCrLf & "Warning: This action is cannot be undone", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.Yes Then
                reloadall()
            End If
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                reloadall()
            End If
        End If
    End Sub

    Private Sub TimerDateTimeNow_Tick(sender As Object, e As EventArgs) Handles TimerDateTimeNow.Tick
        txtdate.Text = Format(Now, "dd/MM/yyyy")
        txttime.Text = Format(Now, "h:mm:ss tt")
    End Sub

    Private Sub dgvpay_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgvpay.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

   
    Private Sub btntkt_Click(sender As Object, e As EventArgs) Handles btntkt.Click
        If rbcancel.Checked = True Then
            TicketCancellation.txttransid.Text = txttrnid.Text
            TicketCancellation.Show()
            TicketCancellation.BringToFront()
        Else
            TicketPrinting.txttransid.Text = txttrnid.Text
            TicketPrinting.txtflightid.Text = cmbselectflight.SelectedItem
            TicketPrinting.Show()
            TicketPrinting.BringToFront()
        End If
        
    End Sub

    
    Private Sub btnproceed_Click(sender As Object, e As EventArgs) Handles btnproceed.Click
        TicketPrinting.Show()
        TicketPrinting.BringToFront()
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        loadtrntable()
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
                    command.CommandText = "SELECT * FROM tbltransaction WHERE TRN_ID ='" & txtsearch.Text & "'"
                    adapt.SelectCommand = command
                    tbltrn.Clear()
                    adapt.Fill(tbltrn)
                    dgvpay.DataSource = tbltrn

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

    
   

    Private Sub btnproceedcancel_Click(sender As Object, e As EventArgs) Handles btnproceedcancel.Click
        TicketCancellation.Show()
        TicketCancellation.BringToFront()
    End Sub

    Private Sub btnreciept_Click(sender As Object, e As EventArgs) Handles btnreciept.Click
        receiptpreview.TextBox1.Text = ""
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + vbTab + "JETT AIRLINES" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + "  Main Street Avenue San Fernando" + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + "     Building (Tower A) Philippines" + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + "          Tax No. 123456789" + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + "          Tel. (045)-87000-000" + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + "     airlinecompanyoffice@gmail.com" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + vbTab + "AIRLINE RECEIPT" + vbNewLine)
        receiptpreview.TextBox1.AppendText("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " + vbNewLine)
        receiptpreview.TextBox1.AppendText("Reciept No: " & txttrnid.Text + vbTab + vbTab + vbTab + vbTab + vbTab + vbTab & "Purpose: " & purpose + vbNewLine)
        receiptpreview.TextBox1.AppendText("Flight ID: " & cmbselectflight.SelectedItem + vbNewLine)

        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)

        receiptpreview.TextBox1.AppendText("Customer Name: " & txtnameres.Text + vbTab + vbTab + vbTab + vbTab & "Phone: " & txtphoneres.Text + vbNewLine)

        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)

        receiptpreview.TextBox1.AppendText("Payment Mode: " & cmbpaymode.SelectedItem + vbNewLine)
        receiptpreview.TextBox1.AppendText("Sub Total: " & txtpaysubtot.Text + vbNewLine)
        receiptpreview.TextBox1.AppendText("VAT: " & txtpayvat.Text + vbNewLine)
        receiptpreview.TextBox1.AppendText("Service Fee: " & txtpaysf.Text + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " + vbNewLine)

        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("Discount Type: " & cmbdctype.SelectedItem + vbNewLine)
        receiptpreview.TextBox1.AppendText("Discount: " & txtpaydiscount.Text + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("Total: " & txttotal.Text + vbTab + vbTab + vbTab + vbTab + vbTab + vbTab & "Amount Received: " & txtpayrecieved.Text + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + vbTab + vbTab + vbTab + "Change: " & txtpaychange.Text + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " + vbNewLine)
        receiptpreview.TextBox1.AppendText("Payment Date: " + Today & vbTab + vbTab + vbTab + vbTab + vbTab + vbTab & "Time: " & TimeOfDay + vbNewLine)
        receiptpreview.TextBox1.AppendText("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)


        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + vbTab + "Payment Status: " & txtpaystats.Text + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + "Processed by:" + vbNewLine)

        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + "  __________________" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + "    " + lbltranspos.Text + vbNewLine)

        receiptpreview.TextBox1.AppendText("" + vbNewLine)
        receiptpreview.TextBox1.AppendText("" + vbNewLine)

        receiptpreview.TextBox1.AppendText("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " + vbNewLine)
        receiptpreview.TextBox1.AppendText("                                 Need help?                  Contact Us:  (045-87000-000)               " + vbNewLine)
        receiptpreview.TextBox1.AppendText("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " + vbNewLine)
        receiptpreview.TextBox1.AppendText(vbTab + vbTab + vbTab + receiptpreview.picturelogo.Text + vbNewLine)
        Print_RecieptPreview_Dialog.ShowDialog()
    End Sub

    Private Sub Print_Reciept_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles Print_Reciept.PrintPage
        e.Graphics.DrawString(receiptpreview.TextBox1.Text, Font, Brushes.Black, 140, 50)
        e.Graphics.DrawImage(receiptpreview.picturelogo.Image, 140, 50, receiptpreview.picturelogo.Width, receiptpreview.picturelogo.Height)

    End Sub

   
    Private Sub Print_RecieptPreview_Dialog_Load(sender As Object, e As EventArgs) Handles Print_RecieptPreview_Dialog.Load
        Print_RecieptPreview_Dialog.Height = 700
        Print_RecieptPreview_Dialog.Width = 500

    End Sub

    
    Private Sub transaction_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If btnapprove.Enabled = False And btntkt.Enabled = False Then
            Dim result As DialogResult = MessageBox.Show("Seats are already approved." & vbCrLf & "Are you sure you want to close this window?" &
                                                         vbCrLf & "" & vbCrLf & "Warning: This action is cannot be undone", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.No Then
                e.Cancel = True
            Else
                BuyTicket.BringToFront()
                Me.Dispose()
            End If
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to close this window?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then
                e.Cancel = True
            Else
                BuyTicket.BringToFront()
                Me.Dispose()
            End If
        End If
        
    End Sub



End Class