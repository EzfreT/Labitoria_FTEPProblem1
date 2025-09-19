<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        CustomerName = New TextBox()
        BeverageSelection = New ComboBox()
        ApplyLoyaltyDiscount = New CheckBox()
        PlaceOrder = New Button()
        Result = New Label()
        Quantity = New NumericUpDown()
        GroupBox1 = New GroupBox()
        CType(Quantity, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' CustomerName
        ' 
        CustomerName.BackColor = SystemColors.InactiveBorder
        CustomerName.Location = New Point(17, 22)
        CustomerName.Name = "CustomerName"
        CustomerName.Size = New Size(232, 23)
        CustomerName.TabIndex = 0
        ' 
        ' BeverageSelection
        ' 
        BeverageSelection.FormattingEnabled = True
        BeverageSelection.Location = New Point(18, 51)
        BeverageSelection.Name = "BeverageSelection"
        BeverageSelection.Size = New Size(245, 23)
        BeverageSelection.TabIndex = 1
        ' 
        ' ApplyLoyaltyDiscount
        ' 
        ApplyLoyaltyDiscount.AutoSize = True
        ApplyLoyaltyDiscount.BackColor = SystemColors.ButtonHighlight
        ApplyLoyaltyDiscount.Location = New Point(18, 109)
        ApplyLoyaltyDiscount.Name = "ApplyLoyaltyDiscount"
        ApplyLoyaltyDiscount.Size = New Size(148, 19)
        ApplyLoyaltyDiscount.TabIndex = 2
        ApplyLoyaltyDiscount.Text = "Apply Loyalty DIscount"
        ApplyLoyaltyDiscount.UseVisualStyleBackColor = False
        ' 
        ' PlaceOrder
        ' 
        PlaceOrder.Location = New Point(18, 134)
        PlaceOrder.Name = "PlaceOrder"
        PlaceOrder.Size = New Size(148, 22)
        PlaceOrder.TabIndex = 4
        PlaceOrder.Text = "Place Order"
        PlaceOrder.UseVisualStyleBackColor = True
        ' 
        ' Result
        ' 
        Result.AutoSize = True
        Result.BackColor = SystemColors.ButtonFace
        Result.Location = New Point(18, 159)
        Result.Name = "Result"
        Result.Size = New Size(45, 15)
        Result.TabIndex = 5
        Result.Text = "Display"
        ' 
        ' Quantity
        ' 
        Quantity.Location = New Point(17, 80)
        Quantity.Name = "Quantity"
        Quantity.Size = New Size(246, 23)
        Quantity.TabIndex = 6
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.ActiveCaption
        GroupBox1.Controls.Add(CustomerName)
        GroupBox1.Controls.Add(Result)
        GroupBox1.Controls.Add(Quantity)
        GroupBox1.Controls.Add(PlaceOrder)
        GroupBox1.Controls.Add(BeverageSelection)
        GroupBox1.Controls.Add(ApplyLoyaltyDiscount)
        GroupBox1.Location = New Point(261, 88)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(579, 250)
        GroupBox1.TabIndex = 7
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1123, 640)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "Form1"
        CType(Quantity, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents CustomerName As TextBox
    Friend WithEvents BeverageSelection As ComboBox
    Friend WithEvents ApplyLoyaltyDiscount As CheckBox
    Friend WithEvents PlaceOrder As Button
    Friend WithEvents Result As Label
    Friend WithEvents Quantity As NumericUpDown
    Friend WithEvents GroupBox1 As GroupBox

End Class
