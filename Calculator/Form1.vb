Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If (Not (TextBox1.Text = "" Or TextBox2.Text = "")) Then

            If (rbAdd.Checked = True) Then
                TextBox3.Text = Integer.Parse(TextBox1.Text) + Integer.Parse(TextBox2.Text)

            ElseIf (rbSubtract.Checked = True) Then
                TextBox3.Text = Integer.Parse(TextBox1.Text) - Integer.Parse(TextBox2.Text)

            ElseIf (rbMultply.Checked = True) Then
                TextBox3.Text = Integer.Parse(TextBox1.Text) * Integer.Parse(TextBox2.Text)

            ElseIf (rbDivied.Checked = True) Then
                TextBox3.Text = Integer.Parse(TextBox1.Text) / Integer.Parse(TextBox2.Text)

            End If

        Else
            TextBox3.Text = ""
        End If

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim frm1 As New Form2()
        frm1.Show()
        Me.Hide()
    End Sub
End Class
