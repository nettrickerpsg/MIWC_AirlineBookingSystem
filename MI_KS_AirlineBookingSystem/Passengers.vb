Public Class Passengers

    Private Sub Passengers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbgender.DropDownStyle = ComboBoxStyle.DropDownList
        autopnrID()
        loadpastable()
        'txtresult.Visible = False
        ' txttktres.Visible = False
        'txtpassres.Visible = False

    End Sub

    Public Sub autopnrID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(PNR_ID) FROM tblpassenger"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "passsengerList")

            Dim maxEmpId As Long = 0
            If records.Tables("passsengerList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("passsengerList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("passsengerList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtpassid.Text = "PNR000001"
            Else
                txtpassid.Text = "PNR" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Sub loadpastable()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT * FROM tblpassenger"
            adapt.SelectCommand = command
            tblpass.Clear()
            adapt.Fill(tblpass)
            dgvpass.DataSource = tblpass
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Sub reload()

        txttktid.Text = "TKT000000"
        txtresult.Clear()
        txtpassid.Clear()
        txtsur.Clear()
        txtfirst.Clear()
        txtmid.Clear()
        txtext.Clear()
        txtmail.Clear()
        txtphone.Clear()
        txtpassport.Clear()
        txtpassres.Clear()
        txttktres.Clear()
        txttktid.Enabled = True
        txtcount.Clear()
        cmbgender.SelectedItem = "Select"
        autopnrID()
        loadpastable()
    End Sub

    Private Sub txttktid_TextChanged(sender As Object, e As EventArgs) Handles txttktid.TextChanged
        updatetkt()


    End Sub
    Sub updatetkt()
        txtpassres.Clear()
        txttktres.Clear()
        conn.Close()
        Opencon()
        Try
            command.Connection = conn
            command.CommandText = "SELECT * FROM tbltktinfo LEFT JOIN tblpassenger ON tbltktinfo.TKT_ID = tblpassenger.TKT_ID WHERE tbltktinfo.TKT_ID='" & txttktid.Text & "'"
            adapt.SelectCommand = command
            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "tkt66result")


            'bind id result
            txttktres.DataBindings.Add("Text", records, "tkt66result.TKT_ID")
            'clear bind
            txttktres.DataBindings.Clear()

            txtpassres.DataBindings.Add("Text", records, "tkt66result.PNR_ID")
            txtpassres.DataBindings.Clear()

            If txttktid.Text = txttktres.Text Then
                picnotfound.Visible = False
                picfound.Visible = True
                
            Else
                picnotfound.Visible = True
                picfound.Visible = False
            End If
            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            'MsgBox("Error Input")
            
            conn.Close()
        End Try
    End Sub
    
    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        
        If txtpassres.Text <> "" Then
            MsgBox("Passenger Record Already Exists")
        ElseIf picnotfound.Visible = True Then
            MsgBox("Enter Valid Ticket ID")
        Else
            If String.IsNullOrEmpty(txtsur.Text) OrElse String.IsNullOrEmpty(txtfirst.Text) OrElse String.IsNullOrEmpty(txtmail.Text) OrElse
            String.IsNullOrEmpty(txtphone.Text) OrElse String.IsNullOrEmpty(txtpassport.Text) OrElse
            String.IsNullOrEmpty(txtcount.Text) OrElse cmbgender.SelectedItem = "Select" Then
                MessageBox.Show("Please fill up all required fields.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then

                    'Open Connection
                    Opencon()
                    Try
                        command.Connection = conn
                        'command/query
                        command.CommandText = "INSERT INTO tblpassenger VALUES ('" & txtpassid.Text & "', '" & txttktid.Text & "', '" & txtsur.Text & "', '" &
                            txtfirst.Text & "', '" & txtmid.Text & "' , '" & txtext.Text & "',  '" & cmbgender.SelectedItem & "', '" &
                            txtpassport.Text & "', '" & txtcount.Text & "', '" & txtmail.Text & "', '" & txtphone.Text & "')"
                        'execute query and non query
                        command.ExecuteNonQuery()
                        txttktid.Enabled = False
                        MsgBox("Passenger Successfully Recorded")
                        conn.Close()
                        loadpastable()

                        'Clear 

                    Catch ex As Exception
                        'MsgBox(ex.ToString)
                        MessageBox.Show("Passenger Record Error or Passenger Record Already Exists.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        conn.Close()
                    End Try

                End If
            End If
            
        End If
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        searchpnr()
        searchpnr()
    End Sub

    Sub searchpnr()
        conn.Close()
        reload()
        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Passenger ID")
        Else
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tblpassenger WHERE PNR_ID='" & txtsearch.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "PassSearchList")



                'bind id result
                txtresult.DataBindings.Add("Text", records, "PassSearchList.PNR_ID")
                'clear bind
                txtresult.DataBindings.Clear()

                Try

                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tblpassenger WHERE PNR_ID='" & txtsearch.Text & "'"
                    adapt.SelectCommand = command
                    tblpass.Clear()
                    adapt.Fill(tblpass)
                    dgvpass.DataSource = tblpass


                Catch ex As Exception
                    MsgBox(ex.ToString)
                    conn.Close()
                End Try

                If txtresult.Text = "" Then
                    MsgBox("No Record Found")
                Else

                    'bind
                    txtpassid.DataBindings.Add("Text", records, "PassSearchList.PNR_ID")
                    'clear bind
                    txtpassid.DataBindings.Clear()

                    


                    txtsur.DataBindings.Add("Text", records, "PassSearchList.Pnr_LName")
                    txtsur.DataBindings.Clear()

                    txtfirst.DataBindings.Add("Text", records, "PassSearchList.Pnr_FName")
                    txtfirst.DataBindings.Clear()

                    txtmid.DataBindings.Add("Text", records, "PassSearchList.Pnr_MName")
                    txtmid.DataBindings.Clear()

                    txtext.DataBindings.Add("Text", records, "PassSearchList.Pnr_ExtName")
                    txtext.DataBindings.Clear()

                    cmbgender.DataBindings.Add("Text", records, "PassSearchList.Pnr_Gender")
                    cmbgender.DataBindings.Clear()

                    txtpassport.DataBindings.Add("Text", records, "PassSearchList.Pnr_Passport_Num")
                    txtpassport.DataBindings.Clear()

                    txtcount.DataBindings.Add("Text", records, "PassSearchList.Pnr_Nationality")
                    txtcount.DataBindings.Clear()

                    txtmail.DataBindings.Add("Text", records, "PassSearchList.Pnr_Emaill")
                    txtmail.DataBindings.Clear()

                    txtphone.DataBindings.Add("Text", records, "PassSearchList.Pnr_Phone")
                    txtphone.DataBindings.Clear()

                    txttktid.DataBindings.Add("Text", records, "PassSearchList.TKT_ID")
                    'clear bind
                    txttktid.DataBindings.Clear()

                    'bind id result
                    txtresult.DataBindings.Add("Text", records, "PassSearchList.PNR_ID")
                    'clear bind
                    txtresult.DataBindings.Clear()
                End If

                conn.Close()
            Catch ex As Exception
                MsgBox(ex.ToString)
                'MsgBox("Record Not Found")
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click

        


        If picnotfound.Visible = True Then
            MsgBox("Enter Valid Ticket ID")
        ElseIf txtpassid.Text <> txtresult.Text Then
            MsgBox("Error update: Pasenger Database Records Missing")
        Else
            If String.IsNullOrEmpty(txtsur.Text) OrElse String.IsNullOrEmpty(txtfirst.Text) OrElse String.IsNullOrEmpty(txtmail.Text) OrElse
            String.IsNullOrEmpty(txtphone.Text) OrElse String.IsNullOrEmpty(txtpassport.Text) OrElse
            String.IsNullOrEmpty(txtcount.Text) OrElse cmbgender.SelectedItem = "Select" Then
                MessageBox.Show("Missing required fields.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then

                    'Open Connection
                    Opencon()
                    Try
                        command.Connection = conn
                        'command/query
                        command.CommandText = "UPDATE tblpassenger SET TKT_ID = '" & txttktid.Text & "', Pnr_LName = '" & txtsur.Text & "', Pnr_FName =  '" &
                            txtfirst.Text & "', Pnr_MName = '" & txtmid.Text & "' , Pnr_ExtName ='" & txtext.Text & "',  Pnr_Gender ='" & cmbgender.SelectedItem & "', Pnr_Passport_Num ='" &
                            txtpassport.Text & "', Pnr_Nationality ='" & txtcount.Text & "', Pnr_Emaill ='" & txtmail.Text & "',  Pnr_Phone ='" & txtphone.Text & "' WHERE PNR_ID = '" & txtpassid.Text & "'"
                        'execute query and non query
                        command.ExecuteNonQuery()
                        MsgBox("Passenger Successfully Updated")
                        Try

                            command.Connection = conn
                            command.CommandText = "SELECT * FROM tblpassenger WHERE PNR_ID='" & txtpassid.Text & "'"
                            adapt.SelectCommand = command
                            tblpass.Clear()
                            adapt.Fill(tblpass)
                            dgvpass.DataSource = tblpass


                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            conn.Close()
                        End Try
                        conn.Close()

                    Catch ex As Exception
                        ' MsgBox(ex.ToString)
                        MsgBox("Passenger Record Error or Already Exists!")
                        conn.Close()
                    End Try


                End If
            End If
            
        End If
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        reload()
    End Sub

   
    Private Sub Passengers_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to close this window?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
            reload()
            txtsearch.Clear()
        End If
    End Sub

    
End Class