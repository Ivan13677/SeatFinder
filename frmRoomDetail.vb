Imports System.Drawing
Imports System.Windows.Forms

Public Class frmRoomDetail
    Inherits Form

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private lblGroup As New Label()
    Private lblSlots As New Label()
    Private lstTimeSlots As New CheckedListBox()
    Private btnContinue As New Button()
    Private btnBack As New Button()

    ' Values received from frmRoomList
    Public Property RoomNumber As Integer
    Public Property GroupSize As Integer

    ' Hardcoded floor for this sample
    Private Const SampleFloor As Integer = 2

    ' Stops the tick logic from running itself again while we untick other boxes
    Private changingTicks As Boolean = False

    ' Text such as "Discussion Room 1, Floor 2" (passed to later forms)
    Public ReadOnly Property RoomLabel As String
        Get
            Return "Discussion Room " & RoomNumber & ", Floor " & SampleFloor
        End Get
    End Property

    ' The slot the user ticked (empty if none)
    Public ReadOnly Property SelectedSlot As String
        Get
            If lstTimeSlots.CheckedItems.Count = 0 Then Return ""
            Return lstTimeSlots.CheckedItems(0).ToString()
        End Get
    End Property

    Public Sub New(roomNumber As Integer, groupSize As Integer)
        Me.RoomNumber = roomNumber
        Me.GroupSize = groupSize
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Room Details"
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

        lblGroup.Name = "lblGroup"
        lblGroup.Text = "Group size: " & Me.GroupSize
        lblGroup.ForeColor = Color.Gray
        lblGroup.TextAlign = ContentAlignment.MiddleCenter
        lblGroup.SetBounds(20, 105, 360, 22)

        ' Time slots as tick boxes (hardcoded sample data)
        lblSlots.Name = "lblSlots"
        lblSlots.Text = "Available time slots"
        lblSlots.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblSlots.SetBounds(50, 170, 300, 25)

        lstTimeSlots.Name = "lstTimeSlots"
        lstTimeSlots.Font = New Font("Segoe UI", 12)
        lstTimeSlots.CheckOnClick = True      ' one click ticks the box
        lstTimeSlots.Items.Add("8:00 - 9:00")
        lstTimeSlots.Items.Add("10:00 - 11:00")
        lstTimeSlots.Items.Add("14:00 - 15:00")
        lstTimeSlots.SetBounds(50, 200, 300, 130)
        AddHandler lstTimeSlots.ItemCheck, AddressOf lstTimeSlots_ItemCheck

        ' Continue button (disabled until a slot is ticked)
        btnContinue.Name = "btnContinue"
        btnContinue.Text = "Continue"
        btnContinue.FlatStyle = FlatStyle.Flat
        btnContinue.BackColor = Color.FromArgb(0, 120, 215)
        btnContinue.ForeColor = Color.White
        btnContinue.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnContinue.Enabled = False
        btnContinue.SetBounds(50, 470, 300, 45)
        AddHandler btnContinue.Click, AddressOf btnContinue_Click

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
            lblTitle, lblGroup, lblSlots, lstTimeSlots, btnContinue, btnBack
        })
    End Sub

    ' Only one box can be ticked at a time; Continue needs a ticked box
    Private Sub lstTimeSlots_ItemCheck(sender As Object, e As ItemCheckEventArgs)
        If changingTicks Then Return

        If e.NewValue = CheckState.Checked Then
            ' Untick all the other boxes
            changingTicks = True
            For i As Integer = 0 To lstTimeSlots.Items.Count - 1
                If i <> e.Index Then lstTimeSlots.SetItemChecked(i, False)
            Next
            changingTicks = False
        End If

        btnContinue.Enabled = (e.NewValue = CheckState.Checked)
    End Sub

    ' Continue opens the booking form and passes the room, group size and slot
    Private Sub btnContinue_Click(sender As Object, e As EventArgs)
        Dim bookRoom As New frmBookRoom(Me.RoomLabel, Me.GroupSize, Me.SelectedSlot)
        bookRoom.Show()
        Me.Hide()
    End Sub

    ' Back shows the hidden room list again and closes this form
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmRoomList Then
                f.Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    ' Only clicking X ends the app
    Private Sub frmRoomDetail_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then Application.Exit()
    End Sub

End Class