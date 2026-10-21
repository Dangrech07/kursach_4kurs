using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class UserRole
{
    public int IdRole { get; set; }

    public string NameRole { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
