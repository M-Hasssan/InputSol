Public Class Form1

    Private Sub signBtn_Click(sender As Object, e As EventArgs) Handles signBtn.Click
        Dim firstName As String
        Dim lastName As String
        Dim emailName As String

        firstName = TextBox1.Text
        lastName = TextBox2.Text
        emailName = TextBox3.Text

        MsgBox("Hello " & " " & firstName & " " & lastName & " " & "Your Email is " & emailName)


    End Sub
End Class
