using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class PartnerProduct
{
    public int Id { get; set; }

    public string? Nameofproduct { get; set; }

    public string? Nameofpartner { get; set; }

    public int? Count { get; set; }

    public DateOnly? Date { get; set; }

    public virtual Partner? NameofpartnerNavigation { get; set; }

    public virtual Product? NameofproductNavigation { get; set; }
}
