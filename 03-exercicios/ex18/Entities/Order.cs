using System;
using ex18.Entities;
using ex18.Entities.Enums;

namespace ex18.Entities;

public class Order
{
    public DateTime Date { get; set; }

    public OrderStatus Status { get; set; }
}