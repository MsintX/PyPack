Public Class BuildedWindow
    Private Sub BuildedWindow_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Application.Exit()
    End Sub

    Private Sub MenuButton_Click(sender As Object, e As EventArgs)
        Hide()
        DefaultWindow.Show()
    End Sub
End Class