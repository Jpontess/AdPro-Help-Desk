using System;
using System.Collections.Generic;

namespace AdProHelpDesk.Models;

public partial class FuncaoUsuario
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
