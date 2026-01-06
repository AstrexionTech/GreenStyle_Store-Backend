using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class Comuna
{
    public int IdComuna { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdRegion { get; set; }

    public virtual ICollection<Direccion> Direccions { get; set; } = new List<Direccion>();

    public virtual Region IdRegionNavigation { get; set; } = null!;
}
