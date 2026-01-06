using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Sku { get; set; }

    public int Precio { get; set; }

    public int Stock { get; set; }

    public string? ImagenUrl { get; set; }

    public int IdCategoria { get; set; }

    public int IdEstProducto { get; set; }

    public virtual ICollection<CarritoProducto> CarritoProductos { get; set; } = new List<CarritoProducto>();

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual EstadoProducto IdEstProductoNavigation { get; set; } = null!;
}
