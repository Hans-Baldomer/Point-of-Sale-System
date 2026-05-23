Imports MySql.Data.MySqlClient
Imports PointofSaleSystem.Models
Imports PointofSaleSystem.Data

Namespace Repositories
    Public Class UserRepository
        Private ReadOnly _factory As New DbConnectionFactory()
        Public Function FindByUsername(username As String) As AppUser
            Using connection = _factory.CreateConnection()
                connection.Open()
                Using command As New MySqlCommand("SELECT id, full_name, password_hash, role, is_active FROM users WHERE USERNAME = @username LIMIT 1", connection)
                    command.Parameters.AddWithValue("@username", username)
                    Using reader = command.ExecuteReader()
                        If reader.Read() Then
                            Return MapUser(reader)
                        End If

                    End Using
                End Using
            End Using
            Return Nothing
        End Function
        Private Function MapUser(reader As MySqlDataReader) As AppUser
            Return New AppUser With {
                .Id = Convert.ToInt32(reader("id")),
                .Fullname = reader("full_name").ToString,
                .PasswordHash = reader("password_hash").ToString,
                .Role = reader("role").ToString,
                .IsActive = Convert.ToBoolean(reader("is_active"))
            }
        End Function
        Public Function Insert(user As AppUser) As Integer

            Using connection = _factory.CreateConnection()
                connection.Open()

                Dim query As String = "INSERT INTO users (full_name, username, password_hash, role, is_active) " &
                                      "VALUES (@full_name, @username, @password_hash, @role, @is_active); SELECT LAST_INSERT_ID();"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@full_name", user.Fullname)
                    command.Parameters.AddWithValue("@username", user.Username)
                    command.Parameters.AddWithValue("@password_hash", user.PasswordHash)
                    command.Parameters.AddWithValue("@role", user.Role)
                    command.Parameters.AddWithValue("@is_active", user.IsActive)

                    Return Convert.ToInt32(command.ExecuteScalar())
                End Using

            End Using

        End Function
        Public Sub Update(user As AppUser)

            Using connection = _factory.CreateConnection()
                connection.Open()

                Using command As New MySqlCommand("
            UPDATE users
            SET full_name=@full_name,
                username=@username,
                role=@role,
                is_active=@is_active
            WHERE id=@id", connection)

                    command.Parameters.AddWithValue("@id", user.Id)
                    command.Parameters.AddWithValue("@full_name", user.Fullname)
                    command.Parameters.AddWithValue("@username", user.Username)
                    command.Parameters.AddWithValue("@role", user.Role)
                    command.Parameters.AddWithValue("@is_active", user.IsActive)

                    command.ExecuteNonQuery()
                End Using

            End Using

        End Sub
        Public Sub UpdatePassword(userId As Integer, passwordHash As String)

            Using connection = _factory.CreateConnection()
                connection.Open()

                Using command As New MySqlCommand("
            UPDATE users
            SET password_hash=@hash
            WHERE id=@id", connection)

                    command.Parameters.AddWithValue("@id", userId)
                    command.Parameters.AddWithValue("@hash", passwordHash)

                    command.ExecuteNonQuery()
                End Using

            End Using

        End Sub
        Public Function GetAll() As List(Of AppUser)

            Dim users As New List(Of AppUser)

            Using connection = _factory.CreateConnection()
                connection.Open()

                Using command As New MySqlCommand("
            SELECT id, full_name, password_hash, role, is_active
            FROM users", connection)

                    Using reader = command.ExecuteReader()
                        While reader.Read()
                            users.Add(MapUser(reader))
                        End While
                    End Using

                End Using
            End Using

            Return users

        End Function

        Public Sub Delete(userId As Integer)
            Using connection = _factory.CreateConnection()
                connection.Open()

                Dim query As String = "DELETE FROM users WHERE id = @id"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@id", userId)
                    command.Parameters.AddWithValue("@go", userId)
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub
    End Class
End Namespace

