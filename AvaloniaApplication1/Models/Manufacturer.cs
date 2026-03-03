using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class Manufacturer
{
    public int Idmanufacturer { get; set; }

    public string Namemanufacturer { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
