using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class Transfer
{
    public int IdConversion { get; set; }

    public int IdDetail { get; set; }

    public int? IdWarehouseFrom { get; set; }

    public int? IdWarehouseTo { get; set; }

    public int Quantity { get; set; }

    public int IdUser { get; set; }

    public DateTime DateOfTransfer { get; set; }

    public string? Comment { get; set; }

    public byte OperationType { get; set; }

    public virtual Detail IdDetailNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;

    public virtual Warehouse? IdWarehouseFromNavigation { get; set; }

    public virtual Warehouse? IdWarehouseToNavigation { get; set; }
}
