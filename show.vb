Imports System.Data.SqlClient
Imports System.Data
Imports System.Diagnostics.Eventing.Reader
Imports Microsoft.Data.SqlClient
Imports System.Windows
Public Class ShowtimesForm
    Private Sub Label1_Click(sender As Object, e As EventArgs)
        Me.Hide()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ShowtimesForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim conStr As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\moust\Desktop\SMScinemaDB (6).mdf;Integrated Security=True;Connect Timeout=30;Encrypt=false"
        Dim con As New SqlConnection(conStr)

        Try
            con.Open()

            ' تعبئة ComboBox1 بعناوين الأفلام
            Dim cmd1 As New SqlCommand("SELECT title FROM movies", con)
            Dim reader1 As SqlDataReader = cmd1.ExecuteReader()
            While reader1.Read()
                ComboBox1.Items.Add(reader1("title").ToString())
            End While
            reader1.Close()

            ' تعبئة ComboBox2 بأسماء القاعات
            Dim cmd2 As New SqlCommand("SELECT Name FROM halls", con)
            Dim reader2 As SqlDataReader = cmd2.ExecuteReader()
            While reader2.Read()
                ComboBox2.Items.Add(reader2("Name").ToString())
            End While
            reader2.Close()

        Catch ex As Exception
            MessageBox.Show("خطأ أثناء تحميل البيانات: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Movie As String = ComboBox1.Text
        Dim hall As String = ComboBox2.Text
        Dim DDate As String = DateTimePicker1.Value.Date.ToString("yyyy-MM-dd")
        Dim Time As String = DateTimePicker1.Value.ToString("HH:mm:ss")

        Dim cmd As New SqlCommand("INSERT INTO showtimes (movieTitle, showDate, showTime, Hall) VALUES (@title, @date, @time, @hall)", con)
        cmd.Parameters.AddWithValue("@title", Movie)
        cmd.Parameters.AddWithValue("@date", DDate)
        cmd.Parameters.AddWithValue("@time", Time)
        cmd.Parameters.AddWithValue("@hall", hall)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Showtime added successfully!")
    End Sub
End Class