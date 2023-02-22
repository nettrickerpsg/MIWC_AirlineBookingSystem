Public Class More

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        BuyTicket.Show()
        BuyTicket.BringToFront()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        transaction.Show()
        transaction.BringToFront()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TicketPrinting.Show()
        TicketPrinting.BringToFront()

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        TicketCancellation.Show()
        TicketCancellation.BringToFront()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Passengers.Show()
        Passengers.BringToFront()

    End Sub
End Class