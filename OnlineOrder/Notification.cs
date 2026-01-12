/// <summary>
/// class for customer notification 
/// </summary>
public class CustomerNotification
{
    public void Notify(Order order, OrderStatus status) //function to notify the status
    {
        Console.WriteLine($"Customer Alert: Order #{order.OrderId} is now {status}");
    }
}
/// <summary>
/// class for Logistic notification 
/// </summary>
public class LogisticsNotification
{
    public void Notify(Order order, OrderStatus status)//function to notify the status
    {
        if (status == OrderStatus.Shipped)
            Console.WriteLine($"Logistics: Dispatch scheduled for Order #{order.OrderId}");
    }
}