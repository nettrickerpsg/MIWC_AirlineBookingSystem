<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WebBrowsing
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnForward = New System.Windows.Forms.Button()
        Me.btnBackward = New System.Windows.Forms.Button()
        Me.btnHome = New System.Windows.Forms.Button()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.btnenter = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.WebViewBrowser = New System.Windows.Forms.WebBrowser()
        Me.LoadingTime = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.SlateBlue
        Me.Panel1.Controls.Add(Me.btnRefresh)
        Me.Panel1.Controls.Add(Me.btnForward)
        Me.Panel1.Controls.Add(Me.btnBackward)
        Me.Panel1.Controls.Add(Me.btnHome)
        Me.Panel1.Controls.Add(Me.txtsearch)
        Me.Panel1.Controls.Add(Me.btnenter)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Location = New System.Drawing.Point(-1, -1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(835, 517)
        Me.Panel1.TabIndex = 0
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.BackColor = System.Drawing.Color.LightCyan
        Me.btnRefresh.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.refresh__2_
        Me.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefresh.Location = New System.Drawing.Point(705, 20)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(33, 33)
        Me.btnRefresh.TabIndex = 6
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'btnForward
        '
        Me.btnForward.BackColor = System.Drawing.Color.LightCyan
        Me.btnForward.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.right_arrow__1_
        Me.btnForward.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnForward.Location = New System.Drawing.Point(88, 20)
        Me.btnForward.Name = "btnForward"
        Me.btnForward.Size = New System.Drawing.Size(33, 33)
        Me.btnForward.TabIndex = 5
        Me.btnForward.UseVisualStyleBackColor = False
        '
        'btnBackward
        '
        Me.btnBackward.BackColor = System.Drawing.Color.LightCyan
        Me.btnBackward.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.arrow
        Me.btnBackward.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBackward.Location = New System.Drawing.Point(49, 20)
        Me.btnBackward.Name = "btnBackward"
        Me.btnBackward.Size = New System.Drawing.Size(33, 33)
        Me.btnBackward.TabIndex = 4
        Me.btnBackward.UseVisualStyleBackColor = False
        '
        'btnHome
        '
        Me.btnHome.BackColor = System.Drawing.Color.LightCyan
        Me.btnHome.BackgroundImage = Global.MI_KS_AirlineBookingSystem.My.Resources.Resources.home__3_
        Me.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnHome.Location = New System.Drawing.Point(13, 20)
        Me.btnHome.Name = "btnHome"
        Me.btnHome.Size = New System.Drawing.Size(33, 33)
        Me.btnHome.TabIndex = 3
        Me.btnHome.UseVisualStyleBackColor = False
        '
        'txtsearch
        '
        Me.txtsearch.AcceptsReturn = True
        Me.txtsearch.AcceptsTab = True
        Me.txtsearch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtsearch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.txtsearch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.AllSystemSources
        Me.txtsearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsearch.Location = New System.Drawing.Point(131, 21)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(569, 31)
        Me.txtsearch.TabIndex = 2
        Me.txtsearch.Text = "https://www.bing.com"
        '
        'btnenter
        '
        Me.btnenter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnenter.Location = New System.Drawing.Point(744, 20)
        Me.btnenter.Name = "btnenter"
        Me.btnenter.Size = New System.Drawing.Size(75, 33)
        Me.btnenter.TabIndex = 1
        Me.btnenter.Text = "Go"
        Me.btnenter.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.Controls.Add(Me.WebViewBrowser)
        Me.Panel2.Location = New System.Drawing.Point(13, 66)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(806, 434)
        Me.Panel2.TabIndex = 0
        '
        'WebViewBrowser
        '
        Me.WebViewBrowser.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.WebViewBrowser.Location = New System.Drawing.Point(0, 0)
        Me.WebViewBrowser.MinimumSize = New System.Drawing.Size(20, 20)
        Me.WebViewBrowser.Name = "WebViewBrowser"
        Me.WebViewBrowser.ScriptErrorsSuppressed = True
        Me.WebViewBrowser.Size = New System.Drawing.Size(806, 434)
        Me.WebViewBrowser.TabIndex = 0
        '
        'LoadingTime
        '
        Me.LoadingTime.Interval = 10000
        '
        'WebBrowsing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(830, 511)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "WebBrowsing"
        Me.Text = "MI_KS-AirlineBookingSystem (Login)"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnForward As System.Windows.Forms.Button
    Friend WithEvents btnBackward As System.Windows.Forms.Button
    Friend WithEvents btnHome As System.Windows.Forms.Button
    Friend WithEvents txtsearch As System.Windows.Forms.TextBox
    Friend WithEvents btnenter As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents WebViewBrowser As System.Windows.Forms.WebBrowser
    Friend WithEvents LoadingTime As System.Windows.Forms.Timer
End Class
