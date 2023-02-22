Public Class Destination
    Sub reload()
        txtid.Clear()
        txtname.Clear()
        txtAA.Clear()
        txtAE.Clear()
        txtresult.Clear()

        cmbstatus.SelectedItem = "Select"
        autoDESID()
        loadDEStable()
        txtname.Enabled = True
    End Sub
    Public Sub autoDESID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(DES_ID) FROM tbldestination"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "DesList")

            Dim maxEmpId As Long = 0
            If records.Tables("DesList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("DesList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("DesList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtid.Text = "DES000001"
            Else
                txtid.Text = "DES" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        conn.Close()

        If String.IsNullOrEmpty(txtname.Text) OrElse String.IsNullOrEmpty(txtAA.Text) OrElse String.IsNullOrEmpty(txtAE.Text) OrElse
             cmbstatus.SelectedItem = "Select" Then
            MessageBox.Show("Please fill up all required fields.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then


                Opencon()
                Try
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tbldestination WHERE Des_Name='" & txtname.Text & "'"
                    adapt.SelectCommand = command
                    'erase dataset
                    records.Clear()
                    'fill again
                    adapt.Fill(records, "DesnameList")


                    'bind id result
                    txtnameres.DataBindings.Add("Text", records, "DesnameList.Des_Name")
                    'clear bind
                    txtnameres.DataBindings.Clear()




                    If txtnameres.Text.Trim = txtname.Text.Trim Then
                        MsgBox("Destination Name Already Exists")
                        txtname.Clear()
                        txtnameres.Text = "}"
                    Else
                        txtnameres.Text = "}"
                        'bind
                        conn.Close()
                        'Open Connection
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "INSERT INTO tbldestination VALUES ('" & txtid.Text & "', '" & txtname.Text & "', '" &
                                txtAA.Text & "', '" & txtAE.Text & "','" & cmbstatus.SelectedItem & "' )"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Destination Record Successfully Added")
                            conn.Close()
                            reload()
                            loadDEStable()
                            Main_Menu.loadFlInfotable()
                            Try
                                Flights.cmbdes.Items.Clear()
                                Flights.cmbdes.Items.Add("Select Destination")
                                Flights.cmbdes.SelectedItem = "Select Destination"
                                command.Connection = conn
                                command.CommandText = "SELECT * FROM tbldestination WHERE Des_Status ='Available'"
                                adapt.SelectCommand = command
                                'erase dataset
                                records.Clear()
                                'fill again
                                adapt.Fill(records, "DesflhtList")


                                For Each row As DataRow In records.Tables("DesflhtList").Rows
                                    Flights.cmbdes.Items.Add(row("Des_Name"))
                                Next


                                conn.Close()
                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                conn.Close()
                            End Try
                            'Clear 

                        Catch ex As Exception
                            'MsgBox(ex.ToString)
                            MessageBox.Show("Please fill up all required fields.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            conn.Close()
                        End Try
                    End If
                    conn.Close()


                Catch ex As Exception
                    'MsgBox(ex.ToString)
                    MsgBox("System Error")
                    conn.Close()
                End Try

            End If
        End If


        
    End Sub



    Private Sub Destination_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbstatus.DropDownStyle = ComboBoxStyle.DropDownList
        autoDESID()
        txtresult.Visible = False
        loadDEStable()
        txtnameres.Visible = False


    End Sub
    Sub loadDEStable()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tbldestination"
            adapt.SelectCommand = command
            destable.Clear()
            adapt.Fill(destable)
            DGVDES.DataSource = destable
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub


    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        reload()

        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Destination ID")
        Else
            txtname.Enabled = False
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tbldestination WHERE DES_ID='" & txtsearch.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "DesList")


                'bind id result
                txtresult.DataBindings.Add("Text", records, "DesList.DES_ID")
                'clear bind
                txtresult.DataBindings.Clear()
                Try
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tbldestination WHERE DES_ID='" & txtsearch.Text & "'"
                    adapt.SelectCommand = command
                    destable.Clear()
                    adapt.Fill(destable)
                    DGVDES.DataSource = destable


                Catch ex As Exception
                    MsgBox(ex.ToString)
                    conn.Close()
                End Try

                If txtresult.Text = "" Then
                    MsgBox("No Record Found")
                Else
                    txtresult.Clear()
                    'bind
                    txtid.DataBindings.Add("Text", records, "DesList.DES_ID")
                    'clear bind
                    txtid.DataBindings.Clear()

                    txtname.DataBindings.Add("Text", records, "DesList.Des_Name")
                    txtname.DataBindings.Clear()

                    txtAA.DataBindings.Add("Text", records, "DesList.DES_Airport_Address")
                    txtAA.DataBindings.Clear()

                    txtAE.DataBindings.Add("Text", records, "DesList.DES_Airport_Email")
                    txtAE.DataBindings.Clear()

                    cmbstatus.DataBindings.Add("Text", records, "DesList.DES_Status")
                    cmbstatus.DataBindings.Clear()

                    'bind id result
                    txtresult.DataBindings.Add("Text", records, "DesList.DES_ID")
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


    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        reload()
        txtsearch.Clear()
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If txtid.Text = txtresult.Text Then
            If String.IsNullOrEmpty(txtname.Text) OrElse String.IsNullOrEmpty(txtAA.Text) OrElse String.IsNullOrEmpty(txtAE.Text) OrElse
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
                        command.CommandText = "UPDATE tbldestination SET DES_Airport_Address = '" & txtAA.Text & "', DES_Airport_Email = '" &
                            txtAA.Text & "', Des_Status = '" & cmbstatus.SelectedItem & "' WHERE DES_ID ='" & txtid.Text & "'"
                        'execute query and non query
                        command.ExecuteNonQuery()
                        MsgBox("Destination Record Successfully Updated")
                        Try
                            command.Connection = conn
                            command.CommandText = "SELECT * FROM tbldestination WHERE DES_ID='" & txtid.Text & "'"
                            adapt.SelectCommand = command
                            destable.Clear()
                            adapt.Fill(destable)
                            DGVDES.DataSource = destable


                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            conn.Close()
                        End Try
                        conn.Close()
                        Main_Menu.loadFlInfotable()
                        Try
                            Flights.cmbdes.Items.Clear()
                            Flights.cmbdes.Items.Add("Select Destination")
                            Flights.cmbdes.SelectedItem = "Select Destination"
                            command.Connection = conn
                            command.CommandText = "SELECT * FROM tbldestination WHERE Des_Status ='Available'"
                            adapt.SelectCommand = command
                            'erase dataset
                            records.Clear()
                            'fill again
                            adapt.Fill(records, "DesflhtList")


                            For Each row As DataRow In records.Tables("DesflhtList").Rows
                                Flights.cmbdes.Items.Add(row("Des_Name"))
                            Next


                            conn.Close()
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            conn.Close()
                        End Try
                    Catch ex As Exception
                        'MsgBox(ex.ToString)
                        MessageBox.Show("Missing required fields.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        conn.Close()
                    End Try


                End If
            End If
        Else
            MsgBox("Error Update: Destination Database Records Missing")
        End If
    End Sub

    Private Sub DGVDES_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles DGVDES.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

   
End Class