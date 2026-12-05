<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DefaultWindow
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        TipsLabel = New Label()
        OpenSourceBtn = New Button()
        ClickMeLinkLabel = New LinkLabel()
        SuspendLayout()
        ' 
        ' TipsLabel
        ' 
        TipsLabel.AutoSize = True
        TipsLabel.Font = New Font("Microsoft YaHei UI", 18.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(134))
        TipsLabel.Location = New Point(12, 9)
        TipsLabel.Name = "TipsLabel"
        TipsLabel.Size = New Size(351, 31)
        TipsLabel.TabIndex = 0
        TipsLabel.Text = "我在等Load方法给我设定文本..."
        ' 
        ' OpenSourceBtn
        ' 
        OpenSourceBtn.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        OpenSourceBtn.Location = New Point(519, 306)
        OpenSourceBtn.Name = "OpenSourceBtn"
        OpenSourceBtn.Size = New Size(75, 23)
        OpenSourceBtn.TabIndex = 1
        OpenSourceBtn.Text = "下一步"
        OpenSourceBtn.UseVisualStyleBackColor = True
        ' 
        ' ClickMeLinkLabel
        ' 
        ClickMeLinkLabel.AutoSize = True
        ClickMeLinkLabel.Location = New Point(12, 40)
        ClickMeLinkLabel.Name = "ClickMeLinkLabel"
        ClickMeLinkLabel.Size = New Size(176, 17)
        ClickMeLinkLabel.TabIndex = 2
        ClickMeLinkLabel.TabStop = True
        ClickMeLinkLabel.Text = "初次使用一定要先看我呐！！！"
        ' 
        ' DefaultWindow
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 17.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(606, 341)
        Controls.Add(ClickMeLinkLabel)
        Controls.Add(OpenSourceBtn)
        Controls.Add(TipsLabel)
        Name = "DefaultWindow"
        Text = "PyPack"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TipsLabel As Label
    Friend WithEvents OpenSourceBtn As Button
    Friend WithEvents ClickMeLinkLabel As LinkLabel

End Class
