using System;
using System.Collections.Generic;

namespace AdProHelpDesk.Models;

public partial class InteracaoChamado
{
    public int Id { get; set; }

    public int ChamadoId { get; set; }

    public int UsuarioId { get; set; }

    public string Descricao { get; set; } = null!;

    public DateTime DataHora { get; set; }

    public bool IsPrivado { get; set; }

    public virtual Chamado Chamado { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
