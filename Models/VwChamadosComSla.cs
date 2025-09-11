using System;
using System.Collections.Generic;

namespace AdProHelpDesk.Models;

public partial class VwChamadosComSla
{
    public int ChamadoId { get; set; }

    public string Titulo { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime DataAbertura { get; set; }

    public DateTime? SlaPrevisto { get; set; }

    public DateTime? DataFechamento { get; set; }

    public int? HorasPassadas { get; set; }

    public string StatusSla { get; set; } = null!;

    public string SolicitanteNome { get; set; } = null!;

    public string SolicitanteEmail { get; set; } = null!;

    public string SolicitanteEmpresa { get; set; } = null!;

    public string? AtendenteNome { get; set; }
}
