<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.emailBtn = New System.Windows.Forms.Label()
        Me.lastBtn = New System.Windows.Forms.Label()
        Me.firstBtn = New System.Windows.Forms.Label()
        Me.signBtn = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(372, 86)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(173, 22)
        Me.TextBox1.TabIndex = 0
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(372, 128)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(173, 22)
        Me.TextBox2.TabIndex = 0
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(372, 167)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(173, 22)
        Me.TextBox3.TabIndex = 0
        '
        'emailBtn
        '
        Me.emailBtn.AutoSize = True
        Me.emailBtn.Location = New System.Drawing.Point(256, 167)
        Me.emailBtn.Name = "emailBtn"
        Me.emailBtn.Size = New System.Drawing.Size(41, 16)
        Me.emailBtn.TabIndex = 2
        Me.emailBtn.Text = "Email"
        '
        'lastBtn
        '
        Me.lastBtn.AutoSize = True
        Me.lastBtn.Location = New System.Drawing.Point(256, 128)
        Me.lastBtn.Name = "lastBtn"
        Me.lastBtn.Size = New System.Drawing.Size(72, 16)
        Me.lastBtn.TabIndex = 2
        Me.lastBtn.Text = "Last Name"
        '
        'firstBtn
        '
        Me.firstBtn.AutoSize = True
        Me.firstBtn.Location = New System.Drawing.Point(256, 86)
        Me.firstBtn.Name = "firstBtn"
        Me.firstBtn.Size = New System.Drawing.Size(72, 16)
        Me.firstBtn.TabIndex = 2
        Me.firstBtn.Text = "First Name"
        '
        'signBtn
        '
        Me.signBtn.Location = New System.Drawing.Point(417, 223)
        Me.signBtn.Name = "signBtn"
        Me.signBtn.Size = New System.Drawing.Size(77, 25)
        Me.signBtn.TabIndex = 3
        Me.signBtn.Text = "Sign In"
        Me.signBtn.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.signBtn)
        Me.Controls.Add(Me.firstBtn)
        Me.Controls.Add(Me.lastBtn)
        Me.Controls.Add(Me.emailBtn)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.TextBox1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents emailBtn As Label
    Friend WithEvents lastBtn As Label
    Friend WithEvents firstBtn As Label
    Friend WithEvents signBtn As Button
End Class
