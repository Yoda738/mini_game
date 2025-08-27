Imports System
Imports System.Windows.Forms
Imports System.Drawing

Public Class TransparentControl
    Inherits Control

    Private ReadOnly Local_Timer As Timer
    Private Local_Image As Image

    Public Sub New()
        SetStyle(ControlStyles.SupportsTransparentBackColor, True)
        BackColor = Color.Transparent
        Local_Timer = New Timer
        With Local_Timer
            .Interval = 50
            .Enabled = True
            .Start()
        End With

        AddHandler Local_Timer.Tick, AddressOf TimerOnClick

    End Sub

    Protected Overrides ReadOnly Property CreateParams() As System.Windows.Forms.CreateParams
        Get
            Dim cp As CreateParams
            cp = MyBase.CreateParams
            cp.ExStyle = &H20
            Return cp
        End Get
    End Property

    Protected Overrides Sub OnMove(ByVal e As System.EventArgs)
        MyBase.OnMove(e)
        RecreateHandle()
    End Sub

    Protected Overrides Sub OnPaint(ByVal e As System.Windows.Forms.PaintEventArgs)
        MyBase.OnPaint(e)

        Dim images As Image() = {
        Image.FromFile("\C:\Users\sam\source\repos\mini_game\mini_game\Resources\FireBall.png\bild1.png"),
        Image.FromFile("C:\Users\sam\source\repos\mini_game\mini_game\Resources\collectable_shrooms.png"),
        Image.FromFile("C:\Users\sam\source\repos\mini_game\mini_game\Resources\Skelet-1400x1400.png"),
        Image.FromFile("C:\Users\sam\source\repos\mini_game\mini_game\Resources\wizzard.png"),
        Image.FromFile("C:\Users\sam\source\repos\mini_game\mini_game\Resources\wizzardRed.png"),
        Image.FromFile("C:\Users\sam\source\repos\mini_game\mini_game\Resources\Skelet2.png")
        }

        For Each img As Image In images
            e.Graphics.DrawImage(img, New Point(0, 0))
        Next

    End Sub

    Protected Overrides Sub OnPaintBackground(ByVal pevent As System.Windows.Forms.PaintEventArgs)
        '  Nichts zeichnen, damit Hintergrund transparent bleibt
    End Sub

    ''' <summary>
    ''' Hack
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ReDraw()
        RecreateHandle()
    End Sub

    Private Sub TimerOnClick(ByVal sender As Object, ByVal e As System.EventArgs)
        RecreateHandle()
        Local_Timer.Stop()

    End Sub

    Public Property Image As Image
        Get
            Return Local_Image
        End Get
        Set(ByVal value As Image)
            Local_Image = value
            RecreateHandle()
        End Set
    End Property
End Class
