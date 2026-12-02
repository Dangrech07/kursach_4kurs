using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class Detail
{
    public int IdDetail { get; set; }

    public int Code { get; set; }

    public string NameDetail { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public string IsPurchased { get; set; } = null!;

    public virtual CompositionOfDetail CodeNavigation { get; set; } = null!;

    public virtual ICollection<ProductionOrderComponent> ProductionOrderComponents { get; set; } = new List<ProductionOrderComponent>();

    public virtual ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();

    public virtual ICollection<Specification> SpecificationIdComponentDetailNavigations { get; set; } = new List<Specification>();

    public virtual ICollection<Specification> SpecificationIdParentDetailNavigations { get; set; } = new List<Specification>();

    public virtual ICollection<WarehouseStock> WarehouseStocks { get; set; } = new List<WarehouseStock>();
}
