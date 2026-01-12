using System.Collections.Generic;
/// <summary>
/// Class for Order
/// </summary>
public class Order
{
    public int OrderId { get; set; }//order id
    required public Customer Customer { get; set; }//customer
    private OrderStatus status; // status of order
    public OrderStatus Status => status;

    public List<OrderItem> Items= new List<OrderItem>(); //List of order items
    public List<OrderStatusLog> StatusHistory = new List<OrderStatusLog>(); // List of order status log 

    /// <summary>
    /// Function to set the status of the order 
    /// </summary>
    /// <param name="newStatus">newStatus of the order</param>
    public void SetStatus(OrderStatus newStatus)
    {
        StatusHistory.Add(new OrderStatusLog //adding order status log
        {
            OldStatus = status,
            NewStatus = newStatus,
            TimeStamp = DateTime.Now
        });

        status = newStatus;//changing status
    }
}