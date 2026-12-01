using BaseDatos;
using BaseDatos.Documents;
using BaseDatos.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
namespace BaseDatosTest;

public class PasesSalidaRepositoryTest
{
    private IServiceProvider serviceProvider = null!;

    [SetUp]
    public void Setup()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", false)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDb"));

        services.AddSingleton<IMongoClient>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            return new MongoClient(settings.ConnectionString);
        });

        services.AddTransient<PaseSalidaRepository>();

        this.serviceProvider = services.BuildServiceProvider();
    }
    [TearDown]
    public void TearDown()
    {
        if (this.serviceProvider is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    // 1.Listar pases de salida para un alumno existente
    [Test]
    public async Task ListarPasesAlumno()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        var list = await repository.ListarPasesAlumno(25328051050209);
        const int cantidadPasesEsperados = 2;

        int cantidadPasesObtenidos = list.Count;

        Assert.That(cantidadPasesEsperados == cantidadPasesObtenidos, $"Se esperaban {cantidadPasesEsperados} y se obtuvieron {cantidadPasesObtenidos} registro de la base de datos");
    }
    [Test]
    public async Task ObtenerPase()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        ObjectId id = ObjectId.Parse("6afc5c410ea896802952afd1");
        var pase = await repository.Consultar(id);

        Assert.That(pase is not null, "No se encontró el pase con el ID proporcionado");
    }

    [Test]
    public async Task Insertar()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        PaseSalida pase = new PaseSalida();
        pase.Carrera = "Electrónica";
        pase.Fecha = new DateTime(2026, 11, 1, 9, 15, 0);
        pase.Grupo = "E";
        pase.Motivo = "Cuestiones familiares";
        pase.NombreTutor = "Sr. Juan Pérez";
        pase.NumControl = 24328051052222;
        pase.Parentesco = "Padre";
        pase.Semestre = 1;
        pase.Telefono = "8333334455";

        await repository.InsertarPase(pase);
    }

    [Test]
    public async Task Modificar()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        PaseSalidaModificar pase = new PaseSalidaModificar();
        pase.Id = ObjectId.Parse("6af25e2a3e395be9bca81b8e");
        pase.Fecha = new DateTime(2026, 10, 30, 9, 15, 0);
        pase.Motivo = "Cuestiones familiares";
        pase.NombreTutor = "Sr. Juan Pérez";
        pase.Parentesco = "Padre";
        pase.Telefono = "8333334465";
        pase.Comentarios = "El padre comentó que saldrían de viaje por las festividades del día de muertos";

        await repository.ModificarPase(pase);
    }

    [Test]
    public async Task Eliminar()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        ObjectId id = ObjectId.Parse("6af25e2a3e395be9bca81b8e");

        await repository.EliminarPase(id);
    }
}