Imports System.Drawing
Imports System.Windows.Forms

Public Class frmBookRoom
    Inherits Form

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private lblSlot As New Label()
    Private lblStudentId As New Label()
    Private txtStudentId As New TextBox()
    Private lblStart As New Label()
    Private dtpStart As New DateTimePicker()
    Private lblEnd As New Label()
    Private dtpEnd As New DateTimePicker()
    Private lblRemaining As New Label()
    Private btnBookNow As New Button()
    Private btnBack As New Button()

    ' Values received from frmRoomDetail
    Public Property RoomLabel As String
    Public Property GroupSize As Integer
    Public Property TimeSlot As String

    ' Each click on the start time arrows moves the time by this many minutes
    Private Const StepMinutes As Integer = 5

    ' The chosen slot's limits, the last accepted start time, and a loop guard
    Private slotStart As Date
    Private slotEnd As Date
    Private lastStart As Date
    Private updating As Boolean = False

    ' Values other forms can read
    Public ReadOnly Property StudentId As String
        Get
            Return txtStudentId.Text.Trim()
        End Get
    End Property

    ' Text such as "14:00 - 15:00" built from the two pickers
    Public ReadOnly Property TimeText As String
        Get
            Return dtpStart.Value.ToString("HH:mm") & " - " & dtpEnd.Value.ToString("HH:mm")
        End Get
    End Property

    ' Total hours between the two times (0 if end is not after start)
    Public ReadOnly Property TotalHours As Double
        Get
            Dim diff As Double = (dtpEnd.Value - dtpStart.Value).TotalHours
            If diff < 0 Then Return 0
            Return diff
        End Get
    End Property

    Public Sub New(roomLabel As String, groupSize As Integer, timeSlot As String)
        Me.RoomLabel = roomLabel
        Me.GroupSize = groupSize
        Me.TimeSlot = timeSlot
        BuildLayout()
        SetPickersFromSlot()
        UpdateRemaining()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Book Room"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)
        Me.Controls.Add(New StepIndicator(3))

        ' Header
        lblTitle.Name = "lblTitle"
        lblTitle.Text = Me.RoomLabel
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(20, 60, 360, 40)

        lblSlot.Name = "lblSlot"
        lblSlot.Text = "Slot: " & Me.TimeSlot
        lblSlot.ForeColor = Color.Gray
        lblSlot.TextAlign = ContentAlignment.MiddleCenter
        lblSlot.SetBounds(20, 105, 360, 22)

        ' Student ID
        lblStudentId.Name = "lblStudentId"
        lblStudentId.Text = "Student ID"
        lblStudentId.SetBounds(50, 170, 300, 20)

        txtStudentId.Name = "txtStudentId"
        txtStudentId.Font = New Font("Segoe UI", 11)
        txtStudentId.SetBounds(50, 192, 300, 27)

        ' Start time picker (hours and minutes only; arrows change the minutes)
        lblStart.Name = "lblStart"
        lblStart.Text = "Start time"
        lblStart.SetBounds(50, 245, 140, 20)

        dtpStart.Name = "dtpStart"
        dtpStart.Format = DateTimePickerFormat.Custom
        dtpStart.CustomFormat = "hh:mm tt"
        dtpStart.ShowUpDown = True
        dtpStart.Font = New Font("Segoe UI", 11)
        dtpStart.SetBounds(50, 267, 140, 27)
        AddHandler dtpStart.ValueChanged, AddressOf StartChanged

        ' End time picker (locked so the user cannot edit it)
        lblEnd.Name = "lblEnd"
        lblEnd.Text = "End time"
        lblEnd.SetBounds(210, 245, 140, 20)

        dtpEnd.Name = "dtpEnd"
        dtpEnd.Format = DateTimePickerFormat.Custom
        dtpEnd.CustomFormat = "hh:mm tt"
        dtpEnd.ShowUpDown = True
        dtpEnd.Enabled = False
        dtpEnd.Font = New Font("Segoe UI", 11)
        dtpEnd.SetBounds(210, 267, 140, 27)

        ' Time remaining between the start and end times
        lblRemaining.Name = "lblRemaining"
        lblRemaining.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblRemaining.SetBounds(50, 325, 300, 28)

        ' Book Now button
        btnBookNow.Name = "btnBookNow"
        btnBookNow.Text = "Book Now"
        btnBookNow.FlatStyle = FlatStyle.Flat
        btnBookNow.BackColor = Color.FromArgb(0, 120, 215)
        btnBookNow.ForeColor = Color.White
        btnBookNow.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBookNow.SetBounds(50, 470, 300, 45)
        AddHandler btnBookNow.Click, AddressOf btnBookNow_Click

        ' Back button
        btnBack.Name = "btnBack"
        btnBack.Text = "Back"
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.BackColor = Color.White
        btnBack.ForeColor = Color.FromArgb(0, 120, 215)
        btnBack.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBack.SetBounds(50, 530, 300, 45)
        AddHandler btnBack.Click, AddressOf btnBack_Click

        Me.Controls.AddRange(New Control() {
            lblTitle, lblSlot, lblStudentId, txtStudentId,
            lblStart, dtpStart, lblEnd, dtpEnd, lblRemaining,
            btnBookNow, btnBack
        })
    End Sub

    ' Fills the pickers from a slot such as "14:00 - 15:00" and remembers its limits
    Private Sub SetPickersFromSlot()
        Try
            Dim parts() As String = Me.TimeSlot.Split("-"c)
            slotStart = Date.Parse(parts(0).Trim())
            slotEnd = Date.Parse(parts(1).Trim())
        Catch
            ' If the slot text cannot be read, use a default hour
            slotStart = Date.Today.AddHours(8)
            slotEnd = Date.Today.AddHours(9)
        End Try

        updating = True
        dtpStart.Value = slotStart
        dtpEnd.Value = slotEnd
        updating = False
        lastStart = slotStart
    End Sub

    ' The user clicked an arrow on the start time.
    ' Whichever part was highlighted, we only move the minutes by StepMinutes.
    Private Sub StartChanged(sender As Object, e As EventArgs)
        If updating Then Return

        Dim diff As Integer = CInt((dtpStart.Value - lastStart).TotalMinutes)
        If diff = 0 Then Return

        ' +1 / +60 / -59 means "up", anything else means "down"
        Dim direction As Integer
        Select Case diff
            Case 1, 60, -59
                direction = 1
            Case Else
                direction = -1
        End Select

        ' Only accept the new time if it stays inside the chosen slot
        Dim target As Date = lastStart.AddMinutes(direction * StepMinutes)
        If target >= slotStart AndAlso target < slotEnd Then
            lastStart = target
        End If

        ' Put the picker on the accepted time (this also undoes any hour change)
        updating = True
        dtpStart.Value = lastStart
        updating = False

        UpdateRemaining()
    End Sub

    ' Shows the time left between the start and end, such as "50 min"
    Private Sub UpdateRemaining()
        Dim left As TimeSpan = dtpEnd.Value - dtpStart.Value

        If left.Hours > 0 Then
            lblRemaining.Text = "Time remaining: " & left.Hours & " hr " & left.Minutes & " min"
        Else
            lblRemaining.Text = "Time remaining: " & left.Minutes & " min"
        End If
    End Sub

    ' Book Now checks the basics, then opens the confirm form
    Private Sub btnBookNow_Click(sender As Object, e As EventArgs)
        If Me.StudentId = "" Then
            MessageBox.Show("Please enter your Student ID.", "Missing information")
            txtStudentId.Focus()
            Return
        End If

        If Me.TotalHours <= 0 Then
            MessageBox.Show("The end time must be after the start time.", "Check the times")
            Return
        End If

        Dim confirm As New frmConfirm(Me.StudentId, Me.RoomLabel, Me.TimeText, Me.TotalHours, Me.GroupSize)
        confirm.Show()
        Me.Hide()
    End Sub

    ' Back shows the hidden room detail form again and closes this one
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmRoomDetail Then
                f.Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    ' Ends the app only when no other form is visible (so X ends it, Back does not)
    Private Sub frmBookRoom_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then Application.Exit()
    End Sub

End Class