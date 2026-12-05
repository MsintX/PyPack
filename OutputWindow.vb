Imports System.IO

Public Class OutputWindow
    Private Sub OutputWindow_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    Private Sub StartButton_Click(sender As Object, e As EventArgs) Handles StartButton.Click
        Dim scriptPath As String = SourceBox.Text.Trim()
        Dim distPath As String = SavePath.Text.Trim()

        If scriptPath = "" OrElse Not File.Exists(scriptPath) Then
            MessageBox.Show("请先选择有效的 Python 源文件")
            Return
        End If
        If distPath = "" Then
            MessageBox.Show("请先选择产物输出文件夹")
            Return
        End If

        Dim pythonExe As String = FindValidPython()
        If pythonExe = "" Then
            MessageBox.Show("未找到安装有 PyInstaller 的 Python 环境" & vbCrLf & "请确保已安装 Python，且运行过命令：pip install pyinstaller")
            Return
        End If

        Dim args As String =
    "-m PyInstaller -F -w """ & scriptPath & """ " &
    "--distpath """ & distPath & """ " &
    "--workpath """ & Path.Combine(distPath, "build") & """ " &
    "--specpath """ & distPath & """"

        Dim psi As New ProcessStartInfo()
        psi.FileName = pythonExe
        psi.Arguments = args
        psi.UseShellExecute = False
        psi.CreateNoWindow = True
        psi.WindowStyle = ProcessWindowStyle.Hidden
        psi.RedirectStandardOutput = True
        psi.RedirectStandardError = True
        psi.WorkingDirectory = Path.GetDirectoryName(scriptPath)

        StartButton.Enabled = False
        Dim NewLine = Environment.NewLine()
        MessageBox.Show("以下是构建信息，请确认：" & NewLine & NewLine & "源码路径：" & SourceBox.Text.Trim() & NewLine & "输出路径：" & SavePath.Text.Trim() & NewLine & NewLine & "确定构建吗？", "构建确认")
        Try
            Using proc As Process = Process.Start(psi)
                Dim stdout As String = proc.StandardOutput.ReadToEnd()
                Dim stderr As String = proc.StandardError.ReadToEnd()
                proc.WaitForExit()

                If proc.ExitCode = 0 Then
                    MessageBox.Show("构建已完成，请前往 " & distPath & " 寻找构建产物", "成功")
                    BuildedWindow.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("构建失败（退出码 " & proc.ExitCode & "）：" & vbCrLf & stderr, "失败")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("启动构建进程时出错：" & vbCrLf & ex.Message, "错误")
        Finally
            StartButton.Enabled = True
        End Try
    End Sub

    Private Function FindValidPython() As String
        Dim candidates As New List(Of String)

        ' 通过where获取
        Try
            Dim psiWhere As New ProcessStartInfo("where", "python.exe")
            psiWhere.UseShellExecute = False
            psiWhere.RedirectStandardOutput = True
            psiWhere.CreateNoWindow = True
            Using proc = Process.Start(psiWhere)
                Dim output = proc.StandardOutput.ReadToEnd()
                proc.WaitForExit()
                For Each line In output.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
                    Dim p = line.Trim()
                    ' 排除假python
                    If Not p.Contains("WindowsApps") Then
                        candidates.Add(p)
                    End If
                Next
            End Using
        Catch
        End Try

        ' 盲猜一些常见的绝对路径
        Dim userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
        candidates.Add(Path.Combine(userProfile, "AppData\Local\Programs\Python\Python312\python.exe"))
        candidates.Add(Path.Combine(userProfile, "AppData\Local\Programs\Python\Python311\python.exe"))
        candidates.Add(Path.Combine(userProfile, "AppData\Local\Programs\Python\Python310\python.exe"))
        candidates.Add(Path.Combine(userProfile, "AppData\Local\Python\bin\python.exe"))

        candidates.Add("C:\Python312\python.exe")
        candidates.Add("C:\Python311\python.exe")
        candidates.Add("C:\Python310\python.exe")

        For Each path In candidates
            If File.Exists(path) AndAlso HasPyInstaller(path) Then
                Return path
            End If
        Next

        Return "" ' 没找到
    End Function

    ''' <summary>
    ''' 验证指定的python是否能运行PyInstaller
    ''' </summary>
    Private Function HasPyInstaller(pythonExePath As String) As Boolean
        Try
            Dim psi As New ProcessStartInfo(pythonExePath, "-m PyInstaller --version")
            psi.UseShellExecute = False
            psi.CreateNoWindow = True
            psi.RedirectStandardOutput = True
            psi.RedirectStandardError = True

            Using proc = Process.Start(psi)
                proc.StandardOutput.ReadToEnd()
                proc.StandardError.ReadToEnd()
                proc.WaitForExit()
                Return proc.ExitCode = 0
            End Using
        Catch
            Return False
        End Try
    End Function

    Private Sub OutputWindow_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BrowseButton1_Click(sender As Object, e As EventArgs) Handles BrowseButton1.Click
        Using ofd As New OpenFileDialog()
            ofd.Title = "选择要构建的 Python 源文件"
            ofd.Filter = "Python 源文件|*.py|所有文件|*.*"
            If ofd.ShowDialog() = DialogResult.OK Then
                SourceBox.Text = ofd.FileName
            End If
        End Using
    End Sub

    Private Sub BrowseButton2_Click(sender As Object, e As EventArgs) Handles BrowseButton2.Click
        Using fbd As New FolderBrowserDialog()
            fbd.Description = "选择构建产物输出文件夹"
            fbd.ShowNewFolderButton = True
            fbd.AutoUpgradeEnabled = True ' True=现代explorer样式 False=旧树形
            If fbd.ShowDialog() = DialogResult.OK Then
                SavePath.Text = fbd.SelectedPath
            End If
        End Using
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles BrowseButton1.Click

    End Sub
End Class