using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class EstadoProducto
{
    public int IdEstProducto { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
