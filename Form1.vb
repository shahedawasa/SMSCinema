Imports System.Data.SqlClient
Imports System.Data
Imports System.Diagnostics.Eventing.Reader
Imports Microsoft.Data.SqlClient
Imports System.Windows
Public Class Form1

    Private Sub Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        time.Text = Date.Now()
        Timer1.Enabled = True




    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        time.Text = Date.Now()
    End Sub

    Private Sub logOut_Click(sender As Object, e As EventArgs) Handles logOut.Click
        End
        Application.Exit()

    End Sub
    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        ' Your event handler code here
    End Sub

    Private Sub time_Click(sender As Object, e As EventArgs) Handles time.Click

        hallsAndSeats.Show()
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
        BookingForm.Show()
    End Sub
End Class
