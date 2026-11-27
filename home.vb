Imports System.Data.SqlClient
Imports System.Data
Imports System.Diagnostics.Eventing.Reader
Imports Microsoft.Data.SqlClient
Imports System.Windows
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Microsoft.VisualBasic.Logging
Imports System.Reflection.Emit
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock
Imports Windows.Win32.System
Public Class home
    Dim currentUserRole As String = ""

    Private Sub home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        time.Text = Date.Now()
        Timer1.Enabled = True

        Dim uN As String = login.txtUsername.Text
        userName.Text = uN
        currentUserRole = GetUserRoleFromDB(uN)
        role.Text = currentUserRole
        CheckPermissions(uN)
        LoadShowtimesData()
    End Sub

    Private Sub bM()

    End Sub
    Private Sub LoadShowtimesData()
        Try
            con.Open()

            Dim cmd As New SqlCommand("SELECT showDate, movieTitle, Hall FROM showtimes", con)
            Dim adapter As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            DataGridView1.DataSource = dt
            DataGridView1.Columns("showDate").HeaderText = "تاريخ العرض"
            DataGridView1.Columns("movieTitle").HeaderText = "اسم الفيلم"
            DataGridView1.Columns("Hall").HeaderText = "اسم القاعة"


        Catch ex As Exception
            MessageBox.Show("خطأ في تحميل بيانات العروض: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub


    Private Sub CheckPermissions(username As String)
        currentUserRole = GetUserRoleFromDB(username)

        If currentUserRole = "Manager" Then
            userManage01.Visible = True
            userManage00.Visible = True
            filmManage01.Visible = True
            filmManage00.Visible = True
            dailyReports01.Visible = True
            dailyReports00.Visible = True
            Label6.Visible = True
            PictureBox3.Visible = True
        ElseIf currentUserRole = "User" Then
            userManage01.Visible = False
            userManage00.Visible = False
            filmManage01.Visible = True
            filmManage00.Visible = True
            dailyReports01.Visible = False
            dailyReports00.Visible = False
            Label6.Visible = True
            PictureBox3.Visible = True
        Else
            userManage01.Visible = False
            userManage00.Visible = False
            filmManage01.Visible = False
            filmManage00.Visible = False
            dailyReports01.Visible = False
            dailyReports00.Visible = False
            Label6.Visible = False
            role.Text = "ERROR"
            PictureBox3.Visible = False
        End If
    End Sub


    Private Function GetUserRoleFromDB(username As String) As String
        Dim role As String = ""
        Try
            If con.State = ConnectionState.Closed Then con.Open()
            Dim cmd As New SqlCommand("SELECT Role FROM users WHERE UserName = @username", con)
            cmd.Parameters.AddWithValue("@username", username)

            Dim result = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                role = result.ToString()
            End If
        Catch ex As Exception
            MessageBox.Show("خطأ أثناء جلب الدور: " & ex.Message)
        Finally
            con.Close()
        End Try

        Return role
    End Function

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        time.Text = Date.Now()
    End Sub

    Private Sub logOut_Click(sender As Object, e As EventArgs) Handles logOut.Click
        End
        Application.Exit()
    End Sub


    Private Sub filmManage01_Click(sender As Object, e As EventArgs) Handles filmManage01.Click
        Me.Hide()
        filmManage.Show()
    End Sub

    Private Sub filmManage00_Click(sender As Object, e As EventArgs) Handles filmManage00.Click
        Me.Hide()
        filmManage.Show()
    End Sub

    Private Sub bookingMovie01_Click(sender As Object, e As EventArgs) Handles bookingMovie01.Click
        'BookingForm.Show()
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        ShowtimesForm.Show()
    End Sub

    Private Sub cinemaInfo01_Click(sender As Object, e As EventArgs) Handles cinemaInfo01.Click
        infoo.Show()

    End Sub

    Private Sub userManage01_Click(sender As Object, e As EventArgs) Handles userManage01.Click

    End Sub

    Private Sub dailyReports01_Click(sender As Object, e As EventArgs) Handles dailyReports01.Click

    End Sub
End Class
