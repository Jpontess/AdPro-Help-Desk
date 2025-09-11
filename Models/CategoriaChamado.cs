using System;
using System.Collections.Generic;

namespace AdProHelpDesk.Models;

public partial class CategoriaChamado
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();
}
