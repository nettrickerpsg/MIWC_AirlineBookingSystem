Public Class Login

    
    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtpassrs.Visible = False
        txtuserrs.Visible = False
        txtresemp.Visible = False
        txtrespos.Visible = False
        txtreslname.Visible = False
        txtresfname.Visible = False

        ' txtresemp.Clear()
        '  txtrespos.Clear()
        ' txtresfname.Clear()
        ' txtreslname.Clear()

    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        
            Opencon()
            Try
                command.Connection = conn
            command.CommandText = "SELECT Log_Username, Log_Password, Emp_Position, Emp_FName, Emp_LName, tbllogcred.EMP_ID FROM tbllogcred  " & _
            "INNER JOIN tblemployee ON tbllogcred.EMP_ID = tblemployee.EMP_ID WHERE Log_Username = '" & txtuser.Text & "' AND Log_Password = '" & txtpass.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "List")
                'bind id result
            txtuserrs.DataBindings.Add("Text", records, "List.Log_Username")
                'clear bind
            txtuserrs.DataBindings.Clear()

            txtpassrs.DataBindings.Add("Text", records, "List.Log_Password")
            txtpassrs.DataBindings.Clear()

            txtresemp.DataBindings.Add("Text", records, "List.EMP_ID")
            txtresemp.DataBindings.Clear()

            txtrespos.DataBindings.Add("Text", records, "List.Emp_Position")
            txtrespos.DataBindings.Clear()

            txtresfname.DataBindings.Add("Text", records, "List.Emp_FName")
            txtresfname.DataBindings.Clear()

            txtreslname.DataBindings.Add("Text", records, "List.Emp_LName")
            txtreslname.DataBindings.Clear()


            If txtuser.Text = "superadmin" And txtpass.Text = "code1234" Then
                Me.Hide()
                txtuser.Clear()
                txtpass.Clear()
                conn.Close()
                Main_Menu.Show()
                Main_Menu.Text = "MI_KS-AirlineBookingSystem.Build.Version.1.0.0.0 (32 bit, Windows) Profile: SUPERADMIN"
                Main_Menu.lblwelcome.Text = "Welcome Back, Super Administrator!"
                Main_Menu.txtpos.Text = "Super Administrator"
                Main_Menu.txtempid.Text = "SUPERADMIN"
                addaccount.Dispose()
                addemployee.Dispose()

            ElseIf txtuserrs.Text = "" And txtpassrs.Text = "" Or txtuserrs.Text = "" Or txtpassrs.Text = "" Then
                MsgBox("Invalid Username or Password")
            ElseIf txtpass.Text = txtpassrs.Text And txtuser.Text = txtuserrs.Text Then
                conn.Close()
                Main_Menu.Text = "MI_KS-AirlineBookingSystem.Build.Version.1.0.0.0 (32 bit, Windows) Profile: " & txtrespos.Text & ""
                Main_Menu.lblwelcome.Text = "Welcome Back, " & txtrespos.Text & " " & txtresfname.Text & " " & txtreslname.Text & "!"
                Main_Menu.txtpos.Text = txtrespos.Text
                Main_Menu.txtempid.Text = txtresemp.Text
                addaccount.Dispose()
                addemployee.Dispose()

                Me.Hide()

                If Main_Menu.txtpos.Text = "Reservationist" Then
                    Main_Menu.panelflights.Enabled = False
                    Main_Menu.panalorigins.Enabled = False
                    Main_Menu.paneldes.Enabled = False
                    Main_Menu.panelplanes.Enabled = False
                    Main_Menu.panelreports.Enabled = False
                    Main_Menu.paneltkt.Enabled = False

                ElseIf Main_Menu.txtpos.Text = "Head Reservationist" Then
                    Main_Menu.panelflights.Enabled = False
                    Main_Menu.panalorigins.Enabled = False
                    Main_Menu.paneldes.Enabled = False
                    Main_Menu.panelplanes.Enabled = False


                ElseIf Main_Menu.txtpos.Text = "Customer Service" Then
                    Main_Menu.panelflights.Enabled = False
                    Main_Menu.panalorigins.Enabled = False
                    Main_Menu.paneldes.Enabled = False
                    Main_Menu.panelplanes.Enabled = False

                ElseIf Main_Menu.txtpos.Text = "Flight Manager" Then
                    Main_Menu.panelbuytkt.Enabled = False
                    Main_Menu.paneltkt.Enabled = False
                    Main_Menu.picmore.Enabled = False

                ElseIf Main_Menu.txtpos.Text = "Check-in Agent" Then
                    Main_Menu.panelbuytkt.Enabled = False
                    Main_Menu.paneltkt.Enabled = False
                    Main_Menu.picmore.Enabled = False
                    Main_Menu.panelflights.Enabled = False
                    Main_Menu.panalorigins.Enabled = False
                    Main_Menu.paneldes.Enabled = False
                    Main_Menu.panelplanes.Enabled = False


                End If

                Main_Menu.Show()
                txtuser.Clear()
                txtpass.Clear()
                txtpassrs.Clear()
                txtuserrs.Clear()

                conn.Close()

            End If

            conn.Close()
        Catch ex As Exception
            'MsgBox(ex.ToString)
            MsgBox("Invalid Username or Password")
                conn.Close()
            End Try

            

    End Sub


    Private Sub chkshowpass_CheckStateChanged(sender As Object, e As EventArgs) Handles chkshowpass.CheckStateChanged
        If chkshowpass.Checked = True Then
            txtpass.UseSystemPasswordChar = False
        Else
            txtpass.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub txtuser_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtuser.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then



            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT Log_Username, Log_Password, Emp_Position, Emp_FName, Emp_LName, tbllogcred.EMP_ID FROM tbllogcred  " & _
                "INNER JOIN tblemployee ON tbllogcred.EMP_ID = tblemployee.EMP_ID WHERE Log_Username = '" & txtuser.Text & "' AND Log_Password = '" & txtpass.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "List")
                'bind id result
                txtuserrs.DataBindings.Add("Text", records, "List.Log_Username")
                'clear bind
                txtuserrs.DataBindings.Clear()

                txtpassrs.DataBindings.Add("Text", records, "List.Log_Password")
                txtpassrs.DataBindings.Clear()

                txtresemp.DataBindings.Add("Text", records, "List.EMP_ID")
                txtresemp.DataBindings.Clear()

                txtrespos.DataBindings.Add("Text", records, "List.Emp_Position")
                txtrespos.DataBindings.Clear()

                txtresfname.DataBindings.Add("Text", records, "List.Emp_FName")
                txtresfname.DataBindings.Clear()

                txtreslname.DataBindings.Add("Text", records, "List.Emp_LName")
                txtreslname.DataBindings.Clear()


                If txtuser.Text = "superadmin" And txtpass.Text = "code1234" Then
                    Me.Hide()
                    txtuser.Clear()
                    txtpass.Clear()
                    conn.Close()
                    Main_Menu.Show()
                    Main_Menu.Text = "MI_KS-AirlineBookingSystem.Build.Version.1.0.0.0 (32 bit, Windows) Profile: SUPERADMIN"
                    Main_Menu.lblwelcome.Text = "Welcome Back, Super Administrator!"
                    Main_Menu.txtpos.Text = "Super Administrator"
                    Main_Menu.txtempid.Text = "SUPERADMIN"
                    addaccount.Dispose()
                    addemployee.Dispose()

                ElseIf txtuserrs.Text = "" And txtpassrs.Text = "" Or txtuserrs.Text = "" Or txtpassrs.Text = "" Then
                    MsgBox("Invalid Username or Password")
                ElseIf txtpass.Text = txtpassrs.Text And txtuser.Text = txtuserrs.Text Then
                    conn.Close()
                    Main_Menu.Text = "MI_KS-AirlineBookingSystem.Build.Version.1.0.0.0 (32 bit, Windows) Profile: " & txtrespos.Text & ""
                    Main_Menu.lblwelcome.Text = "Welcome Back, " & txtrespos.Text & " " & txtresfname.Text & " " & txtreslname.Text & "!"
                    Main_Menu.txtpos.Text = txtrespos.Text
                    Main_Menu.txtempid.Text = txtresemp.Text
                    addaccount.Dispose()
                    addemployee.Dispose()
                    Me.Hide()

                    If Main_Menu.txtpos.Text = "Reservationist" Then
                        Main_Menu.panelflights.Enabled = False
                        Main_Menu.panalorigins.Enabled = False
                        Main_Menu.paneldes.Enabled = False
                        Main_Menu.panelplanes.Enabled = False
                        Main_Menu.panelreports.Enabled = False
                        Main_Menu.paneltkt.Enabled = False

                    ElseIf Main_Menu.txtpos.Text = "Head Reservationist" Then
                        Main_Menu.panelflights.Enabled = False
                        Main_Menu.panalorigins.Enabled = False
                        Main_Menu.paneldes.Enabled = False
                        Main_Menu.panelplanes.Enabled = False


                    ElseIf Main_Menu.txtpos.Text = "Customer Service" Then
                        Main_Menu.panelflights.Enabled = False
                        Main_Menu.panalorigins.Enabled = False
                        Main_Menu.paneldes.Enabled = False
                        Main_Menu.panelplanes.Enabled = False

                    ElseIf Main_Menu.txtpos.Text = "Flight Manager" Then
                        Main_Menu.panelbuytkt.Enabled = False
                        Main_Menu.paneltkt.Enabled = False
                        Main_Menu.picmore.Enabled = False

                    ElseIf Main_Menu.txtpos.Text = "Check-in Agent" Then
                        Main_Menu.panelbuytkt.Enabled = False
                        Main_Menu.paneltkt.Enabled = False
                        Main_Menu.picmore.Enabled = False
                        Main_Menu.panelflights.Enabled = False
                        Main_Menu.panalorigins.Enabled = False
                        Main_Menu.paneldes.Enabled = False
                        Main_Menu.panelplanes.Enabled = False
                        ChooseReport.btnsales.Enabled = False


                    End If

                    Main_Menu.Show()
                    txtuser.Clear()
                    txtpass.Clear()
                    txtpassrs.Clear()
                    txtuserrs.Clear()

                    conn.Close()

                End If

                conn.Close()
            Catch ex As Exception
                'MsgBox(ex.ToString)
                MsgBox("Invalid Username or Password")
                conn.Close()
            End Try




        End If

    End Sub

    Private Sub txtuser_TextChanged(sender As Object, e As EventArgs) Handles txtuser.TextChanged
        If txtuser.Text = "superadmin" And txtpass.Text = "code1234" Then
            btnaddemployee.Visible = True
            addaccount.btnsearch.Visible = True
            addaccount.btnupdate.Visible = True
        Else
            btnaddemployee.Visible = False
            addaccount.btnsearch.Visible = False
            addaccount.btnupdate.Visible = False
        End If

    End Sub

    Private Sub txtpass_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtpass.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then



            Opencon()
            Try
                command.Connection = conn
                command.CommandText = "SELECT Log_Username, Log_Password, Emp_Position, Emp_FName, Emp_LName, tbllogcred.EMP_ID FROM tbllogcred  " & _
                "INNER JOIN tblemployee ON tbllogcred.EMP_ID = tblemployee.EMP_ID WHERE Log_Username = '" & txtuser.Text & "' AND Log_Password = '" & txtpass.Text & "'"
                adapt.SelectCommand = command
                'erase dataset
                records.Clear()
                'fill again
                adapt.Fill(records, "List")
                'bind id result
                txtuserrs.DataBindings.Add("Text", records, "List.Log_Username")
                'clear bind
                txtuserrs.DataBindings.Clear()

                txtpassrs.DataBindings.Add("Text", records, "List.Log_Password")
                txtpassrs.DataBindings.Clear()

                txtresemp.DataBindings.Add("Text", records, "List.EMP_ID")
                txtresemp.DataBindings.Clear()

                txtrespos.DataBindings.Add("Text", records, "List.Emp_Position")
                txtrespos.DataBindings.Clear()

                txtresfname.DataBindings.Add("Text", records, "List.Emp_FName")
                txtresfname.DataBindings.Clear()

                txtreslname.DataBindings.Add("Text", records, "List.Emp_LName")
                txtreslname.DataBindings.Clear()


                If txtuser.Text = "superadmin" And txtpass.Text = "code1234" Then
                    Me.Hide()
                    txtuser.Clear()
                    txtpass.Clear()
                    conn.Close()
                    Main_Menu.Show()
                    Main_Menu.Text = "MI_KS-AirlineBookingSystem.Build.Version.1.0.0.0 (32 bit, Windows) Profile: SUPERADMIN"
                    Main_Menu.lblwelcome.Text = "Welcome Back, Super Administrator!"
                    Main_Menu.txtpos.Text = "Super Administrator"
                    Main_Menu.txtempid.Text = "SUPERADMIN"
                    addaccount.Dispose()
                    addemployee.Dispose()

                ElseIf txtuserrs.Text = "" And txtpassrs.Text = "" Or txtuserrs.Text = "" Or txtpassrs.Text = "" Then
                    MsgBox("Invalid Username or Password")
                ElseIf txtpass.Text = txtpassrs.Text And txtuser.Text = txtuserrs.Text Then
                    conn.Close()
                    Main_Menu.Text = "MI_KS-AirlineBookingSystem.Build.Version.1.0.0.0 (32 bit, Windows) Profile: " & txtrespos.Text & ""
                    Main_Menu.lblwelcome.Text = "Welcome Back, " & txtrespos.Text & " " & txtresfname.Text & " " & txtreslname.Text & "!"
                    Main_Menu.txtpos.Text = txtrespos.Text
                    Main_Menu.txtempid.Text = txtresemp.Text
                    addaccount.Dispose()
                    addemployee.Dispose()
                    Me.Hide()

                    If Main_Menu.txtpos.Text = "Reservationist" Then
                        Main_Menu.panelflights.Enabled = False
                        Main_Menu.panalorigins.Enabled = False
                        Main_Menu.paneldes.Enabled = False
                        Main_Menu.panelplanes.Enabled = False
                        Main_Menu.panelreports.Enabled = False
                        Main_Menu.paneltkt.Enabled = False

                    ElseIf Main_Menu.txtpos.Text = "Head Reservationist" Then
                        Main_Menu.panelflights.Enabled = False
                        Main_Menu.panalorigins.Enabled = False
                        Main_Menu.paneldes.Enabled = False
                        Main_Menu.panelplanes.Enabled = False


                    ElseIf Main_Menu.txtpos.Text = "Customer Service" Then
                        Main_Menu.panelflights.Enabled = False
                        Main_Menu.panalorigins.Enabled = False
                        Main_Menu.paneldes.Enabled = False
                        Main_Menu.panelplanes.Enabled = False

                    ElseIf Main_Menu.txtpos.Text = "Flight Manager" Then
                        Main_Menu.panelbuytkt.Enabled = False
                        Main_Menu.paneltkt.Enabled = False
                        Main_Menu.picmore.Enabled = False

                    ElseIf Main_Menu.txtpos.Text = "Check-in Agent" Then
                        Main_Menu.panelbuytkt.Enabled = False
                        Main_Menu.paneltkt.Enabled = False
                        Main_Menu.picmore.Enabled = False
                        Main_Menu.panelflights.Enabled = False
                        Main_Menu.panalorigins.Enabled = False
                        Main_Menu.paneldes.Enabled = False
                        Main_Menu.panelplanes.Enabled = False


                    End If

                    Main_Menu.Show()
                    txtuser.Clear()
                    txtpass.Clear()
                    txtpassrs.Clear()
                    txtuserrs.Clear()

                    conn.Close()

                End If

                conn.Close()
            Catch ex As Exception
                'MsgBox(ex.ToString)
                MsgBox("Invalid Username or Password")
                conn.Close()
            End Try

        End If
    End Sub

    Private Sub txtpass_TextChanged(sender As Object, e As EventArgs) Handles txtpass.TextChanged
        If txtuser.Text = "superadmin" And txtpass.Text = "code1234" Then
            btnaddemployee.Visible = True
            addaccount.btnsearch.Visible = True
            addaccount.btnupdate.Visible = True
        Else
            btnaddemployee.Visible = False
            addaccount.btnsearch.Visible = False
            addaccount.btnupdate.Visible = False
        End If
    End Sub

    Private Sub btnaddemployee_Click(sender As Object, e As EventArgs) Handles btnaddemployee.Click
        txtuser.Clear()
        txtpass.Clear()
        addemployee.Show()
    End Sub

    
    Private Sub btnregister_Click(sender As Object, e As EventArgs) Handles btnregister.Click
        addaccount.Show()
    End Sub

    Private Sub Login_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Splash_Screen.Close()
    End Sub

    
    Private Sub btnweb_Click(sender As Object, e As EventArgs) Handles btnweb.Click
        WebBrowsing.Show()
        WebBrowsing.BringToFront()
    End Sub
End Class