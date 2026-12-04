

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim LabelTransparente1 = New LabelTransparente()
        Panel1.BackColor = Color.DarkOrange
        PictureBox1.Parent = Panel1
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        LabelTransparente1.Parent = Panel1
        With LabelTransparente1
            .PictureBoxFondo = PictureBox1
            .Text = "Ejemplo de Integración de Datos"
            .BackColor = Color.Transparent
            .ForeColor = Color.Lime
            .Font = New Font(
                "Arial",
                26,
                FontStyle.Bold
            )

            .Location = New Point(35, 35)
            .Size = New Size(370, 160)
            .BringToFront()
            .ActualizarTransparencia()

        End With

        Dim LabelTransparente2 = New LabelTransparente()
        PictureBox2.BackColor = Color.DarkOrange
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.Parent = PictureBox2
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.Location = New Point(150, 50)

        LabelTransparente2.Parent = PictureBox2
        With LabelTransparente2
            .PictureBoxFondo = PictureBox3
            .Text = "Ejemplo 2 de Integración de Datos"
            .BackColor = Color.Transparent
            .ForeColor = Color.Lime
            .Font = New Font(
                "Arial",
                26,
                FontStyle.Bold
            )
            .Location = New Point(85, 55)
            .Size = New Size(370, 160)
            .BringToFront()
            .ActualizarTransparencia()
        End With

    End Sub
End Class
