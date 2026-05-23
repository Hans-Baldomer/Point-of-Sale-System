<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserManagementForm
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
        Me.UsersGrid = New System.Windows.Forms.DataGridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.DeactivateButton = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.NewButton = New System.Windows.Forms.Button()
        Me.ActiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.RoleComboBox = New System.Windows.Forms.ComboBox()
        Me.PasswordTextbox = New System.Windows.Forms.TextBox()
        Me.UsernameTextbox = New System.Windows.Forms.TextBox()
        Me.FullnameTextbox = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.UsersGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'UsersGrid
        '
        Me.UsersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.UsersGrid.Location = New System.Drawing.Point(14, 15)
        Me.UsersGrid.Margin = New System.Windows.Forms.Padding(2)
        Me.UsersGrid.Name = "UsersGrid"
        Me.UsersGrid.RowTemplate.Height = 24
        Me.UsersGrid.Size = New System.Drawing.Size(338, 377)
        Me.UsersGrid.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.DeactivateButton)
        Me.GroupBox1.Controls.Add(Me.SaveButton)
        Me.GroupBox1.Controls.Add(Me.NewButton)
        Me.GroupBox1.Controls.Add(Me.ActiveCheckBox)
        Me.GroupBox1.Controls.Add(Me.RoleComboBox)
        Me.GroupBox1.Controls.Add(Me.PasswordTextbox)
        Me.GroupBox1.Controls.Add(Me.UsernameTextbox)
        Me.GroupBox1.Controls.Add(Me.FullnameTextbox)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(365, 15)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Size = New System.Drawing.Size(234, 377)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "User Detail"
        '
        'Label5
        '
        Me.Label5.Location = New System.Drawing.Point(17, 268)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(212, 46)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "Leave password blank when editing to keep it unchanged"
        '
        'DeactivateButton
        '
        Me.DeactivateButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!)
        Me.DeactivateButton.Location = New System.Drawing.Point(149, 221)
        Me.DeactivateButton.Margin = New System.Windows.Forms.Padding(2)
        Me.DeactivateButton.Name = "DeactivateButton"
        Me.DeactivateButton.Size = New System.Drawing.Size(80, 32)
        Me.DeactivateButton.TabIndex = 11
        Me.DeactivateButton.Text = "Deactivate"
        Me.DeactivateButton.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveButton.Location = New System.Drawing.Point(71, 221)
        Me.SaveButton.Margin = New System.Windows.Forms.Padding(2)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(67, 32)
        Me.SaveButton.TabIndex = 10
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'NewButton
        '
        Me.NewButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewButton.Location = New System.Drawing.Point(4, 221)
        Me.NewButton.Margin = New System.Windows.Forms.Padding(2)
        Me.NewButton.Name = "NewButton"
        Me.NewButton.Size = New System.Drawing.Size(59, 32)
        Me.NewButton.TabIndex = 9
        Me.NewButton.Text = "New"
        Me.NewButton.UseVisualStyleBackColor = True
        '
        'ActiveCheckBox
        '
        Me.ActiveCheckBox.AutoSize = True
        Me.ActiveCheckBox.Location = New System.Drawing.Point(82, 176)
        Me.ActiveCheckBox.Margin = New System.Windows.Forms.Padding(2)
        Me.ActiveCheckBox.Name = "ActiveCheckBox"
        Me.ActiveCheckBox.Size = New System.Drawing.Size(56, 17)
        Me.ActiveCheckBox.TabIndex = 8
        Me.ActiveCheckBox.Text = "Active"
        Me.ActiveCheckBox.UseVisualStyleBackColor = True
        '
        'RoleComboBox
        '
        Me.RoleComboBox.FormattingEnabled = True
        Me.RoleComboBox.Items.AddRange(New Object() {"admin", "cashier"})
        Me.RoleComboBox.Location = New System.Drawing.Point(82, 137)
        Me.RoleComboBox.Margin = New System.Windows.Forms.Padding(2)
        Me.RoleComboBox.Name = "RoleComboBox"
        Me.RoleComboBox.Size = New System.Drawing.Size(136, 21)
        Me.RoleComboBox.TabIndex = 7
        '
        'PasswordTextbox
        '
        Me.PasswordTextbox.Location = New System.Drawing.Point(83, 98)
        Me.PasswordTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.PasswordTextbox.Name = "PasswordTextbox"
        Me.PasswordTextbox.Size = New System.Drawing.Size(136, 20)
        Me.PasswordTextbox.TabIndex = 6
        '
        'UsernameTextbox
        '
        Me.UsernameTextbox.Location = New System.Drawing.Point(83, 61)
        Me.UsernameTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.UsernameTextbox.Name = "UsernameTextbox"
        Me.UsernameTextbox.Size = New System.Drawing.Size(136, 20)
        Me.UsernameTextbox.TabIndex = 5
        '
        'FullnameTextbox
        '
        Me.FullnameTextbox.Location = New System.Drawing.Point(82, 26)
        Me.FullnameTextbox.Margin = New System.Windows.Forms.Padding(2)
        Me.FullnameTextbox.Name = "FullnameTextbox"
        Me.FullnameTextbox.Size = New System.Drawing.Size(136, 20)
        Me.FullnameTextbox.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(24, 140)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(29, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Role"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(24, 101)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(53, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Password"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 63)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Username"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 26)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Full Name"
        '
        'UserManagementForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(608, 428)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.UsersGrid)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "UserManagementForm"
        Me.Text = "UserManagementForm"
        CType(Me.UsersGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents UsersGrid As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents DeactivateButton As Button
    Friend WithEvents SaveButton As Button
    Friend WithEvents NewButton As Button
    Friend WithEvents ActiveCheckBox As CheckBox
    Friend WithEvents RoleComboBox As ComboBox
    Friend WithEvents PasswordTextbox As TextBox
    Friend WithEvents UsernameTextbox As TextBox
    Friend WithEvents FullnameTextbox As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
