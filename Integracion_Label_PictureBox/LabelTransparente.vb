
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

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)

        If Me.Parent Is Nothing Then Return
        Dim estado = e.Graphics.Save()

        Try
            e.Graphics.TranslateTransform(-Me.Left, -Me.Top)
            ' El fondo siempre corresponde al contenedor.
            Using pincel As New SolidBrush(Me.Parent.BackColor)
                e.Graphics.FillRectangle(pincel, Me.Parent.ClientRectangle)
            End Using
            ' Dibujar el PictureBox interno, si fue asignado.
            If PictureBoxFondo IsNot Nothing Then
                If PictureBoxFondo.Image IsNot Nothing Then
                    Dim imagen As Image = PictureBoxFondo.Image
                    ' Bounds está expresado respecto al contenedor
                    ' cuando el PictureBox es hijo directo.
                    Dim destino As Rectangle = PictureBoxFondo.Bounds
                    Select Case PictureBoxFondo.SizeMode
                        Case PictureBoxSizeMode.StretchImage
                            e.Graphics.DrawImage(imagen, destino)
                        Case PictureBoxSizeMode.Normal,
                             PictureBoxSizeMode.AutoSize
                            e.Graphics.DrawImage(imagen, destino.Location)
                        Case PictureBoxSizeMode.CenterImage
                            Dim x As Integer = destino.X + (destino.Width - imagen.Width) \ 2
                            Dim y As Integer = destino.Y + (destino.Height - imagen.Height) \ 2
                            e.Graphics.DrawImage(imagen, x, y)
                        Case PictureBoxSizeMode.Zoom
                            Dim escala As Single = Math.Min(
                                destino.Width / CSng(imagen.Width),
                                destino.Height / CSng(imagen.Height)
                            )
                            Dim ancho As Integer = CInt(imagen.Width * escala)
                            Dim alto As Integer = CInt(imagen.Height * escala)
                            Dim x As Integer = destino.X + (destino.Width - ancho) \ 2
                            Dim y As Integer = destino.Y + (destino.Height - alto) \ 2
                            e.Graphics.DrawImage(imagen, New Rectangle(x, y, ancho, alto))
                    End Select
                End If
            End If
        Finally
            e.Graphics.Restore(estado)
        End Try

    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
    End Sub

    Public Sub ActualizarTransparencia()
        Me.Invalidate()
    End Sub

End Class
