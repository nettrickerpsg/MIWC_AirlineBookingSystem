Imports Microsoft.Reporting.WinForms

Public Class reporting

    Private Sub reporting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ChooseReport.Hide()

    End Sub

    Sub loadflightticketsreport()
        Dim reportFTDS As ReportDataSource
        Me.Report_ViewerFT.RefreshReport()
        Try
            With Report_ViewerFT.LocalReport
                .ReportPath = Application.StartupPath & "\Reports\ReportFlightTicket.rdlc"
                .DataSources.Clear()
                .SetParameters(New ReportParameter("ReportParameter1", txtflightID.Text & " TICKETS"))
            End With
            Dim dsflightticket As New DataSet1
            Opencon()
            command.Connection = conn
            command.CommandText = "SELECT tbltktinfo.TKT_ID, CONCAT(PNR_LName,' ',PNR_FName,' ',PNR_MName,' ',PNR_ExtName) " & _
            "AS Passenger_Name, Pnr_Passport_Num, Pnr_Nationality, Tkt_ReleaseCancel_Status FROM tbltktinfo LEFT JOIN " & _
            "tblpassenger ON tbltktinfo.TKT_ID = tblpassenger.TKT_ID LEFT JOIN tblflight ON " & _
            "tbltktinfo.FLHT_ID = tblflight.FLHT_ID WHERE tbltktinfo.FLHT_ID = '" & txtflightID.Text & "'"
            adapt.SelectCommand = command
            adapt.Fill(dsflightticket.Tables("dtFlightTickets"))
            conn.Close()

            reportFTDS = New ReportDataSource("FlightTicketDataSet", dsflightticket.Tables("dtFlightTickets"))
            Report_ViewerFT.LocalReport.DataSources.Add(reportFTDS)
            Report_ViewerFT.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
            Report_ViewerFT.ZoomMode = ZoomMode.Percent
            Report_ViewerFT.ZoomPercent = 100

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub

    Private Sub btnlaodreport_Click(sender As Object, e As EventArgs) Handles btnlaodreport.Click
        If txtflightID.Text = "" Then
            MsgBox("Enter Flight ID")
        Else
            loadflightticketsreport()
        End If
    End Sub

    Private Sub reporting_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to close this window?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            e.Cancel = True
        Else
            Me.Dispose()
            ChooseReport.Show()
            ChooseReport.BringToFront()
        End If
    End Sub
End Class