using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        // Products
        var products = new Dictionary<int, Product>
        {
            {1, new Product{Id=1, Name="Laptop", Price=50000}},
            {2, new Product{Id=2, Name="Mouse", Price=400}},
            {3, new Product{Id=3, Name="Keyboard", Price=700}},
            {4, new Product{Id=4, Name="Headphones", Price=1200}},
            {5, new Product{Id=5, Name="Monitor", Price=9000}}
        };

        // Customers
        var customers = new List<Customer>
        {
            new Customer{Id=1, Name="Rohit"},
            new Customer{Id=2, Name="Amit"},
            new Customer{Id=3, Name="Neha"}
        };

        // Order
        var order = new Order
        {
            OrderId = 101,
            Customer = customers[1]
        };

        order.Items.Add(new OrderItem { Product = products[1], Quantity = 1 });
        order.Items.Add(new OrderItem { Product = products[2], Quantity = 2 });

        var pricing = new PricingService();
        var orderService = new OrderService();

        // Notifications
        var customerNotify = new CustomerNotification();
        var logisticsNotify = new LogisticsNotification();

        orderService.StatusChangedDelegate += customerNotify.Notify;
        orderService.StatusChangedDelegate += logisticsNotify.Notify;

        orderService.ChangeStatus(order, OrderStatus.Paid);
        orderService.ChangeStatus(order, OrderStatus.Packed);
        orderService.ChangeStatus(order, OrderStatus.Shipped);
        orderService.ChangeStatus(order, OrderStatus.Delivered);

        var report = new OrderReportService();
        report.PrintOrder(order, pricing.CalculateTotal(order));

        Console.ReadLine();
    }
}
