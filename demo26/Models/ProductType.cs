using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class ProductType
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public decimal? Koef { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
