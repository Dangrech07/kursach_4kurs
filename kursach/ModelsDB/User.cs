using System;
using System.Collections.Generic;

namespace kursach.ModelsDB;

public partial class User
{
    public int UserId { get; set; }

    public string LastName { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Role { get; set; }

    public DateTime DateOfBirth { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();

    public virtual UserRole RoleNavigation { get; set; } = null!;

    public virtual ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();
}
