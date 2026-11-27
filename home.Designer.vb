<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class home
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(home))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.logOut = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.role = New System.Windows.Forms.Label()
        Me.userName = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.time = New System.Windows.Forms.Label()
        Me.sms = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.filmManage00 = New System.Windows.Forms.Label()
        Me.userManage00 = New System.Windows.Forms.Label()
        Me.cinemaInfo00 = New System.Windows.Forms.Label()
        Me.dailyReports00 = New System.Windows.Forms.Label()
        Me.bookingMovie00 = New System.Windows.Forms.Label()
        Me.filmManage01 = New System.Windows.Forms.PictureBox()
        Me.userManage01 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.cinemaInfo01 = New System.Windows.Forms.PictureBox()
        Me.dailyReports01 = New System.Windows.Forms.PictureBox()
        Me.bookingMovie01 = New System.Windows.Forms.PictureBox()
        Me.movieName = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.filmManage01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.userManage01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cinemaInfo01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dailyReports01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bookingMovie01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel1.Controls.Add(Me.logOut)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.role)
        Me.Panel1.Controls.Add(Me.userName)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.time)
        Me.Panel1.Controls.Add(Me.sms)
        Me.Panel1.Location = New System.Drawing.Point(1, 1)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1191, 79)
        Me.Panel1.TabIndex = 0
        '
        'logOut
        '
        Me.logOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.logOut.ForeColor = System.Drawing.SystemColors.ControlText
        Me.logOut.Location = New System.Drawing.Point(1070, 53)
        Me.logOut.Margin = New System.Windows.Forms.Padding(2)
        Me.logOut.Name = "logOut"
        Me.logOut.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.logOut.Size = New System.Drawing.Size(98, 20)
        Me.logOut.TabIndex = 3
        Me.logOut.Text = "تسجيل خروج"
        Me.logOut.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(1117, 27)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Label2.Size = New System.Drawing.Size(48, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "الصلاحية:"
        '
        'role
        '
        Me.role.AutoSize = True
        Me.role.Location = New System.Drawing.Point(1016, 27)
        Me.role.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.role.Name = "role"
        Me.role.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.role.Size = New System.Drawing.Size(24, 13)
        Me.role.TabIndex = 2
        Me.role.Text = "role"
        '
        'userName
        '
        Me.userName.AutoSize = True
        Me.userName.Location = New System.Drawing.Point(1016, 3)
        Me.userName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.userName.Name = "userName"
        Me.userName.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.userName.Size = New System.Drawing.Size(60, 13)
        Me.userName.TabIndex = 2
        Me.userName.Text = "User Name"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(1089, 3)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Label1.Size = New System.Drawing.Size(73, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "أسم المستخدم:"
        '
        'time
        '
        Me.time.AutoSize = True
        Me.time.Location = New System.Drawing.Point(509, 62)
        Me.time.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.time.Name = "time"
        Me.time.Size = New System.Drawing.Size(26, 13)
        Me.time.TabIndex = 1
        Me.time.Text = "time"
        '
        'sms
        '
        Me.sms.AutoSize = True
        Me.sms.Font = New System.Drawing.Font("Segoe UI", 48.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sms.Location = New System.Drawing.Point(510, -13)
        Me.sms.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.sms.Name = "sms"
        Me.sms.Size = New System.Drawing.Size(161, 86)
        Me.sms.TabIndex = 0
        Me.sms.Text = "SMS"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 18.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Red
        Me.Label5.Location = New System.Drawing.Point(171, 106)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Label5.Size = New System.Drawing.Size(167, 32)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "أفضل فيلم مبيعاً:"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.PictureBox1.Location = New System.Drawing.Point(147, 140)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(211, 266)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 6
        Me.PictureBox1.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(484, 88)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(206, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "عرض تقارير الأفلام المحجوزة وعدد الحجوزات"
        '
        'DataGridView1
        '
        Me.DataGridView1.BackgroundColor = System.Drawing.SystemColors.GrayText
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(430, 135)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(2)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.Size = New System.Drawing.Size(481, 271)
        Me.DataGridView1.TabIndex = 8
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.HotTrack
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.filmManage00)
        Me.Panel2.Controls.Add(Me.userManage00)
        Me.Panel2.Controls.Add(Me.cinemaInfo00)
        Me.Panel2.Controls.Add(Me.dailyReports00)
        Me.Panel2.Controls.Add(Me.bookingMovie00)
        Me.Panel2.Controls.Add(Me.filmManage01)
        Me.Panel2.Controls.Add(Me.userManage01)
        Me.Panel2.Controls.Add(Me.PictureBox3)
        Me.Panel2.Controls.Add(Me.cinemaInfo01)
        Me.Panel2.Controls.Add(Me.dailyReports01)
        Me.Panel2.Controls.Add(Me.bookingMovie01)
        Me.Panel2.Location = New System.Drawing.Point(1, 481)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1191, 102)
        Me.Panel2.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(116, 79)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(137, 21)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "إدارة جدول العروض"
        '
        'filmManage00
        '
        Me.filmManage00.AutoSize = True
        Me.filmManage00.Cursor = System.Windows.Forms.Cursors.Hand
        Me.filmManage00.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.filmManage00.Location = New System.Drawing.Point(861, 79)
        Me.filmManage00.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.filmManage00.Name = "filmManage00"
        Me.filmManage00.Size = New System.Drawing.Size(83, 21)
        Me.filmManage00.TabIndex = 7
        Me.filmManage00.Text = "إدارة الأفلام"
        '
        'userManage00
        '
        Me.userManage00.AutoSize = True
        Me.userManage00.Cursor = System.Windows.Forms.Cursors.Hand
        Me.userManage00.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.userManage00.Location = New System.Drawing.Point(254, 79)
        Me.userManage00.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.userManage00.Name = "userManage00"
        Me.userManage00.Size = New System.Drawing.Size(122, 21)
        Me.userManage00.TabIndex = 7
        Me.userManage00.Text = "إدارة المستخدمين"
        '
        'cinemaInfo00
        '
        Me.cinemaInfo00.AutoSize = True
        Me.cinemaInfo00.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cinemaInfo00.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cinemaInfo00.Location = New System.Drawing.Point(541, 79)
        Me.cinemaInfo00.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.cinemaInfo00.Name = "cinemaInfo00"
        Me.cinemaInfo00.Size = New System.Drawing.Size(118, 21)
        Me.cinemaInfo00.TabIndex = 7
        Me.cinemaInfo00.Text = "معلومات السينما"
        '
        'dailyReports00
        '
        Me.dailyReports00.AutoSize = True
        Me.dailyReports00.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dailyReports00.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dailyReports00.Location = New System.Drawing.Point(378, 79)
        Me.dailyReports00.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.dailyReports00.Name = "dailyReports00"
        Me.dailyReports00.Size = New System.Drawing.Size(144, 21)
        Me.dailyReports00.TabIndex = 7
        Me.dailyReports00.Text = "عرض التقارير اليومية"
        '
        'bookingMovie00
        '
        Me.bookingMovie00.AutoSize = True
        Me.bookingMovie00.Cursor = System.Windows.Forms.Cursors.Hand
        Me.bookingMovie00.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bookingMovie00.Location = New System.Drawing.Point(723, 79)
        Me.bookingMovie00.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.bookingMovie00.Name = "bookingMovie00"
        Me.bookingMovie00.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.bookingMovie00.Size = New System.Drawing.Size(66, 21)
        Me.bookingMovie00.TabIndex = 7
        Me.bookingMovie00.Text = "حجز فيلم"
        '
        'filmManage01
        '
        Me.filmManage01.Cursor = System.Windows.Forms.Cursors.Hand
        Me.filmManage01.Image = CType(resources.GetObject("filmManage01.Image"), System.Drawing.Image)
        Me.filmManage01.Location = New System.Drawing.Point(849, 10)
        Me.filmManage01.Margin = New System.Windows.Forms.Padding(2)
        Me.filmManage01.Name = "filmManage01"
        Me.filmManage01.Size = New System.Drawing.Size(97, 68)
        Me.filmManage01.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.filmManage01.TabIndex = 6
        Me.filmManage01.TabStop = False
        '
        'userManage01
        '
        Me.userManage01.Cursor = System.Windows.Forms.Cursors.Hand
        Me.userManage01.Image = CType(resources.GetObject("userManage01.Image"), System.Drawing.Image)
        Me.userManage01.Location = New System.Drawing.Point(260, 10)
        Me.userManage01.Margin = New System.Windows.Forms.Padding(2)
        Me.userManage01.Name = "userManage01"
        Me.userManage01.Size = New System.Drawing.Size(97, 68)
        Me.userManage01.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.userManage01.TabIndex = 6
        Me.userManage01.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(123, 10)
        Me.PictureBox3.Margin = New System.Windows.Forms.Padding(2)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(97, 68)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox3.TabIndex = 6
        Me.PictureBox3.TabStop = False
        '
        'cinemaInfo01
        '
        Me.cinemaInfo01.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cinemaInfo01.Image = CType(resources.GetObject("cinemaInfo01.Image"), System.Drawing.Image)
        Me.cinemaInfo01.Location = New System.Drawing.Point(547, 10)
        Me.cinemaInfo01.Margin = New System.Windows.Forms.Padding(2)
        Me.cinemaInfo01.Name = "cinemaInfo01"
        Me.cinemaInfo01.Size = New System.Drawing.Size(97, 68)
        Me.cinemaInfo01.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.cinemaInfo01.TabIndex = 6
        Me.cinemaInfo01.TabStop = False
        '
        'dailyReports01
        '
        Me.dailyReports01.Cursor = System.Windows.Forms.Cursors.Hand
        Me.dailyReports01.Image = CType(resources.GetObject("dailyReports01.Image"), System.Drawing.Image)
        Me.dailyReports01.Location = New System.Drawing.Point(394, 10)
        Me.dailyReports01.Margin = New System.Windows.Forms.Padding(2)
        Me.dailyReports01.Name = "dailyReports01"
        Me.dailyReports01.Size = New System.Drawing.Size(97, 68)
        Me.dailyReports01.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.dailyReports01.TabIndex = 6
        Me.dailyReports01.TabStop = False
        '
        'bookingMovie01
        '
        Me.bookingMovie01.Cursor = System.Windows.Forms.Cursors.Hand
        Me.bookingMovie01.Image = CType(resources.GetObject("bookingMovie01.Image"), System.Drawing.Image)
        Me.bookingMovie01.Location = New System.Drawing.Point(710, 10)
        Me.bookingMovie01.Margin = New System.Windows.Forms.Padding(2)
        Me.bookingMovie01.Name = "bookingMovie01"
        Me.bookingMovie01.Size = New System.Drawing.Size(80, 68)
        Me.bookingMovie01.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.bookingMovie01.TabIndex = 6
        Me.bookingMovie01.TabStop = False
        '
        'movieName
        '
        Me.movieName.AutoSize = True
        Me.movieName.Cursor = System.Windows.Forms.Cursors.Hand
        Me.movieName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.movieName.Location = New System.Drawing.Point(227, 434)
        Me.movieName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.movieName.Name = "movieName"
        Me.movieName.Size = New System.Drawing.Size(76, 21)
        Me.movieName.TabIndex = 10
        Me.movieName.Text = "اسم الفيلم"
        '
        'PictureBox2
        '
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(159, 430)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(2)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(45, 32)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 11
        Me.PictureBox2.TabStop = False
        '
        'Timer1
        '
        '
        'home
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1192, 583)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.movieName)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "home"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.filmManage01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.userManage01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cinemaInfo01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dailyReports01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bookingMovie01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents time As Label
    Friend WithEvents sms As Label
    Friend WithEvents logOut As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents role As Label
    Friend WithEvents userName As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents filmManage00 As Label
    Friend WithEvents userManage00 As Label
    Friend WithEvents cinemaInfo00 As Label
    Friend WithEvents dailyReports00 As Label
    Friend WithEvents bookingMovie00 As Label
    Friend WithEvents filmManage01 As PictureBox
    Friend WithEvents userManage01 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents cinemaInfo01 As PictureBox
    Friend WithEvents dailyReports01 As PictureBox
    Friend WithEvents bookingMovie01 As PictureBox
    Friend WithEvents movieName As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Timer1 As Timer

End Class
