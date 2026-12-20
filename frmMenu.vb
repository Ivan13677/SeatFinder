Imports System.Drawing
Imports System.Windows.Forms

Public Class frmMenu
    Inherits Form

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private lblSubtitle As New Label()
    Private btnSeatFinder As New Button()
    Private btnRoomBooking As New Button()

    Public Sub New()
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Menu"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Main Menu"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(30, 130, 340, 40)

        ' Subtitle
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Text = "What would you like to do?"
        lblSubtitle.ForeColor = Color.Gray
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        lblSubtitle.SetBounds(30, 175, 340, 25)

        ' Seat Finder button
        StyleButton(btnSeatFinder, "btnSeatFinder", "Seat Finder", 260)
        AddHandler btnSeatFinder.Click, AddressOf btnSeatFinder_Click

        ' Discussion Room Booking button
        StyleButton(btnRoomBooking, "btnRoomBooking", "Discussion Room Booking", 345)
        AddHandler btnRoomBooking.Click, AddressOf btnRoomBooking_Click

        Me.Controls.AddRange(New Control() {
            lblTitle, lblSubtitle, btnSeatFinder, btnRoomBooking
        })
    End Sub

    ' Gives a button the same blue style (saves repeating the code)
    Private Sub StyleButton(btn As Button, btnName As String, caption As String, y As Integer)
        btn.Name = btnName
        btn.Text = caption
        btn.FlatStyle = FlatStyle.Flat
        btn.BackColor = Color.FromArgb(0, 120, 215)
        btn.ForeColor = Color.White
        btn.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btn.SetBounds(50, y, 300, 60)
    End Sub

    
    ' Opens the filter page first, then the seat finder
    Private Sub btnSeatFinder_Click(sender As Object, e As EventArgs)
        Dim filter As New frmFilter()
        filter.Show()
        Me.Hide()
    End Sub

    ' Opens the room booking flow (starts with the select type screen)
    Private Sub btnRoomBooking_Click(sender As Object, e As EventArgs)
        Dim selectType As New frmSelectType()
        selectType.Show()
        Me.Hide()
    End Sub

    ' Clicking X on the menu ends the whole app
    Private Sub frmMenu_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

End Class