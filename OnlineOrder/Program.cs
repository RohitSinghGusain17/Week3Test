using System;
using System.Collections.Generic;

public class Program
{
    static Dictionary<int, Product> products = new Dictionary<int, Product>();//Static Dictionary to store products
    static List<Customer> customers = new List<Customer>();//list to store customers

    public static void Main(string[] args)
    {
        // Add products
        products.Add(1, new Product { Id = 1, Name = "Laptop", Price = 50000 });
        products.Add(2, new Product { Id = 2, Name = "Mouse", Price = 400 });
        products.Add(3, new Product { Id = 3, Name = "Keyboard", Price = 700 });
        products.Add(4, new Product { Id = 4, Name = "Headphones", Price = 1200 });
        products.Add(5, new Product { Id = 5, Name = "Monitor", Price = 9000 });

        // Add customers using AddRange
        customers.AddRange(new List<Customer>
        {
            new Customer { Id = 1, Name = "Rohit" },
            new Customer { Id = 2, Name = "Amit" },
            new Customer { Id = 3, Name = "Neha" }
        });

        // Order
        var order = new Order
        {
            OrderId = 101,
            Customer = customers[1]
        };

        // Add order items using AddRange
        order.Items.AddRange(new List<OrderItem>
        {
            new OrderItem { Product = products[1], Quantity = 1 },
            new OrderItem { Product = products[2], Quantity = 2 }
        });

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
