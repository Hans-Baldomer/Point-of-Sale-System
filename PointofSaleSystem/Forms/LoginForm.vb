Imports PointofSaleSystem.Services

Partial Class LoginForm
    Private ReadOnly _auth As New AuthService()

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub PasswordTextbox_KeyDown(sender As Object, e As KeyEventArgs) Handles PasswordTextbox.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoginButton_Click(sender, EventArgs.Empty)
        End If
    End Sub

    Private Sub LoginButton_Click(sender As Object, e As EventArgs) Handles LoginButton.Click
        Try
            Dim user = _auth.Login(UsernameTextbox.Text, PasswordTextbox.Text)
            If user Is Nothing Then
                MessageLabel.Text = "Invalid username or password"
                Return
            End If

            Session.CurrentUser = user
            MessageLabel.Text = String.Empty
            Hide()

            If user.Role = "admin" Then
                Using form As New AdminDashboardForm()
                    form.ShowDialog(Me)
                End Using
            Else
                Using form As New PosForm()
                    form.ShowDialog(Me)
                End Using
            End If

            Session.CurrentUser = Nothing
            PasswordTextbox.Clear()
            Show()
            UsernameTextbox.Focus()
        Catch ex As Exception
            MessageLabel.Text = ex.Message
        End Try
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
