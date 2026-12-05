
Imports System.Drawing
Imports System.Windows.Forms
Imports System.ComponentModel

Public Class LabelTransparente
    Inherits Label

    <Browsable(False)>
    Public Property PictureBoxFondo As PictureBox

    Public Sub New()

        Me.SetStyle(
            ControlStyles.UserPaint Or
            ControlStyles.AllPaintingInWmPaint Or
            ControlStyles.OptimizedDoubleBuffer,
            True
        )

        Me.BackColor = Color.Transparent
        Me.ForeColor = Color.Lime
        Me.AutoSize = False

    End Sub

    'Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)

    '    If Me.Parent Is Nothing Then Return
    '    Dim estado = e.Graphics.Save()

    '    Try
    '        e.Graphics.TranslateTransform(-Me.Left, -Me.Top)
    '        ' El fondo siempre corresponde al contenedor.
    '        Using pincel As New SolidBrush(Me.Parent.BackColor)
    '            e.Graphics.FillRectangle(pincel, Me.Parent.ClientRectangle)
    '        End Using
    '        ' Dibujar el PictureBox interno, si fue asignado.
    '        If PictureBoxFondo IsNot Nothing Then
    '            If PictureBoxFondo.Image IsNot Nothing Then
    '                Dim imagen As Image = PictureBoxFondo.Image
    '                ' Bounds está expresado respecto al contenedor
    '                ' cuando el PictureBox es hijo directo.
    '                Dim destino As Rectangle = PictureBoxFondo.Bounds
    '                Select Case PictureBoxFondo.SizeMode
    '                    Case PictureBoxSizeMode.StretchImage
    '                        e.Graphics.DrawImage(imagen, destino)
    '                    Case PictureBoxSizeMode.Normal,
    '                         PictureBoxSizeMode.AutoSize
    '                        e.Graphics.DrawImage(imagen, destino.Location)
    '                    Case PictureBoxSizeMode.CenterImage
    '                        Dim x As Integer = destino.X + (destino.Width - imagen.Width) \ 2
    '                        Dim y As Integer = destino.Y + (destino.Height - imagen.Height) \ 2
    '                        e.Graphics.DrawImage(imagen, x, y)
    '                    Case PictureBoxSizeMode.Zoom
    '                        Dim escala As Single = Math.Min(
    '                            destino.Width / CSng(imagen.Width),
    '                            destino.Height / CSng(imagen.Height)
    '                        )
    '                        Dim ancho As Integer = CInt(imagen.Width * escala)
    '                        Dim alto As Integer = CInt(imagen.Height * escala)
    '                        Dim x As Integer = destino.X + (destino.Width - ancho) \ 2
    '                        Dim y As Integer = destino.Y + (destino.Height - alto) \ 2
    '                        e.Graphics.DrawImage(imagen, New Rectangle(x, y, ancho, alto))
    '                End Select
    '            End If
    '        End If
    '    Finally
    '        e.Graphics.Restore(estado)
    '    End Try

    'End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)

        If Me.Parent Is Nothing Then Return
        Dim estado = e.Graphics.Save()

        Try

            e.Graphics.TranslateTransform(-Me.Left, -Me.Top)
            ' ==========================================
            ' 1. REPRODUCIR EL FONDO DEL CONTENEDOR
            ' ==========================================
            Using pincel As New SolidBrush(Me.Parent.BackColor)
                e.Graphics.FillRectangle(pincel, Me.Parent.ClientRectangle)
            End Using
            ' Si el contenedor es Panel y tiene imagen,
            ' dibujar su BackgroundImage.
            If TypeOf Me.Parent Is Panel Then
                Dim panel As Panel = DirectCast(Me.Parent, Panel)
                If panel.BackgroundImage IsNot Nothing Then
                    Dim imagenFondo As Image = panel.BackgroundImage
                    Dim destino As Rectangle =
                    panel.ClientRectangle
                    Select Case panel.BackgroundImageLayout
                        Case ImageLayout.Stretch
                            e.Graphics.DrawImage(imagenFondo, destino)
                        Case ImageLayout.Center
                            Dim x As Integer = (destino.Width - imagenFondo.Width) \ 2
                            Dim y As Integer = (destino.Height - imagenFondo.Height) \ 2
                            e.Graphics.DrawImage(imagenFondo, x, y)
                        Case ImageLayout.Zoom
                            Dim escala As Single = Math.Min(
                            destino.Width / CSng(imagenFondo.Width),
                            destino.Height / CSng(imagenFondo.Height)
                        )
                            Dim ancho As Integer = CInt(imagenFondo.Width * escala)
                            Dim alto As Integer = CInt(imagenFondo.Height * escala)
                            Dim x As Integer = (destino.Width - ancho) \ 2
                            Dim y As Integer = (destino.Height - alto) \ 2
                            e.Graphics.DrawImage(imagenFondo, New Rectangle(x, y, ancho, alto))
                        Case ImageLayout.Tile
                            Using textura As New TextureBrush(imagenFondo, Drawing2D.WrapMode.Tile)
                                e.Graphics.FillRectangle(textura, destino)
                            End Using
                        Case ImageLayout.None
                            e.Graphics.DrawImage(imagenFondo, Point.Empty)
                    End Select
                End If
            End If
            ' ==========================================
            ' 2. REPRODUCIR IMAGEN DEL PICTUREBOX
            ' ==========================================
            If TypeOf Me.Parent Is PictureBox Then
                Dim contenedor As PictureBox =
                DirectCast(Me.Parent, PictureBox)
                DibujarImagen(
                e.Graphics, contenedor.Image,
                contenedor.SizeMode, contenedor.ClientRectangle)
            End If
            ' ==========================================
            ' 3. DIBUJAR PICTUREBOXFONDO
            ' ==========================================
            If PictureBoxFondo IsNot Nothing Then
                DibujarImagen(e.Graphics, PictureBoxFondo.Image,
                PictureBoxFondo.SizeMode, PictureBoxFondo.Bounds)
            End If
        Finally
            e.Graphics.Restore(estado)
        End Try
    End Sub


    '    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)

    '        If Me.Parent Is Nothing Then Return

    '        Dim estado = e.Graphics.Save()

    '        Try

    '            ' Coordenadas del Label respecto al contenedor.
    '            e.Graphics.TranslateTransform(-Me.Left, -Me.Top)

    '            ' 1. Dibujar el color de fondo del contenedor.
    '            Using pincel As New SolidBrush(Me.Parent.BackColor)

    '                e.Graphics.FillRectangle(
    '                pincel,
    '                Me.Parent.ClientRectangle
    '            )

    '            End Using

    '            ' 2. Si el contenedor es un PictureBox,
    '            ' dibujar también su imagen de fondo.
    '            If TypeOf Me.Parent Is PictureBox Then

    '                Dim contenedor As PictureBox =
    '                DirectCast(Me.Parent, PictureBox)

    '                DibujarImagen(
    '                e.Graphics,
    '                contenedor.Image,
    '                contenedor.SizeMode,
    '                contenedor.ClientRectangle
    '            )

    '            End If

    '            ' 3. Dibujar la imagen del PictureBox interno.
    '            If PictureBoxFondo IsNot Nothing Then

    '                If PictureBoxFondo.Image IsNot Nothing Then

    '                    DibujarImagen(
    '                    e.Graphics,
    '                    PictureBoxFondo.Image,
    '                    PictureBoxFondo.SizeMode,
    '                    PictureBoxFondo.Bounds
    '                )

    '                End If

    '            End If

    '        Finally

    '            e.Graphics.Restore(estado)

    '        End Try

    '    End Sub


    Private Sub DibujarImagen(graphics As Graphics, imagen As Image, sizeMode As PictureBoxSizeMode, destino As Rectangle)

        If imagen Is Nothing Then Return

        Select Case sizeMode

            Case PictureBoxSizeMode.StretchImage

                graphics.DrawImage(imagen, destino)

            Case PictureBoxSizeMode.Normal,
             PictureBoxSizeMode.AutoSize

                graphics.DrawImage(imagen, destino.Location)

            Case PictureBoxSizeMode.CenterImage

                Dim x As Integer = destino.X +
                (destino.Width - imagen.Width) \ 2

                Dim y As Integer = destino.Y +
                (destino.Height - imagen.Height) \ 2

                graphics.DrawImage(imagen, x, y)

            Case PictureBoxSizeMode.Zoom

                Dim escala As Single = Math.Min(
                destino.Width / CSng(imagen.Width),
                destino.Height / CSng(imagen.Height)
            )

                Dim ancho As Integer = CInt(imagen.Width * escala)
                Dim alto As Integer = CInt(imagen.Height * escala)

                Dim x As Integer = destino.X +
                (destino.Width - ancho) \ 2

                Dim y As Integer = destino.Y +
                (destino.Height - alto) \ 2

                graphics.DrawImage(
                imagen,
                New Rectangle(x, y, ancho, alto)
            )

        End Select

    End Sub


    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
    End Sub

    Public Sub ActualizarTransparencia()
        Me.Invalidate()
    End Sub

End Class
