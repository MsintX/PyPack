Public Class DefaultWindow
    Private Sub DefaultWindow_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim UserName = Environment.UserName()
        TipsLabel.Text = "欢迎，" & UserName & "！"
    End Sub
    Private Sub TipsLabel_Click(sender As Object, e As EventArgs) Handles TipsLabel.Click
        Dim URL = "https://www.bilibili.com/video/BV1GJ411x7h7/?spm_id_from=333.337.search-card.all.click"
        MessageBox.Show("恭喜你发现了彩蛋！点击'确定'即可触发！", "彩蛋")
        Try
            Process.Start(New ProcessStartInfo(URL) With {
                .UseShellExecute = True
            })
        Catch ex As Exception
            MessageBox.Show("触发失败了（这真的是坏消息吗。。。），这是报错：\n" & ex.Message)
        End Try
    End Sub

    Private Sub OpenSourceBtn_Click(sender As Object, e As EventArgs) Handles OpenSourceBtn.Click
        ChoosePackage.Show()
        Me.Hide()
    End Sub

    Private Sub ClickMeLinkLabel_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles ClickMeLinkLabel.LinkClicked
        Dim NewLine = Environment.NewLine
        MessageBox.Show("这里是PyPack的使用说明呐！！" & NewLine & NewLine & "在使用PyPack前，一定要确认PyInstall存在哦！" & NewLine & NewLine & "在开始流程后，此向导会引导你进行构建哦！", "使用说明")
    End Sub

    Private Sub DefaultWindow_Closed(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub
End Class
