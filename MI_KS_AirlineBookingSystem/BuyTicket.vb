Public Class BuyTicket

    Sub reload()

        txtresult.Clear()
        txtcusid.Clear()
        txtsur.Clear()
        txtfirst.Clear()
        txtmid.Clear()
        txtext.Clear()
        txtmail.Clear()
        txtphone.Clear()
        txtstreet.Clear()
        txtcity.Clear()
        txtreg.Clear()
        txtcount.Clear()
        cmbgender.SelectedItem = "Select"
        autocusID()
        loadCUstable()
    End Sub

    Public Sub autocusID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(CUS_ID) FROM tblcustomer"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "cusList")

            Dim maxEmpId As Long = 0
            If records.Tables("cusList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("cusList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("cusList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtcusid.Text = "CUS000001"
            Else
                txtcusid.Text = "CUS" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub


    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If String.IsNullOrEmpty(txtsur.Text) OrElse String.IsNullOrEmpty(txtfirst.Text) OrElse String.IsNullOrEmpty(txtmail.Text) OrElse
            String.IsNullOrEmpty(txtphone.Text) OrElse String.IsNullOrEmpty(txtstreet.Text) OrElse String.IsNullOrEmpty(txtcity.Text) OrElse
            String.IsNullOrEmpty(txtreg.Text) OrElse String.IsNullOrEmpty(txtcount.Text) OrElse cmbgender.SelectedItem = "Select" Then
            MessageBox.Show("Please fill up all required fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then

                'Open Connection
                Opencon()
                Try
                    command.Connection = conn
                    'command/query
                    command.CommandText = "INSERT INTO tblcustomer VALUES ('" & txtcusid.Text & "', '" & txtsur.Text & "', '" &
                        txtfirst.Text & "', '" & txtmid.Text & "' , '" & txtext.Text & "',  '" & cmbgender.SelectedItem & "', '" & txtmail.Text & "', '" & txtphone.Text & "', '" &
                        txtstreet.Text & "', '" & txtcity.Text & "', '" & txtreg.Text & "', '" & txtcount.Text & "')"
                    'execute query and non query
                    command.ExecuteNonQuery()
                    MsgBox("Customer Record Successfully Recorded")
                    conn.Close()
                    loadCUstable()
                    reload()
                    'Clear 

                Catch ex As Exception
                    'MsgBox(ex.ToString)
                    MsgBox("Record Error or Already Exists!")
                    conn.Close()
                End Try

            End If
        End If


       
    End Sub

    Private Sub BuyTicket_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbgender.DropDownStyle = ComboBoxStyle.DropDownList
        autocusID()
        loadCUstable()
        txtresult.Visible = False

    End Sub


    Sub loadCUstable()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT * FROM tblcustomer"
            adapt.SelectCommand = command
            tblcus.Clear()
            adapt.Fill(tblcus)
            dgvcus.DataSource = tblcus
            conn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If txtcusid.Text = txtresult.Text Then
            If String.IsNullOrEmpty(txtsur.Text) OrElse String.IsNullOrEmpty(txtfirst.Text) OrElse String.IsNullOrEmpty(txtmail.Text) OrElse
            String.IsNullOrEmpty(txtphone.Text) OrElse String.IsNullOrEmpty(txtstreet.Text) OrElse String.IsNullOrEmpty(txtcity.Text) OrElse
            String.IsNullOrEmpty(txtreg.Text) OrElse String.IsNullOrEmpty(txtcount.Text) OrElse cmbgender.SelectedItem = "Select" Then
                MessageBox.Show("Missing required fields.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then

                    'Open Connection
                    Opencon()
                    Try
                        command.Connection = conn
                        'command/query
                        command.CommandText = "UPDATE tblcustomer SET Cus_LName = '" & txtsur.Text & "', Cus_FName = '" & txtfirst.Text & "', Cus_MName = '" &
                            txtmid.Text & "', Cus_ExtName = '" & txtext.Text & "' ,  Cus_Gender ='" & cmbgender.SelectedItem & "', Cus_Emaill = '" & txtmail.Text & "', Cus_Phone = '" &
                            txtphone.Text & "', Cus_Street_Address = '" & txtstreet.Text & "', Cus_City = '" & txtcity.Text & "', Cus_StateRegion = '" &
                            txtreg.Text & "', Cus_Country = '" & txtcount.Text & "' WHERE CUS_ID ='" & txtcusid.Text & "'"
                        'execute query and non query
                        command.ExecuteNonQuery()
                        MsgBox("Customer Record Successfully Updated")
                        Try

                            command.Connection = conn
                            command.CommandText = "SELECT * FROM tblcustomer WHERE CUS_ID='" & txtresult.Text & "'"
                            adapt.SelectCommand = command
                            tblcus.Clear()
                            adapt.Fill(tblcus)
                            dgvcus.DataSource = tblcus


                        Catch ex As Exception
                            MsgBox(ex.ToString)
                            conn.Close()
                        End Try
                        conn.Close()

                        transaction.updatedcusinfo()

                    Catch ex As Exception
                        ' MsgBox(ex.ToString)
                        MsgBox("Customer Record Error or Already Exists!")
                        conn.Close()
                    End Try


                End If
            End If

           
        Else
            MsgBox("Error Update: Customer  Database Records Missing")
            conn.Close()
        End If
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        reload()
        txtsearch.Clear()
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        reload()
        conn.Close()
        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Customer ID")
        Else
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tblcustomer WHERE CUS_ID='" & txtsearch.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "CUSSList")



                'bind id result
                txtresult.DataBindings.Add("Text", records, "CUSSList.CUS_ID")
                'clear bind
                txtresult.DataBindings.Clear()

                Try

                    command.Connection = conn
                    command.CommandText = "SELECT * FROM tblcustomer WHERE CUS_ID='" & txtsearch.Text & "'"
                    adapt.SelectCommand = command
                    tblcus.Clear()
                    adapt.Fill(tblcus)
                    dgvcus.DataSource = tblcus


                Catch ex As Exception
                    MsgBox(ex.ToString)
                    conn.Close()
                End Try

                If txtresult.Text = "" Then
                    MsgBox("No Record Found")
                Else
                    txtresult.Clear()
                    'bind
                    txtcusid.DataBindings.Add("Text", records, "CUSSList.CUS_ID")
                    'clear bind
                    txtcusid.DataBindings.Clear()

                    txtsur.DataBindings.Add("Text", records, "CUSSList.Cus_LName")
                    txtsur.DataBindings.Clear()

                    txtfirst.DataBindings.Add("Text", records, "CUSSList.Cus_FName")
                    txtfirst.DataBindings.Clear()

                    txtmid.DataBindings.Add("Text", records, "CUSSList.Cus_MName")
                    txtmid.DataBindings.Clear()

                    txtext.DataBindings.Add("Text", records, "CUSSList.Cus_ExtName")
                    txtext.DataBindings.Clear()

                    txtmail.DataBindings.Add("Text", records, "CUSSList.Cus_Emaill")
                    txtmail.DataBindings.Clear()

                    txtphone.DataBindings.Add("Text", records, "CUSSList.Cus_Phone")
                    txtphone.DataBindings.Clear()

                    txtstreet.DataBindings.Add("Text", records, "CUSSList.Cus_Street_Address")
                    txtstreet.DataBindings.Clear()

                    txtcity.DataBindings.Add("Text", records, "CUSSList.Cus_City")
                    txtcity.DataBindings.Clear()

                    txtreg.DataBindings.Add("Text", records, "CUSSList.Cus_StateRegion")
                    txtreg.DataBindings.Clear()

                    txtcount.DataBindings.Add("Text", records, "CUSSList.Cus_Country")
                    txtcount.DataBindings.Clear()

                    cmbgender.DataBindings.Add("Text", records, "CUSSList.Cus_Gender")
                    cmbgender.DataBindings.Clear()

                    'bind id result
                    txtresult.DataBindings.Add("Text", records, "CUSSList.CUS_ID")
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

    Private Sub btnbuytkt_Click(sender As Object, e As EventArgs) Handles btnbuytkt.Click
        transaction.Show()
    End Sub

    Private Sub dgvcus_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles dgvcus.ColumnAdded
        e.Column.SortMode = DataGridViewColumnSortMode.NotSortable
    End Sub

    Private Sub BuyTicket_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to close this window?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
        End If
    End Sub
End Class