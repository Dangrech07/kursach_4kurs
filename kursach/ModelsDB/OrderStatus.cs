using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class OrderStatus
{
    public byte Status { get; set; }

    public string NameStatus { get; set; } = null!;

    public bool IsFinal { get; set; }

    public virtual ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();
}
