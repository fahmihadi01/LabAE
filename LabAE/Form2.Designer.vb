<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class register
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        TextBox4 = New TextBox()
        ComboBox1 = New ComboBox()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("SF Pro Text", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(331, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(102, 27)
        Label1.TabIndex = 0
        Label1.Text = "Register"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("SF Pro Text", 10.2F)
        Label2.Location = New Point(216, 130)
        Label2.Name = "Label2"
        Label2.Size = New Size(42, 20)
        Label2.TabIndex = 1
        Label2.Text = "NIM"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("SF Pro Text", 10.2F)
        Label3.Location = New Point(216, 168)
        Label3.Name = "Label3"
        Label3.Size = New Size(128, 20)
        Label3.TabIndex = 2
        Label3.Text = "Nama Lengkap"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("SF Pro Text", 10.2F)
        Label4.Location = New Point(216, 206)
        Label4.Name = "Label4"
        Label4.Size = New Size(51, 20)
        Label4.TabIndex = 3
        Label4.Text = "Kelas"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("SF Pro Text", 10.2F)
        Label5.Location = New Point(216, 244)
        Label5.Name = "Label5"
        Label5.Size = New Size(76, 20)
        Label5.TabIndex = 4
        Label5.Text = "No. Koin"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("SF Pro Text", 10.2F)
        Label6.Location = New Point(217, 281)
        Label6.Name = "Label6"
        Label6.Size = New Size(60, 20)
        Label6.TabIndex = 5
        Label6.Text = "Status"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("SF Pro Text", 10.2F)
        TextBox1.Location = New Point(370, 128)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(199, 28)
        TextBox1.TabIndex = 6
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("SF Pro Text", 10.2F)
        TextBox2.Location = New Point(370, 165)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(199, 28)
        TextBox2.TabIndex = 7
        ' 
        ' TextBox3
        ' 
        TextBox3.Font = New Font("SF Pro Text", 10.2F)
        TextBox3.Location = New Point(370, 202)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(199, 28)
        TextBox3.TabIndex = 8
        ' 
        ' TextBox4
        ' 
        TextBox4.Font = New Font("SF Pro Text", 10.2F)
        TextBox4.Location = New Point(370, 240)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(199, 28)
        TextBox4.TabIndex = 9
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("SF Pro Text", 10.2F)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Mahasiswa Aktif", "Alumni"})
        ComboBox1.Location = New Point(370, 279)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(199, 28)
        ComboBox1.TabIndex = 10
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("SF Pro Text", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(331, 341)
        Button1.Name = "Button1"
        Button1.Size = New Size(122, 43)
        Button1.TabIndex = 11
        Button1.Text = "Register"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' register
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button1)
        Controls.Add(ComboBox1)
        Controls.Add(TextBox4)
        Controls.Add(TextBox3)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "register"
        Text = "Register"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Button1 As Button
End Class
