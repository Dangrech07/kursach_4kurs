using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class CompositionOfDetail
{
    public int IdCompDetail { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Specification> Specifications { get; set; } = new List<Specification>();
}
