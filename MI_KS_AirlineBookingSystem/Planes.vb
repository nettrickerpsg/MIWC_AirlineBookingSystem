Public Class Planes

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrEmpty(txtname.Text) OrElse String.IsNullOrEmpty(txtBS.Text) OrElse String.IsNullOrEmpty(txtES.Text) OrElse
             cmbstatus.SelectedItem = "Select" Then
            MessageBox.Show("Please fill up all required fields.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then

                'Open Connection
                Opencon()
                Try
                    command.Connection = conn
                    'command/query
                    command.CommandText = "INSERT INTO tblplane VALUES ('" & txtid.Text & "', '" & txtname.Text & "', '" &
                        txtBS.Text & "', '" & txtES.Text & "','" & cmbstatus.SelectedItem & "' )"
                    'execute query and non query
                    command.ExecuteNonQuery()

                    Flights.cmbplane.Items.Clear()
                    Flights.cmbplane.Items.Add("Select Plane")
                    Flights.cmbplane.SelectedItem = "Select Plane"
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tblplane WHERE Pln_Status ='Available'"
                    adapt.SelectCommand = command
                    'erase dataset
                    records.Clear()
                    'fill again
                    adapt.Fill(records, "PlnflhtList")


                    For Each row As DataRow In records.Tables("PlnflhtList").Rows
                        Flights.cmbplane.Items.Add(row("PLN_ID"))
                    Next

                    MsgBox("Plane Record Successfully Added")
                    conn.Close()
                    reload()
                    loadPLNtable()
                    Main_Menu.loadFlInfotable()
                    'Clear 

                Catch ex As Exception
                    'MsgBox(ex.ToString)
                    MessageBox.Show("Please fill up all required fields.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    conn.Close()
                End Try


            End If
        End If


        
    End Sub
    Sub loadPLNtable()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT * FROM tblplane"
            adapt.SelectCommand = command
            plntable.Clear()
            adapt.Fill(plntable)
            DGVPLN.DataSource = plntable
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Sub reload()
        txtid.Clear()
        txtname.Clear()
        txtBS.Clear()
        txtES.Clear()
        txtresult.Clear()

        cmbstatus.SelectedItem = "Select"
        autoPlnID()
        loadPLNtable()
    End Sub


    Public Sub autoPlnID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(PLN_ID) FROM tblplane"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "PlnList")

            Dim maxEmpId As Long = 0
            If records.Tables("PlnList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("PlnList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("PLnList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtid.Text = "PLN000001"
            Else
                txtid.Text = "PLN" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try

    End Sub

    
    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        reload()
        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Plane ID")
        Else
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tblplane WHERE PLN_ID ='" & txtsearch.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "PlnList")


                'bind id result
                txtresult.DataBindings.Add("Text", records, "PlnList.PLN_ID")
                'clear bind
                txtresult.DataBindings.Clear()
                Try
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tblplane WHERE PLN_ID ='" & txtsearch.Text & "'"
                    adapt.SelectCommand = command
                    plntable.Clear()
                    adapt.Fill(plntable)
                    DGVPLN.DataSource = plntable


                Catch ex As Exception
                    MsgBox(ex.ToString)
                    conn.Close()
                End Try

                If txtresult.Text = "" Then
                    MsgBox("No Record Found")
                Else
                    txtresult.Clear()
                    'bind
                    txtid.DataBindings.Add("Text", records, "PlnList.PLN_ID")
                    'clear bind
                    txtid.DataBindings.Clear()

                    txtname.DataBindings.Add("Text", records, "PlnList.Pln_Name")
                    txtname.DataBindings.Clear()

                    txtBS.DataBindings.Add("Text", records, "PlnList.Pln_Business_Seat_Cap")
                    txtBS.DataBindings.Clear()

                    txtES.DataBindings.Add("Text", records, "PlnList.Pln_Economy_Seat_Cap")
                    txtES.DataBindings.Clear()

                    cmbstatus.DataBindings.Add("Text", records, "PlnList.Pln_Status")
                    cmbstatus.DataBindings.Clear()

                    'bind id result
                    txtresult.DataBindings.Add("Text", records, "PlnList.PLN_ID")
                    'clear bind
                    txtresult.DataBindings.Clear()
                End If

                conn.Close()
            Catch ex As Exception
                'MsgBox(ex.ToString)
                MsgBox("Record Not Found")
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        
        If txtid.Text = txtresult.Text Then
            If String.IsNullOrEmpty(txtname.Text) OrElse String.IsNullOrEmpty(txtBS.Text) OrElse String.IsNullOrEmpty(txtES.Text) OrElse
           cmbstatus.SelectedItem = "Select" Then
                MessageBox.Show("Missing required fields.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then

                    'Open Connection
                    Opencon()
                    Try
                        command.Connection = conn
                        'command/query
                        command.CommandText = "UPDATE tblplane SET Pln_Name = '" & txtname.Text & "', Pln_Business_Seat_Cap = '" & txtBS.Text & "', Pln_Economy_Seat_Cap = '" &
                            txtES.Text & "', Pln_Status = '" & cmbstatus.SelectedItem & "' WHERE PLN_ID ='" & txtid.Text & "'"
                        'execute query and non query
                        command.ExecuteNonQuery()
                        MsgBox("Record Successfully Updated")
                        Try
                            command.Connection = conn
                            command.CommandText = "SELECT * FROM tblplane WHERE PLN_ID='" & txtid.Text & "'"
                            adapt.SelectCommand = command
                            plntable.Clear()
                            adapt.Fill(plntable)
                            DGVPLN.DataSource = plntable

                            Flights.cmbplane.Items.Clear()
                            Flights.cmbplane.Items.Add("Select Plane")
                            Flights.cmbplane.SelectedItem = "Select Plane"
                            command.Connection = conn
                            command.CommandText = "SELECT * FROM tblplane WHERE Pln_Status ='Available'"
                            adapt.SelectCommand = command
                            'erase dataset
                            records.Clear()
                            'fill again
                            adapt.Fill(records, "PlnflhtList")


                            For Each row As DataRow In records.Tables("PlnflhtList").Rows
                                Flights.cmbplane.Items.Add(row("PLN_ID"))
                            Next



                            conn.Close()
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            conn.Close()
                        End Try

                        conn.Close()
                        Main_Menu.loadFlInfotable()

                    Catch ex As Exception
                        'MsgBox(ex.ToString)
                        MessageBox.Show("Missing required fields.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        conn.Close()
                    End Try



                End If
            End If
            
        Else
            MsgBox("Error Update: Plane Database Records Missing")
        End If



    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        reload()
        txtsearch.Clear()
    End Sub

    Private Sub Planes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbstatus.DropDownStyle = ComboBoxStyle.DropDownList
        autoPlnID()
        txtresult.Visible = False
        loadPLNtable()

    End Sub

    

    


    
    Private Sub DGVPLN_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles DGVPLN.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    
    
    
    
   
End Class