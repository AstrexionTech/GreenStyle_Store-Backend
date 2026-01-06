using System;
using System.Collections.Generic;

namespace GreenStyle_Store_Backend.Models;

public partial class RolUsuario
{
    public int IdRol { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
