Imports System.Data.SqlClient
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock
Imports SqlCommand = System.Data.SqlClient.SqlCommand
Public Class filmManage

    Private Sub filmManage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        time.Text = Date.Now()
        Timer1.Enabled = True
        moviePoster.Image = My.Resources.defaultMoviePic




    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        time.Text = Date.Now()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        End
        Application.Exit()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
        openFileDialog.Title = "Select an Image"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            moviePoster.Image = Image.FromFile(openFileDialog.FileName)
            moviePoster.SizeMode = PictureBoxSizeMode.StretchImage
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        moviePoster.Image = My.Resources.defaultMoviePic

    End Sub

    Private Sub clear_Click(sender As Object, e As EventArgs) Handles clear.Click
        nameMovie.Text = ""
        typeMovie.Text = ""
        ageMovie.Text = ""
        desMovie.Text = ""
        timeMovie.Text = ""
        moviePoster.Image = My.Resources.defaultMoviePic
        movieID.Text = ""

    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs)
        Me.Hide()
        home.Show()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Try
            con.Open()

            Dim command As New SqlCommand("INSERT INTO Movies VALUES (@Name, @Type, @Age, @Description, @Time, @Poster)", con)
            command.Parameters.AddWithValue("@Name", nameMovie.Text)
            command.Parameters.AddWithValue("@Type", typeMovie.Text)
            command.Parameters.AddWithValue("@Age", ageMovie.Text)
            command.Parameters.AddWithValue("@Description", desMovie.Text)
            command.Parameters.AddWithValue("@Time", timeMovie.Text)

            Dim imageToSave As Image
            If moviePoster.Image Is Nothing Then
                imageToSave = My.Resources.defaultMoviePic
            Else
                imageToSave = moviePoster.Image
            End If

            Dim ms As New MemoryStream()
            imageToSave.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
            Dim imageBytes As Byte() = ms.ToArray()
            command.Parameters.AddWithValue("@Poster", imageBytes)

            command.ExecuteNonQuery()

            MessageBox.Show("تم إضافة الفيلم بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("حدث خطأ أثناء إضافة الفيلم: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try


    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Try
            con.Open()

            Dim updateQuery As String = "UPDATE Movies SET "
            Dim hasField As Boolean = False
            Dim command As New SqlCommand()
            command.Connection = con

            If nameMovie.Text.Trim() <> "" Then
                updateQuery &= "title = @title, "
                command.Parameters.AddWithValue("@title", nameMovie.Text)
                hasField = True
            End If

            If timeMovie.Text.Trim() <> "" Then
                updateQuery &= "Duration = @Duration, "
                command.Parameters.AddWithValue("@Duration", timeMovie.Text)
                hasField = True
            End If

            If typeMovie.Text.Trim() <> "" Then
                updateQuery &= "Genre = @Genre, "
                command.Parameters.AddWithValue("@Genre", typeMovie.Text)
                hasField = True
            End If

            If ageMovie.Text.Trim() <> "" Then
                updateQuery &= "AgeRating = @AgeRating, "
                command.Parameters.AddWithValue("@AgeRating", ageMovie.Text)
                hasField = True
            End If

            If desMovie.Text.Trim() <> "" Then
                updateQuery &= "Description = @Description, "
                command.Parameters.AddWithValue("@Description", desMovie.Text)
                hasField = True
            End If

            If moviePoster.Image IsNot Nothing Then
                Dim ms As New MemoryStream()
                moviePoster.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                Dim imageBytes As Byte() = ms.ToArray()
                updateQuery &= "Image = @Image, "
                command.Parameters.AddWithValue("@Image", imageBytes)
                hasField = True
            End If

            If Not hasField Then
                MessageBox.Show("يرجى تعبئة حقل واحد على الأقل لتعديله.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Try
            End If

            updateQuery = updateQuery.TrimEnd(","c, " "c)
            updateQuery &= " WHERE MovieID = @MovieID"
            command.Parameters.AddWithValue("@MovieID", Integer.Parse(movieID.Text))

            command.CommandText = updateQuery
            command.ExecuteNonQuery()

            MessageBox.Show("تم تعديل الفيلم بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("حدث خطأ أثناء تعديل الفيلم: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try


    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Try
            con.Open()

            If movieID.Text.Trim() = "" Then
                MessageBox.Show("يرجى إدخال رقم الفيلم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Try
            End If

            Dim getTitleCmd As New SqlCommand("SELECT title FROM Movies WHERE MovieID = @MovieID", con)
            getTitleCmd.Parameters.AddWithValue("@MovieID", Integer.Parse(movieID.Text))

            Dim movieTitle As String = CStr(getTitleCmd.ExecuteScalar())

            If String.IsNullOrEmpty(movieTitle) Then
                MessageBox.Show("لا يوجد فيلم بهذا الرقم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Try
            End If

            Dim result As DialogResult = MessageBox.Show("هل أنت متأكد أنك تريد حذف الفيلم: " & movieTitle & "؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Dim deleteCmd As New SqlCommand("DELETE FROM Movies WHERE MovieID = @MovieID", con)
                deleteCmd.Parameters.AddWithValue("@MovieID", Integer.Parse(movieID.Text))
                deleteCmd.ExecuteNonQuery()

                MessageBox.Show("تم حذف الفيلم بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)

                nameMovie.Clear()
                timeMovie.Clear()
                typeMovie.Clear()
                ageMovie.Clear()
                desMovie.Clear()
                moviePoster.Image = Nothing
            End If

        Catch ex As Exception
            MessageBox.Show("حدث خطأ أثناء الحذف: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try


    End Sub

    Private Sub movieID_TextChanged(sender As Object, e As EventArgs) Handles movieID.TextChanged

    End Sub

    Private Sub movieID_Leave(sender As Object, e As EventArgs) Handles movieID.Leave
        Try
            con.Open()

            Dim command As New SqlCommand("SELECT title, Duration, Genre, AgeRating, Description, Image FROM Movies WHERE MovieID = @MovieID", con)
            command.Parameters.AddWithValue("@MovieID", Integer.Parse(movieID.Text))

            Dim reader = command.ExecuteReader

            If reader.Read Then
                nameMovie.Text = reader("title").ToString
                timeMovie.Text = reader("Duration").ToString
                typeMovie.Text = reader("Genre").ToString
                ageMovie.Text = reader("AgeRating").ToString
                desMovie.Text = reader("Description").ToString

                If Not reader.IsDBNull(reader.GetOrdinal("Image")) Then
                    Dim imageBytes = CType(reader("Image"), Byte())
                    If imageBytes.Length > 0 Then
                        Using ms As New MemoryStream(imageBytes)
                            moviePoster.Image = Image.FromStream(ms)
                            moviePoster.SizeMode = PictureBoxSizeMode.StretchImage
                        End Using
                    Else
                        moviePoster.Image = Nothing
                    End If
                Else
                    moviePoster.Image = Nothing
                End If

            Else
                MessageBox.Show("لا يوجد فيلم بهذا الرقم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            reader.Close()

        Catch ex As Exception
            MessageBox.Show("حدث خطأ أثناء جلب البيانات: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try


    End Sub

    Private Sub PictureBox4_Click_1(sender As Object, e As EventArgs) Handles PictureBox4.Click
        home.Show()
        Me.Hide()
    End Sub
End Class