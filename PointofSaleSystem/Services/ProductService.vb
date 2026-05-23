Imports PointofSaleSystem.Repositories
Imports PointofSaleSystem.Models



Namespace Services
    Public Class ProductService

        Public Function FindByBarcode(barcode As String) As Product
            Return _repository.FindByBarcode(barcode)
        End Function

        Private Sub ValidateProduct(product As Product)
            If String.IsNullOrWhiteSpace(product.Barcode) Then
                Throw New ArgumentException("Barcode is required.")
            End If
            If String.IsNullOrWhiteSpace(product.Name) Then
                Throw New ArgumentException("Product name is required.")
            End If
            If product.Price < 0D Then
                Throw New ArgumentException("Price cannot be negative.")
            End If
            If product.StockQuantity < 0 Then
                Throw New ArgumentException("Stock cannot be negative")
            End If
        End Sub

        Public Sub Save(product As Product)

            ValidateProduct(product)
            Dim existing As Product = Nothing
            If Not String.IsNullOrWhiteSpace(product.Barcode) Then
                existing = _repository.FindByBarcode(product.Barcode.Trim())
            End If

            If existing Is Nothing Then
                _repository.Add(product)
            Else
                product.Id = existing.Id
                _repository.Update(product)
            End If
        End Sub
        Private ReadOnly _repository As New ProductRepository()

        Public Function Search(term As String) As List(Of Product)
            Return _repository.Search(term)
        End Function

        Public Sub Deactivate(id As Integer)
            _repository.Deactivate(id)
        End Sub
    End Class
End Namespace