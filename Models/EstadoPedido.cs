using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class EstadoPedido
{
    public int IdEstPedido { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
