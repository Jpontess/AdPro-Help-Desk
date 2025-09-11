using System;
using System.Collections.Generic;
using AdProHelpDesk.Models;
using Microsoft.EntityFrameworkCore;

namespace AdProHelpDesk.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CategoriaChamado> CategoriaChamados { get; set; }

    public virtual DbSet<Chamado> Chamados { get; set; }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<FuncaoUsuario> FuncaoUsuarios { get; set; }

    public virtual DbSet<InteracaoChamado> InteracaoChamados { get; set; }

    public virtual DbSet<StatusChamado> StatusChamados { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VwChamadosComSla> VwChamadosComSlas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=JOAOPEDRO;Database=AdProHelpDesk;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoriaChamado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC27487A2AE6");

            entity.ToTable("CategoriaChamado");

            entity.HasIndex(e => e.Nome, "UQ__Categori__7D8FE3B233C55C3A").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Chamado>(entity =>
        {
            entity.HasKey(e => e.ChamadoId).HasName("PK__Chamado__52CCE9820238E13C");

            entity.ToTable("Chamado", tb => tb.HasTrigger("TRG_ValidarFechamentoChamado"));

            entity.Property(e => e.ChamadoId).HasColumnName("Chamado_ID");
            entity.Property(e => e.AtendenteId).HasColumnName("Atendente_ID");
            entity.Property(e => e.CategoriaId).HasColumnName("Categoria_ID");
            entity.Property(e => e.DataAbertura)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Data_Abertura");
            entity.Property(e => e.DataFechamento)
                .HasColumnType("datetime")
                .HasColumnName("Data_Fechamento");
            entity.Property(e => e.SlaHoras)
                .HasDefaultValue(4)
                .HasColumnName("SLA_Horas");
            entity.Property(e => e.SolicitanteId).HasColumnName("Solicitante_ID");
            entity.Property(e => e.StatusId).HasColumnName("Status_ID");
            entity.Property(e => e.Titulo)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Atendente).WithMany(p => p.ChamadoAtendentes)
                .HasForeignKey(d => d.AtendenteId)
                .HasConstraintName("FK_Chamado_Atendente");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Chamados)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chamado_Categoria");

            entity.HasOne(d => d.Solicitante).WithMany(p => p.ChamadoSolicitantes)
                .HasForeignKey(d => d.SolicitanteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chamado_Solicitante");

            entity.HasOne(d => d.Status).WithMany(p => p.Chamados)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chamado_Status");
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departam__3214EC2772205FA3");

            entity.ToTable("Departamento");

            entity.HasIndex(e => e.Nome, "UQ__Departam__7D8FE3B28C1F2528").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Empresa__3214EC2754F8D794");

            entity.ToTable("Empresa");

            entity.HasIndex(e => e.Nome, "UQ__Empresa__7D8FE3B20B4374DF").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FuncaoUsuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FuncaoUs__3214EC2776A5F1E7");

            entity.ToTable("FuncaoUsuario");

            entity.HasIndex(e => e.Nome, "UQ__FuncaoUs__7D8FE3B25C56A50E").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InteracaoChamado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Interaca__3214EC27D48FBF40");

            entity.ToTable("InteracaoChamado");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ChamadoId).HasColumnName("Chamado_ID");
            entity.Property(e => e.DataHora)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UsuarioId).HasColumnName("Usuario_ID");

            entity.HasOne(d => d.Chamado).WithMany(p => p.InteracaoChamados)
                .HasForeignKey(d => d.ChamadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Interacao_Chamado");

            entity.HasOne(d => d.Usuario).WithMany(p => p.InteracaoChamados)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Interacao_Usuario");
        });

        modelBuilder.Entity<StatusChamado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StatusCh__3214EC27E3125159");

            entity.ToTable("StatusChamado");

            entity.HasIndex(e => e.Descricao, "UQ__StatusCh__008BA9EF1B82A074").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Descricao)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3214EC27B3F5B45D");

            entity.ToTable("Usuario", tb => tb.HasTrigger("TRG_ValidaRegrasNegocioUsuario"));

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534B4FA5678").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CodigoRecuperacao).HasMaxLength(10);
            entity.Property(e => e.DepartamentoId).HasColumnName("Departamento_ID");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmpresaId).HasColumnName("Empresa_ID");
            entity.Property(e => e.FuncaoUsuarioId).HasColumnName("FuncaoUsuario_ID");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SenhaHash).HasMaxLength(256);
            entity.Property(e => e.Telefone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Departamento).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.DepartamentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Departamento");

            entity.HasOne(d => d.Empresa).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.EmpresaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Empresa");

            entity.HasOne(d => d.FuncaoUsuario).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.FuncaoUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_FuncaoUsuario");
        });

        modelBuilder.Entity<VwChamadosComSla>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ChamadosComSLA");

            entity.Property(e => e.AtendenteNome)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Atendente_Nome");
            entity.Property(e => e.ChamadoId).HasColumnName("Chamado_ID");
            entity.Property(e => e.DataAbertura)
                .HasColumnType("datetime")
                .HasColumnName("Data_Abertura");
            entity.Property(e => e.DataFechamento)
                .HasColumnType("datetime")
                .HasColumnName("Data_Fechamento");
            entity.Property(e => e.HorasPassadas).HasColumnName("Horas_Passadas");
            entity.Property(e => e.SlaPrevisto)
                .HasColumnType("datetime")
                .HasColumnName("SLA_Previsto");
            entity.Property(e => e.SolicitanteEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Solicitante_Email");
            entity.Property(e => e.SolicitanteEmpresa)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Solicitante_Empresa");
            entity.Property(e => e.SolicitanteNome)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Solicitante_Nome");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StatusSla)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("Status_SLA");
            entity.Property(e => e.Titulo)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
