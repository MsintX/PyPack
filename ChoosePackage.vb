Public Class ChoosePackage
    Private Async Sub ChooseWindow_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Await Task.Delay(100)
        MessageBox.Show("非常抱歉，由于PyInstaller限制，您无法自定义产物类型" & Environment.NewLine & "并且，由于PyPack的框架（Windows Forms）仅可在 Windows 运行，所以构建产物会确定为 .exe 应用程序。", "非常抱歉")
        Me.Hide()
        OutputWindow.Show()
    End Sub

    Private Sub NextButton_Click(sender As Object, e As EventArgs) Handles NextButton.Click
        MessageBox.Show("扎啤吧怎么点到的", "！？开挂？！")
        Application.Exit()
    End Sub
    Private Sub ChooseWindow_Closed(sender As Object, e As EventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
End Class