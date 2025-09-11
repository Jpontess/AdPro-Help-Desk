using System;
using System.Collections.Generic;

namespace AdProHelpDesk.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public string? Telefone { get; set; }

    public int FuncaoUsuarioId { get; set; }

    public int DepartamentoId { get; set; }

    public int EmpresaId { get; set; }

    public string? CodigoRecuperacao { get; set; }

    public DateTime? DataExpiracaoCodigo { get; set; }

    public virtual ICollection<Chamado> ChamadoAtendentes { get; set; } = new List<Chamado>();

    public virtual ICollection<Chamado> ChamadoSolicitantes { get; set; } = new List<Chamado>();

    public virtual Departamento Departamento { get; set; } = null!;

    public virtual Empresa Empresa { get; set; } = null!;

    public virtual FuncaoUsuario FuncaoUsuario { get; set; } = null!;

    public virtual ICollection<InteracaoChamado> InteracaoChamados { get; set; } = new List<InteracaoChamado>();
}
