using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class Region
{
    public int IdRegion { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Comuna> Comunas { get; set; } = new List<Comuna>();
}
