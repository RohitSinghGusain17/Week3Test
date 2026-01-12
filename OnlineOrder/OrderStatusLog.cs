/// <summary>
/// Class of OrderStatus Log
/// </summary>
public class OrderStatusLog
{
    public OrderStatus OldStatus { get; set; } //old status of product
    public OrderStatus NewStatus { get; set; }//new status of product
    public DateTime TimeStamp { get; set; } // time stamp
}