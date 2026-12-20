Imports System.Drawing
Imports System.Windows.Forms

Public Class frmRegister
    Inherits Form

    ' Controls (created in code, not in the Designer)
    Private lblTitle As New Label()
    Private lblEmail As New Label()
    Private txtEmail As New TextBox()
    Private lblStudentId As New Label()
    Private txtStudentId As New TextBox()
    Private lblPassword As New Label()
    Private txtPassword As New TextBox()
    Private lblConfirm As New Label()
    Private txtConfirmPassword As New TextBox()
    Private btnSignUp As New Button()

    ' True when we leave through Sign Up, so closing does not end the app
    Private returningToLogin As Boolean = False

    Public Sub New()
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ' Form settings (same as frmLogin)
        Me.Text = "Seat Finder - Register"
        Me.ClientSize = New Size(400, 700)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(245, 247, 250)
        Me.Font = New Font("Segoe UI", 10)

        ' Title
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "Create Account"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(33, 76, 140)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.SetBounds(30, 90, 340, 40)

        ' Email
        lblEmail.Name = "lblEmail"
        lblEmail.Text = "Email"
        lblEmail.SetBounds(50, 180, 300, 20)
        txtEmail.Name = "txtEmail"
        txtEmail.Font = New Font("Segoe UI", 11)
        txtEmail.SetBounds(50, 202, 300, 27)

        ' Student ID
        lblStudentId.Name = "lblStudentId"
        lblStudentId.Text = "Student ID"
        lblStudentId.SetBounds(50, 250, 300, 20)
        txtStudentId.Name = "txtStudentId"
        txtStudentId.Font = New Font("Segoe UI", 11)
        txtStudentId.SetBounds(50, 272, 300, 27)

        ' Password (shown as *)
        lblPassword.Name = "lblPassword"
        lblPassword.Text = "Password"
        lblPassword.SetBounds(50, 320, 300, 20)
        txtPassword.Name = "txtPassword"
        txtPassword.Font = New Font("Segoe UI", 11)
        txtPassword.PasswordChar = "*"c
        txtPassword.SetBounds(50, 342, 300, 27)

        ' Confirm password (shown as *)
        lblConfirm.Name = "lblConfirm"
        lblConfirm.Text = "Confirm Password"
        lblConfirm.SetBounds(50, 390, 300, 20)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.Font = New Font("Segoe UI", 11)
        txtConfirmPassword.PasswordChar = "*"c
        txtConfirmPassword.SetBounds(50, 412, 300, 27)

        ' Sign Up button
        btnSignUp.Name = "btnSignUp"
        btnSignUp.Text = "Sign Up"
        btnSignUp.FlatStyle = FlatStyle.Flat
        btnSignUp.BackColor = Color.FromArgb(0, 120, 215)
        btnSignUp.ForeColor = Color.White
        btnSignUp.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnSignUp.SetBounds(50, 490, 300, 45)
        AddHandler btnSignUp.Click, AddressOf btnSignUp_Click

        ' Add everything to the form
        Me.Controls.AddRange(New Control() {
            lblTitle, lblEmail, txtEmail, lblStudentId, txtStudentId,
            lblPassword, txtPassword, lblConfirm, txtConfirmPassword, btnSignUp
        })

        Me.AcceptButton = btnSignUp
    End Sub

    ' Sign Up goes back to the login form (no account is saved yet)
    Private Sub btnSignUp_Click(sender As Object, e As EventArgs)
        returningToLogin = True

        ' The login form is hidden, not closed, so find it and show it again
        For Each f As Form In Application.OpenForms
            If TypeOf f Is frmLogin Then
                f.Show()
                Exit For
            End If
        Next

        Me.Close()
    End Sub

    ' Clicking X ends the app, but Sign Up does not
    Private Sub frmRegister_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not returningToLogin Then
            Application.Exit()
        End If
    End Sub

End Class