
Imports System.Drawing.Printing

Public Class TicketPreview

    Private Sub txtpassname_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtpassname.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtflightid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtflightid.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtsource_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtsource.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtdes_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdes.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtdepdate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdepdate.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtdeptime_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdeptime.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtpassname2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtpassname2.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtflightid2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtflightid2.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtsource2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtsource2.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtdes2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdes2.KeyPress
        e.Handled = True
    End Sub

    Private Sub txtdepdate2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdepdate2.KeyPress
        e.Handled = True
    End Sub


    Private Sub txtdeptime2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdeptime2.KeyPress
        e.Handled = True
    End Sub

    

   
   
   

    Private Sub TicketPreview_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        TicketPrinting.BringToFront()
    End Sub
End Class