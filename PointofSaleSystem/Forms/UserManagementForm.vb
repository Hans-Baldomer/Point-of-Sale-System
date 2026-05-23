Imports PointofSaleSystem.Models
Imports PointofSaleSystem.Services


Public Class UserManagementForm
    Private _selectedId As Integer = 0
    Private ReadOnly _service As New UserService()
    Private _sessionUsers As New List(Of AppUser)()
    Private Sub UsersGrid_SelectionChanged(sender As Object, e As EventArgs) Handles UsersGrid.SelectionChanged
        If UsersGrid.SelectedRows.Count = 0 OrElse UsersGrid.CurrentRow Is Nothing OrElse
UsersGrid.CurrentRow.DataBoundItem Is Nothing Then
            Return
        End If
        Dim user = DirectCast(UsersGrid.CurrentRow.DataBoundItem, AppUser)
        _selectedId = user.Id
        FullnameTextbox.Text = user.Fullname
        UsernameTextbox.Text = user.Username
        PasswordTextbox.Clear()
        RoleComboBox.SelectedItem = user.Role
        ActiveCheckBox.Checked = user.IsActive
    End Sub

    Private Sub SaveButton_Click(sender As Object, e As EventArgs) Handles SaveButton.Click
        Try

            Dim role = If(RoleComboBox.SelectedItem Is Nothing, "cashier", RoleComboBox.SelectedItem.ToString())
            Dim user As New AppUser With {
                .Id = _selectedId,
                .Fullname = FullnameTextbox.Text.Trim(),
                .Username = UsernameTextbox.Text.Trim(),
                .Role = role,
                .IsActive = ActiveCheckBox.Checked
            }

            Dim savedId As Integer = _service.Save(user, PasswordTextbox.Text)

            If _selectedId = 0 Then
                user.Id = savedId
                _sessionUsers.Add(user)
            Else
                Dim existing = _sessionUsers.FirstOrDefault(Function(u) u.Id = _selectedId)
                If existing IsNot Nothing Then
                    Dim index = _sessionUsers.IndexOf(existing)
                    _sessionUsers(index) = user
                End If
            End If

            RemoveHandler UsersGrid.SelectionChanged, AddressOf UsersGrid_SelectionChanged

            UsersGrid.DataSource = Nothing
            UsersGrid.DataSource = _sessionUsers.ToList()
            UsersGrid.ClearSelection()

            AddHandler UsersGrid.SelectionChanged, AddressOf UsersGrid_SelectionChanged

            ClearForm()
            MessageBox.Show("User saved.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub LoadUsers()
        UsersGrid.DataSource = _service.GetUsers()
        UsersGrid.ClearSelection()
    End Sub
    Private Sub ClearForm()

        _selectedId = 0

        FullnameTextbox.Clear()
        UsernameTextbox.Clear()
        PasswordTextbox.Clear()

        RoleComboBox.SelectedIndex = 0

        ActiveCheckBox.Checked = True

        UsersGrid.ClearSelection()

    End Sub

    Private Sub UserManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RoleComboBox.Items.Clear()
        RoleComboBox.Items.Add("admin")
        RoleComboBox.Items.Add("cashier")
        RoleComboBox.SelectedIndex = 0

        Try
            If _sessionUsers Is Nothing Then
                _sessionUsers = New List(Of AppUser)()
            End If

            RemoveHandler UsersGrid.SelectionChanged, AddressOf UsersGrid_SelectionChanged

            UsersGrid.DataSource = Nothing
            UsersGrid.DataSource = _sessionUsers.ToList()
            UsersGrid.ClearSelection()

            AddHandler UsersGrid.SelectionChanged, AddressOf UsersGrid_SelectionChanged

        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        UsersGrid.DataSource = Nothing
    End Sub

    Private Sub NewButton_Click(sender As Object, e As EventArgs) Handles NewButton.Click
        If String.IsNullOrWhiteSpace(FullnameTextbox.Text) AndAlso String.IsNullOrWhiteSpace(UsernameTextbox.Text) AndAlso String.IsNullOrWhiteSpace(PasswordTextbox.Text) Then
            ClearForm()
        End If

        SaveButton.PerformClick()
        FullnameTextbox.Focus()
    End Sub

    Private Sub DeactivateButton_Click(sender As Object, e As EventArgs) Handles DeactivateButton.Click

        If UsersGrid.CurrentRow IsNot Nothing AndAlso UsersGrid.CurrentRow.DataBoundItem IsNot Nothing Then
            Dim user = DirectCast(UsersGrid.CurrentRow.DataBoundItem, AppUser)
            _selectedId = user.Id
        End If
        If _selectedId <= 0 Then
            MessageBox.Show("Please select a user from the grid to delete.", "Delete User", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result = MessageBox.Show("Are you sure you want to remove this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Try
                _service.Delete(_selectedId)

                Dim userToRemove = _sessionUsers.FirstOrDefault(Function(u) u.Id = _selectedId)
                If userToRemove IsNot Nothing Then
                    _sessionUsers.Remove(userToRemove)
                End If

                ClearForm()

                RemoveHandler UsersGrid.SelectionChanged, AddressOf UsersGrid_SelectionChanged

                UsersGrid.DataSource = Nothing
                UsersGrid.DataSource = _sessionUsers.ToList()
                UsersGrid.ClearSelection()

                AddHandler UsersGrid.SelectionChanged, AddressOf UsersGrid_SelectionChanged

                MessageBox.Show("User removed successfully.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error removing user: " & ex.Message, "Users", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If

    End Sub

End Class