Imports MySql.Data.MySqlClient
Imports PointofSaleSystem.Data
Imports PointofSaleSystem.Models



Namespace Repositories
    Public Class ProductRepository
        Private ReadOnly _factory As New DbConnectionFactory()

        Public Function FindByBarcode(barcode As String) As Product

            Using connection = _factory.CreateConnection()

                connection.Open()

                Using command As New MySqlCommand(
            "SELECT id, barcode, name, price, stock_quantity, is_active
             FROM products
             WHERE barcode = @barcode
             LIMIT 1", connection)

                    command.Parameters.AddWithValue("@barcode", barcode)

                    Using reader = command.ExecuteReader()

                        If reader.Read() Then
                            Return MapProduct(reader)
                        End If

                    End Using

                End Using

            End Using

            Return Nothing

        End Function

        Public Function GetAll(Optional includeInactive As Boolean = False) As List(Of Product)
            Dim products As New List(Of Product)()

            Using connection = _factory.CreateConnection()
                connection.Open()
                Dim sql = "SELECT id, barcode, name, price, stock_quantity, is_active FROM products"
                If Not includeInactive Then
                    sql &= " WHERE is_active = 1"
                End If
                sql &= " ORDER BY name"

                Using command As New MySqlCommand(sql, connection)
                    Using reader = command.ExecuteReader()
                        While reader.Read()
                            products.Add(MapProduct(reader))
                        End While
                    End Using
                End Using
            End Using
            Return products
        End Function

        Private Sub FillProductsParameters(command As MySqlCommand, product As Product)
            command.Parameters.AddWithValue("@barcode", product.Barcode)
            command.Parameters.AddWithValue("@name", product.Name)
            command.Parameters.AddWithValue("@price", product.Price)
            command.Parameters.AddWithValue("@stock", product.StockQuantity)
            command.Parameters.AddWithValue("@active", product.IsActive)
        End Sub

        Private Function MapProduct(reader As MySqlDataReader) As Product
            Return New Product With {
                .Id = Convert.ToInt32(reader("id")),
                .Barcode = reader("barcode").ToString(),
                .Name = reader("name").ToString(),
                .Price = Convert.ToDecimal(reader("price")),
                .StockQuantity = Convert.ToInt32(reader("stock_quantity")),
                .IsActive = Convert.ToBoolean(reader("is_active"))
            }
        End Function

        Public Function Search(term As String) As List(Of Product)
            Dim products As New List(Of Product)()

            Using connection = _factory.CreateConnection()
                connection.Open()
                Using command As New MySqlCommand("SELECT id, barcode, name, price, stock_quantity, is_active FROM products 
                WHERE is_active = 1 AND (barcode LIKE @term OR name LIKE @term) ORDER BY name", connection)
                    command.Parameters.AddWithValue("@term", "%" & term & "%")
                    Using reader = command.ExecuteReader()
                        While reader.Read()
                            products.Add(MapProduct(reader))
                        End While
                    End Using
                End Using
            End Using

            Return products
        End Function

        Public Sub Add(product As Product)
            Using connection = _factory.CreateConnection()
                connection.Open()
                Using command As New MySqlCommand("INSERT INTO products (barcode, name, price, stock_quantity, is_active) 
VALUES (@barcode, @name, @price, @stock, @active)", connection)
                    FillProductsParameters(command, product)
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Sub Update(product As Product)
            Using connection = _factory.CreateConnection()
                connection.Open()
                Using command As New MySqlCommand("UPDATE products SET barcode = @barcode, name = @name, price = @price, 
stock_quantity = @stock, is_active = @active WHERE id = @id", connection)
                    command.Parameters.AddWithValue("@id", product.Id)
                    FillProductsParameters(command, product)
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Sub Deactivate(productId As Integer)
            Using connection = _factory.CreateConnection()
                connection.Open()
                Using command As New MySqlCommand("UPDATE products SET is_active = 0 WHERE id = @id", connection)
                    command.Parameters.AddWithValue("@id", productId)
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub
    End Class

End Namespace


