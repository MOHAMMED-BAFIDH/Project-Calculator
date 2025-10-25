Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar

Public Class Form2

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Frm1 As New Form1()
        Frm1.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        If (Not (TextBox1.Text = "" Or TextBox2.Text = "")) Then

            If (rbMod.Checked = True) Then
                TextBox3.Text = Integer.Parse(TextBox1.Text) Mod Integer.Parse(TextBox2.Text)

            ElseIf (rbRafa.Checked = True) Then
                TextBox3.Text = Integer.Parse(TextBox1.Text) ^ Integer.Parse(TextBox2.Text)

            ElseIf (rbSqer.Checked = True) Then

                TextBox3.Text = Math.Sqrt(Integer.Parse(TextBox1.Text))

            ElseIf (rbVal.Checked = True) Then

                TextBox3.Text = Math.Abs(Integer.Parse(TextBox1.Text))

            End If

        Else
            TextBox3.Text = ""
        End If

    End Sub

    Private Sub rbSqer_CheckedChanged(sender As Object, e As EventArgs) Handles rbSqer.CheckedChanged
        TextBox2.Visible = False
    End Sub

    Private Sub rbVal_CheckedChanged(sender As Object, e As EventArgs) Handles rbVal.CheckedChanged
        TextBox2.Visible = False
    End Sub

    Private Sub rbMod_CheckedChanged(sender As Object, e As EventArgs) Handles rbMod.CheckedChanged
        TextBox2.Visible = True
    End Sub

    Private Sub rbRafa_CheckedChanged(sender As Object, e As EventArgs) Handles rbRafa.CheckedChanged
         TextBox2.Visible = true
    End Sub
End Class