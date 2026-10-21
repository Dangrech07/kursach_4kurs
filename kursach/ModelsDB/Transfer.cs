using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class Transfer
{
    public int IdСonversion { get; set; }

    public int QuantitySteel { get; set; }

    public int QuantityCastIron { get; set; }

    public int QuantityAluminum { get; set; }

    public int QuantityCooper { get; set; }

    public int QuantityBrass { get; set; }

    public int QuantityBronze { get; set; }

    public int IdUser { get; set; }

    public DateTime DateOfTransfer { get; set; }

    public virtual User IdUserNavigation { get; set; } = null!;
}
