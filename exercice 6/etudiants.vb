Module etudiants
    Public Structure Etudiant
        Dim nom As String
        Dim prenom As String
        Dim note As Double
    End Structure
    Public listeEtudiants As New List(Of Etudiant)
    Function ajouter(E As Etudiant)

        listeEtudiants.Add(E)
        MessageBox.Show("Ajouter avec succes " & listeEtudiants.Count())
    End Function
    Function existe(ch As String) As Boolean
        Dim test As Boolean = False
        For Each et As Etudiant In listeEtudiants
            If et.nom = ch Then
                test = True
                Exit For
            End If
        Next
        Return test
    End Function
End Module
