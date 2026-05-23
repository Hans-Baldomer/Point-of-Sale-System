Imports System.ComponentModel
Imports PointofSaleSystem.Models
Imports PointofSaleSystem.Services
Imports MySql.Data.MySqlClient
Public Class PosForm
    Private ReadOnly _cart As New BindingList(Of SaleItem)
    Private ReadOnly _scanService As New BarcodeScanService()
    Private ReadOnly _productService As New ProductService()
    Private ReadOnly _saleService As New SaleService()

    Private Sub ShowStatus(message As String,
                       Optional color As Color = Nothing)

        StatusLabel.Text = message

        If color <> Nothing Then
            StatusLabel.ForeColor = color
        Else
            StatusLabel.ForeColor = Color.DarkRed
        End If

    End Sub


    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        Dim cashierName = If(Session.CurrentUser Is Nothing, "Cashier", Session.CurrentUser.FullName)
        UserLabel.Text = "Logged in as " & cashierName
        CartGrid.DataSource = _cart
        ' Add any initialization after the InitializeComponent() call.

    End Sub


    Private Sub ScanTextbox_KeyDown(sender As Object, e As KeyEventArgs) Handles ScanTextbox.KeyDown
        If e.KeyCode <> Keys.Enter Then
            Return
        End If

        e.SuppressKeyPress = True
        Try
            Dim scan = _scanService.Parse(ScanTextbox.Text)
            Dim product = _productService.FindByBarcode(scan.Barcode)
            If product Is Nothing Then
                ShowStatus("Barcode not found: " & scan.Barcode)
                Return
            End If

            AddToCart(product, scan.Quantity)
            ShowStatus("Added " & scan.Quantity.ToString() & " x " & product.Name, Color.DarkGreen)
        Catch ex As Exception
            ShowStatus(ex.Message)
        Finally
            ScanTextbox.Clear()
            ScanTextbox.Focus()
        End Try
    End Sub

    Private Sub AddToCart(product As Product, quantity As Integer)
        Dim existing = _cart.FirstOrDefault(Function(item) item.ProductId = product.Id)
        If existing Is Nothing Then
            _cart.Add(New SaleItem With {
                .ProductId = product.Id,
                .Barcode = product.Barcode,
                .ProductName = product.Name,
                .Quantity = quantity,
                .UnitPrice = product.Price
                  })
        Else
            existing.Quantity += quantity
            _cart.ResetBindings()
        End If

        RefreshTotal()
    End Sub

    Private Sub RefreshTotal()
        TotalLabel.Text = "Total: " & _cart.Sum(Function(item) item.LineTotal).ToString("N2")
    End Sub

    Private Sub SaveButton_Click(sender As Object, e As EventArgs) Handles SaveButton.Click

        If _cart.Count = 0 Then
            MessageBox.Show("Cannot process an empty transaction.", "POS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim conn As New MySqlConnection("server=localhost;database=pos_demo;uid=root;pwd=;")
            conn.Open()

            If Session.CurrentUser Is Nothing Then
                MessageBox.Show("No cashier session found.", "POS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim finalTotal As Decimal = _cart.Sum(Function(item) item.LineTotal)

            Dim saleId = _saleService.SaveSale(Session.CurrentUser.Id, _cart.ToList(), conn)
            conn.Close()

            TotalLabel.Text = "Total: " & finalTotal.ToString("N2")

            MessageBox.Show("Sale saved. Sale No: " & saleId.ToString(), "POS", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ScanTextbox.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "POS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        If _cart.Count = 0 Then
            Return
        End If

        Dim result = MessageBox.Show("Clear all items in cart?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            _cart.Clear()
            RefreshTotal()
            ShowStatus("Cart cleared", Color.DarkOrange)
            ScanTextbox.Focus()
        End If
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs) Handles RemoveButton.Click
        If CartGrid.SelectedRows.Count = 0 OrElse CartGrid.CurrentRow Is Nothing OrElse
       CartGrid.CurrentRow.DataBoundItem Is Nothing Then
            ShowStatus("Please select an item from the cart to remove.")
            Return
        End If

        Dim selectedItem = DirectCast(CartGrid.CurrentRow.DataBoundItem, SaleItem)

        Dim response = MessageBox.Show($"Remove '{selectedItem.ProductName}' from cart?", "Remove Item", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If response = DialogResult.Yes Then
            _cart.Remove(selectedItem)

            RefreshTotal()

            ShowStatus("Removed {selectedItem.ProductName} from transaction.", Color.DarkOrange)
            ScanTextbox.Focus()
        End If
    End Sub

    Private Sub LogoutButton_Click(sender As Object, e As EventArgs) Handles LogoutButton.Click
        Close()
    End Sub
End Class