Imports System.Drawing
Imports System.Windows.Forms

Public Class frmLogin
    Inherits Form

    ' Controls (created in code, not in the Designer)
    Private lblTitle As New Label()
    Private lblEmail As New Label()
    Private txtEmail As New TextBox()
    Private lblPassword As New Label()
    Private txtPassword As New TextBox()
    Private btnGetStarted As New Button()
    Private lnkCreateAccount As New LinkLabel()

    Public Sub New()
        BuildLayout()
    End Sub

    ' Sets up the form and all its controls
    Private Sub BuildLayout()
        ' Form settings
        Me.Text = "Seat Finder - Login"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Sign in with Email"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(30, 130, 340, 40)

        ' Email label and box
        lblEmail.Name = "lblEmail"
        lblEmail.Text = "Email"
        lblEmail.SetBounds(50, 230, 300, 20)

        txtEmail.Name = "txtEmail"
        txtEmail.Font = New Font("Segoe UI", 11)
        txtEmail.SetBounds(50, 252, 300, 27)

        ' Password label and box (characters shown as *)
        lblPassword.Name = "lblPassword"
        lblPassword.Text = "Password"
        lblPassword.SetBounds(50, 305, 300, 20)

        txtPassword.Name = "txtPassword"
        txtPassword.Font = New Font("Segoe UI", 11)
        txtPassword.PasswordChar = "*"c
        txtPassword.SetBounds(50, 327, 300, 27)

        ' Get Started button
        btnGetStarted.Name = "btnGetStarted"
        btnGetStarted.Text = "Get Started"
        btnGetStarted.FlatStyle = FlatStyle.Flat
        btnGetStarted.BackColor = Color.FromArgb(0, 120, 215)
        btnGetStarted.ForeColor = Color.White
        btnGetStarted.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnGetStarted.SetBounds(50, 400, 300, 45)
        AddHandler btnGetStarted.Click, AddressOf btnGetStarted_Click

        ' "Create account" link
        lnkCreateAccount.Name = "lnkCreateAccount"
        lnkCreateAccount.Text = "First time here? Create account"
        lnkCreateAccount.TextAlign = ContentAlignment.MiddleCenter
        lnkCreateAccount.LinkColor = Color.FromArgb(0, 120, 215)
        lnkCreateAccount.SetBounds(50, 460, 300, 23)
        AddHandler lnkCreateAccount.LinkClicked, AddressOf lnkCreateAccount_LinkClicked

        ' Add everything to the form
        Me.Controls.AddRange(New Control() {
            lblTitle, lblEmail, txtEmail, lblPassword, txtPassword,
            btnGetStarted, lnkCreateAccount
        })

        ' Pressing Enter clicks Get Started
        Me.AcceptButton = btnGetStarted
    End Sub

    ' Opens the menu. Email and password are not checked yet.
    Private Sub btnGetStarted_Click(sender As Object, e As EventArgs)
        Dim menu As New frmMenu()
        menu.Show()
        Me.Hide()
    End Sub

    ' Opens the registration form
    Private Sub lnkCreateAccount_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Dim register As New frmRegister()
        register.Show()
        Me.Hide()
    End Sub

End Class