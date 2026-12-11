using HospitalAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAPI.Infrastructure.Data.Configurations;

public class MedicoConfiguration : IEntityTypeConfiguration<Medico>
{
    public void Configure(EntityTypeBuilder<Medico> builder)
    {
        builder.ToTable("Medicos");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Cedula)
            .IsRequired()
            .HasMaxLength(11);

        builder.HasIndex(m => m.Cedula)
            .IsUnique();

        builder.Property(m => m.Exequatur)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(m => m.Exequatur)
            .IsUnique();

        builder.Property(m => m.Telefono)
            .HasMaxLength(20);

        builder.Property(m => m.Email)
            .HasMaxLength(150);

        builder.HasOne(m => m.Especialidad)
            .WithMany()
            .HasForeignKey(m => m.EspecialidadId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}