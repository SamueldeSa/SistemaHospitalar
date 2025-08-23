using Microsoft.EntityFrameworkCore;
using SistemaHospitalar.Entities;

namespace SistemaHospitalar.Data
{
    public class SistemaHospitalarContext : DbContext
    {
        public SistemaHospitalarContext(DbContextOptions<SistemaHospitalarContext> options) 
            : base(options){ }

        public DbSet<Paciente> Pacientes => Set<Paciente>();
        public DbSet<Medico> Medicos => Set<Medico>();
        public DbSet<Consulta> Consultas => Set<Consulta>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Paciente>(e =>
            {

                // -- PACIENTE
                e.ToTable("Paciente");
                e.HasKey(p => p.Id);

                e.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(120);

                e.Property(p => p.Cpf)
                .IsRequired()
                .HasMaxLength(11);

                e.Property(p => p.Numero)
                .HasMaxLength(20);

                e.Property(p => p.DataNascimento)
                .IsRequired();

                e.HasIndex(p => p.Cpf)
                .IsUnique();


                

            });

            // --  Medico

            modelBuilder.Entity<Medico>(e =>
            {
                e.ToTable("Medicos");
                e.HasKey(m => m.Id);

                e.Property(m => m.Nome)
                 .IsRequired()
                 .HasMaxLength(120);

                e.Property(m => m.Crm)
                 .IsRequired()
                 .HasMaxLength(20);

                e.Property(m => m.Especialidade)
                 .IsRequired()
                 .HasMaxLength(80);

                e.Property(m => m.Telefone)
                 .HasMaxLength(20);

                e.HasIndex(m => m.Crm)
                 .IsUnique();                           // CRM único
            });


            // ---------- USUARIO (login) ----------
            modelBuilder.Entity<Usuario>(e =>
            {
                e.ToTable("Usuarios");
                e.HasKey(u => u.Id);

                e.Property(u => u.Nome)
                 .IsRequired()
                 .HasMaxLength(120);

                e.Property(u => u.Email)
                 .IsRequired()
                 .HasMaxLength(150);

                e.Property(u => u.SenhaHash)
                 .IsRequired()
                 .HasMaxLength(200);                    // hash é um texto longo

                e.Property(u => u.Perfil)
                 .IsRequired()
                 .HasMaxLength(30)
                 .HasDefaultValue("Paciente");          // valor padrão no banco (opcional)

                e.HasIndex(u => u.Email)
                 .IsUnique();                           // Email único
            });

            // ---------- CONSULTA ----------
            modelBuilder.Entity<Consulta>(e =>
            {
                e.ToTable("Consultas");
                e.HasKey(c => c.Id);

                e.Property(c => c.DataHora)
                 .IsRequired();

                e.Property(c => c.Observacoes)
                 .HasMaxLength(500);

                // FK para Paciente
                e.HasOne(c => c.Paciente)
                 .WithMany()                            // sem coleção na entidade Paciente (pode adicionar depois)
                 .HasForeignKey(c => c.PacienteId)
                 .OnDelete(DeleteBehavior.Restrict);    // impede excluir Paciente se houver Consultas

                // FK para Medico
                e.HasOne(c => c.Medico)
                 .WithMany()
                 .HasForeignKey(c => c.MedicoId)
                 .OnDelete(DeleteBehavior.Restrict);    // impede excluir Medico se houver Consultas
            });

            base.OnModelCreating(modelBuilder);





        }


    }
}
