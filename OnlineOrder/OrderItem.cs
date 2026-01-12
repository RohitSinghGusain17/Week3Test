/// <summary>
/// Class OrderItem of the ordered product
/// </summary>
public class OrderItem
{
    required public Product Product { get; set; }//type of Product
    public int Quantity { get; set; }//Product quantity
    /// <summary>
    /// Function to get total price
    /// </summary>
    /// <returns>total price</returns>
    public double GetTotal()
    {
        return Product.Price * Quantity;
    }
}
