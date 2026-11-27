Imports System.Data.SqlClient
Imports System.Security.Cryptography.X509Certificates
Imports System.Data


Imports SqlDataReader = System.Data.SqlClient.SqlDataReader

Public Class hallsAndSeats
    Public seatCount As Integer

    Private Sub hallsAndSeats_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        booking(Panel2, "Dseat")
        booking(Panel3, "Cseat")
        booking(Panel4, "Bseat")
        booking(Panel5, "Aseat")

        seatCount = 0
    End Sub

    Private Sub PictureBox_Click(sender As Object, e As EventArgs)
        Dim pictureBox As PictureBox = CType(sender, PictureBox)
        Dim tableName As String = ""

        If pictureBox.Parent Is Panel2 Then
            tableName = "Dseat"
        ElseIf pictureBox.Parent Is Panel3 Then
            tableName = "Cseat"
        ElseIf pictureBox.Parent Is Panel4 Then
            tableName = "Bseat"
        ElseIf pictureBox.Parent Is Panel5 Then
            tableName = "Aseat"
        Else
            MessageBox.Show("حدث خطأ: لم يتم التعرف على اللوحة (Panel) الخاصة بالمقعد.")
            Return
        End If

        pic(pictureBox, tableName)
    End Sub

    Public Sub pic(pic As PictureBox, tablename As String)
        Dim seatID As String = pic.Name.Substring(3)

        Try
            con.Open()
            Dim cmd As New SqlCommand("SELECT IsAvailable FROM [" & tablename & "] WHERE SeatID=@seatID", con)
            cmd.Parameters.AddWithValue("@seatID", seatID)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                Dim isAvailable As Boolean = reader("IsAvailable")
                reader.Close()

                If pic.Tag = Nothing AndAlso isAvailable = True Then
                    pic.Image = My.Resources.setsAva
                    pic.Tag = "setsAva"
                    pic.Cursor = Cursors.Hand
                    seatCount -= 1
                    'ElseIf pic.Tag.ToString() = "setsAva" AndAlso isAvailable = True AndAlso seatCount < CInt(BookingForm.TextBox1.Text) Then
                    pic.Image = My.Resources.setsSel
                    pic.Tag = Nothing
                    pic.Cursor = Cursors.Hand
                    seatCount += 1
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Public Sub booking(panel As Panel, tablename As String)
        Dim startX As Integer = 5
        Dim startY As Integer = 5
        Dim boxWidth As Integer = 40
        Dim boxHeight As Integer = 43
        Dim spacingX As Integer = 50
        Dim spacingY As Integer = 70
        Dim picturesPerRow As Integer
        Dim totalRows As Integer

        ' تحديد حجم الشبكة حسب اسم الجدول
        Select Case tablename
            Case "Dseat"
                picturesPerRow = 14
                totalRows = 3
            Case "Cseat"
                picturesPerRow = 12
                totalRows = 3
            Case "Bseat"
                picturesPerRow = 10
                totalRows = 2
            Case "Aseat"
                picturesPerRow = 8
                totalRows = 1
            Case Else
                MessageBox.Show("حدث خطأ: لم يتم التعرف على اسم الجدول.")
                Return
        End Select

        Dim picCounter As Integer = 1
        Dim labelCounter As Integer = 1

        Try
            con.Open()
            For row As Integer = 0 To totalRows - 1
                For col As Integer = 0 To picturesPerRow - 1
                    Dim pictureBox As New PictureBox()
                    pictureBox.Name = "pic" & picCounter.ToString()
                    pictureBox.Size = New Size(boxWidth, boxHeight)
                    Dim picX As Integer = startX + col * (boxWidth + spacingX)
                    Dim picY As Integer = startY + row * spacingY
                    pictureBox.Location = New Point(picX, picY)
                    pictureBox.SizeMode = PictureBoxSizeMode.StretchImage

                    Dim cmd As New SqlCommand("SELECT IsAvailable FROM [" & tablename & "] WHERE SeatID='" & picCounter & "'", con)
                    Dim reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim seatType As Integer = reader("IsAvailable")
                        If seatType = True Then
                            pictureBox.Tag = "setsAva"
                            pictureBox.Image = My.Resources.setsAva
                            pictureBox.Cursor = Cursors.Hand
                        Else
                            pictureBox.Image = My.Resources.setsBooking
                            pictureBox.Tag = "setBooking"
                        End If
                    End If
                    reader.Close()

                    panel.Controls.Add(pictureBox)

                    Dim label As New Label()
                    Dim prefix As String = tablename.Substring(0, 1).ToLower()
                    label.Name = prefix & labelCounter.ToString()
                    label.Text = label.Name
                    label.Size = New Size(boxWidth, 15)
                    label.Location = New Point(picX, picY + boxHeight + 3)
                    label.TextAlign = ContentAlignment.MiddleCenter
                    label.Font = New Font("Segoe UI", 8, FontStyle.Regular)
                    label.BackColor = Color.Transparent
                    panel.Controls.Add(label)

                    AddHandler pictureBox.Click, AddressOf PictureBox_Click

                    picCounter += 1
                    labelCounter += 1
                Next
            Next
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim selectedSeats As New List(Of String)
        Dim totalPrice As Integer = 0

        For Each pnl As Panel In New Panel() {Panel2, Panel3, Panel4, Panel5}
            For Each ctrl As Control In pnl.Controls
                If TypeOf ctrl Is PictureBox Then
                    Dim pic As PictureBox = CType(ctrl, PictureBox)
                    If pic.Tag Is Nothing Then
                        Dim seatNumber As String = pic.Name.Substring(3)
                        Dim section As String = ""

                        If pic.Parent Is Panel2 Then
                            section = "D"
                            totalPrice += 5
                        ElseIf pic.Parent Is Panel3 Then
                            section = "C"
                            totalPrice += 6
                        ElseIf pic.Parent Is Panel4 Then
                            section = "B"
                            totalPrice += 8
                        ElseIf pic.Parent Is Panel5 Then
                            section = "A"
                            totalPrice += 10
                        End If

                        selectedSeats.Add(section & seatNumber)
                    End If
                End If
            Next
        Next

        'Dim BookingForm As New BookingForm()
        'BookingForm.SetSelectedSeats(selectedSeats, totalPrice)
        'BookingForm.Show()
        'Me.Hide()
    End Sub
End Class
