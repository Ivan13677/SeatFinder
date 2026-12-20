Imports System.Drawing
Imports System.Windows.Forms

Public Class frmSelectType
    Inherits Form

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private lblGroupSize As New Label()
    Private nudGroupSize As New NumericUpDown()
    Private lblNote As New Label()
    Private btnNext As New Button()
    Private btnBack As New Button()

    ' True when we leave with Back, so closing does not end the app
    Private goingBack As Boolean = False

    ' Other forms can read the chosen group size
    Public ReadOnly Property GroupSize As Integer
        Get
            Return CInt(nudGroupSize.Value)
        End Get
    End Property

    Public Sub New()
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Select Group Size"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)
        Me.Controls.Add(New StepIndicator(1))

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Select Group Size"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(30, 110, 340, 40)

        ' Group size heading
        lblGroupSize.Name = "lblGroupSize"
        lblGroupSize.Text = "Group Size"
        lblGroupSize.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblGroupSize.SetBounds(50, 220, 300, 25)

        ' Group size box: discussion rooms need at least 4 people
        nudGroupSize.Name = "nudGroupSize"
        nudGroupSize.Font = New Font("Segoe UI", 11)
        nudGroupSize.Minimum = 4
        nudGroupSize.Maximum = 8
        nudGroupSize.Value = 4
        nudGroupSize.SetBounds(50, 250, 100, 27)

        ' Note about the minimum
        lblNote.Name = "lblNote"
        lblNote.Text = "Discussion rooms need a group of 4 or more."
        lblNote.ForeColor = Color.Gray
        lblNote.SetBounds(50, 290, 300, 40)

        ' Next button
        btnNext.Name = "btnNext"
        btnNext.Text = "Next"
        btnNext.FlatStyle = FlatStyle.Flat
        btnNext.BackColor = Color.FromArgb(0, 120, 215)
        btnNext.ForeColor = Color.White
        btnNext.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnNext.SetBounds(50, 460, 300, 45)
        AddHandler btnNext.Click, AddressOf btnNext_Click

        ' Back button
        btnBack.Name = "btnBack"
        btnBack.Text = "Back"
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.BackColor = Color.White
        btnBack.ForeColor = Color.FromArgb(0, 120, 215)
        btnBack.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBack.SetBounds(50, 520, 300, 45)
        AddHandler btnBack.Click, AddressOf btnBack_Click

        Me.Controls.AddRange(New Control() {
            lblTitle, lblGroupSize, nudGroupSize, lblNote, btnNext, btnBack
        })

        Me.AcceptButton = btnNext
    End Sub

    ' Next opens the room list and passes the group size to it
    Private Sub btnNext_Click(sender As Object, e As EventArgs)
        Dim roomList As New frmRoomList(Me.GroupSize)
        roomList.Show()
        Me.Hide()
    End Sub

    ' Back shows the hidden menu again and closes this form
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        goingBack = True
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmMenu Then
                f.Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    ' Clicking X ends the app, but Back does not
    Private Sub frmSelectType_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then Application.Exit()
    End Sub

End Class