<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class etudiant
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtnom = New TextBox()
        txtprenom = New TextBox()
        txtnote = New TextBox()
        btnajouter = New Button()
        Button2 = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        dgvEtudiants = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        btnafficher = New Button()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvEtudiants, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(94, 119)
        Label1.Name = "Label1"
        Label1.Size = New Size(67, 31)
        Label1.TabIndex = 0
        Label1.Text = "Nom"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(80, 181)
        Label2.Name = "Label2"
        Label2.Size = New Size(98, 31)
        Label2.TabIndex = 1
        Label2.Text = "Prenom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(94, 250)
        Label3.Name = "Label3"
        Label3.Size = New Size(67, 31)
        Label3.TabIndex = 2
        Label3.Text = "Note"
        ' 
        ' txtnom
        ' 
        txtnom.Location = New Point(190, 115)
        txtnom.Name = "txtnom"
        txtnom.Size = New Size(125, 27)
        txtnom.TabIndex = 3
        ' 
        ' txtprenom
        ' 
        txtprenom.Location = New Point(195, 185)
        txtprenom.Name = "txtprenom"
        txtprenom.Size = New Size(125, 27)
        txtprenom.TabIndex = 4
        ' 
        ' txtnote
        ' 
        txtnote.Location = New Point(186, 250)
        txtnote.Name = "txtnote"
        txtnote.Size = New Size(125, 27)
        txtnote.TabIndex = 5
        ' 
        ' btnajouter
        ' 
        btnajouter.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnajouter.Location = New Point(53, 354)
        btnajouter.Name = "btnajouter"
        btnajouter.Size = New Size(108, 48)
        btnajouter.TabIndex = 6
        btnajouter.Text = "ajouter"
        btnajouter.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(186, 354)
        Button2.Name = "Button2"
        Button2.Size = New Size(106, 45)
        Button2.TabIndex = 7
        Button2.Text = "annuler"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' dgvEtudiants
        ' 
        dgvEtudiants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEtudiants.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3})
        dgvEtudiants.Location = New Point(377, 115)
        dgvEtudiants.Name = "dgvEtudiants"
        dgvEtudiants.RowHeadersWidth = 51
        dgvEtudiants.Size = New Size(411, 188)
        dgvEtudiants.TabIndex = 8
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "Nom"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Prenom"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Note"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' btnafficher
        ' 
        btnafficher.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnafficher.Location = New Point(319, 354)
        btnafficher.Name = "btnafficher"
        btnafficher.Size = New Size(117, 45)
        btnafficher.TabIndex = 9
        btnafficher.Text = "afficher"
        btnafficher.UseVisualStyleBackColor = True
        ' 
        ' etudiant
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnafficher)
        Controls.Add(dgvEtudiants)
        Controls.Add(Button2)
        Controls.Add(btnajouter)
        Controls.Add(txtnote)
        Controls.Add(txtprenom)
        Controls.Add(txtnom)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "etudiant"
        Text = "etudiant"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvEtudiants, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtnom As TextBox
    Friend WithEvents txtprenom As TextBox
    Friend WithEvents txtnote As TextBox
    Friend WithEvents btnajouter As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents dgvEtudiants As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents btnafficher As Button

End Class
