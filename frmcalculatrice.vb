Public Class Form1
    Dim a As Integer
    Dim b As Integer
    Dim res As String
    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TxtB.TextChanged

    End Sub

    Private Sub TxtA_TextChanged(sender As Object, e As EventArgs) Handles TxtA.TextChanged

    End Sub

    Private Sub btnPlus_Click(sender As Object, e As EventArgs) Handles btnPlus.Click
        If Not Integer.TryParse(TxtA.Text, a) Then
            MessageBox.Show("a doit etre un entier", "Erreur")
            Return
        End If
        If Not Integer.TryParse(TxtB.Text, b) Then
            MessageBox.Show("b doit etre un entier", "Erreur")
            Return
        End If
        a = TxtA.Text
        b = TxtB.Text
        res = a + b
    End Sub

    Private Sub btnMult_Click(sender As Object, e As EventArgs) Handles btnMult.Click
        If Not Integer.TryParse(TxtA.Text, a) Then
            MessageBox.Show("a doit etre un entier", "Erreur")
            res = "a et b doivent etre indiqué"
            Return
        End If
        If Not Integer.TryParse(TxtB.Text, b) Then
            MessageBox.Show("b doit etre un entier", "Erreur")
            res = "a et b doivent etre indiqué"
            Return
        End If
        a = TxtA.Text
        b = TxtB.Text
        res = TxtA.Text & "*" & b & " =  " & (a * b)

    End Sub

    Private Sub btnEqual_Click(sender As Object, e As EventArgs) Handles btnEqual.Click
        TxtA.Text = ""
        TxtB.Clear()
        lblResultat.Text = res
    End Sub
End Class
