using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class VwCompositionOfDetail
{
    public int IdDetail { get; set; }

    public string НазваниеДетали { get; set; } = null!;

    public bool? Сталь { get; set; }

    public bool? Чугун { get; set; }

    public bool? Алюминий { get; set; }

    public bool? Медь { get; set; }

    public bool? Латунь { get; set; }

    public bool? Бронза { get; set; }
}
