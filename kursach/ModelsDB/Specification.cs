using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class Specification
{
    public int IdSpecification { get; set; }

    public int IdParentDetail { get; set; }

    public int IdComponentDetail { get; set; }

    public int Quantity { get; set; }

    public virtual CompositionOfDetail IdComponentDetailNavigation { get; set; } = null!;

    public virtual Detail IdParentDetailNavigation { get; set; } = null!;
}
