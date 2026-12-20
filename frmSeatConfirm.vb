Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Public Class frmSeatConfirm
    Inherits Form

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private btnConfirm As New Button()
    Private btnBack As New Button()

    ' Values received from frmSeatFinder
    Public Property SeatId As String
    Public Property SeatKind As String
    Public Property Floor As String
    Public Property NoiseLevel As String
    Public Property PowerText As String

    Public Sub New(seatId As String, seatKind As String, floor As String, noiseLevel As String, powerText As String)
        Me.SeatId = seatId
        Me.SeatKind = seatKind
        Me.Floor = floor
        Me.NoiseLevel = noiseLevel
        Me.PowerText = powerText
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Confirm Seat"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Confirm Seat"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(30, 60, 340, 40)

        Me.Controls.Add(New StepIndicator(3))
        Me.Controls.Add(lblTitle)

        ' Summary rows: a gray caption with the value under it
        AddRow("Seat", "Seat", Me.SeatId, 130)
        AddRow("Type", "Seat type", Me.SeatKind, 190)
        AddRow("Zone", "Zone", Me.Floor, 250)
        AddRow("Noise", "Noise level", Me.NoiseLevel, 310)
        AddRow("Power", "Power plug", Me.PowerText, 370)

        ' Confirm button
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Text = "Confirm"
        btnConfirm.FlatStyle = FlatStyle.Flat
        btnConfirm.BackColor = Color.FromArgb(0, 120, 215)
        btnConfirm.ForeColor = Color.White
        btnConfirm.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnConfirm.SetBounds(50, 490, 300, 45)
        AddHandler btnConfirm.Click, AddressOf btnConfirm_Click

        ' Back button
        btnBack.Name = "btnBack"
        btnBack.Text = "Back"
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.BackColor = Color.White
        btnBack.ForeColor = Color.FromArgb(0, 120, 215)
        btnBack.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBack.SetBounds(50, 550, 300, 45)
        AddHandler btnBack.Click, AddressOf btnBack_Click

        Me.Controls.AddRange(New Control() {btnConfirm, btnBack})
    End Sub

    ' Adds one summary row (caption label + value label)
    Private Sub AddRow(key As String, caption As String, value As String, y As Integer)
        Dim cap As New Label()
        cap.Name = "lblCap" & key
        cap.Text = caption
        cap.ForeColor = Color.Gray
        cap.SetBounds(50, y, 300, 20)

        Dim val As New Label()
        val.Name = "lbl" & key
        val.Text = value
        val.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        val.SetBounds(50, y + 20, 300, 28)

        Me.Controls.Add(cap)
        Me.Controls.Add(val)
    End Sub

    ' Confirm shows the message, then returns to the main menu
    Private Sub btnConfirm_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Seat " & Me.SeatId & " selected successfully", "Seat Finder")

        ' Show the main menu first, so the app keeps running while the other forms close
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmMenu Then
                f.Show()
                f.BringToFront()
                Exit For
            End If
        Next

        ' Close the seat finder forms (on a copy of the list, because closing changes the original)
        For Each f As Form In Application.OpenForms.Cast(Of Form)().ToList()
            If TypeOf f Is frmFilter OrElse TypeOf f Is frmSeatFinder Then
                f.Close()
            End If
        Next

        Me.Close()
    End Sub

    ' Back shows the hidden seat finder again and closes this form
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmSeatFinder Then
                f.Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    ' Ends the app only when no other form is visible (so X ends it, Confirm and Back do not)
    Private Sub frmSeatConfirm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then Application.Exit()
    End Sub

End Class