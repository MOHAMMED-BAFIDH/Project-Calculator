<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.rbVal = New System.Windows.Forms.RadioButton()
        Me.rbSqer = New System.Windows.Forms.RadioButton()
        Me.rbRafa = New System.Windows.Forms.RadioButton()
        Me.rbMod = New System.Windows.Forms.RadioButton()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button4.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.Location = New System.Drawing.Point(263, 290)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(156, 42)
        Me.Button4.TabIndex = 39
        Me.Button4.Text = "الة حاسبة بسيطة"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button5.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.Location = New System.Drawing.Point(263, 216)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(147, 42)
        Me.Button5.TabIndex = 38
        Me.Button5.Text = "تنفيذ العملية"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.SeaGreen
        Me.GroupBox2.Controls.Add(Me.rbVal)
        Me.GroupBox2.Controls.Add(Me.rbSqer)
        Me.GroupBox2.Controls.Add(Me.rbRafa)
        Me.GroupBox2.Controls.Add(Me.rbMod)
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 39)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.GroupBox2.Size = New System.Drawing.Size(213, 250)
        Me.GroupBox2.TabIndex = 37
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "العمليات الحسابية"
        '
        'rbVal
        '
        Me.rbVal.AutoSize = True
        Me.rbVal.BackColor = System.Drawing.Color.SteelBlue
        Me.rbVal.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.rbVal.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbVal.Location = New System.Drawing.Point(73, 208)
        Me.rbVal.Name = "rbVal"
        Me.rbVal.Size = New System.Drawing.Size(130, 22)
        Me.rbVal.TabIndex = 3
        Me.rbVal.TabStop = True
        Me.rbVal.Text = "القيمة المطلقة"
        Me.rbVal.UseVisualStyleBackColor = False
        '
        'rbSqer
        '
        Me.rbSqer.AutoSize = True
        Me.rbSqer.BackColor = System.Drawing.Color.SteelBlue
        Me.rbSqer.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.rbSqer.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbSqer.Location = New System.Drawing.Point(86, 164)
        Me.rbSqer.Name = "rbSqer"
        Me.rbSqer.Size = New System.Drawing.Size(121, 22)
        Me.rbSqer.TabIndex = 2
        Me.rbSqer.TabStop = True
        Me.rbSqer.Text = "الجذرالتربيعي"
        Me.rbSqer.UseVisualStyleBackColor = False
        '
        'rbRafa
        '
        Me.rbRafa.AutoSize = True
        Me.rbRafa.BackColor = System.Drawing.Color.SteelBlue
        Me.rbRafa.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.rbRafa.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbRafa.Location = New System.Drawing.Point(82, 109)
        Me.rbRafa.Name = "rbRafa"
        Me.rbRafa.Size = New System.Drawing.Size(121, 22)
        Me.rbRafa.TabIndex = 1
        Me.rbRafa.TabStop = True
        Me.rbRafa.Text = "رفع لقوى (^)"
        Me.rbRafa.UseVisualStyleBackColor = False
        '
        'rbMod
        '
        Me.rbMod.AutoSize = True
        Me.rbMod.BackColor = System.Drawing.Color.SteelBlue
        Me.rbMod.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.rbMod.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbMod.Location = New System.Drawing.Point(51, 58)
        Me.rbMod.Name = "rbMod"
        Me.rbMod.Size = New System.Drawing.Size(155, 22)
        Me.rbMod.TabIndex = 0
        Me.rbMod.TabStop = True
        Me.rbMod.Text = "باقي القسمة (%)"
        Me.rbMod.UseVisualStyleBackColor = False
        '
        'TextBox3
        '
        Me.TextBox3.Enabled = False
        Me.TextBox3.Location = New System.Drawing.Point(263, 156)
        Me.TextBox3.Multiline = True
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(100, 25)
        Me.TextBox3.TabIndex = 45
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(263, 98)
        Me.TextBox2.Multiline = True
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(100, 25)
        Me.TextBox2.TabIndex = 44
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(263, 39)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(100, 25)
        Me.TextBox1.TabIndex = 43
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.SeaGreen
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.Label3.Location = New System.Drawing.Point(394, 151)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 25)
        Me.Label3.TabIndex = 42
        Me.Label3.Text = "النتيجة"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.SeaGreen
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.Label2.Location = New System.Drawing.Point(394, 93)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(150, 25)
        Me.Label2.TabIndex = 41
        Me.Label2.Text = "ادخل العدد الثاني"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.SeaGreen
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.Label1.Location = New System.Drawing.Point(394, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(140, 25)
        Me.Label1.TabIndex = 40
        Me.Label1.Text = "ادخل العدد الاول"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(549, 391)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.GroupBox2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form2"
        Me.Text = "الة حسبة متقدمة"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents rbVal As RadioButton
    Friend WithEvents rbSqer As RadioButton
    Friend WithEvents rbRafa As RadioButton
    Friend WithEvents rbMod As RadioButton
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
