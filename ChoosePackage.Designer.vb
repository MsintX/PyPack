<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ChoosePackage
    Inherits System.Windows.Forms.Form

    'Form 重写 Dispose，以清理组件列表。
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        TipsLabel = New Label()
        ComboBox1 = New ComboBox()
        NextButton = New Button()
        SuspendLayout()
        ' 
        ' TipsLabel
        ' 
        TipsLabel.AutoSize = True
        TipsLabel.Font = New Font("Microsoft YaHei UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(134))
        TipsLabel.Location = New Point(12, 9)
        TipsLabel.Name = "TipsLabel"
        TipsLabel.Size = New Size(206, 31)
        TipsLabel.TabIndex = 0
        TipsLabel.Text = "选择产出的包格式"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Windows API 应用程序(.exe)", "Linux 可执行文件", "MacOS 可执行文件"})
        ComboBox1.Location = New Point(12, 59)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(206, 25)
        ComboBox1.TabIndex = 1
        ' 
        ' NextButton
        ' 
        NextButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        NextButton.Location = New Point(717, 421)
        NextButton.Name = "NextButton"
        NextButton.Size = New Size(75, 23)
        NextButton.TabIndex = 2
        NextButton.Text = "下一步"
        NextButton.UseVisualStyleBackColor = True
        ' 
        ' ChoosePackage
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(NextButton)
        Controls.Add(ComboBox1)
        Controls.Add(TipsLabel)
        Name = "ChoosePackage"
        Text = "BuildWindow"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TipsLabel As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents NextButton As Button
End Class
