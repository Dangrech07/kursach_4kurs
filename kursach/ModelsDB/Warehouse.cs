using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class Warehouse
{
    public int IdWarehouse { get; set; }

    public string NameWarehouse { get; set; } = null!;

    public string? Address { get; set; }

    public virtual ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();

    public virtual ICollection<WarehouseStock> WarehouseStocks { get; set; } = new List<WarehouseStock>();
}
