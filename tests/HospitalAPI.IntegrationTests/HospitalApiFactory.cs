using HospitalAPI.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalAPI.IntegrationTests;

public class HospitalApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string BaseDeDatosDePruebas = "HospitalDb_Test";

    private const string CadenaDePruebas =
        "Server=.\\SQLEXPRESS;Database=" + BaseDeDatosDePruebas +
        ";Trusted_Connection=True;TrustServerCertificate=True;";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection", CadenaDePruebas);
    }

    async Task IAsyncLifetime.InitializeAsync()
    {
        await ReiniciarBaseDeDatosAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await EliminarBaseDeDatosAsync();
    }

    private async Task ReiniciarBaseDeDatosAsync()
    {
        using var scope = Services.CreateScope();
        var contexto = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
        VerificarQueEsLaBaseDePruebas(contexto);

        await contexto.Database.EnsureDeletedAsync();
        await contexto.Database.MigrateAsync();
    }

    private async Task EliminarBaseDeDatosAsync()
    {
        using var scope = Services.CreateScope();
        var contexto = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
        VerificarQueEsLaBaseDePruebas(contexto);

        await contexto.Database.EnsureDeletedAsync();
    }

    private static void VerificarQueEsLaBaseDePruebas(HospitalDbContext contexto)
    {
        var nombre = contexto.Database.GetDbConnection().Database;

        if (nombre != BaseDeDatosDePruebas)
        {
            throw new InvalidOperationException(
                $"Las pruebas de integracion apuntan a '{nombre}' y no a '{BaseDeDatosDePruebas}'. " +
                "Se cancela para no borrar la base de datos real.");
        }
    }
}