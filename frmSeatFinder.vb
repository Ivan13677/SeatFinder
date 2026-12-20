Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Public Class frmSeatFinder
    Inherits Form

    ' One seat, table, sofa or chair on the floor plan (sample data only)
    Private Class SeatInfo
        Public Id As String
        Public Kind As String        ' Desk, Table, Sofa or Chair
        Public HasPower As Boolean
        Public Status As String      ' Free, Booked or Taken
    End Class

    ' Controls (created in code)
    Private lblTitle As New Label()
    Private lblFilters As New Label()
    Private lblAvailable As New Label()
    Private flowKinds As New FlowLayoutPanel()
    Private pnlSeatMap As New FlowLayoutPanel()
    Private chkFreeOnly As New CheckBox()
    Private lblSelected As New Label()
    Private btnSelect As New Button()
    Private btnBack As New Button()
    Private floorButtons As New List(Of Button)()

    ' Colours (same as the room list)
    Private ReadOnly colFree As Color = Color.FromArgb(120, 200, 90)
    Private ReadOnly colBooked As Color = Color.FromArgb(255, 165, 60)
    Private ReadOnly colTaken As Color = Color.FromArgb(235, 110, 110)
    Private ReadOnly colBlue As Color = Color.FromArgb(0, 120, 215)

    Private ReadOnly floorNames() As String = {"Floor 1", "Panas", "Floor 2", "Floor 3"}

    ' Filter choices from frmFilter, the floor and seat type being shown, and the chosen seat
    Private noiseChoice As String
    Private powerChoice As String
    Private zoneChoice As String
    Private currentFloor As String
    Private currentKind As String = ""
    Private selectedSeat As SeatInfo = Nothing

    ' Receives the filter choices from frmFilter
    Public Sub New(noise As String, power As String, zone As String)
        noiseChoice = noise
        powerChoice = power
        zoneChoice = zone
        BuildLayout()

        ' One short line that shows the chosen filters
        Dim noiseText As String = "Any noise"
        If noise = "Silent Zone" Then noiseText = "Silent"
        If noise = "Talking Zone" Then noiseText = "Talking"

        Dim powerText As String = "Any power"
        If power = "With" Then powerText = "With power"
        If power = "Without" Then powerText = "No power"

        Dim zoneText As String = "Any zone"
        If zone <> "" AndAlso zone <> "No Preference" Then zoneText = zone

        lblFilters.Text = noiseText & " | " & powerText & " | " & zoneText

        ' Start on the chosen zone if the noise level allows it, otherwise the first allowed floor
        If floorNames.Contains(zone) AndAlso FloorAllowed(zone) Then
            currentFloor = zone
        Else
            currentFloor = floorNames.First(Function(f) FloorAllowed(f))
        End If

        RefreshFloorTabs()
        BuildMap()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as the other forms)
        Me.Text = "Seat Finder - Find a Seat"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Seat Finder"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(30, 50, 340, 40)

        ' Summary of the chosen filters
        lblFilters.Name = "lblFilters"
        lblFilters.ForeColor = Color.Gray
        lblFilters.TextAlign = ContentAlignment.MiddleCenter
        lblFilters.SetBounds(30, 92, 340, 22)

        ' Floor tabs: Floor 1, Panas, Floor 2, Floor 3
        For i As Integer = 0 To floorNames.Length - 1
            Dim btn As New Button()
            btn.Name = "btnFloor" & (i + 1)
            btn.Text = floorNames(i)
            btn.Tag = floorNames(i)
            btn.FlatStyle = FlatStyle.Flat
            btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            btn.FlatAppearance.BorderColor = colBlue
            btn.SetBounds(50 + i * 77, 122, 69, 34)
            AddHandler btn.Click, AddressOf FloorTab_Click
            floorButtons.Add(btn)
            Me.Controls.Add(btn)
        Next

        ' "N Available" label (counted in BuildMap)
        lblAvailable.Name = "lblAvailable"
        lblAvailable.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblAvailable.SetBounds(50, 164, 300, 24)

        ' Colour legend
        AddLegend("pnlGreen", "lblLegendGreen", "Free", colFree, 50, 196)
        AddLegend("pnlOrange", "lblLegendOrange", "Booked", colBooked, 155, 196)
        AddLegend("pnlRed", "lblLegendRed", "Taken", colTaken, 260, 196)

        ' Seat type tabs (Desks, Tables, Sofas, Chairs), filled in BuildMap
        flowKinds.Name = "flowKinds"
        flowKinds.WrapContents = False
        flowKinds.SetBounds(50, 228, 300, 32)

        ' Seat map: a scrolling panel that fills with seat buttons
        pnlSeatMap.Name = "pnlSeatMap"
        pnlSeatMap.BackColor = Color.White
        pnlSeatMap.BorderStyle = BorderStyle.FixedSingle
        pnlSeatMap.AutoScroll = True
        pnlSeatMap.FlowDirection = FlowDirection.LeftToRight
        pnlSeatMap.WrapContents = True
        pnlSeatMap.SetBounds(50, 266, 300, 215)

        ' Hide booked and taken seats
        chkFreeOnly.Name = "chkFreeOnly"
        chkFreeOnly.Text = "Show free seats only"
        chkFreeOnly.SetBounds(50, 486, 300, 24)
        AddHandler chkFreeOnly.CheckedChanged, AddressOf chkFreeOnly_CheckedChanged

        ' Selected seat label
        lblSelected.Name = "lblSelected"
        lblSelected.ForeColor = Color.Gray
        lblSelected.SetBounds(50, 514, 300, 24)

        ' Select Seat button (disabled until a free seat is chosen)
        btnSelect.Name = "btnSelect"
        btnSelect.Text = "Select Seat"
        btnSelect.FlatStyle = FlatStyle.Flat
        btnSelect.BackColor = colBlue
        btnSelect.ForeColor = Color.White
        btnSelect.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnSelect.Enabled = False
        btnSelect.SetBounds(50, 542, 300, 45)
        AddHandler btnSelect.Click, AddressOf btnSelect_Click

        ' Back button
        btnBack.Name = "btnBack"
        btnBack.Text = "Back"
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.BackColor = Color.White
        btnBack.ForeColor = colBlue
        btnBack.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBack.SetBounds(50, 597, 300, 45)
        AddHandler btnBack.Click, AddressOf btnBack_Click

        Me.Controls.AddRange(New Control() {
            New StepIndicator(2), lblTitle, lblFilters, lblAvailable, flowKinds,
            pnlSeatMap, chkFreeOnly, lblSelected, btnSelect, btnBack
        })
    End Sub

    ' ---------- Sample floor data ----------

    ' Floors 2 and 3 are silent; Floor 1 and Panas are talking
    Private Function IsSilentFloor(floor As String) As Boolean
        Return (floor = "Floor 2" OrElse floor = "Floor 3")
    End Function

    ' Talking Zone blocks the silent floors, and Silent Zone blocks the talking floors
    Private Function FloorAllowed(floor As String) As Boolean
        If noiseChoice = "Silent Zone" Then Return IsSilentFloor(floor)
        If noiseChoice = "Talking Zone" Then Return Not IsSilentFloor(floor)
        Return True
    End Function

    ' Sample status so the map has free, booked and taken seats
    Private Function StatusFor(n As Integer) As String
        If n Mod 4 = 0 Then Return "Taken"
        If n Mod 5 = 2 Then Return "Booked"
        Return "Free"
    End Function

    ' Adds a run of seats of one kind, such as F1-D1, F1-D2, ...
    Private Sub AddSeats(list As List(Of SeatInfo), prefix As String, kind As String, firstNo As Integer, count As Integer, hasPower As Boolean)
        For i As Integer = firstNo To firstNo + count - 1
            Dim s As New SeatInfo()
            s.Kind = kind
            s.HasPower = hasPower
            s.Id = prefix & "-" & kind.Substring(0, 1) & i
            s.Status = StatusFor(list.Count + 1)
            list.Add(s)
        Next
    End Sub

    ' The seats on each floor (desks are the green power areas on the plans)
    Private Function GetSeats(floor As String) As List(Of SeatInfo)
        Dim list As New List(Of SeatInfo)()
        Select Case floor
            Case "Floor 1"
                AddSeats(list, "F1", "Desk", 1, 30, True)
                AddSeats(list, "F1", "Table", 1, 10, False)
                AddSeats(list, "F1", "Sofa", 1, 2, False)
            Case "Panas"
                AddSeats(list, "P", "Table", 1, 2, True)      ' the two green tables
                AddSeats(list, "P", "Table", 3, 12, False)    ' was 7
                AddSeats(list, "P", "Chair", 1, 12, False)    ' was 6
            Case "Floor 2"
                AddSeats(list, "F2", "Desk", 1, 28, True)
                AddSeats(list, "F2", "Table", 1, 8, False)
            Case "Floor 3"
                AddSeats(list, "F3", "Desk", 1, 56, True)
                AddSeats(list, "F3", "Table", 1, 11, False)
        End Select
        Return list
    End Function

    ' Does a seat match the power filter? (the noise filter is handled by the floor tabs)
    Private Function Matches(s As SeatInfo) As Boolean
        If powerChoice = "With" AndAlso Not s.HasPower Then Return False
        If powerChoice = "Without" AndAlso s.HasPower Then Return False
        Return True
    End Function

    Private Function ColorFor(status As String) As Color
        If status = "Free" Then Return colFree
        If status = "Booked" Then Return colBooked
        Return colTaken
    End Function

    ' ---------- Floor tabs ----------

    ' Current floor is blue, allowed floors are white, blocked floors are gray and disabled
    Private Sub RefreshFloorTabs()
        For Each btn As Button In floorButtons
            Dim floor As String = CStr(btn.Tag)
            If Not FloorAllowed(floor) Then
                btn.Enabled = False
                btn.BackColor = Color.FromArgb(230, 230, 230)
                btn.ForeColor = Color.Gray
            ElseIf floor = currentFloor Then
                btn.Enabled = True
                btn.BackColor = colBlue
                btn.ForeColor = Color.White
            Else
                btn.Enabled = True
                btn.BackColor = Color.White
                btn.ForeColor = colBlue
            End If
        Next
    End Sub

    ' The user picked another floor
    Private Sub FloorTab_Click(sender As Object, e As EventArgs)
        currentFloor = CStr(CType(sender, Button).Tag)
        RefreshFloorTabs()
        BuildMap()
    End Sub

    ' ---------- Drawing the map ----------

    ' Fills the seat type tabs and the map for the current floor
    Private Sub BuildMap()
        pnlSeatMap.Controls.Clear()
        flowKinds.Controls.Clear()
        selectedSeat = Nothing
        lblSelected.Text = "Selected seat: none"
        btnSelect.Enabled = False

        ' Seats on this floor that match the power filter
        Dim floorSeats As List(Of SeatInfo) = GetSeats(currentFloor).Where(Function(s) Matches(s)).ToList()
        lblAvailable.Text = floorSeats.Where(Function(s) s.Status = "Free").Count() & " Available"

        Dim kinds As List(Of String) = floorSeats.Select(Function(s) s.Kind).Distinct().ToList()
        If kinds.Count = 0 Then
            AddMessage("No seats on " & currentFloor & " match your filters. Try another floor.")
            Return
        End If
        If Not kinds.Contains(currentKind) Then currentKind = kinds(0)

        ' One small tab per seat type, showing how many are free
        For Each k As String In kinds
            Dim kindName As String = k
            Dim freeCount As Integer = floorSeats.Where(Function(s) s.Kind = kindName AndAlso s.Status = "Free").Count()

            Dim chip As New Button()
            chip.Text = k & "s (" & freeCount & ")"
            chip.Tag = k
            chip.FlatStyle = FlatStyle.Flat
            chip.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            chip.FlatAppearance.BorderColor = colBlue
            chip.Size = New Size(92, 30)
            chip.Margin = New Padding(0, 0, 4, 0)
            If k = currentKind Then
                chip.BackColor = colBlue
                chip.ForeColor = Color.White
            Else
                chip.BackColor = Color.White
                chip.ForeColor = colBlue
            End If
            AddHandler chip.Click, AddressOf Kind_Click
            flowKinds.Controls.Add(chip)
        Next

        ' Seats of the chosen type (power seats first)
        Dim shown As List(Of SeatInfo) = floorSeats.Where(Function(s) s.Kind = currentKind) _
                                                   .OrderByDescending(Function(s) s.HasPower).ToList()
        If chkFreeOnly.Checked Then shown = shown.Where(Function(s) s.Status = "Free").ToList()

        If shown.Count = 0 Then
            AddMessage("No free " & currentKind.ToLower() & "s here. Try another type or floor.")
            Return
        End If

        ' Sub-headings only when the group has both power and non-power seats
        Dim mixed As Boolean = shown.Any(Function(s) s.HasPower) AndAlso shown.Any(Function(s) Not s.HasPower)
        Dim lastPower As Boolean? = Nothing

        For Each s As SeatInfo In shown
            If mixed AndAlso (Not lastPower.HasValue OrElse lastPower.Value <> s.HasPower) Then
                Dim lbl As New Label()
                lbl.Text = If(s.HasPower, "With power", "No power")
                lbl.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                lbl.ForeColor = colBlue
                lbl.TextAlign = ContentAlignment.MiddleLeft
                lbl.Size = New Size(265, 22)
                pnlSeatMap.Controls.Add(lbl)
                lastPower = s.HasPower
            End If

            Dim btn As New Button()
            btn.Text = s.Id.Substring(s.Id.IndexOf("-") + 1)   ' "F1-D12" shows as "D12"
            btn.Tag = s
            btn.Font = New Font("Segoe UI", 8, FontStyle.Bold)
            btn.FlatStyle = FlatStyle.Flat
            btn.BackColor = ColorFor(s.Status)
            btn.FlatAppearance.BorderSize = 1
            btn.FlatAppearance.BorderColor = Color.Gray
            btn.Size = New Size(40, 30)
            btn.Margin = New Padding(2)        ' smaller gaps so 6 seats still fit in a row
            btn.Padding = Padding.Empty        ' no extra space taken from the text
            btn.TextAlign = ContentAlignment.MiddleCenter
            AddHandler btn.Click, AddressOf Seat_Click
            pnlSeatMap.Controls.Add(btn)
        Next
    End Sub

    ' Shows a gray message inside the map panel
    Private Sub AddMessage(text As String)
        Dim msg As New Label()
        msg.Text = text
        msg.ForeColor = Color.Gray
        msg.Size = New Size(260, 60)
        pnlSeatMap.Controls.Add(msg)
    End Sub

    ' The user picked another seat type
    Private Sub Kind_Click(sender As Object, e As EventArgs)
        currentKind = CStr(CType(sender, Button).Tag)
        BuildMap()
    End Sub

    ' The "free seats only" box was ticked or unticked
    Private Sub chkFreeOnly_CheckedChanged(sender As Object, e As EventArgs)
        BuildMap()
    End Sub

    ' Only free seats can be selected; the chosen one gets a blue border
    Private Sub Seat_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim s As SeatInfo = CType(btn.Tag, SeatInfo)

        If s.Status <> "Free" Then Return   ' ignore orange and red

        For Each b As Button In pnlSeatMap.Controls.OfType(Of Button)()
            b.FlatAppearance.BorderSize = 1
            b.FlatAppearance.BorderColor = Color.Gray
        Next

        btn.FlatAppearance.BorderSize = 2      ' thinner border so the full text stays visible
        btn.FlatAppearance.BorderColor = colBlue
        selectedSeat = s
        lblSelected.Text = "Selected seat: " & s.Id
        btnSelect.Enabled = True
    End Sub

    ' Adds one legend item: a small colour square plus its text
    Private Sub AddLegend(pnlName As String, lblName As String, caption As String, c As Color, x As Integer, y As Integer)
        Dim pnl As New Panel()
        pnl.Name = pnlName
        pnl.BackColor = c
        pnl.SetBounds(x, y + 4, 16, 16)

        Dim lbl As New Label()
        lbl.Name = lblName
        lbl.Text = caption
        lbl.TextAlign = ContentAlignment.MiddleLeft
        lbl.SetBounds(x + 22, y, 70, 24)

        Me.Controls.Add(pnl)
        Me.Controls.Add(lbl)
    End Sub

    ' ---------- Buttons ----------

    ' Select Seat opens the confirm page and passes the seat details
    Private Sub btnSelect_Click(sender As Object, e As EventArgs)
        Dim noiseText As String = If(IsSilentFloor(currentFloor), "Silent Zone", "Talking Zone")
        Dim powerText As String = If(selectedSeat.HasPower, "With power plug", "No power plug")

        Dim confirm As New frmSeatConfirm(selectedSeat.Id, selectedSeat.Kind, currentFloor, noiseText, powerText)
        confirm.Show()
        Me.Hide()
    End Sub

    ' Back shows the hidden filter page again and closes this form
    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmFilter Then
                f.Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    ' Ends the app only when no other form is visible (so X ends it, Back does not)
    Private Sub frmSeatFinder_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then Application.Exit()
    End Sub

End Class