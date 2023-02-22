Public Class Splash_Screen

    Private Sub Splash_Screen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Splash_Timer.Start()
    End Sub

    Private Sub Splash_Timer_Tick(sender As Object, e As EventArgs) Handles Splash_Timer.Tick
        If SplashProgressBar.Value = SplashProgressBar.Maximum Then
            Splash_Timer.Stop()
            Me.Hide()
            Login.Show()
        Else
            SplashProgressBar.PerformStep()
            splashpercentlabel.Text = SplashProgressBar.Value & ("%")
            airplanepic.Location = New Point(airplanepic.Location.X + 15, airplanepic.Location.Y - 15)

            If SplashProgressBar.Value >= 20 Then
                lblcurrentstats.Text = "Checking for updates..."
            End If
            If SplashProgressBar.Value >= 30 Then
                lblcurrentstats.Text = "Connecting Database..."
            End If
            If SplashProgressBar.Value >= 50 Then
                lblcurrentstats.Text = "Initializing Components..."
            End If
            If SplashProgressBar.Value >= 75 Then
                lblcurrentstats.Text = "Finishing up... Please wait..."
            End If
            If SplashProgressBar.Value >= 90 Then
                lblcurrentstats.Text = "System Sucessfully Loaded"
            End If
        End If
    End Sub

  
End Class