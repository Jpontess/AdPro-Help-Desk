using System;
using System.Collections.Generic;

namespace AdProHelpDesk.Models;

public partial class Chamado
{
    public int ChamadoId { get; set; }

    public string Titulo { get; set; } = null!;

    public string? DescricaoInicial { get; set; }

    public DateTime DataAbertura { get; set; }

    public int SolicitanteId { get; set; }

    public int StatusId { get; set; }

    public int CategoriaId { get; set; }

    public int? AtendenteId { get; set; }

    public DateTime? DataFechamento { get; set; }

    public int SlaHoras { get; set; }

    public virtual Usuario? Atendente { get; set; }

    public virtual CategoriaChamado Categoria { get; set; } = null!;

    public virtual ICollection<InteracaoChamado> InteracaoChamados { get; set; } = new List<InteracaoChamado>();

    public virtual Usuario Solicitante { get; set; } = null!;

    public virtual StatusChamado Status { get; set; } = null!;
}
