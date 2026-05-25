using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Article { get; set; } = null!;

    public decimal MinPrice { get; set; }

    public virtual ProductType TypeNavigation { get; set; } = null!;
}
