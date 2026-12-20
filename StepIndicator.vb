Imports System.Drawing
Imports System.Windows.Forms

' A small progress bar of three connected circles.
' Circles up to the current step are filled blue.
Public Class StepIndicator
    Inherits Panel

    Private ReadOnly currentStep As Integer

    Public Sub New(stepNumber As Integer)
        currentStep = stepNumber
        Me.SetBounds(30, 8, 340, 34)
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.DoubleBuffered = True
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim xs() As Integer = {20, 156, 292}   ' left edge of each circle
        Const d As Integer = 28                ' circle size

        Using pen As New Pen(Color.Gray, 1.5F)
            ' Lines between the circles
            e.Graphics.DrawLine(pen, xs(0) + d, 17, xs(1), 17)
            e.Graphics.DrawLine(pen, xs(1) + d, 17, xs(2), 17)

            For i As Integer = 0 To 2
                If i < currentStep Then
                    Using brush As New SolidBrush(Color.FromArgb(0, 120, 215))
                        e.Graphics.FillEllipse(brush, xs(i), 3, d, d)
                    End Using
                End If
                e.Graphics.DrawEllipse(pen, xs(i), 3, d, d)
            Next
        End Using
    End Sub

End Class