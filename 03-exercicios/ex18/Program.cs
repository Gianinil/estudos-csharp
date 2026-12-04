using System;
using ex18.Entities.Enums;
using ex18.Entities;
using System.Globalization;

class  Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter cliente data: ");
        
        Client client = new Client();
        
        Console.Write("Name: ");
        client.Name = Console.ReadLine();
        Console.Write("Email: ");
        client.Email = Console.ReadLine();
        Console.Write("Birth date (DD/MM/YYYY): ");
        client.BirthDate = DateTime.Parse(Console.ReadLine());
        
        
        Console.WriteLine("Enter order data: ");
        
        Order order = new Order();

        Console.Write("Status: ");
        order.Status = Enum.Parse<OrderStatus>(Console.ReadLine());
        
        Console.Write( "How many itens to this order? : ");
        
        
        
        int n = int.Parse(Console.ReadLine());
        
        for (int i = 1; i <= n; i++)
        {
            Console.WriteLine($"Enter #{i} item data:");
            Console.Write("Product name: ");
            string productName = Console.ReadLine();
            Console.Write("Product price: ");
            double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Product product = new Product(productName, price);

            Console.Write("Quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            OrderItem orderItem = new OrderItem(quantity, price, product);

            order.AddItem(orderItem);
        }

        Console.WriteLine();
        Console.WriteLine("ORDER SUMMARY:");
        Console.WriteLine(order);

    }
}