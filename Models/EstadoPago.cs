using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class EstadoPago
{
    public int IdEstPago { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
