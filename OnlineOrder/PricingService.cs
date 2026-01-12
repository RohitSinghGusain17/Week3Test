using System.Collections.Generic;
/// <summary>
/// Class PricingService to calculate the price of the product
/// </summary>
public class PricingService
{
    /// <summary>
    /// Fucntion to calculate the total price
    /// </summary>
    /// <param name="order">Order</param>
    /// <returns>total</returns>
    public double CalculateTotal(Order order)
    {
        double subtotal = 0;
        foreach (var item in order.Items)
            subtotal += item.GetTotal();

        double discount = subtotal * 0.10;
        double tax = (subtotal - discount) * 0.05;

        return subtotal - discount + tax;
    }
}
