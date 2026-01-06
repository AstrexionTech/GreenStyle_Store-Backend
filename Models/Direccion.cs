using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class Direccion
{
    public int IdDireccion { get; set; }

    public string Direccion1 { get; set; } = null!;

    public int? CodigoPostal { get; set; }

    public int IdUsuario { get; set; }

    public int IdComuna { get; set; }

    public virtual Comuna IdComunaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
