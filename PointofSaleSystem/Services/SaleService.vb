Imports PointofSaleSystem.Models
Imports PointofSaleSystem.Repositories
Imports MySql.Data.MySqlClient

Namespace Services
    Public Class SaleService
        Private ReadOnly _sales As New SaleRepository()
        Public Function SaveSale(cashierId As Integer, items As List(Of SaleItem), connection As MySqlConnection) As Integer
            If items Is Nothing OrElse items.Count = 0 Then
                Throw New ArgumentException("Cart is empty.")
            End If

            Dim sale As New Sale With {
                .CashierId = cashierId,
                .TotalAmount = items.Sum(Function(item) item.LineTotal),
                .Items = items
            }

            Return _sales.SaveSale(sale, connection)
        End Function
    End Class

End Namespace
