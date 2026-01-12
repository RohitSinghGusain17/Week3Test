using System;
using System.ComponentModel.DataAnnotations;
/// <summary>
/// class OrderReport Service to Print the order report
/// </summary>
public class OrderReportService
{
    /// <summary>
    /// Function to print order report
    /// </summary>
    /// <param name="order">order</param>
    /// <param name="total">total</param>
    public void PrintOrder(Order order, double total)
    {
        Console.WriteLine($"\n Order #{order.OrderId} Customer: {order.Customer.Name}");
        Console.WriteLine("Items:");
        foreach (var item in order.Items)
            Console.WriteLine($" - {item.Product.Name} - {item.Quantity} = {item.GetTotal()}");

        Console.WriteLine($"Total Amount: {total}");
        Console.WriteLine($"Current Status: {order.Status}");

        Console.WriteLine("Status History:");
        foreach (var log in order.StatusHistory)
            Console.WriteLine($"{log.OldStatus} - {log.NewStatus} at {log.TimeStamp}");
    }
}
