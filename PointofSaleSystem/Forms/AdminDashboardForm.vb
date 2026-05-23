Imports PointofSaleSystem.Services
Imports PointofSaleSystem.Models
Partial Public Class AdminDashboardForm
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        Dim nameText = If(Session.CurrentUser Is Nothing, "Admin", Session.CurrentUser.Fullname)
        SubtitleLabel.Text = "Logged in as " & nameText
        ' Add any initialization after the InitializeComponent() call.
    End Sub


    Private Sub ProductsButton_Click(sender As Object, e As EventArgs) Handles ProductsButton.Click
        Using form As New ProductManagementForm()
            form.ShowDialog(Me)
        End Using
    End Sub

    Private Sub UsersButton_Click(sender As Object, e As EventArgs) Handles UsersButton.Click
        Using form As New UserManagementForm()
            form.ShowDialog(Me)
        End Using
    End Sub

    Private Sub LogoutButton_Click(sender As Object, e As EventArgs) Handles LogoutButton.Click
        Close()
    End Sub


End Class