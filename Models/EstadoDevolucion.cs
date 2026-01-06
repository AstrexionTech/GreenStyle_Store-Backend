using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class EstadoDevolucion
{
    public int IdEstDevolucion { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Devolucion> Devoluciones { get; set; } = new List<Devolucion>();
}
