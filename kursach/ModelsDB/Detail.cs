using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class Detail
{
    public int IdDetail { get; set; }

    public string Code { get; set; } = null!;

    public string NameDetail { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public string IsPurchased { get; set; } = null!;

    public bool IsPurchasedBit { get; set; }

    public bool IsActive { get; set; }

    public virtual CompositionOfDetail? CompositionOfDetail { get; set; }

    public virtual ICollection<ProductionOrderComponent> ProductionOrderComponents { get; set; } = new List<ProductionOrderComponent>();

    public virtual ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();

    public virtual ICollection<Specification> Specifications { get; set; } = new List<Specification>();

    public virtual ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();

    public virtual ICollection<WarehouseStock> WarehouseStocks { get; set; } = new List<WarehouseStock>();
}
