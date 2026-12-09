using HospitalAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAPI.Infrastructure.Data.Configurations;

public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> builder)
    {
        builder.ToTable("Pacientes");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Cedula)
            .IsRequired()
            .HasMaxLength(11);

        builder.HasIndex(p => p.Cedula)
            .IsUnique();

        builder.Property(p => p.Sexo)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.Telefono)
            .HasMaxLength(20);

        builder.Property(p => p.Email)
            .HasMaxLength(150);

        builder.Property(p => p.Direccion)
            .HasMaxLength(250);

        builder.Property(p => p.FechaRegistro)
            .HasConversion(
                aBaseDeDatos => aBaseDeDatos,
                deBaseDeDatos => DateTime.SpecifyKind(deBaseDeDatos, DateTimeKind.Utc));
    }
}