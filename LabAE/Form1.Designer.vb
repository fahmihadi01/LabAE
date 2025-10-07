<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class login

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
        label = New Label()
        Label4 = New Label()
        linkregis = New LinkLabel()
        user = New TextBox()
        pass = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        btnlogin = New Button()
        SuspendLayout()
        ' 
        ' label
        ' 
        label.AutoSize = True
        label.Font = New Font("SF Pro Text", 10.2F)
        label.Location = New Point(237, 170)
        label.Name = "label"
        label.Size = New Size(91, 20)
        label.TabIndex = 1
        label.Text = "Username"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("SF Pro Text", 9F)
        Label4.Location = New Point(270, 251)
        Label4.Name = "Label4"
        Label4.Size = New Size(173, 18)
        Label4.TabIndex = 3
        Label4.Text = "Don't have an account?"
        ' 
        ' linkregis
        ' 
        linkregis.AutoSize = True
        linkregis.Font = New Font("SF Pro Text", 9F)
        linkregis.Location = New Point(443, 251)
        linkregis.Name = "linkregis"
        linkregis.Size = New Size(68, 18)
        linkregis.TabIndex = 4
        linkregis.TabStop = True
        linkregis.Text = "Register"
        ' 
        ' user
        ' 
        user.Font = New Font("SF Pro Text", 10.2F)
        user.Location = New Point(352, 167)
        user.Name = "user"
        user.Size = New Size(195, 28)
        user.TabIndex = 5
        ' 
        ' pass
        ' 
        pass.BackColor = SystemColors.Window
        pass.Font = New Font("SF Pro Text", 10.2F)
        pass.Location = New Point(352, 204)
        pass.Name = "pass"
        pass.Size = New Size(195, 28)
        pass.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("SF Pro Text", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(272, 94)
        Label2.Name = "Label2"
        Label2.Size = New Size(245, 27)
        Label2.TabIndex = 0
        Label2.Text = "Welcome, Engineers"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("SF Pro Text", 10.2F)
        Label3.Location = New Point(237, 207)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 20)
        Label3.TabIndex = 2
        Label3.Text = "Password"
        ' 
        ' btnlogin
        ' 
        btnlogin.Font = New Font("SF Pro Text", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnlogin.Location = New Point(321, 309)
        btnlogin.Name = "btnlogin"
        btnlogin.Size = New Size(148, 35)
        btnlogin.TabIndex = 7
        btnlogin.Text = "Login"
        btnlogin.UseVisualStyleBackColor = True
        ' 
        ' login
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnlogin)
        Controls.Add(pass)
        Controls.Add(user)
        Controls.Add(linkregis)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(label)
        Controls.Add(Label2)
        Name = "login"
        Text = "LOGIN"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents label As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents linkregis As LinkLabel
    Friend WithEvents user As TextBox
    Friend WithEvents pass As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnlogin As Button

End Class
