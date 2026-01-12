using System;
using System.Collections.Generic;
/// <summary>
/// Class order Service
/// </summary>
public class OrderService
{
    public OrderStatusChangedHandler? StatusChangedDelegate; //Delegate

    private Dictionary<OrderStatus, List<OrderStatus>> _validTransitions = new Dictionary<OrderStatus, List<OrderStatus>>//Dictionary to store order status
    {
        { OrderStatus.Created, new List<OrderStatus>{ OrderStatus.Paid, OrderStatus.Cancelled }},
        { OrderStatus.Paid, new List<OrderStatus>{ OrderStatus.Packed }},
        { OrderStatus.Packed, new List<OrderStatus>{ OrderStatus.Shipped }},
        { OrderStatus.Shipped, new List<OrderStatus>{ OrderStatus.Delivered }},
    };
    /// <summary>
    /// Function to change status of order
    /// </summary>
    /// <param name="order">Order</param>
    /// <param name="newStatus">Order</param>
    /// <exception cref="ArgumentException">Error</exception>
    public void ChangeStatus(Order order, OrderStatus newStatus)
    {
        if (!_validTransitions.ContainsKey(order.Status) || !_validTransitions[order.Status].Contains(newStatus))
        {
            Console.WriteLine($"Invalid transition: {order.Status} → {newStatus}");
            return;
        }

        order.SetStatus(newStatus);
        Console.WriteLine($"Order #{order.OrderId} status changed to {newStatus}");

        if (StatusChangedDelegate != null)
        {
            foreach (OrderStatusChangedHandler handler in StatusChangedDelegate.GetInvocationList())
            {
                try
                {
                    handler(order, newStatus);
                }
                catch
                {
                    throw new ArgumentException("Error while handing");
                }
            }
        }
    }
}
