using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class Partner
{
    public int Id { get; set; }

    public string? Type { get; set; }

    public string Name { get; set; } = null!;

    public string? Director { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Adress { get; set; }

    public string? Inn { get; set; }

    public int? Reiting { get; set; }
}
