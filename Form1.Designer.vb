<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Panel1 = New Panel()
        time = New Label()
        logOut = New Button()
        Label2 = New Label()
        Label3 = New Label()
        role = New Label()
        userName = New Label()
        Label1 = New Label()
        Timer1 = New Timer(components)
        DataGridView1 = New DataGridView()
        Label4 = New Label()
        Panel2 = New Panel()
        Label6 = New Label()
        filmManage00 = New Label()
        userManage00 = New Label()
        cinemaInfo00 = New Label()
        dailyReports00 = New Label()
        bookingMovie00 = New Label()
        filmManage01 = New PictureBox()
        userManage01 = New PictureBox()
        PictureBox3 = New PictureBox()
        cinemaInfo01 = New PictureBox()
        dailyReports01 = New PictureBox()
        bookingMovie01 = New PictureBox()
        Label5 = New Label()
        PictureBox1 = New PictureBox()
        movieName = New Label()
        PictureBox2 = New PictureBox()
        Panel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(filmManage01, ComponentModel.ISupportInitialize).BeginInit()
        CType(userManage01, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(cinemaInfo01, ComponentModel.ISupportInitialize).BeginInit()
        CType(dailyReports01, ComponentModel.ISupportInitialize).BeginInit()
        CType(bookingMovie01, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(time)
        Panel1.Controls.Add(logOut)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(role)
        Panel1.Controls.Add(userName)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(1, 1)
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1350, 91)
        Panel1.TabIndex = 0
        ' 
        ' time
        ' 
        time.AutoSize = True
        time.Location = New Point(594, 71)
        time.Name = "time"
        time.Size = New Size(41, 15)
        time.TabIndex = 1
        time.Text = "Label4"
        ' 
        ' logOut
        ' 
        logOut.Cursor = Cursors.Hand
        logOut.ForeColor = SystemColors.ControlText
        logOut.Location = New Point(1228, 64)
        logOut.Margin = New Padding(3, 2, 3, 2)
        logOut.Name = "logOut"
        logOut.RightToLeft = RightToLeft.Yes
        logOut.Size = New Size(114, 22)
        logOut.TabIndex = 2
        logOut.Text = "تسجيل خروج"
        logOut.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 48F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(594, 2)
        Label2.Name = "Label2"
        Label2.Size = New Size(161, 86)
        Label2.TabIndex = 1
        Label2.Text = "SMS"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold)
        Label3.Location = New Point(1267, 26)
        Label3.Name = "Label3"
        Label3.RightToLeft = RightToLeft.Yes
        Label3.Size = New Size(85, 25)
        Label3.TabIndex = 1
        Label3.Text = "الصلاحية:"
        ' 
        ' role
        ' 
        role.AutoSize = True
        role.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold)
        role.Location = New Point(1141, 26)
        role.Name = "role"
        role.RightToLeft = RightToLeft.Yes
        role.Size = New Size(47, 25)
        role.TabIndex = 1
        role.Text = "role"
        ' 
        ' userName
        ' 
        userName.AutoSize = True
        userName.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold)
        userName.Location = New Point(1120, 5)
        userName.Name = "userName"
        userName.RightToLeft = RightToLeft.Yes
        userName.Size = New Size(109, 25)
        userName.TabIndex = 1
        userName.Text = "User Name"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold)
        Label1.Location = New Point(1227, 5)
        Label1.Name = "Label1"
        Label1.RightToLeft = RightToLeft.Yes
        Label1.Size = New Size(130, 25)
        Label1.TabIndex = 1
        Label1.Text = "أسم المستخدم:"
        ' 
        ' Timer1
        ' 
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = SystemColors.GrayText
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(497, 110)
        DataGridView1.Margin = New Padding(3, 2, 3, 2)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(326, 353)
        DataGridView1.TabIndex = 1
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(527, 93)
        Label4.Name = "Label4"
        Label4.Size = New Size(221, 15)
        Label4.TabIndex = 2
        Label4.Text = "عرض تقارير الأفلام المحجوزة وعدد الحجوزات"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = SystemColors.HotTrack
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(filmManage00)
        Panel2.Controls.Add(userManage00)
        Panel2.Controls.Add(cinemaInfo00)
        Panel2.Controls.Add(dailyReports00)
        Panel2.Controls.Add(bookingMovie00)
        Panel2.Controls.Add(filmManage01)
        Panel2.Controls.Add(userManage01)
        Panel2.Controls.Add(PictureBox3)
        Panel2.Controls.Add(cinemaInfo01)
        Panel2.Controls.Add(dailyReports01)
        Panel2.Controls.Add(bookingMovie01)
        Panel2.Location = New Point(1, 467)
        Panel2.Margin = New Padding(3, 2, 3, 2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1350, 118)
        Panel2.TabIndex = 3
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Cursor = Cursors.Hand
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(136, 92)
        Label6.Name = "Label6"
        Label6.Size = New Size(137, 21)
        Label6.TabIndex = 7
        Label6.Text = "إدارة جدول العروض"
        ' 
        ' filmManage00
        ' 
        filmManage00.AutoSize = True
        filmManage00.Cursor = Cursors.Hand
        filmManage00.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        filmManage00.Location = New Point(1004, 92)
        filmManage00.Name = "filmManage00"
        filmManage00.Size = New Size(83, 21)
        filmManage00.TabIndex = 7
        filmManage00.Text = "إدارة الأفلام"
        ' 
        ' userManage00
        ' 
        userManage00.AutoSize = True
        userManage00.Cursor = Cursors.Hand
        userManage00.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        userManage00.Location = New Point(296, 92)
        userManage00.Name = "userManage00"
        userManage00.Size = New Size(122, 21)
        userManage00.TabIndex = 7
        userManage00.Text = "إدارة المستخدمين"
        ' 
        ' cinemaInfo00
        ' 
        cinemaInfo00.AutoSize = True
        cinemaInfo00.Cursor = Cursors.Hand
        cinemaInfo00.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cinemaInfo00.Location = New Point(631, 92)
        cinemaInfo00.Name = "cinemaInfo00"
        cinemaInfo00.Size = New Size(118, 21)
        cinemaInfo00.TabIndex = 7
        cinemaInfo00.Text = "معلومات السينما"
        ' 
        ' dailyReports00
        ' 
        dailyReports00.AutoSize = True
        dailyReports00.Cursor = Cursors.Hand
        dailyReports00.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dailyReports00.Location = New Point(441, 92)
        dailyReports00.Name = "dailyReports00"
        dailyReports00.Size = New Size(144, 21)
        dailyReports00.TabIndex = 7
        dailyReports00.Text = "عرض التقارير اليومية"
        ' 
        ' bookingMovie00
        ' 
        bookingMovie00.AutoSize = True
        bookingMovie00.Cursor = Cursors.Hand
        bookingMovie00.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        bookingMovie00.Location = New Point(844, 91)
        bookingMovie00.Name = "bookingMovie00"
        bookingMovie00.RightToLeft = RightToLeft.Yes
        bookingMovie00.Size = New Size(66, 21)
        bookingMovie00.TabIndex = 7
        bookingMovie00.Text = "حجز فيلم"
        ' 
        ' filmManage01
        ' 
        filmManage01.Cursor = Cursors.Hand
        filmManage01.Image = CType(resources.GetObject("filmManage01.Image"), Image)
        filmManage01.Location = New Point(990, 11)
        filmManage01.Margin = New Padding(3, 2, 3, 2)
        filmManage01.Name = "filmManage01"
        filmManage01.Size = New Size(113, 78)
        filmManage01.SizeMode = PictureBoxSizeMode.Zoom
        filmManage01.TabIndex = 6
        filmManage01.TabStop = False
        ' 
        ' userManage01
        ' 
        userManage01.Cursor = Cursors.Hand
        userManage01.Image = CType(resources.GetObject("userManage01.Image"), Image)
        userManage01.Location = New Point(303, 11)
        userManage01.Margin = New Padding(3, 2, 3, 2)
        userManage01.Name = "userManage01"
        userManage01.Size = New Size(113, 78)
        userManage01.SizeMode = PictureBoxSizeMode.Zoom
        userManage01.TabIndex = 6
        userManage01.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Cursor = Cursors.Hand
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(144, 11)
        PictureBox3.Margin = New Padding(3, 2, 3, 2)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(113, 78)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 6
        PictureBox3.TabStop = False
        ' 
        ' cinemaInfo01
        ' 
        cinemaInfo01.Cursor = Cursors.Hand
        cinemaInfo01.Image = CType(resources.GetObject("cinemaInfo01.Image"), Image)
        cinemaInfo01.Location = New Point(638, 11)
        cinemaInfo01.Margin = New Padding(3, 2, 3, 2)
        cinemaInfo01.Name = "cinemaInfo01"
        cinemaInfo01.Size = New Size(113, 78)
        cinemaInfo01.SizeMode = PictureBoxSizeMode.Zoom
        cinemaInfo01.TabIndex = 6
        cinemaInfo01.TabStop = False
        ' 
        ' dailyReports01
        ' 
        dailyReports01.Cursor = Cursors.Hand
        dailyReports01.Image = CType(resources.GetObject("dailyReports01.Image"), Image)
        dailyReports01.Location = New Point(459, 11)
        dailyReports01.Margin = New Padding(3, 2, 3, 2)
        dailyReports01.Name = "dailyReports01"
        dailyReports01.Size = New Size(113, 78)
        dailyReports01.SizeMode = PictureBoxSizeMode.StretchImage
        dailyReports01.TabIndex = 6
        dailyReports01.TabStop = False
        ' 
        ' bookingMovie01
        ' 
        bookingMovie01.Cursor = Cursors.Hand
        bookingMovie01.Image = CType(resources.GetObject("bookingMovie01.Image"), Image)
        bookingMovie01.Location = New Point(829, 11)
        bookingMovie01.Margin = New Padding(3, 2, 3, 2)
        bookingMovie01.Name = "bookingMovie01"
        bookingMovie01.Size = New Size(94, 78)
        bookingMovie01.SizeMode = PictureBoxSizeMode.Zoom
        bookingMovie01.TabIndex = 6
        bookingMovie01.TabStop = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.FlatStyle = FlatStyle.Flat
        Label5.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Red
        Label5.Location = New Point(111, 93)
        Label5.Name = "Label5"
        Label5.RightToLeft = RightToLeft.Yes
        Label5.Size = New Size(167, 32)
        Label5.TabIndex = 4
        Label5.Text = "أفضل فيلم مبيعاً:"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.ButtonHighlight
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(66, 118)
        PictureBox1.Margin = New Padding(3, 2, 3, 2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(246, 307)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 5
        PictureBox1.TabStop = False
        ' 
        ' movieName
        ' 
        movieName.AutoSize = True
        movieName.Cursor = Cursors.Hand
        movieName.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        movieName.Location = New Point(172, 429)
        movieName.Name = "movieName"
        movieName.Size = New Size(76, 21)
        movieName.TabIndex = 7
        movieName.Text = "اسم الفيلم"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Cursor = Cursors.Hand
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(66, 426)
        PictureBox2.Margin = New Padding(3, 2, 3, 2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(52, 38)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 8
        PictureBox2.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveBorder
        ClientSize = New Size(1232, 586)
        Controls.Add(PictureBox2)
        Controls.Add(movieName)
        Controls.Add(PictureBox1)
        Controls.Add(Label5)
        Controls.Add(Panel2)
        Controls.Add(Label4)
        Controls.Add(DataGridView1)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 2, 3, 2)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "pic"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(filmManage01, ComponentModel.ISupportInitialize).EndInit()
        CType(userManage01, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(cinemaInfo01, ComponentModel.ISupportInitialize).EndInit()
        CType(dailyReports01, ComponentModel.ISupportInitialize).EndInit()
        CType(bookingMovie01, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents logOut As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents time As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents role As Label
    Friend WithEvents userName As Label
    Friend WithEvents bookingMovie00 As Label
    Friend WithEvents bookingMovie01 As PictureBox
    Friend WithEvents dailyReports00 As Label
    Friend WithEvents dailyReports01 As PictureBox
    Friend WithEvents cinemaInfo00 As Label
    Friend WithEvents cinemaInfo01 As PictureBox
    Friend WithEvents userManage00 As Label
    Friend WithEvents userManage01 As PictureBox
    Friend WithEvents filmManage00 As Label
    Friend WithEvents filmManage01 As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents movieName As Label
    Friend WithEvents PictureBox2 As PictureBox

End Class
