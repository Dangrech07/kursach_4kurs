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

    public virtual ProductionOrderComponent? ProductionOrderComponent { get; set; }

    public virtual ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();

    public virtual ICollection<Specification> SpecificationIdComponentDetailNavigations { get; set; } = new List<Specification>();

    public virtual ICollection<Specification> SpecificationIdParentDetailNavigations { get; set; } = new List<Specification>();
}
