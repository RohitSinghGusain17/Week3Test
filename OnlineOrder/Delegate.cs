/// <summary>
/// Delegate OrderStatusChangedHandler to handle the status of the order
/// </summary>
/// <param name="order">Order</param>
/// <param name="newStatus">OrderStatus</param>
public delegate void OrderStatusChangedHandler(Order order, OrderStatus newStatus);