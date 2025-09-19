Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Populate ComboBox with beverage items
        BeverageSelection.Items.Add("Espresso")
        BeverageSelection.Items.Add("Latte")
        BeverageSelection.Items.Add("Capucinno")
        BeverageSelection.Items.Add("Americano")
        BeverageSelection.Items.Add("Mocha")
        Quantity.Value = 1 ' default quantity
    End Sub

    Private Sub PlaceOrder_Click(sender As Object, e As EventArgs) Handles PlaceOrder.Click
        ' Validate inputs
        If CustomerName.Text.Trim() = "" Then
            MessageBox.Show("Please enter customer name.")
            Exit Sub
        End If

        If BeverageSelection.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a beverage.")
            Exit Sub
        End If

        ' Get selected beverage and quantity
        Dim selectedBeverage As String = BeverageSelection.SelectedItem.ToString()
        Dim quantityOrdered As Integer = CInt(Quantity.Value)

        ' Determine beverage price (using Select Case for simplicity)
        Dim price As Decimal
        Select Case selectedBeverage
            Case "Espresso"
                price = 120
            Case "Latte"
                price = 150
            Case "Capucinno"
                price = 160
            Case "Americano"
                price = 130
            Case "Mocha"
                price = 170
            Case Else
                price = 0
        End Select

        ' Calculate subtotal
        Dim subtotal As Decimal = price * quantityOrdered

        ' Calculate discount
        Dim discountAmount As Decimal = 0
        If ApplyLoyaltyDiscount.Checked Then
            discountAmount = subtotal * 0.1D
        End If

        ' Calculate final total
        Dim finalTotal As Decimal = subtotal - discountAmount

        ' Display results in label
        Result.Text = "Subtotal: ₱" & subtotal.ToString("0.00") & vbCrLf &
                      "Discount: ₱" & discountAmount.ToString("0.00") & vbCrLf &
                      "Final Total: ₱" & finalTotal.ToString("0.00")

        ' Show confirmation message
        MessageBox.Show("Order for " & CustomerName.Text & " submitted." & vbCrLf &
                        "Total: ₱" & finalTotal.ToString("0.00"))
    End Sub

End Class