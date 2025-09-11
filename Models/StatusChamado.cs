using System;
using System.Collections.Generic;

namespace AdProHelpDesk.Models;

public partial class StatusChamado
{
    public int Id { get; set; }

    public string Descricao { get; set; } = null!;

    public virtual ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();
}
