using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class EmpresaEnvio
{
    public int IdEmpresa { get; set; }

    public string NombreEmpresa { get; set; } = null!;

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
