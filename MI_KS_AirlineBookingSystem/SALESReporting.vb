Imports Microsoft.Reporting.WinForms


Public Class SALESReporting

    Private Sub SALESReporting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        datepicker.Value = Date.Now
        datepicker.Format = DateTimePickerFormat.Custom
        datepicker.CustomFormat = "dd/MM/yyyy"

        ChooseReport.Hide()

    End Sub

    Sub loadsalesreport()

        Dim reportSales As ReportDataSource
        Me.Report_Viewer_Sales.RefreshReport()
        Try
            With Report_Viewer_Sales.LocalReport
                .ReportPath = Application.StartupPath & "\Reports\ReportSalesReport.rdlc"
                .DataSources.Clear()
                .SetParameters(New ReportParameter("ReportParameter2", "SALES REPORT - " & datepicker.Text))
            End With

            Dim dssales As New DataSet2

            Opencon()
            command.Connection = conn
            command.CommandText = "SELECT tbltransaction.TRN_ID AS Invoice_Number,Pay_Purpose AS Purpose, CONCAT(Trn_Date, ' ', Trn_Time) AS Date_Time, " & _
            "FLHT_ID AS Flight_ID, Pay_BC_Count AS BCT, Pay_EC_Count AS ECT, Pay_Mode AS Mode_of_Payment, " & _
            "Pay_Total  AS TOTAL, EMP_ID AS CASHIER,  PAY_ID AS Payment_ID FROM tbltransaction LEFT JOIN tblpayment ON tbltransaction.TRN_ID = tblpayment.TRN_ID WHERE Trn_Date ='" & datepicker.Text & "'"

            adapt.SelectCommand = command
            adapt.Fill(dssales.Tables("dtSalesReport"))
            conn.Close()

            reportSales = New ReportDataSource("SalesReportDataset", dssales.Tables("dtSalesReport"))
            Report_Viewer_Sales.LocalReport.DataSources.Add(reportSales)
            Report_Viewer_Sales.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)
            Report_Viewer_Sales.ZoomMode = ZoomMode.Percent
            Report_Viewer_Sales.ZoomPercent = 100

        Catch ex As Exception
            MsgBox(ex.ToString)
            conn.Close()
        End Try
    End Sub


    Private Sub btnlaodreport_Click(sender As Object, e As EventArgs) Handles btnlaodreport.Click
        loadsalesreport()
    End Sub
   
    Private Sub SALESReporting_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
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