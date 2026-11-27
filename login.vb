Imports System.Data.SqlClient
Imports System.Data
Public Class login
    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim con As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\moust\Desktop\SMScinemaDB (6).mdf;Integrated Security=True;Connect Timeout=30;Encrypt=false")
        Dim cmd As New SqlCommand("SELECT Role FROM users WHERE userName=@username AND Password=@password", con)
        cmd.Parameters.AddWithValue("@username", txtUsername.Text)
        cmd.Parameters.AddWithValue("@password", txtPassword.Text)
        Try
            con.Open()
            Dim role As Object = cmd.ExecuteScalar()
            con.Close()

            If role IsNot Nothing Then
                Dim userRole As String = role.ToString()
                If role.ToString() = "Manager" Then
                    home.Show()
                ElseIf role.ToString() = "User" Then
                    home.Show()
                    home.filmManage01.Hide()
                    home.dailyReports01.Hide()
                    home.PictureBox3.Hide()
                ElseIf role.ToString() = "Cashier" Then
                    home.Show()
                    home.filmManage01.Hide()
                Else
                    MessageBox.Show("الصلاحية غير معروفة.")
                End If
                home.userName.Text = txtUsername.Text
                home.role.Text = userRole
                Me.Hide()

            Else
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.")
            End If

        Catch ex As Exception
            MessageBox.Show("خطأ: " & ex.Message)
        Finally


        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        End
        Application.Exit()
    End Sub
End Class