

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim LabelTransparente1 = New LabelTransparente()
        Panel1.BackColor = Color.Transparent
        PictureBox1.Parent = Panel1
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        LabelTransparente1.Parent = Panel1
        With LabelTransparente1
            .PictureBoxFondo = PictureBox1
            .Text = "Ejemplo de Integración de Datos"
            .BackColor = Color.Transparent
            .ForeColor = Color.Lime
            .Font = New Font("Arial", 26, FontStyle.Bold)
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
            .Font = New Font("Arial", 26, FontStyle.Bold)
            .Location = New Point(85, 55)
            .Size = New Size(370, 160)
            .BringToFront()
            .ActualizarTransparencia()
        End With

        'PictureBox3.Parent = PictureBox2
        'Label1.Parent = PictureBox2
        'Label1.Location = New Point(20, 50)
        'PictureBox3.Location = New Point(15, 50)
        'Label1.Visible = False
        'PictureBox3.Visible = False
        'PictureBox2.Invalidate()

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click


    End Sub

    Private Sub PictureBox2_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox2.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias
        'Dibujar segunda imagen
        If PictureBox3.Image IsNot Nothing Then
            g.DrawImage(PictureBox3.Image, PictureBox3.Bounds)
        End If
        Dim texto As String = Label1.Text

        Using fuente As New Font("Arial", 38, FontStyle.Bold)
            Dim posicion As New RectangleF(Label1.Left, Label1.Top, Label1.Width, Label1.Height)
            Using brillo As New SolidBrush(Color.FromArgb(70, 80, 255, 50))
                g.DrawString(texto, fuente, brillo, posicion.X + 2, posicion.Y)
            End Using

            Using pincel As New SolidBrush(Color.LimeGreen)
                g.DrawString(texto, fuente, pincel, posicion)
            End Using
        End Using
    End Sub
End Class
