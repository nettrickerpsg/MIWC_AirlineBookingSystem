
Public Class addemployee
    Dim position As String
    Private Sub addemployee_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        autoID()
        txtresult.Visible = False
        cmbpos.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Sub reload()

        txtempid.Clear()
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
        cmbpos.SelectedItem = "Select"
        autoID()
    End Sub

    Public Sub autoID()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(EMP_ID) FROM tblemployee"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "EMList")

            Dim maxEmpId As Long = 0
            If records.Tables("EMList").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("EMList").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("EMList").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtempid.Text = "EMP000001"
            Else
                txtempid.Text = "EMP" & (maxEmpId + 1).ToString("D6")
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
            String.IsNullOrEmpty(txtreg.Text) OrElse String.IsNullOrEmpty(txtcount.Text) OrElse cmbpos.SelectedItem = "Select" Then
            MessageBox.Show("Please fill up all required fields.", "Record Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then


                'Open Connection
                Opencon()
                Try
                    command.Connection = conn
                    'command/query
                    command.CommandText = "INSERT INTO tblemployee VALUES ('" & txtempid.Text & "', '" & txtsur.Text & "', '" &
                        txtfirst.Text & "', '" & txtmid.Text & "' , '" & txtext.Text & "', '" & txtmail.Text & "', '" & txtphone.Text & "', '" &
                        txtstreet.Text & "', '" & txtcity.Text & "', '" & txtreg.Text & "', '" & txtcount.Text & "',  '" & cmbpos.SelectedItem & "')"
                    'execute query and non query
                    command.ExecuteNonQuery()
                    MsgBox("Record Successfully Added")
                    conn.Close()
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

   

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        reload()
        If txtsearch.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Employee ID")
        Else
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tblemployee WHERE EMP_ID='" & txtsearch.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "EMList")


                'bind id result
                txtresult.DataBindings.Add("Text", records, "EMList.EMP_ID")
                'clear bind
                txtresult.DataBindings.Clear()

                If txtresult.Text = "" Then
                    MsgBox("No Record Found")
                Else
                    txtresult.Clear()
                    'bind
                    txtempid.DataBindings.Add("Text", records, "EMList.EMP_ID")
                    'clear bind
                    txtempid.DataBindings.Clear()

                    txtsur.DataBindings.Add("Text", records, "EMList.Emp_LName")
                    txtsur.DataBindings.Clear()

                    txtfirst.DataBindings.Add("Text", records, "EMList.Emp_FName")
                    txtfirst.DataBindings.Clear()

                    txtmid.DataBindings.Add("Text", records, "EMList.Emp_MName")
                    txtmid.DataBindings.Clear()

                    txtext.DataBindings.Add("Text", records, "EMList.Emp_ExtName")
                    txtext.DataBindings.Clear()

                    txtmail.DataBindings.Add("Text", records, "EMList.Emp_Emaill")
                    txtmail.DataBindings.Clear()

                    txtphone.DataBindings.Add("Text", records, "EMList.Emp_Phone")
                    txtphone.DataBindings.Clear()

                    txtstreet.DataBindings.Add("Text", records, "EMList.Emp_Street_Address")
                    txtstreet.DataBindings.Clear()

                    txtcity.DataBindings.Add("Text", records, "EMList.Emp_City")
                    txtcity.DataBindings.Clear()

                    txtreg.DataBindings.Add("Text", records, "EMList.Emp_StateRegion")
                    txtreg.DataBindings.Clear()

                    txtcount.DataBindings.Add("Text", records, "EMList.Emp_Country")
                    txtcount.DataBindings.Clear()

                    cmbpos.DataBindings.Add("Text", records, "EMList.Emp_Position")
                    cmbpos.DataBindings.Clear()

                    'bind id result
                    txtresult.DataBindings.Add("Text", records, "EMList.EMP_ID")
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
        If txtempid.Text = txtresult.Text Then
            If String.IsNullOrEmpty(txtsur.Text) OrElse String.IsNullOrEmpty(txtfirst.Text) OrElse String.IsNullOrEmpty(txtmail.Text) OrElse
            String.IsNullOrEmpty(txtphone.Text) OrElse String.IsNullOrEmpty(txtstreet.Text) OrElse String.IsNullOrEmpty(txtcity.Text) OrElse
            String.IsNullOrEmpty(txtreg.Text) OrElse String.IsNullOrEmpty(txtcount.Text) OrElse cmbpos.SelectedItem = "Select" Then
                MessageBox.Show("Missing required fields.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim result As DialogResult = MessageBox.Show("Are you sure you want to proceed?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then

                    'Open Connection
                    Opencon()
                    Try
                        command.Connection = conn
                        'command/query
                        command.CommandText = "UPDATE tblemployee SET Emp_LName = '" & txtsur.Text & "', Emp_FName = '" & txtfirst.Text & "', Emp_MName = '" &
                            txtmid.Text & "', Emp_ExtName = '" & txtext.Text & "' , Emp_Emaill = '" & txtmail.Text & "', Emp_Phone = '" &
                            txtphone.Text & "', Emp_Street_Address = '" & txtstreet.Text & "', Emp_City = '" & txtcity.Text & "', Emp_StateRegion = '" &
                            txtreg.Text & "', Emp_Country = '" & txtcount.Text & "', Emp_Position = '" & cmbpos.SelectedItem & "' WHERE EMP_ID ='" & txtempid.Text & "'"
                        'execute query and non query
                        command.ExecuteNonQuery()
                        MsgBox("Record Successfully Updated")
                        conn.Close()


                    Catch ex As Exception
                        ' MsgBox(ex.ToString)
                        MsgBox("Update Error or Already Exists!")
                        conn.Close()
                    End Try

                End If
            End If

            
        Else
            MsgBox("Error Update: Employee Database Records Missing")
        End If
    End Sub
End Class