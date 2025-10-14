using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AdProHelpDesk.Models;

public partial class Usuario
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Por favor informe um nome para o usuário")]
    public string? Nome { get; set; }


    [Required(ErrorMessage = "Por favor informe um E-mail para o usuário")]
    public string? Email { get; set; }


    [Required(ErrorMessage = "Por favor informe uma senha para o usuário")]
    public string? SenhaHash { get; set; } 

    public string? Telefone { get; set; }

    public int FuncaoUsuarioId { get; set; }

    public int DepartamentoId { get; set; }


    [Required(ErrorMessage = "Por favor informe a qual empresa o usuário pertence")]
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
