using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class MaterialType
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public decimal? Brak { get; set; }

    public virtual Product? NameNavigation { get; set; }
}
