using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class Devolucion
{
    public int IdDevolucion { get; set; }

    public DateTime? FechaSolicitud { get; set; }

    public string? Motivo { get; set; }

    public string? ComentarioSoporte { get; set; }

    public int IdPedido { get; set; }

    public int IdEstDevolucion { get; set; }

    public virtual EstadoDevolucion IdEstDevolucionNavigation { get; set; } = null!;

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;
}
