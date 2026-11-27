<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class hallsAndSeats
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
        Button2 = New Button()
        Label7 = New Label()
        Label6 = New Label()
        Panel5 = New Panel()
        Panel4 = New Panel()
        Panel3 = New Panel()
        Panel2 = New Panel()
        Label5 = New Label()
        Label3 = New Label()
        Label1 = New Label()
        PictureBox106 = New PictureBox()
        Button1 = New Button()
        time = New Label()
        Label2 = New Label()
        Label4 = New Label()
        Panel1 = New Panel()
        PictureBox104 = New PictureBox()
        CType(PictureBox106, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox104, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(701, 151)
        Button2.Name = "Button2"
        Button2.Size = New Size(205, 31)
        Button2.TabIndex = 21
        Button2.Text = "تأكيد أختيار المقاعد"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(515, 155)
        Label7.Name = "Label7"
        Label7.RightToLeft = RightToLeft.Yes
        Label7.Size = New Size(36, 20)
        Label7.TabIndex = 19
        Label7.Text = "متاح"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(371, 155)
        Label6.Name = "Label6"
        Label6.RightToLeft = RightToLeft.Yes
        Label6.Size = New Size(50, 20)
        Label6.TabIndex = 20
        Label6.Text = "محجوز"
        ' 
        ' Panel5
        ' 
        Panel5.Location = New Point(418, 930)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(982, 71)
        Panel5.TabIndex = 15
        ' 
        ' Panel4
        ' 
        Panel4.Location = New Point(289, 747)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(1152, 144)
        Panel4.TabIndex = 16
        ' 
        ' Panel3
        ' 
        Panel3.Location = New Point(219, 469)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1152, 216)
        Panel3.TabIndex = 17
        ' 
        ' Panel2
        ' 
        Panel2.Location = New Point(132, 202)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1286, 236)
        Panel2.TabIndex = 18
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(29, 834)
        Label5.Name = "Label5"
        Label5.Size = New Size(19, 20)
        Label5.TabIndex = 11
        Label5.Text = "A"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(29, 505)
        Label3.Name = "Label3"
        Label3.Size = New Size(18, 20)
        Label3.TabIndex = 12
        Label3.Text = "C"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(29, 202)
        Label1.Name = "Label1"
        Label1.Size = New Size(20, 20)
        Label1.TabIndex = 13
        Label1.Text = "D"
        ' 
        ' PictureBox106
        ' 
        PictureBox106.Image = My.Resources.Resources.setsAva
        PictureBox106.Location = New Point(453, 139)
        PictureBox106.Name = "PictureBox106"
        PictureBox106.Size = New Size(44, 43)
        PictureBox106.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox106.TabIndex = 9
        PictureBox106.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(1305, 82)
        Button1.Name = "Button1"
        Button1.Size = New Size(84, 25)
        Button1.TabIndex = 4
        Button1.Text = "end"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' time
        ' 
        time.AutoSize = True
        time.Location = New Point(1317, 39)
        time.Name = "time"
        time.Size = New Size(53, 20)
        time.TabIndex = 1
        time.Text = "Label4"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Black", 48F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(588, 0)
        Label2.Name = "Label2"
        Label2.RightToLeft = RightToLeft.Yes
        Label2.Size = New Size(330, 86)
        Label2.TabIndex = 1
        Label2.Text = "أدارة الأفلام"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(29, 684)
        Label4.Name = "Label4"
        Label4.Size = New Size(18, 20)
        Label4.TabIndex = 14
        Label4.Text = "B"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(time)
        Panel1.Controls.Add(Label2)
        Panel1.Location = New Point(1, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1543, 121)
        Panel1.TabIndex = 8
        ' 
        ' PictureBox104
        ' 
        PictureBox104.Image = My.Resources.Resources.setsBooking
        PictureBox104.Location = New Point(298, 139)
        PictureBox104.Name = "PictureBox104"
        PictureBox104.Size = New Size(44, 43)
        PictureBox104.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox104.TabIndex = 10
        PictureBox104.TabStop = False
        ' 
        ' hallsAndSeats
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveBorder
        ClientSize = New Size(1547, 1026)
        Controls.Add(Button2)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Panel5)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(PictureBox106)
        Controls.Add(Label4)
        Controls.Add(Panel1)
        Controls.Add(PictureBox104)
        FormBorderStyle = FormBorderStyle.None
        Name = "hallsAndSeats"
        StartPosition = FormStartPosition.CenterScreen
        Text = "hallsAndSeats"
        CType(PictureBox106, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox104, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button2 As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox106 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents time As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox104 As PictureBox
End Class
