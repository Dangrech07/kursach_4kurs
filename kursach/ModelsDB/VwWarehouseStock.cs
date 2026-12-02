using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class VwWarehouseStock
{
    public int IdDetail { get; set; }

    public string Деталь { get; set; } = null!;

    public int IdWarehouse { get; set; }

    public string Склад { get; set; } = null!;

    public int Количество { get; set; }

    public DateTime ПоследнееИзменение { get; set; }
}
