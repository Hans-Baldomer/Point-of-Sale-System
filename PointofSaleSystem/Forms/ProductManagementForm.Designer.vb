<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ProductManagementForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.SearchLabel = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BarcodeLabel = New System.Windows.Forms.Label()
        Me.NameLabel = New System.Windows.Forms.Label()
        Me.PriceLabel = New System.Windows.Forms.Label()
        Me.StockLabel = New System.Windows.Forms.Label()
        Me.SearchTextbox = New System.Windows.Forms.TextBox()
        Me.SearchButton = New System.Windows.Forms.Button()
        Me.RefreshButton = New System.Windows.Forms.Button()
        Me.ProductsGrid = New System.Windows.Forms.DataGridView()
        Me.BarcodeTextbox = New System.Windows.Forms.TextBox()
        Me.NameTextbox = New System.Windows.Forms.TextBox()
        Me.PriceInput = New System.Windows.Forms.NumericUpDown()
        Me.StockInput = New System.Windows.Forms.NumericUpDown()
        Me.ActiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.NewButton = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        CType(Me.ProductsGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PriceInput, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockInput, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SearchLabel
        '
        Me.SearchLabel.AutoSize = True
        Me.SearchLabel.Location = New System.Drawing.Point(9, 13)
        Me.SearchLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.SearchLabel.Name = "SearchLabel"
        Me.SearchLabel.Size = New System.Drawing.Size(41, 13)
        Me.SearchLabel.TabIndex = 0
        Me.SearchLabel.Text = "Search"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(415, 43)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Product Details"
        '
        'BarcodeLabel
        '
        Me.BarcodeLabel.AutoSize = True
        Me.BarcodeLabel.Location = New System.Drawing.Point(439, 64)
        Me.BarcodeLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.BarcodeLabel.Name = "BarcodeLabel"
        Me.BarcodeLabel.Size = New System.Drawing.Size(47, 13)
        Me.BarcodeLabel.TabIndex = 2
        Me.BarcodeLabel.Text = "Barcode"
        '
        'NameLabel
        '
        Me.NameLabel.AutoSize = True
        Me.NameLabel.Location = New System.Drawing.Point(439, 102)
        Me.NameLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.NameLabel.Name = "NameLabel"
        Me.NameLabel.Size = New System.Drawing.Size(35, 13)
        Me.NameLabel.TabIndex = 3
        Me.NameLabel.Text = "Name"
        '
        'PriceLabel
        '
        Me.PriceLabel.AutoSize = True
        Me.PriceLabel.Location = New System.Drawing.Point(439, 142)
        Me.PriceLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.PriceLabel.Name = "PriceLabel"
        Me.PriceLabel.Size = New System.Drawing.Size(31, 13)
        Me.PriceLabel.TabIndex = 4
        Me.PriceLabel.Text = "Price"
        '
        'StockLabel
        '
        Me.StockLabel.AutoSize = True
        Me.StockLabel.Location = New System.Drawing.Point(439, 182)
        Me.StockLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.StockLabel.Name = "StockLabel"
        Me.StockLabel.Size = New System.Drawing.Size(35, 13)
        Me.StockLabel.TabIndex = 5
        Me.StockLabel.Text = "Stock"
        '
        'SearchTextbox
        '
        Me.SearchTextbox.Location = New System.Drawing.Point(53, 11)
        Me.SearchTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.SearchTextbox.Name = "SearchTextbox"
        Me.SearchTextbox.Size = New System.Drawing.Size(189, 20)
        Me.SearchTextbox.TabIndex = 6
        '
        'SearchButton
        '
        Me.SearchButton.Location = New System.Drawing.Point(254, 7)
        Me.SearchButton.Margin = New System.Windows.Forms.Padding(2)
        Me.SearchButton.Name = "SearchButton"
        Me.SearchButton.Size = New System.Drawing.Size(56, 24)
        Me.SearchButton.TabIndex = 7
        Me.SearchButton.Text = "Search"
        Me.SearchButton.UseVisualStyleBackColor = True
        '
        'RefreshButton
        '
        Me.RefreshButton.Location = New System.Drawing.Point(314, 7)
        Me.RefreshButton.Margin = New System.Windows.Forms.Padding(2)
        Me.RefreshButton.Name = "RefreshButton"
        Me.RefreshButton.Size = New System.Drawing.Size(56, 24)
        Me.RefreshButton.TabIndex = 8
        Me.RefreshButton.Text = "Refresh"
        Me.RefreshButton.UseVisualStyleBackColor = True
        '
        'ProductsGrid
        '
        Me.ProductsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ProductsGrid.Location = New System.Drawing.Point(13, 43)
        Me.ProductsGrid.Margin = New System.Windows.Forms.Padding(2)
        Me.ProductsGrid.Name = "ProductsGrid"
        Me.ProductsGrid.RowTemplate.Height = 24
        Me.ProductsGrid.Size = New System.Drawing.Size(380, 364)
        Me.ProductsGrid.TabIndex = 9
        '
        'BarcodeTextbox
        '
        Me.BarcodeTextbox.Location = New System.Drawing.Point(489, 64)
        Me.BarcodeTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.BarcodeTextbox.Name = "BarcodeTextbox"
        Me.BarcodeTextbox.Size = New System.Drawing.Size(108, 20)
        Me.BarcodeTextbox.TabIndex = 10
        '
        'NameTextbox
        '
        Me.NameTextbox.Location = New System.Drawing.Point(489, 102)
        Me.NameTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.NameTextbox.Name = "NameTextbox"
        Me.NameTextbox.Size = New System.Drawing.Size(108, 20)
        Me.NameTextbox.TabIndex = 11
        '
        'PriceInput
        '
        Me.PriceInput.Location = New System.Drawing.Point(489, 142)
        Me.PriceInput.Margin = New System.Windows.Forms.Padding(2)
        Me.PriceInput.Name = "PriceInput"
        Me.PriceInput.Size = New System.Drawing.Size(106, 20)
        Me.PriceInput.TabIndex = 12
        '
        'StockInput
        '
        Me.StockInput.Location = New System.Drawing.Point(489, 180)
        Me.StockInput.Margin = New System.Windows.Forms.Padding(2)
        Me.StockInput.Name = "StockInput"
        Me.StockInput.Size = New System.Drawing.Size(106, 20)
        Me.StockInput.TabIndex = 13
        '
        'ActiveCheckBox
        '
        Me.ActiveCheckBox.AutoSize = True
        Me.ActiveCheckBox.Location = New System.Drawing.Point(489, 216)
        Me.ActiveCheckBox.Margin = New System.Windows.Forms.Padding(2)
        Me.ActiveCheckBox.Name = "ActiveCheckBox"
        Me.ActiveCheckBox.Size = New System.Drawing.Size(56, 17)
        Me.ActiveCheckBox.TabIndex = 14
        Me.ActiveCheckBox.Text = "Active"
        Me.ActiveCheckBox.UseVisualStyleBackColor = True
        '
        'NewButton
        '
        Me.NewButton.Location = New System.Drawing.Point(430, 249)
        Me.NewButton.Margin = New System.Windows.Forms.Padding(2)
        Me.NewButton.Name = "NewButton"
        Me.NewButton.Size = New System.Drawing.Size(56, 29)
        Me.NewButton.TabIndex = 15
        Me.NewButton.Text = "New"
        Me.NewButton.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(501, 249)
        Me.SaveButton.Margin = New System.Windows.Forms.Padding(2)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(56, 29)
        Me.SaveButton.TabIndex = 16
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(571, 249)
        Me.DeleteButton.Margin = New System.Windows.Forms.Padding(2)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(78, 29)
        Me.DeleteButton.TabIndex = 17
        Me.DeleteButton.Text = "Deactivate"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'ProductManagementForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(669, 422)
        Me.Controls.Add(Me.DeleteButton)
        Me.Controls.Add(Me.SaveButton)
        Me.Controls.Add(Me.NewButton)
        Me.Controls.Add(Me.ActiveCheckBox)
        Me.Controls.Add(Me.StockInput)
        Me.Controls.Add(Me.PriceInput)
        Me.Controls.Add(Me.NameTextbox)
        Me.Controls.Add(Me.BarcodeTextbox)
        Me.Controls.Add(Me.ProductsGrid)
        Me.Controls.Add(Me.RefreshButton)
        Me.Controls.Add(Me.SearchButton)
        Me.Controls.Add(Me.SearchTextbox)
        Me.Controls.Add(Me.StockLabel)
        Me.Controls.Add(Me.PriceLabel)
        Me.Controls.Add(Me.NameLabel)
        Me.Controls.Add(Me.BarcodeLabel)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.SearchLabel)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "ProductManagementForm"
        Me.Text = "ProductManagementForm"
        CType(Me.ProductsGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PriceInput, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockInput, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SearchLabel As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BarcodeLabel As Label
    Friend WithEvents NameLabel As Label
    Friend WithEvents PriceLabel As Label
    Friend WithEvents StockLabel As Label
    Friend WithEvents SearchTextbox As TextBox
    Friend WithEvents SearchButton As Button
    Friend WithEvents RefreshButton As Button
    Friend WithEvents ProductsGrid As DataGridView
    Friend WithEvents BarcodeTextbox As TextBox
    Friend WithEvents NameTextbox As TextBox
    Friend WithEvents PriceInput As NumericUpDown
    Friend WithEvents StockInput As NumericUpDown
    Friend WithEvents ActiveCheckBox As CheckBox
    Friend WithEvents NewButton As Button
    Friend WithEvents SaveButton As Button
    Friend WithEvents DeleteButton As Button
End Class
