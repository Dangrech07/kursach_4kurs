using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class WarehouseStock
{
    public int IdDetail { get; set; }

    public int IdWarehouse { get; set; }

    public int Quantity { get; set; }

    public DateTime LastUpdate { get; set; }

    public virtual Detail IdDetailNavigation { get; set; } = null!;

    public virtual Warehouse IdWarehouseNavigation { get; set; } = null!;
}
