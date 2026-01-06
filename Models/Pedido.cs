using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class Pedido
{
    public int IdPedido { get; set; }

    public DateTime? FechaPedido { get; set; }

    public int TotalPedido { get; set; }

    public string? NumeroSeguimiento { get; set; }

    public int? PuntosUsados { get; set; }

    public int? PuntosGanados { get; set; }

    public int IdUsuario { get; set; }

    public int IdEstPedido { get; set; }

    public int? IdEmpresa { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual ICollection<Devolucion> Devoluciones { get; set; } = new List<Devolucion>();

    public virtual EmpresaEnvio? IdEmpresaNavigation { get; set; }

    public virtual EstadoPedido IdEstPedidoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual Pago? Pago { get; set; }
}
