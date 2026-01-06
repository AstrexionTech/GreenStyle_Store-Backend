using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class Pago
{
    public int IdPago { get; set; }

    public string? ReferenciaExterna { get; set; }

    public int Monto { get; set; }

    public DateTime? FechaPago { get; set; }

    public int IdPedido { get; set; }

    public int IdEstPago { get; set; }

    public int IdMetodoPago { get; set; }

    public virtual EstadoPago IdEstPagoNavigation { get; set; } = null!;

    public virtual MetodoPago IdMetodoPagoNavigation { get; set; } = null!;

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;
}
