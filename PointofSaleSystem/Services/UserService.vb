Imports PointofSaleSystem.Models
Imports PointofSaleSystem.Repositories

Namespace Services
    Public Class UserService

        Private ReadOnly _repo As New UserRepository()
        Private ReadOnly _hasher As New PasswordHasher()
        Private Sub ValidateUser(user As AppUser, plainPassword As String)
            If String.IsNullOrWhiteSpace(user.Fullname) Then
                Throw New ArgumentException("Full name is required.")
            End If
            If String.IsNullOrWhiteSpace(user.Username) Then
                Throw New ArgumentException("Username is required.")
            End If
            If user.Id = 0 AndAlso String.IsNullOrWhiteSpace(plainPassword) Then
                Throw New ArgumentException("Password is required for new users.")
            End If
            If user.Role <> "admin" AndAlso user.Role <> "cashier" Then
                Throw New ArgumentException("Role must be admin or cashier.")
            End If

            Dim shouldUpdatePassword = Not String.IsNullOrWhiteSpace(plainPassword)
            If shouldUpdatePassword Then
                user.PasswordHash = _hasher.HashPassword(plainPassword)
            End If
        End Sub


        Public Function Save(user As AppUser, plainPassword As String) As Integer

            ValidateUser(user, plainPassword)

            If user.Id = 0 Then
                Dim existing = _repository.FindByUsername(user.Username)
                If existing IsNot Nothing Then
                    Throw New Exception("Username is already taken.")
                End If
            End If

            If String.IsNullOrWhiteSpace(plainPassword) Then
                Throw New Exception("Password is required for new users.")
            End If


            If Not String.IsNullOrWhiteSpace(plainPassword) Then
                user.PasswordHash = _hasher.HashPassword(plainPassword)
            End If

            If user.Id = 0 Then
                Dim newId As Integer = _repository.Insert(user)
                user.Id = newId
                Return newId
            Else
                _repository.Update(user)
                If Not String.IsNullOrWhiteSpace(plainPassword) Then
                    _repository.UpdatePassword(user.Id, user.PasswordHash)
                End If
                Return user.Id
            End If
        End Function
        Public Function GetUsers() As List(Of AppUser)
            Return _repository.GetAll()
        End Function
        Private ReadOnly _repository As New UserRepository()
        Public Sub Delete(userId As Integer)
            _repository.Delete(userId)
        End Sub


    End Class

End Namespace
