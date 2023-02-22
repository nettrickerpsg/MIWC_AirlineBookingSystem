

Public Class WebBrowsing

    Private Sub WebBrowse_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        WebViewBrowser.Dock = DockStyle.Fill
        WebViewBrowser.Navigate("https://www.bing.com")
    End Sub

    Private Sub btnenter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnenter.Click
        LoadingTime.Interval = 10000
        LoadingTime.Start()
        WebViewBrowser.Navigate(txtsearch.Text)
    End Sub

    Private Sub btnHome_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHome.Click
        WebViewBrowser.Navigate("https://www.bing.com")
    End Sub

    Private Sub btnForward_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnForward.Click
        WebViewBrowser.GoForward()
    End Sub

    Private Sub btnBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBackward.Click
        WebViewBrowser.GoBack()
    End Sub

    Private Sub btnRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        WebViewBrowser.Refresh()
    End Sub

    

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        If txtsearch.Text = "" Or txtsearch.Text = "https:/" Or txtsearch.Text = "https:" Or txtsearch.Text = "https" Then
            txtsearch.Text = "https://"
        End If
    End Sub

    Private Sub WebViewBrowser_DocumentCompleted(sender As Object, e As WebBrowserDocumentCompletedEventArgs) Handles WebViewBrowser.DocumentCompleted
        txtsearch.Text = WebViewBrowser.Url.ToString

        If WebViewBrowser.DocumentText.Length = 0 Then
            MessageBox.Show("No content was found on the page. Please check your internet connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub LoadingTime_Tick(sender As Object, e As EventArgs) Handles LoadingTime.Tick
        WebViewBrowser.Stop()
        LoadingTime.Stop()
    End Sub
End Class