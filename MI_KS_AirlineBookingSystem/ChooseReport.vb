Public Class ChooseReport

 
    Private Sub btnflighttktreport_Click(sender As Object, e As EventArgs) Handles btnflighttktreport.Click

        reporting.Show()
        reporting.BringToFront()
    End Sub

    Private Sub btnsales_Click(sender As Object, e As EventArgs) Handles btnsales.Click

        SALESReporting.Show()
        SALESReporting.BringToFront()
    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        PaymentRecords.Show()
        PaymentRecords.BringToFront()
    End Sub
End Class