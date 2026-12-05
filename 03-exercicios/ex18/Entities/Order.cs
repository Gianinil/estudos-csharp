using System;
using ex18.Entities;
using ex18.Entities.Enums;
using System.Globalization;
using System.Text;

namespace ex18.Entities;


public class Order
{
    public DateTime Moment { get; set; }
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    public DateTime Date { get; set; }

    public OrderStatus Status { get; set; }
    
    public void AddItem(OrderItem item)
    {
        Items.Add(item);
    }

    public void RemoveItem(OrderItem item)
    {
        Items.Remove(item);
    }

    public double Total()
    {
        double sum = 0.0;
        foreach (OrderItem item in Items) {
            sum += item.SubTotal();
        }
        return sum;
    }
    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Order moment: " + Moment.ToString("dd/MM/yyyy HH:mm:ss"));
        sb.AppendLine("Order status: " + Status);
        sb.AppendLine("Client: " + typeof(Client));
        sb.AppendLine("Order items:");
        foreach (OrderItem item in Items)
        {
            sb.AppendLine(item.ToString());
        }
        sb.AppendLine("Total price: $" + Total().ToString("F2", CultureInfo.InvariantCulture));
        return sb.ToString();
    }
}