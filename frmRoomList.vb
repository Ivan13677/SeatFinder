Imports System.Drawing
Imports System.Windows.Forms

Public Class frmRoomList
    Inherits Form

    ' Sample statuses for rooms 1 to 8 (hardcoded, no database)
    Private Enum RoomStatus
        Free     ' green
        Booked   ' orange
        Taken    ' red
    End Enum

    Private ReadOnly statuses() As RoomStatus = {
        RoomStatus.Free, RoomStatus.Taken, RoomStatus.Booked, RoomStatus.Taken,
        RoomStatus.Taken, RoomStatus.Booked, RoomStatus.Taken, RoomStatus.Taken
    }

    ' Colors
    Private ReadOnly colFree As Color = Color.FromArgb(120, 200, 90)
    Private ReadOnly colBooked As Color = Color.FromArgb(255, 165, 60)
    Private ReadOnly colTaken As Color = Color.FromArgb(235, 110, 110)
    Private ReadOnly colBlue As Color = Color.FromArgb(0, 120, 215)

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private lblAvailable As New Label()
    Private lblGroup As New Label()
    Private lblHint As New Label()
    Private btnBook As New Button()
    Private btnBack As New Button()
    Private roomButtons As New List(Of Button)()

    ' Values shared with other forms
    Public Property GroupSize As Integer
    Public Property SelectedRoom As Integer = 0   ' 0 = nothing selected

    ' True when we leave with Back, so closing does not end the app
    Private goingBack As Boolean = False

    ' The group size comes from frmSelectType
    Public Sub New(groupSize As Integer)
        Me.GroupSize = groupSize
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Rooms"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)
        Me.Controls.Add(New StepIndicator(2))

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Select a Room"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(30, 50, 340, 40)

        ' Count the free rooms from the sample data
        Dim freeCount As Integer = 0
        For Each s As RoomStatus In statuses
            If s = RoomStatus.Free Then freeCount += 1
        Next

        lblAvailable.Name = "lblAvailable"
        lblAvailable.Text = "Available rooms: " & freeCount
        lblAvailable.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblAvailable.SetBounds(50, 110, 300, 25)

        lblGroup.Name = "lblGroup"
        lblGroup.Text = "Group size: " & Me.GroupSize
        lblGroup.ForeColor = Color.Gray
        lblGroup.SetBounds(50, 138, 300, 22)

        ' Color legend
        AddLegend("pnlGreen", "lblLegendGreen", "Green = free", colFree, 175)
        AddLegend("pnlOrange", "lblLegendOrange", "Orange = booked", colBooked, 205)
        AddLegend("pnlRed", "lblLegendRed", "Red = taken", colTaken, 235)

        ' Grid of 8 room buttons: two rows of four
        Dim xs() As Integer = {37, 122, 207, 292}
        For i As Integer = 0 To 7
            Dim btn As New Button()
            btn.Name = "btnRoom" & (i + 1)
            btn.Text = (i + 1).ToString()
            btn.Tag = i + 1   ' the room number
            btn.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            btn.FlatStyle = FlatStyle.Flat
            btn.BackColor = ColorFor(statuses(i))
            btn.FlatAppearance.BorderSize = 1
            btn.FlatAppearance.BorderColor = Color.Gray
            btn.SetBounds(xs(i Mod 4), 290 + (i \ 4) * 85, 70, 70)
            AddHandler btn.Click, AddressOf RoomButton_Click
            roomButtons.Add(btn)
            Me.Controls.Add(btn)
        Next

        ' Hint
        lblHint.Name = "lblHint"
        lblHint.Text = "Select a discussion room and click Book"
        lblHint.ForeColor = Color.Gray
        lblHint.SetBounds(50, 470, 300, 25)

        ' Book button (disabled until a free room is selected)
        btnBook.Name = "btnBook"
        btnBook.Text = "Book"
        btnBook.FlatStyle = FlatStyle.Flat
        btnBook.BackColor = colBlue
        btnBook.ForeColor = Color.White
        btnBook.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBook.Enabled = False
        btnBook.SetBounds(50, 520, 300, 45)
        AddHandler btnBook.Click, AddressOf btnBook_Click

        ' Back button
        btnBack.Name = "btnBack"
        btnBack.Text = "Back"
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.BackColor = Color.White
        btnBack.ForeColor = colBlue
        btnBack.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBack.SetBounds(50, 580, 300, 45)
        AddHandler btnBack.Click, AddressOf btnBack_Click

        Me.Controls.AddRange(New Control() {
            lblTitle, lblAvailable, lblGroup, lblHint, btnBook, btnBack
        })
    End Sub

    ' Adds one legend row: a small color square plus its text
    Private Sub AddLegend(pnlName As String, lblName As String, caption As String, c As Color, y As Integer)
        Dim pnl As New Panel()
        pnl.Name = pnlName
        pnl.BackColor = c
        pnl.SetBounds(50, y, 22, 22)

        Dim lbl As New Label()
        lbl.Name = lblName
        lbl.Text = caption
        lbl.TextAlign = ContentAlignment.MiddleLeft
        lbl.SetBounds(85, y, 250, 22)

        Me.Controls.Add(pnl)
        Me.Controls.Add(lbl)
    End Sub

    ' Picks the color for a status
    Private Function ColorFor(s As RoomStatus) As Color
        Select Case s
            Case RoomStatus.Free
                Return colFree
            Case RoomStatus.Booked
                Return colBooked
            Case Else
                Return colTaken
        End Select
    End Function

    ' Only green rooms can be selected; the selected one gets a thick blue border
    Private Sub RoomButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim roomNumber As Integer = CInt(btn.Tag)

        If statuses(roomNumber - 1) <> RoomStatus.Free Then Return   ' ignore orange and red

        ' Clear the old highlight
        For Each b As Button In roomButtons
            b.FlatAppearance.BorderSize = 1
            b.FlatAppearance.BorderColor = Color.Gray
        Next

        ' Highlight the clicked room
        btn.FlatAppearance.BorderSize = 4
        btn.FlatAppearance.BorderColor = colBlue
        Me.SelectedRoom = roomNumber
        btnBook.Enabled = True
    End Sub

    ' Book opens the room detail form and passes the room and group size
    Private Sub btnBook_Click(sender As Object, e As EventArgs)
        Dim detail As New frmRoomDetail(Me.SelectedRoom, Me.GroupSize)
        detail.Show()
        Me.Hide()
    End Sub

    ' Back shows the hidden group size form again and closes this one
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        goingBack = True
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmSelectType Then
                f.Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    ' Clicking X ends the app, but Back does not
     Private Sub frmRoomList_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then Application.Exit()
    End Sub

End Class