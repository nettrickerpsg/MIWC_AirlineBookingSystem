Public Class Sources

    Private Sub Sources_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        autoSorID()
        loadSORtable()
        txtresult.Visible = False
        cmbstatus.DropDownStyle = ComboBoxStyle.DropDownList
        txtnameres.Visible = False

    End Sub

    Sub reload()
        txtsorid.Clear()
        txtairport.Clear()
        txtmail.Clear()
        txtname.Clear()
        txtresult.Clear()

        cmbstatus.SelectedItem = "Select"
        autoSorID()
        loadSORtable()
        txtname.Enabled = True
    End Sub

    Public Sub autoSorID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(SOR_ID) FROM tblsources"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "SORList")

            Dim maxEmpId As Long = 0
            If records.Tables("SORList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("SORList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("SORList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtsorid.Text = "SOR000001"
            Else
                txtsorid.Text = "SOR" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try

    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        conn.Close()

        If String.IsNullOrEmpty(txtname.Text) OrElse String.IsNullOrEmpty(txtairport.Text) OrElse String.IsNullOrEmpty(txtmail.Text) OrElse
             cmbstatus.SelectedItem = "Select" Then
            MessageBox.Show("Please fill up all required fields.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then

                Opencon()
                Try
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tblsources WHERE Sor_Name='" & txtname.Text & "'"
                    adapt.SelectCommand = command
                    'erase dataset
                    records.Clear()
                    'fill again
                    adapt.Fill(records, "SornameList")


                    'bind id result
                    txtnameres.DataBindings.Add("Text", records, "SornameList.Sor_Name")
                    'clear bind
                    txtnameres.DataBindings.Clear()


                    If txtnameres.Text.Trim = txtname.Text.Trim Then
                        MsgBox("Origin Name Already Exists")
                        txtname.Clear()
                        txtnameres.Text = "}"
                    Else
                        txtnameres.Text = "}"
                        'bind
                        'Open Connection
                        conn.Close()
                        Opencon()
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "INSERT INTO tblsources VALUES ('" & txtsorid.Text & "', '" & txtname.Text & "', '" &
                                txtairport.Text & "', '" & txtmail.Text & "', '" & cmbstatus.SelectedItem & "')"
                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Origin Record Successfully Added")
                            Try
                                Flights.cmborigin.Items.Clear()
                                Flights.cmborigin.Items.Add("Select Origin")
                                Flights.cmborigin.SelectedItem = "Select Origin"
                                command.Connection = conn
                                command.CommandText = "SELECT * FROM tblsources WHERE Sor_Status ='Available'"
                                adapt.SelectCommand = command
                                'erase dataset
                                records.Clear()
                                'fill again
                                adapt.Fill(records, "SorflhtList")


                                For Each row As DataRow In records.Tables("SorflhtList").Rows
                                    Flights.cmborigin.Items.Add(row("Sor_Name"))
                                Next


                                conn.Close()
                            Catch ex As Exception
                                MsgBox(ex.ToString)
                                conn.Close()
                            End Try
                            conn.Close()
                            reload()
                            loadSORtable()
                            Main_Menu.loadFlInfotable()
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

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        reload()


        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Origin ID")
        Else
            txtname.Enabled = False
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tblsources WHERE SOR_ID='" & txtsearch.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "SORList")


                'bind id result
                txtresult.DataBindings.Add("Text", records, "SORList.SOR_ID")
                'clear bind
                txtresult.DataBindings.Clear()


                Try
                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tblsources WHERE SOR_ID='" & txtsearch.Text & "'"
                    adapt.SelectCommand = command
                    sortable.Clear()
                    adapt.Fill(sortable)
                    dtgsources.DataSource = sortable


                Catch ex As Exception
                    MsgBox(ex.ToString)
                    conn.Close()
                End Try



                If txtresult.Text = "" Then
                    MsgBox("No Record Found")

                Else
                    txtresult.Clear()
                    'bind
                    txtsorid.DataBindings.Add("Text", records, "SORList.SOR_ID")
                    'clear bind
                    txtsorid.DataBindings.Clear()

                    txtname.DataBindings.Add("Text", records, "SORList.Sor_Name")
                    txtname.DataBindings.Clear()

                    txtairport.DataBindings.Add("Text", records, "SORList.Sor_Airport_Address")
                    txtairport.DataBindings.Clear()

                    txtmail.DataBindings.Add("Text", records, "SORList.Sor_Airport_Email")
                    txtmail.DataBindings.Clear()

                    cmbstatus.DataBindings.Add("Text", records, "SORList.Sor_Status")
                    cmbstatus.DataBindings.Clear()


                    'bind id result
                    txtresult.DataBindings.Add("Text", records, "SORList.SOR_ID")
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

    'table load function
    Sub loadSORtable()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tblsources"
            adapt.SelectCommand = command
            sortable.Clear()
            adapt.Fill(sortable)
            dtgsources.DataSource = sortable
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        



        If txtsorid.Text = txtresult.Text Then

            If String.IsNullOrEmpty(txtname.Text) OrElse String.IsNullOrEmpty(txtairport.Text) OrElse String.IsNullOrEmpty(txtmail.Text) OrElse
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
                        command.CommandText = "UPDATE tblsources SET Sor_Name = '" & txtname.Text & "', Sor_Airport_Address = '" & txtairport.Text & "', Sor_Airport_Email = '" &
                            txtmail.Text & "', Sor_Status = '" & cmbstatus.SelectedItem & "' WHERE SOR_ID ='" & txtsorid.Text & "'"
                        'execute query and non query
                        command.ExecuteNonQuery()
                        MsgBox("Record Successfully Updated")
                        Try
                            command.Connection = conn
                            command.CommandText = "SELECT * FROM tblsources WHERE SOR_ID='" & txtsorid.Text & "'"
                            adapt.SelectCommand = command
                            sortable.Clear()
                            adapt.Fill(sortable)
                            dtgsources.DataSource = sortable


                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            conn.Close()
                        End Try

                        Try
                            Flights.cmborigin.Items.Clear()
                            Flights.cmborigin.Items.Add("Select Origin")
                            Flights.cmborigin.SelectedItem = "Select Origin"
                            command.Connection = conn
                            command.CommandText = "SELECT * FROM tblsources WHERE Sor_Status ='Available'"
                            adapt.SelectCommand = command
                            'erase dataset
                            records.Clear()
                            'fill again
                            adapt.Fill(records, "SorflhtList")


                            For Each row As DataRow In records.Tables("SorflhtList").Rows
                                Flights.cmborigin.Items.Add(row("Sor_Name"))
                            Next


                            conn.Close()
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            conn.Close()
                        End Try
                        conn.Close()

                        Main_Menu.loadFlInfotable()
                    Catch ex As Exception
                        MsgBox(ex.ToString)
                        MessageBox.Show("Missing required fields.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        conn.Close()
                    End Try

                End If
            End If

        Else
            MsgBox("Error Update: Origin Database Records Missing")
        End If
    End Sub

    Private Sub dtgsources_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dtgsources.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    

    
   
End Class