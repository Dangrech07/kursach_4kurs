using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class ProductionOrderComponent
{
    public int IdOrder { get; set; }

    public int IdComponentDetail { get; set; }

    public int QuantityPlanned { get; set; }

    public int? QuantityActual { get; set; }

    public virtual Detail IdComponentDetailNavigation { get; set; } = null!;

    public virtual ProductionOrder IdOrderNavigation { get; set; } = null!;
}
