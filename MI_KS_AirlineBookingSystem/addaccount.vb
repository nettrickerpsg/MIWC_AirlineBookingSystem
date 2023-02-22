Imports System.Net.Mail

Public Class addaccount

    Private Sub addaccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        autoGen()
        txtrsempid.Visible = False
        txtrsuser.Visible = False
        txtsearchrs.Visible = False


    End Sub

    Sub reload()
        txtlogid.Clear()
        txtempid.Clear()
        txtpassword.Clear()
        txtusername.Clear()
        txtconfirm.Clear()
        txtrsuser.Clear()
        txtrsempid.Clear()
        chkshowpass.Checked = False
        autoGen()
    End Sub

    Public Sub autoGen()
        Opencon()
        Try

            command.Connection = conn
            command.CommandText = "SELECT COUNT(LOG_ID) FROM tbllogcred"
            adapt.SelectCommand = command

            'erase dataset
            records.Clear()
            'fill again
            adapt.Fill(records, "Rets")

            Dim maxEmpId As Long = 0
            If records.Tables("Rets").Rows.Count > 0 AndAlso Not IsDBNull(records.Tables("Rets").Rows(0)(0)) Then
                maxEmpId = CLng(records.Tables("Rets").Rows(0)(0))
            End If

            If maxEmpId = 0 Then
                txtlogid.Text = "ACC000001"
            Else
                txtlogid.Text = "ACC" & (maxEmpId + 1).ToString("D6")
            End If

            conn.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try

    End Sub

    
    Private Sub btncreate_Click(sender As Object, e As EventArgs) Handles btncreate.Click
        If txtempid.Text.Trim().Length = 0 Then
            MsgBox("Missing Employee ID")
        ElseIf txtusername.Text.Trim().Length = 0 Then
            MsgBox("Missing Username")
        ElseIf txtpassword.Text.Trim().Length = 0 Then
            MsgBox("Missing Password")
        ElseIf txtconfirm.Text.Trim().Length = 0 Then
            MsgBox("Re-type Password")
        Else
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT Log_Username FROM tbllogcred WHERE Log_Username = '" & txtusername.Text & "'"
                adapt.SelectCommand = command
                records.Clear()
                adapt.Fill(records, "Rets")

                txtrsuser.DataBindings.Add("Text", records, "Rets.Log_Username")
                txtrsuser.DataBindings.Clear()

                If txtrsuser.Text = txtusername.Text Then
                    MsgBox("Username is already taken")
                Else
                    txtrsuser.Clear()

                    Try
                        command.Connection = conn
                        command.CommandText = "SELECT EMP_ID FROM tbllogcred WHERE EMP_ID = '" & txtempid.Text & "'"
                        adapt.SelectCommand = command
                        records.Clear()
                        adapt.Fill(records, "Rets")

                        txtrsempid.DataBindings.Add("Text", records, "Rets.EMP_ID")
                        txtrsempid.DataBindings.Clear()

                        If txtrsempid.Text = txtempid.Text Then
                            MsgBox("Employee Already Have An Account")
                        Else
                            txtrsempid.Clear()
                            If txtpassword.Text = txtconfirm.Text Then
                                'Open Connection

                                Try
                                    command.Connection = conn
                                    'command/query
                                    command.CommandText = "INSERT INTO tbllogcred VALUES ('" & txtlogid.Text & "', '" & txtempid.Text & "', '" &
                                        txtusername.Text & "', '" & txtpassword.Text & "')"
                                    'execute query and non query
                                    command.ExecuteNonQuery()
                                    MsgBox("Account Successfully Created")
                                    conn.Close()
                                    reload()
                                    'Clear 

                                Catch ex As Exception
                                    'MsgBox(ex.ToString)
                                    MsgBox("Create Account Error: Account Already Exists or Invalid Employee ID!")
                                    conn.Close()
                                End Try
                            Else
                                MsgBox("Passwords Don't Match")
                            End If
                        End If

                        conn.Close()
                    Catch ex As Exception
                        MsgBox(ex.ToString)
                        'MsgBox("Create Account Error")
                        conn.Close()
                    End Try
                End If

                conn.Close()
            Catch ex As Exception
                MsgBox(ex.ToString)
                'MsgBox("Create Account Error")
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnreload_Click(sender As Object, e As EventArgs) Handles btnreload.Click
        reload()
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        If txtempid.Text.Trim().Length = 0 Then
            MsgBox("Please Enter Employee ID")
        Else
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT * FROM tbllogcred WHERE EMP_ID='" & txtempid.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "Rets")


                'bind id result
                txtsearchrs.DataBindings.Add("Text", records, "Rets.EMP_ID")
                'clear bind
                txtsearchrs.DataBindings.Clear()

                If txtsearchrs.Text = "" Then
                    MsgBox("No Account Found")
                Else
                    txtsearchrs.Clear()
                    'bind
                    txtempid.DataBindings.Add("Text", records, "Rets.EMP_ID")
                    'clear bind
                    txtempid.DataBindings.Clear()

                    txtlogid.DataBindings.Add("Text", records, "Rets.LOG_ID")
                    txtlogid.DataBindings.Clear()

                    txtusername.DataBindings.Add("Text", records, "Rets.Log_Username")
                    txtusername.DataBindings.Clear()

                    txtpassword.DataBindings.Add("Text", records, "Rets.Log_Password")
                    txtpassword.DataBindings.Clear()

                    txtconfirm.DataBindings.Add("Text", records, "Rets.Log_Password")
                    txtconfirm.DataBindings.Clear()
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
        If txtempid.Text.Trim().Length = 0 Then
            MsgBox("Missing Employee ID")
        ElseIf txtusername.Text.Trim().Length = 0 Then
            MsgBox("Missing Username")
        ElseIf txtpassword.Text.Trim().Length = 0 Then
            MsgBox("Missing Password")
        ElseIf txtconfirm.Text.Trim().Length = 0 Then
            MsgBox("Re-type Password")
        Else
            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT Log_Username FROM tbllogcred WHERE Log_Username = '" & txtusername.Text & "'"
                adapt.SelectCommand = command
                records.Clear()
                adapt.Fill(records, "Rets")

                txtrsuser.DataBindings.Add("Text", records, "Rets.Log_Username")
                txtrsuser.DataBindings.Clear()

                If txtrsuser.Text = txtusername.Text Then
                    MsgBox("Username is already taken")
                Else
                    txtrsuser.Clear()
                    If txtpassword.Text = txtconfirm.Text Then
                        Try
                            command.Connection = conn
                            'command/query
                            command.CommandText = "UPDATE tbllogcred SET Log_Username = '" & txtusername.Text & "', Log_Password = '" & txtpassword.Text & "' WHERE LOG_ID ='" & txtlogid.Text & "'"


                            'execute query and non query
                            command.ExecuteNonQuery()
                            MsgBox("Account Successfully Updated")
                            conn.Close()
                            reload()
                            'Clear 

                        Catch ex As Exception
                            'MsgBox(ex.ToString)
                            MsgBox("Update Account Error: Account Already Exists or Invalid Employee ID!")
                            conn.Close()
                        End Try
                    Else
                        MsgBox("Passwords Don't Match")
                    End If
                End If

                conn.Close()
            Catch ex As Exception
                MsgBox(ex.ToString)
                'MsgBox("Create Account Error")
                conn.Close()
            End Try
        End If
    End Sub

    

    Private Sub chkshowpass_CheckStateChanged(sender As Object, e As EventArgs) Handles chkshowpass.CheckStateChanged
        If chkshowpass.Checked = True Then
            txtpassword.UseSystemPasswordChar = False
            txtconfirm.UseSystemPasswordChar = False
        Else
            txtpassword.UseSystemPasswordChar = True
            txtconfirm.UseSystemPasswordChar = True
        End If
    End Sub
End Class