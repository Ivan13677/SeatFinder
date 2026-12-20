Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Public Class frmFilter
    Inherits Form

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private lblNoise As New Label()
    Private lblPower As New Label()
    Private lblZone As New Label()
    Private pnlNoise As New Panel()
    Private pnlPower As New Panel()
    Private pnlZone As New Panel()
    Private rbSilent As New RadioButton()
    Private rbTalking As New RadioButton()
    Private rbNoNoise As New RadioButton()
    Private rbWith As New RadioButton()
    Private rbWithout As New RadioButton()
    Private rbFloor1 As New RadioButton()
    Private rbPanas As New RadioButton()
    Private rbFloor2 As New RadioButton()
    Private rbFloor3 As New RadioButton()
    Private rbNoPref As New RadioButton()
    Private btnNext As New Button()
    Private btnBack As New Button()

    Private ReadOnly colBlue As Color = Color.FromArgb(0, 120, 215)

    ' Choices other forms can read (empty text = no preference)
    Public ReadOnly Property NoiseLevel As String
        Get
            If rbSilent.Checked Then Return "Silent Zone"
            If rbTalking.Checked Then Return "Talking Zone"
            Return ""
        End Get
    End Property

    Public ReadOnly Property PowerPlug As String
        Get
            If rbWith.Checked Then Return "With"
            If rbWithout.Checked Then Return "Without"
            Return ""
        End Get
    End Property

    Public ReadOnly Property Zone As String
        Get
            For Each rb As RadioButton In pnlZone.Controls.OfType(Of RadioButton)()
                If rb.Checked Then Return rb.Text
            Next
            Return ""
        End Get
    End Property

    Public Sub New()
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Selection Phase"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Selection Phase"
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.SetBounds(50, 80, 300, 35)

        ' Noise level (No Preference is chosen by default)
        StyleHeading(lblNoise, "lblNoise", "Noise Level", 125)
        pnlNoise.Name = "pnlNoise"
        pnlNoise.SetBounds(50, 150, 300, 86)
        StyleOption(pnlNoise, rbSilent, "rbSilent", "Silent Zone", 0, 0, 145)
        StyleOption(pnlNoise, rbTalking, "rbTalking", "Talking Zone", 155, 0, 145)
        StyleOption(pnlNoise, rbNoNoise, "rbNoNoise", "No Preference", 0, 46, 300)
        AddHandler rbSilent.CheckedChanged, AddressOf NoiseChanged
        AddHandler rbTalking.CheckedChanged, AddressOf NoiseChanged

        ' Power plug
        StyleHeading(lblPower, "lblPower", "Power Plug", 251)
        pnlPower.Name = "pnlPower"
        pnlPower.SetBounds(50, 276, 300, 40)
        StyleOption(pnlPower, rbWith, "rbWith", "With", 0, 0, 145)
        StyleOption(pnlPower, rbWithout, "rbWithout", "Without", 155, 0, 145)

        ' Zone
        StyleHeading(lblZone, "lblZone", "Zone", 331)
        pnlZone.Name = "pnlZone"
        pnlZone.SetBounds(50, 356, 300, 130)
        StyleOption(pnlZone, rbFloor1, "rbFloor1", "Floor 1", 0, 0, 145)
        StyleOption(pnlZone, rbPanas, "rbPanas", "Panas", 155, 0, 145)
        StyleOption(pnlZone, rbFloor2, "rbFloor2", "Floor 2", 0, 46, 145)
        StyleOption(pnlZone, rbFloor3, "rbFloor3", "Floor 3", 155, 46, 145)
        StyleOption(pnlZone, rbNoPref, "rbNoPref", "No Preference", 0, 92, 300)
        rbNoPref.Checked = True    ' default zone choice
        rbNoNoise.Checked = True   ' default noise choice

        ' Next button
        btnNext.Name = "btnNext"
        btnNext.Text = "Next"
        btnNext.FlatStyle = FlatStyle.Flat
        btnNext.BackColor = colBlue
        btnNext.ForeColor = Color.White
        btnNext.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnNext.SetBounds(50, 540, 300, 45)
        AddHandler btnNext.Click, AddressOf btnNext_Click

        ' Back button
        btnBack.Name = "btnBack"
        btnBack.Text = "Back"
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.BackColor = Color.White
        btnBack.ForeColor = colBlue
        btnBack.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBack.SetBounds(50, 600, 300, 45)
        AddHandler btnBack.Click, AddressOf btnBack_Click

        Me.Controls.AddRange(New Control() {
            New StepIndicator(1), lblTitle, lblNoise, pnlNoise, lblPower, pnlPower,
            lblZone, pnlZone, btnNext, btnBack
        })
    End Sub

    ' Section heading style
    Private Sub StyleHeading(lbl As Label, lblName As String, caption As String, y As Integer)
        lbl.Name = lblName
        lbl.Text = caption
        lbl.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lbl.SetBounds(50, y, 300, 25)
    End Sub

    ' Radio button that looks like a button and turns blue when chosen
    Private Sub StyleOption(parent As Panel, rb As RadioButton, rbName As String, caption As String, x As Integer, y As Integer, w As Integer)
        rb.Name = rbName
        rb.Text = caption
        rb.Appearance = Appearance.Button
        rb.TextAlign = ContentAlignment.MiddleCenter
        rb.FlatStyle = FlatStyle.Flat
        rb.BackColor = Color.White
        rb.ForeColor = colBlue
        rb.FlatAppearance.BorderColor = colBlue
        rb.FlatAppearance.CheckedBackColor = colBlue
        rb.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        rb.SetBounds(x, y, w, 36)
        AddHandler rb.CheckedChanged, AddressOf Option_CheckedChanged
        parent.Controls.Add(rb)
    End Sub

    ' Chosen option gets white text so it is readable on blue (blocked ones stay gray)
    Private Sub Option_CheckedChanged(sender As Object, e As EventArgs)
        Dim rb As RadioButton = CType(sender, RadioButton)
        If Not rb.Enabled Then
            rb.ForeColor = Color.Gray
        Else
            rb.ForeColor = If(rb.Checked, Color.White, colBlue)
        End If
    End Sub

    ' The noise level changed, so block the zones that do not fit it
    Private Sub NoiseChanged(sender As Object, e As EventArgs)
        Dim silent As Boolean = rbSilent.Checked
        Dim talking As Boolean = rbTalking.Checked

        SetZoneAllowed(rbFloor1, Not silent)    ' Floor 1 and Panas are talking zones
        SetZoneAllowed(rbPanas, Not silent)
        SetZoneAllowed(rbFloor2, Not talking)   ' Floor 2 and Floor 3 are silent zones
        SetZoneAllowed(rbFloor3, Not talking)

        ' If the chosen zone was just blocked, go back to No Preference
        If Not pnlZone.Controls.OfType(Of RadioButton)().Any(Function(r) r.Checked) Then
            rbNoPref.Checked = True
        End If
    End Sub

    ' Enables a zone button, or grays it out and unticks it
    Private Sub SetZoneAllowed(rb As RadioButton, allowed As Boolean)
        If Not allowed Then rb.Checked = False
        rb.Enabled = allowed
        If allowed Then
            rb.BackColor = Color.White
            rb.ForeColor = If(rb.Checked, Color.White, colBlue)
        Else
            rb.BackColor = Color.FromArgb(230, 230, 230)
            rb.ForeColor = Color.Gray
        End If
    End Sub

    ' Next opens the seat finder and passes the chosen filters to it
    Private Sub btnNext_Click(sender As Object, e As EventArgs)
        Dim seatFinder As New frmSeatFinder(Me.NoiseLevel, Me.PowerPlug, Me.Zone)
        seatFinder.Show()
        Me.Hide()
    End Sub

    ' Back shows the hidden menu again and closes this form
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmMenu Then
                f.Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    ' Ends the app only when no other form is visible (so X ends it, Back does not)
    Private Sub frmFilter_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then Application.Exit()
    End Sub

End Class