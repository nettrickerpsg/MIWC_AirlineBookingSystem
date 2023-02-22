Public Class Flights

    Private Sub Flights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtresult.Visible = False

        autoFlightID()
        loadFlighttable()

        cmbplane.DropDownStyle = ComboBoxStyle.DropDownList
        cmborigin.DropDownStyle = ComboBoxStyle.DropDownList
        cmbdes.DropDownStyle = ComboBoxStyle.DropDownList
        cmbflhtstats.DropDownStyle = ComboBoxStyle.DropDownList
        cmbdeptime.DropDownStyle = ComboBoxStyle.DropDownList
        cmbarrtime.DropDownStyle = ComboBoxStyle.DropDownList
        dtparrival.Format = DateTimePickerFormat.Custom
        dtparrival.CustomFormat = "dd/MM/yyyy"
        dtpdepart.Format = DateTimePickerFormat.Custom
        dtpdepart.CustomFormat = "dd/MM/yyyy"

        Try
            cmbplane.Items.Clear()
            cmbplane.Items.Add("Select Plane")
            cmbplane.SelectedItem = "Select Plane"
            command.Connection = conn
            command.CommandText = "SELECT * FROM tblplane WHERE Pln_Status ='Available'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "PlnflhtList")


            For Each row As DataRow In records.Tables("PlnflhtList").Rows
                cmbplane.Items.Add(row("PLN_ID"))
            Next


            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try

        Try
            cmborigin.Items.Clear()
            cmborigin.Items.Add("Select Origin")
            cmborigin.SelectedItem = "Select Origin"
            command.Connection = conn
            command.CommandText = "SELECT * FROM tblsources WHERE Sor_Status ='Available'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "SorflhtList")


            For Each row As DataRow In records.Tables("SorflhtList").Rows
                cmborigin.Items.Add(row("Sor_Name"))
            Next


            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try


        Try
            cmbdes.Items.Clear()
            cmbdes.Items.Add("Select Destination")
            cmbdes.SelectedItem = "Select Destination"
            command.Connection = conn
            command.CommandText = "SELECT * FROM tbldestination WHERE Des_Status ='Available'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "DesflhtList")


            For Each row As DataRow In records.Tables("DesflhtList").Rows
                cmbdes.Items.Add(row("Des_Name"))
            Next


            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub
    'reload
    Sub reload()
        txtflightid.Clear()
        autoFlightID()
        cmbplane.SelectedItem = "Select Plane"
        txtmaxbc.Clear()
        txtmaxec.Clear()
        txtsorid.Clear()
        txtdesid.Clear()
        cmborigin.SelectedItem = "Select Origin"
        cmbdes.SelectedItem = "Select Destination"
        txtdistance.Clear()
        dtpdepart.Value = "1/1/23"
        dtparrival.Value = "1/2/23"
        cmbdeptime.SelectedItem = "Select"
        cmbarrtime.SelectedItem = "Select"
        txtbcseats.Clear()
        txtecseats.Clear()
        txtbcprice.Clear()
        txtecprice.Clear()
        cmbflhtstats.SelectedItem = "Select"
        txtresult.Clear()

        loadFlighttable()
        

    End Sub

    Public Sub autoFlightID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(FLHT_ID) FROM tblflight"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "flightList")

            Dim maxEmpId As Long = 0
            If records.Tables("flightList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("flightList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("flightList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtflightid.Text = "FLHT000001"
            Else
                txtflightid.Text = "FLHT" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Sub loadFlighttable()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT * FROM tblflight"
            adapt.SelectCommand = command
            tblflightsettings.Clear()
            adapt.Fill(tblflightsettings)
            dgvflightsets.DataSource = tblflightsettings
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub



    
    

    

    Private Sub cmbplane_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbplane.SelectedValueChanged
        conn.Close()
        txtmaxbc.Clear()
        txtmaxec.Clear()
            Opencon()
            Try
                command.Connection = conn
            command.CommandText = "SELECT * FROM tblplane WHERE PLN_ID='" & cmbplane.SelectedItem & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
            adapt.Fill(records, "planeseatsList")


                'bind id result
            txtmaxbc.DataBindings.Add("Text", records, "planeseatsList.Pln_Business_Seat_Cap")
                'clear bind
            txtmaxbc.DataBindings.Clear()

            txtmaxec.DataBindings.Add("Text", records, "planeseatsList.Pln_Economy_Seat_Cap")
            txtmaxec.DataBindings.Clear()

            txtbcseats.Clear()
            txtecseats.Clear()
                conn.Close()
            Catch ex As Exception
                'MsgBox(ex.ToString)
            MsgBox("Plane Record Not Found")
                conn.Close()
            End Try

    End Sub


   
    

   
    Private Sub cmborigin_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmborigin.SelectedIndexChanged
        If cmborigin.SelectedItem = cmbdes.SelectedItem Then
            MsgBox("Origin and Destination Must Be Different")
            cmborigin.SelectedItem = "Select Origin"
            cmbdes.SelectedItem = "Select Destination"
        End If



        conn.Close()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tblsources WHERE Sor_Name='" & cmborigin.SelectedItem & "'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "SornameflhtList")


            'bind id result
            txtsorid.DataBindings.Add("Text", records, "SornameflhtList.SOR_ID")
            'clear bind
            txtsorid.DataBindings.Clear()

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            'MsgBox("System Error")
            conn.Close()
        End Try

        If cmborigin.SelectedItem = "Select Origin" Then
            txtsorid.Clear()
        End If


    End Sub

    Private Sub cmbdes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbdes.SelectedIndexChanged
        If cmborigin.SelectedItem = cmbdes.SelectedItem Then
            MsgBox("Origin and Destination Must Be Different")
            cmborigin.SelectedItem = "Select Origin"
            cmbdes.SelectedItem = "Select Destination"
        End If

        conn.Close()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tbldestination WHERE Des_Name='" & cmbdes.SelectedItem & "'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "DesnameflhtList")


            'bind id result
            txtdesid.DataBindings.Add("Text", records, "DesnameflhtList.DES_ID")
            'clear bind
            txtdesid.DataBindings.Clear()

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            'MsgBox("System Error")
            conn.Close()
        End Try

        If cmbdes.SelectedItem = "Select Destination" Then
            txtdesid.Clear()
        End If
    End Sub

    Private Sub txtbcseats_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtbcseats.KeyPress
        If cmbplane.SelectedItem = "Select Plane" Then
            MsgBox("Select Plane First")
            e.Handled = True
        Else
            Dim maxbcs As Integer

            Try
                maxbcs = Integer.Parse(txtmaxbc.Text)
            Catch ex As FormatException
                MessageBox.Show("Invalid integer value")
            End Try

            If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
                e.Handled = True
                txtbcseats.Clear()
                maxbcs = 0
                MsgBox("Error: Digit Inputs Only!")

            End If
            If Val(txtbcseats.Text & e.KeyChar) > maxbcs Then
                e.Handled = True
                txtbcseats.Clear()
                maxbcs = 0
                MsgBox("Plane Max BC Seats Exceeds")

            End If
        End If
        
    End Sub

    Private Sub txtecseats_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtecseats.KeyPress
        If cmbplane.SelectedItem = "Select Plane" Then
            MsgBox("Select Plane First")
            e.Handled = True
        Else
            Dim maxecs As Integer

            Try
                maxecs = Integer.Parse(txtmaxec.Text)
            Catch ex As FormatException
                MessageBox.Show("Invalid integer value")
            End Try

            If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
                e.Handled = True
                txtecseats.Clear()
                maxecs = 0
                MsgBox("Error: Digit Inputs Only!")

            End If
            If Val(txtecseats.Text & e.KeyChar) > maxecs Then
                e.Handled = True
                txtecseats.Clear()
                maxecs = 0
                MsgBox("Plane Max EC Seats Exceeds")

            End If
        End If
    End Sub

   
    
    
    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
                conn.Close()
                Opencon()
                Try
                    command.Connection = conn
                    'command/query
            command.CommandText = "INSERT INTO tblflight VALUES ('" & txtflightid.Text & "', '" & txtsorid.Text & "', '" &
                         txtdesid.Text & "', '" & cmbplane.SelectedItem & "', '" & txtdistance.Text & "', '" & dtpdepart.Value & "', '" &
                         cmbdeptime.SelectedItem & "', '" & dtparrival.Value & "', '" & cmbarrtime.SelectedItem & "', '" & txtbcseats.Text & "', '" &
                         txtecseats.Text & "', '" & txtbcprice.Text & "', '" & txtecprice.Text & "', '" & cmbflhtstats.SelectedItem & "')"
                    'execute query and non query
                    command.ExecuteNonQuery()
            MsgBox("Flight Successfully Scheduled")

            

            Try
                cmbplane.Items.Clear()
                cmbplane.Items.Add("Select Plane")
                cmbplane.SelectedItem = "Select Plane"
                command.Connection = conn
                command.CommandText = "SELECT * FROM tblplane WHERE Pln_Status ='Available'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "PlnflhtList")


                For Each row As DataRow In records.Tables("PlnflhtList").Rows
                    cmbplane.Items.Add(row("PLN_ID"))
                Next


                conn.Close()
            Catch ex As Exception
                'MsgBox(ex.ToString)
                MsgBox("No Plane Selected")
                conn.Close()
            End Try

            conn.Close()
            reload()
            loadFlighttable()
            Main_Menu.loadFlInfotable()
            Planes.loadPLNtable()
            'Clear 

        Catch ex As Exception
            'MsgBox(ex.ToString)
            MessageBox.Show("Missing required fields or Flight record already exists.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            conn.Close()
        End Try

    End Sub

   
    

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        search()
        search()
        search()
        search()
        
    End Sub

    Sub search()
        conn.Close()
        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Flight ID")
        Else

            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tblflight INNER JOIN tblsources ON tblflight.SOR_ID = tblsources.SOR_ID " & _
                "INNER JOIN tbldestination ON tblflight.DES_ID = tbldestination.DES_ID WHERE FLHT_ID ='" & txtsearch.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "FlhtDSList")


                'bind id result
                txtresult.DataBindings.Add("Text", records, "FlhtDSList.FLHT_ID")
                'clear bind
                txtresult.DataBindings.Clear()

                Try
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tblflight WHERE FLHT_ID ='" & txtsearch.Text & "'"
                    adapt.SelectCommand = command
                    tblflightsettings.Clear()
                    adapt.Fill(tblflightsettings)
                    dgvflightsets.DataSource = tblflightsettings
                    conn.Close()
                Catch ex As Exception
                    MsgBox(ex.ToString)
                    conn.Close()
                End Try




                If txtresult.Text = "" Then
                    reload()
                    MsgBox("No Record Found")

                Else
                   

                    txtresult.Clear()

                    txtflightid.DataBindings.Add("Text", records, "FlhtDSList.FLHT_ID")
                    txtflightid.DataBindings.Clear()

                    cmbplane.DataBindings.Add("Text", records, "FlhtDSList.PLN_ID")
                    cmbplane.DataBindings.Clear()



                    dtpdepart.DataBindings.Add("Text", records, "FlhtDSList.Flht_Departure_Date")
                    'clear bind
                    dtpdepart.DataBindings.Clear()

                    dtparrival.DataBindings.Add("Text", records, "FlhtDSList.Flht_Arrival_Date")
                    'clear bind
                    dtparrival.DataBindings.Clear()

                    cmbdeptime.DataBindings.Add("Text", records, "FlhtDSList.Flht_Departure_Time")
                    'clear bind
                    cmbdeptime.DataBindings.Clear()

                    cmbarrtime.DataBindings.Add("Text", records, "FlhtDSList.Flht_Arrival_Time")
                    'clear bind
                    cmbarrtime.DataBindings.Clear()



                    txtbcseats.DataBindings.Add("Text", records, "FlhtDSList.Flht_Business_Class_Avlbl_Seats")
                    'clear bind
                    txtbcseats.DataBindings.Clear()

                    txtecseats.DataBindings.Add("Text", records, "FlhtDSList.Flht_Economy_Class_Avlbl_Seats")
                    'clear bind
                    txtecseats.DataBindings.Clear()

                    txtbcprice.DataBindings.Add("Text", records, "FlhtDSList.Flht_Business_Class_Price")
                    'clear bind
                    txtbcprice.DataBindings.Clear()

                    txtecprice.DataBindings.Add("Text", records, "FlhtDSList.Flht_Economy_Class_Price")
                    'clear bind
                    txtecprice.DataBindings.Clear()

                    cmbflhtstats.DataBindings.Add("Text", records, "FlhtDSList.Flht_Status")
                    'clear bind
                    cmbflhtstats.DataBindings.Clear()



                    cmborigin.DataBindings.Add("Text", records, "FlhtDSList.Sor_Name")
                    cmborigin.DataBindings.Clear()

                    cmbdes.DataBindings.Add("Text", records, "FlhtDSList.Des_Name")
                    cmbdes.DataBindings.Clear()

                    txtdistance.DataBindings.Add("Text", records, "FlhtDSList.Flht_Distance")
                    txtdistance.DataBindings.Clear()

                    'bind id result
                    txtresult.DataBindings.Add("Text", records, "FlhtDSList.FLHT_ID")
                    'clear bind
                    txtresult.DataBindings.Clear()
                    conn.Close()
                End If

                conn.Close()
            Catch ex As Exception
                MsgBox(ex.ToString)
                'MsgBox("Record Not Found")
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        reload()
        txtsearch.Clear()
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        conn.Close()
        If txtflightid.Text = txtresult.Text Then
            Opencon()
            Try
                command.Connection = conn
                'command/query
                command.CommandText = "UPDATE tblflight SET SOR_ID = '" & txtsorid.Text & "', DES_ID = '" &
                             txtdesid.Text & "', PLN_ID = '" & cmbplane.SelectedItem & "', Flht_Distance = '" & txtdistance.Text & "', Flht_Departure_Date = '" & dtpdepart.Value & "', Flht_Departure_Time ='" &
                             cmbdeptime.SelectedItem & "',Flht_Arrival_Date = '" & dtparrival.Value & "', Flht_Arrival_Time = '" & cmbarrtime.SelectedItem & "', Flht_Business_Class_Avlbl_Seats ='" & txtbcseats.Text & "',Flht_Economy_Class_Avlbl_Seats = '" &
                             txtecseats.Text & "', Flht_Business_Class_Price ='" & txtbcprice.Text & "', Flht_Economy_Class_Price ='" & txtecprice.Text & "', Flht_Status ='" & cmbflhtstats.SelectedItem & "' WHERE FLHT_ID = '" & txtflightid.Text & "'"
                'execute query and non query
                command.ExecuteNonQuery()
                MsgBox("Flight Successfully Updated")



                Try
                    cmbplane.Items.Clear()
                    cmbplane.Items.Add("Select Plane")
                    cmbplane.SelectedItem = "Select Plane"
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tblplane WHERE Pln_Status ='Available'"
                    adapt.SelectCommand = command
                    'erase dataset
                    records.Clear()
                    'fill again
                    adapt.Fill(records, "PlnflhtList")


                    For Each row As DataRow In records.Tables("PlnflhtList").Rows
                        cmbplane.Items.Add(row("PLN_ID"))
                    Next


                    conn.Close()
                Catch ex As Exception
                    'MsgBox(ex.ToString)
                    MsgBox("No Plane Selected")
                    conn.Close()
                End Try



                conn.Close()
                reload()
                loadFlighttable()
                Main_Menu.loadFlInfotable()
                Planes.loadPLNtable()

                'Clear 

            Catch ex As Exception
                'MsgBox(ex.ToString)
                MessageBox.Show("Missing required fields or Flight record already exists.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                conn.Close()
            End Try
        Else
            MsgBox("Error Update: Flight Database Records Missing")
        End If
        
    End Sub

    Private Sub Flights_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to close this window?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
        End If
    End Sub
End Class