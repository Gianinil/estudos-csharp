using System;
using ex18.Entities.Enums;
using ex18.Entities;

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

        OrderItem orderItem = new OrderItem();
        
        orderItem.Quantity = int.Parse(Console.ReadLine());

    }
}