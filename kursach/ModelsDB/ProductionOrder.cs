using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class ProductionOrder
{
    public int IdOrder { get; set; }

    public int IdDetail { get; set; }

    public int Quantity { get; set; }

    public int IdWarehouseTo { get; set; }

    public int IdUser { get; set; }

    public string Status { get; set; } = null!;

    public DateTime DateCreated { get; set; }

    public DateTime? DateCompleted { get; set; }

    public virtual Detail IdDetailNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;

    public virtual Warehouse IdWarehouseToNavigation { get; set; } = null!;

    public virtual ICollection<ProductionOrderComponent> ProductionOrderComponents { get; set; } = new List<ProductionOrderComponent>();

    public virtual OrderStatus StatusNavigation { get; set; } = null!;
}
