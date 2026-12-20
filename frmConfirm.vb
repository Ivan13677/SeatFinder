Imports System.Drawing
Imports System.Windows.Forms

Public Class frmConfirm
    Inherits Form

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private btnConfirm As New Button()
    Private btnBack As New Button()

    ' Values received from frmBookRoom
    Public Property StudentId As String
    Public Property RoomLabel As String
    Public Property TimeText As String
    Public Property TotalHours As Double
    Public Property GroupSize As Integer

    Public Sub New(studentId As String, roomLabel As String, timeText As String, totalHours As Double, groupSize As Integer)
        Me.StudentId = studentId
        Me.RoomLabel = roomLabel
        Me.TimeText = timeText
        Me.TotalHours = totalHours
        Me.GroupSize = groupSize
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Confirm"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)
        Me.Controls.Add(New StepIndicator(3))

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Confirm Booking"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(30, 60, 340, 40)
        Me.Controls.Add(lblTitle)

        ' Summary rows: a gray caption with the value under it
        AddRow("Student", "Student ID", Me.StudentId, 140)
        AddRow("Room", "Room", Me.RoomLabel, 200)
        AddRow("Time", "Time", Me.TimeText, 260)
        
        ' Show the booked time as minutes instead of a decimal
        Dim booked As TimeSpan = TimeSpan.FromMinutes(Math.Round(Me.TotalHours * 60))
        Dim bookedText As String

        If booked.Hours > 0 Then
            bookedText = booked.Hours & " hr " & booked.Minutes & " min"
        Else
            bookedText = booked.Minutes & " min"
        End If

        AddRow("Hours", "Total time", bookedText, 320)

        AddRow("Group", "Group size", Me.GroupSize.ToString(), 380)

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
        MessageBox.Show("Booking successful", "Seat Finder")

        ' Show the main menu first, so the app keeps running while the other forms close
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmMenu Then
                f.Show()
                f.BringToFront()
                Exit For
            End If
        Next

        ' Close the booking forms (on a copy of the list, because closing changes the original)
        For Each f As Form In Application.OpenForms.Cast(Of Form)().ToList()
            If TypeOf f Is frmSelectType OrElse TypeOf f Is frmRoomList _
               OrElse TypeOf f Is frmRoomDetail OrElse TypeOf f Is frmBookRoom Then
                f.Close()
            End If
        Next

        Me.Close()
    End Sub

    ' Back shows the hidden book room form again and closes this one
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmBookRoom Then
                f.Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    ' Ends the app only when no other form is visible (so X ends it, Confirm and Back do not)
    Private Sub frmConfirm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then Application.Exit()
    End Sub

End Class