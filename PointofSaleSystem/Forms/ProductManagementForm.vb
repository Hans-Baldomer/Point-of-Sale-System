Imports PointofSaleSystem.Models
Imports PointofSaleSystem.Services
Public Class ProductManagementForm
    Private ReadOnly _service As New ProductService()
    Private _selectedId As Integer
    Private _sessionProducts As New List(Of Product)
    Private Sub LoadProducts(Optional term As String = "")
        ' Unhook to prevent loading data from triggering textbox fills automatically
        RemoveHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged

        ProductsGrid.DataSource = Nothing
        ProductsGrid.DataSource = _service.Search(term)
        ProductsGrid.ClearSelection()

        If ProductsGrid.CurrentRow IsNot Nothing Then
            ProductsGrid.CurrentRow.Selected = False
        End If

        AddHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged
    End Sub
    ' ProductsGrid.DataSource = Nothing
    'ProductsGrid.DataSource = _service.Search(term)
    ' ProductsGrid.ClearSelection()

    Private Sub ProductsGrid_SelectionChanged(sender As Object, e As EventArgs) Handles ProductsGrid.SelectionChanged
        If ProductsGrid.SelectedRows.Count = 0 OrElse ProductsGrid.CurrentRow Is Nothing OrElse
                ProductsGrid.CurrentRow.DataBoundItem Is Nothing Then
            Return
        End If

        Dim product = DirectCast(ProductsGrid.CurrentRow.DataBoundItem, Product)
        _selectedId = product.Id
        BarcodeTextbox.Text = product.Barcode
        NameTextbox.Text = product.Name
        PriceInput.Value = product.Price
        StockInput.Value = product.StockQuantity
        ActiveCheckBox.Checked = product.IsActive
    End Sub

    Private Sub SaveButton_Click(sender As Object, e As EventArgs) Handles SaveButton.Click
        Try
            Dim product As New Product With {
                .Id = _selectedId,
                .Barcode = BarcodeTextbox.Text.Trim(),
                .Name = NameTextbox.Text.Trim(),
                .Price = PriceInput.Value,
                .StockQuantity = Convert.ToInt32(StockInput.Value),
                .IsActive = ActiveCheckBox.Checked
            }
            _service.Save(product)

            If _selectedId = 0 Then
                _sessionProducts.Add(product)
            Else
                Dim existing = _sessionProducts.FirstOrDefault(Function(p) p.Id = _selectedId)
                If existing IsNot Nothing Then
                    Dim index = _sessionProducts.IndexOf(existing)
                    _sessionProducts(index) = product
                End If
            End If

            RemoveHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged

            ProductsGrid.DataSource = Nothing
            ProductsGrid.DataSource = _sessionProducts.ToList()
            ProductsGrid.ClearSelection()

            AddHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged
            ClearForm()



            MessageBox.Show("Product saved.", "Products", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Products", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub DeleteButton_Click(sender As Object, e As EventArgs) Handles DeleteButton.Click
        If _selectedId = 0 Then
            Return
        End If
        If MessageBox.Show("Deactivate this product?", "Products", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            _service.Deactivate(_selectedId)
            LoadProducts(SearchTextbox.Text)
        End If
    End Sub
    Private Sub ClearForm()
        ' 1. Temporarily unhook the selection event so it doesn't fire while we clear
        RemoveHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged

        ' 2. Clear out the selection and reset ID
        _selectedId = 0
        ProductsGrid.ClearSelection()
        If ProductsGrid.CurrentRow IsNot Nothing Then
            ProductsGrid.CurrentRow.Selected = False
        End If

        ' 3. Physically empty the input fields
        BarcodeTextbox.Clear()
        NameTextbox.Clear()
        PriceInput.Value = 0D
        StockInput.Value = 0
        ActiveCheckBox.Checked = True

        ' 4. Re-hook the selection event back up for normal use
        AddHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged
    End Sub

    Private Sub BarcodeTextbox_TextChanged(sender As Object, e As EventArgs) Handles BarcodeTextbox.TextChanged

    End Sub

    Private Sub ProductManagementForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub NewButton_Click(sender As Object, e As EventArgs) Handles NewButton.Click
        If String.IsNullOrWhiteSpace(NameTextbox.Text) AndAlso String.IsNullOrWhiteSpace(BarcodeTextbox.Text) Then
            ClearForm()
        End If


        SaveButton.PerformClick()
        BarcodeTextbox.Focus()
    End Sub

    Private Sub SearchButton_Click(sender As Object, e As EventArgs) Handles SearchButton.Click
        Dim searchTerm As String = SearchTextbox.Text.Trim()

        If String.IsNullOrWhiteSpace(searchTerm) Then
            MessageBox.Show("Please enter a product name or barcode to search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Try
            Dim foundProducts = _service.Search(searchTerm)

            If foundProducts Is Nothing OrElse foundProducts.Count = 0 Then
                MessageBox.Show("The Product is unavailable", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            For Each product In foundProducts
                Dim isDuplicate = _sessionProducts.Any(Function(p) p.Id = product.Id)

                If Not isDuplicate Then
                    _sessionProducts.Add(product)
                End If
            Next

            RemoveHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged

            ProductsGrid.DataSource = Nothing
            ProductsGrid.DataSource = _sessionProducts.ToList()
            ProductsGrid.ClearSelection()

            AddHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged
        Catch ex As Exception
            MessageBox.Show("Error during search: " & ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RefreshButton_Click(sender As Object, e As EventArgs) Handles RefreshButton.Click
        ClearForm()
        SearchTextbox.Clear()

        _sessionProducts.Clear()

        RemoveHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged

        ProductsGrid.DataSource = Nothing
        ProductsGrid.DataSource = _sessionProducts.ToList()
        ProductsGrid.ClearSelection()

        AddHandler ProductsGrid.SelectionChanged, AddressOf ProductsGrid_SelectionChanged

        SearchTextbox.Focus()
    End Sub
End Class