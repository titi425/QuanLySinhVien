<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dangky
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_email = New System.Windows.Forms.TextBox()
        Me.btn_trove = New System.Windows.Forms.Button()
        Me.btn_dangky = New System.Windows.Forms.Button()
        Me.txt_password = New System.Windows.Forms.TextBox()
        Me.txt_fullname = New System.Windows.Forms.TextBox()
        Me.txt_username = New System.Windows.Forms.TextBox()
        Me.lbl_mk = New System.Windows.Forms.Label()
        Me.lbl_tendangnhap = New System.Windows.Forms.Label()
        Me.lbl_hovaten = New System.Windows.Forms.Label()
        Me.lbl_dangky = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 13.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label1.Location = New System.Drawing.Point(56, 400)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(144, 42)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "EMAIL"
        '
        'txt_email
        '
        Me.txt_email.Location = New System.Drawing.Point(482, 406)
        Me.txt_email.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txt_email.Multiline = True
        Me.txt_email.Name = "txt_email"
        Me.txt_email.Size = New System.Drawing.Size(584, 39)
        Me.txt_email.TabIndex = 20
        '
        'btn_trove
        '
        Me.btn_trove.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btn_trove.Font = New System.Drawing.Font("Times New Roman", 10.125!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btn_trove.Location = New System.Drawing.Point(784, 554)
        Me.btn_trove.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btn_trove.Name = "btn_trove"
        Me.btn_trove.Size = New System.Drawing.Size(214, 73)
        Me.btn_trove.TabIndex = 19
        Me.btn_trove.Text = "TRỞ VỀ"
        Me.btn_trove.UseVisualStyleBackColor = False
        '
        'btn_dangky
        '
        Me.btn_dangky.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btn_dangky.Font = New System.Drawing.Font("Times New Roman", 10.125!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.btn_dangky.Location = New System.Drawing.Point(478, 554)
        Me.btn_dangky.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btn_dangky.Name = "btn_dangky"
        Me.btn_dangky.Size = New System.Drawing.Size(214, 73)
        Me.btn_dangky.TabIndex = 18
        Me.btn_dangky.Text = "ĐĂNG KÝ"
        Me.btn_dangky.UseVisualStyleBackColor = False
        '
        'txt_password
        '
        Me.txt_password.Location = New System.Drawing.Point(478, 494)
        Me.txt_password.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txt_password.Multiline = True
        Me.txt_password.Name = "txt_password"
        Me.txt_password.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_password.Size = New System.Drawing.Size(584, 39)
        Me.txt_password.TabIndex = 17
        '
        'txt_fullname
        '
        Me.txt_fullname.Location = New System.Drawing.Point(482, 310)
        Me.txt_fullname.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txt_fullname.Multiline = True
        Me.txt_fullname.Name = "txt_fullname"
        Me.txt_fullname.Size = New System.Drawing.Size(584, 39)
        Me.txt_fullname.TabIndex = 16
        '
        'txt_username
        '
        Me.txt_username.Location = New System.Drawing.Point(478, 219)
        Me.txt_username.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txt_username.Multiline = True
        Me.txt_username.Name = "txt_username"
        Me.txt_username.Size = New System.Drawing.Size(584, 39)
        Me.txt_username.TabIndex = 15
        '
        'lbl_mk
        '
        Me.lbl_mk.AutoSize = True
        Me.lbl_mk.Font = New System.Drawing.Font("Times New Roman", 13.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.lbl_mk.Location = New System.Drawing.Point(56, 488)
        Me.lbl_mk.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_mk.Name = "lbl_mk"
        Me.lbl_mk.Size = New System.Drawing.Size(227, 42)
        Me.lbl_mk.TabIndex = 14
        Me.lbl_mk.Text = "PASSWORD"
        '
        'lbl_tendangnhap
        '
        Me.lbl_tendangnhap.AutoSize = True
        Me.lbl_tendangnhap.Font = New System.Drawing.Font("Times New Roman", 13.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.lbl_tendangnhap.Location = New System.Drawing.Point(56, 219)
        Me.lbl_tendangnhap.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_tendangnhap.Name = "lbl_tendangnhap"
        Me.lbl_tendangnhap.Size = New System.Drawing.Size(233, 42)
        Me.lbl_tendangnhap.TabIndex = 13
        Me.lbl_tendangnhap.Text = "USERNAME"
        '
        'lbl_hovaten
        '
        Me.lbl_hovaten.AutoSize = True
        Me.lbl_hovaten.Font = New System.Drawing.Font("Times New Roman", 13.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.lbl_hovaten.Location = New System.Drawing.Point(56, 310)
        Me.lbl_hovaten.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_hovaten.Name = "lbl_hovaten"
        Me.lbl_hovaten.Size = New System.Drawing.Size(240, 42)
        Me.lbl_hovaten.TabIndex = 12
        Me.lbl_hovaten.Text = "FULL NAME"
        '
        'lbl_dangky
        '
        Me.lbl_dangky.AutoSize = True
        Me.lbl_dangky.Font = New System.Drawing.Font("Times New Roman", 13.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.lbl_dangky.Location = New System.Drawing.Point(590, 60)
        Me.lbl_dangky.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_dangky.Name = "lbl_dangky"
        Me.lbl_dangky.Size = New System.Drawing.Size(193, 42)
        Me.lbl_dangky.TabIndex = 11
        Me.lbl_dangky.Text = "ĐĂNG KÝ"
        '
        'dangky
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1340, 806)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_email)
        Me.Controls.Add(Me.btn_trove)
        Me.Controls.Add(Me.btn_dangky)
        Me.Controls.Add(Me.txt_password)
        Me.Controls.Add(Me.txt_fullname)
        Me.Controls.Add(Me.txt_username)
        Me.Controls.Add(Me.lbl_mk)
        Me.Controls.Add(Me.lbl_tendangnhap)
        Me.Controls.Add(Me.lbl_hovaten)
        Me.Controls.Add(Me.lbl_dangky)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "dangky"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txt_email As TextBox
    Friend WithEvents btn_trove As Button
    Friend WithEvents btn_dangky As Button
    Friend WithEvents txt_password As TextBox
    Friend WithEvents txt_fullname As TextBox
    Friend WithEvents txt_username As TextBox
    Friend WithEvents lbl_mk As Label
    Friend WithEvents lbl_tendangnhap As Label
    Friend WithEvents lbl_hovaten As Label
    Friend WithEvents lbl_dangky As Label
End Class
