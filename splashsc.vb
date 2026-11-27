Public Class splashsc
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Panel2.Width += 3
        If Panel2.Width >= 722 Then
            Timer1.Stop()
            login.Show()
            Me.Hide()
        End If
    End Sub
End Class
