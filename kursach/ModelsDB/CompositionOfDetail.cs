using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class CompositionOfDetail
{
    public int Code { get; set; }

    public string NameDetail { get; set; } = null!;

    public bool? Steel { get; set; }

    public bool? CastIron { get; set; }

    public bool? Aluminum { get; set; }

    public bool? Copper { get; set; }

    public bool? Brass { get; set; }

    public bool? Bronze { get; set; }

    public virtual ICollection<Detail> Details { get; set; } = new List<Detail>();
}
