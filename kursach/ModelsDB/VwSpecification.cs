using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class VwSpecification
{
    public int IdSpecification { get; set; }

    public string РодительскаяДеталь { get; set; } = null!;

    public string Компонент { get; set; } = null!;

    public int Количество { get; set; }
}
