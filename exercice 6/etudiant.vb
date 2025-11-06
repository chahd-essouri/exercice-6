Public Class etudiant

    Private Sub btnajouter_Click(sender As Object, e As EventArgs) Handles btnajouter.Click
        Dim test As Boolean = True
        Dim nom As String
        Dim prenom As String
        Dim note As Double
        Dim etud As New etudiants.Etudiant()


        ErrorProvider1.Clear()
        nom = txtnom.Text.Trim()
        prenom = txtprenom.Text.Trim()

        If txtnote.Text.Trim() <> "" Then
            note = CDbl(txtnote.Text)
        End If
        If nom = "" Then
            ErrorProvider1.SetError(txtnom, "viuelliez indique le nom")
            test = False
        End If
        If prenom = "" Then
            ErrorProvider1.SetError(txtprenom, "veillez indiquer le prenom")
            test = False
        End If
        If Not Double.TryParse(txtnote.Text, note) Then
            ErrorProvider1.SetError(txtnote, "veuillez interoduire une note entre 0 et 20")
            test = False
        ElseIf note < 0 OrElse note > 20 Then
            ErrorProvider1.SetError(txtnote, "veuillez introduire un entier entre 0 et 20")
            test = False
        End If

        If test Then
            etud.nom = nom
            etud.prenom = prenom
            etud.note = note
            ajouter(etud)
        End If
    End Sub
    Private Sub txtnote_keyPress(sender As Object, e As KeyPressEventArgs) Handles txtnote.KeyPress
        MessageBox.Show("vous avez cliquez" & e.KeyChar)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
        End If
    End Sub
    Private Sub btnafficher_click(sender As Object, e As EventArgs) Handles btnafficher.click
        dgvEtudiants.Rows.Clear()
        If listeEtudiants.Count = 0 Then
            MessageBox.Show("aucun etudiant enregistre", "Information")
            Exit Sub
        End If
        For Each et As etudiants.Etudiant In listeEtudiants
            dgvEtudiants.Rows.Add(et.nom, et.prenom, et.note)

        Next
    End Sub
End Class
