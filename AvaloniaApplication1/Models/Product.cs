using System;
using System.Collections.Generic;

namespace AvaloniaApplication1.Models;

public partial class Product
{
    public int Idproduct { get; set; }

    public string Nameproduct { get; set; } = null!;

    public decimal? Cost { get; set; }

    public int Idmanufacturer { get; set; }

    public DateTime Dateproduction { get; set; }

    public virtual Manufacturer IdmanufacturerNavigation { get; set; } = null!;
}
