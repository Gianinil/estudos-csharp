using System;
using System.Globalization;
using Enum.Entities;
using Enum.Entities.Enums;

namespace Enum
{
    class Program
    {
        static void Main(string[] args)
        {
            pedido pedid = new pedido
            {
                Id = 1080,
                Moment = DateTime.Now,
                Status = OrderStatus.PendingPayment
            };

            Console.WriteLine(pedid);
            
            string txt = OrderStatus.PendingPayment.ToString();
            Console.WriteLine(txt);
            
            OrderStatus os = System.Enum.Parse<OrderStatus>("Delivered");
            
            Console.WriteLine(os);
            Console.WriteLine(txt);
            
        }
    }
}