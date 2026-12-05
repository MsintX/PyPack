<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OutputWindow
    Inherits System.Windows.Forms.Form

    'Form 重写 Dispose，以清理组件列表。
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

    'Windows 窗体设计器所必需的
    Private components As System.ComponentModel.IContainer

    '注意: 以下过程是 Windows 窗体设计器所必需的
    '可以使用 Windows 窗体设计器修改它。  
    '不要使用代码编辑器修改它。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        TipsLabel = New Label()
        SavePath = New TextBox()
        BrowseButton2 = New Button()
        StartButton = New Button()
        Label1 = New Label()
        BrowseButton1 = New Button()
        SourceBox = New TextBox()
        SuspendLayout()
        ' 
        ' TipsLabel
        ' 
        TipsLabel.AutoSize = True
        TipsLabel.Font = New Font("Microsoft YaHei UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(134))
        TipsLabel.Location = New Point(12, 9)
        TipsLabel.Name = "TipsLabel"
        TipsLabel.Size = New Size(191, 38)
        TipsLabel.TabIndex = 0
        TipsLabel.Text = "选择产物路径"
        ' 
        ' SavePath
        ' 
        SavePath.Location = New Point(12, 156)
        SavePath.Name = "SavePath"
        SavePath.Size = New Size(189, 23)
        SavePath.TabIndex = 1
        ' 
        ' BrowseButton2
        ' 
        BrowseButton2.Location = New Point(207, 156)
        BrowseButton2.Name = "BrowseButton2"
        BrowseButton2.Size = New Size(75, 23)
        BrowseButton2.TabIndex = 2
        BrowseButton2.Text = "浏览..."
        BrowseButton2.UseVisualStyleBackColor = True
        ' 
        ' StartButton
        ' 
        StartButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        StartButton.Location = New Point(713, 415)
        StartButton.Name = "StartButton"
        StartButton.Size = New Size(75, 23)
        StartButton.TabIndex = 3
        StartButton.Text = "开始构建"
        StartButton.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft YaHei UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(134))
        Label1.Location = New Point(12, 115)
        Label1.Name = "Label1"
        Label1.Size = New Size(249, 38)
        Label1.TabIndex = 4
        Label1.Text = "选择产物输出路径"
        ' 
        ' BrowseButton1
        ' 
        BrowseButton1.Location = New Point(207, 60)
        BrowseButton1.Name = "BrowseButton1"
        BrowseButton1.Size = New Size(75, 23)
        BrowseButton1.TabIndex = 6
        BrowseButton1.Text = "浏览..."
        BrowseButton1.UseVisualStyleBackColor = True
        ' 
        ' SourceBox
        ' 
        SourceBox.Location = New Point(12, 60)
        SourceBox.Name = "SourceBox"
        SourceBox.Size = New Size(189, 23)
        SourceBox.TabIndex = 5
        ' 
        ' OutputWindow
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BrowseButton1)
        Controls.Add(SourceBox)
        Controls.Add(Label1)
        Controls.Add(StartButton)
        Controls.Add(BrowseButton2)
        Controls.Add(SavePath)
        Controls.Add(TipsLabel)
        Name = "OutputWindow"
        Text = "OutputWindow"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TipsLabel As Label
    Friend WithEvents SavePath As TextBox
    Friend WithEvents BrowseButton2 As Button
    Friend WithEvents StartButton As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents BrowseButton1 As Button
    Friend WithEvents SourceBox As TextBox
End Class
