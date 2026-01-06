using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string? RutUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int? Telefono { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public int? PuntosCliente { get; set; }

    public int IdRol { get; set; }

    public virtual ICollection<Carrito> Carritos { get; set; } = new List<Carrito>();

    public virtual ICollection<Direccion> Direccions { get; set; } = new List<Direccion>();

    public virtual RolUsuario IdRolNavigation { get; set; } = null!;

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
