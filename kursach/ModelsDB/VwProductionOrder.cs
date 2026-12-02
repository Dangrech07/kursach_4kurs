using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class VwProductionOrder
{
    public int IdOrder { get; set; }

    public string Деталь { get; set; } = null!;

    public int Количество { get; set; }

    public string Склад { get; set; } = null!;

    public string Пользователь { get; set; } = null!;

    public string Статус { get; set; } = null!;

    public DateTime ДатаСоздания { get; set; }

    public DateTime? ДатаЗавершения { get; set; }
}
