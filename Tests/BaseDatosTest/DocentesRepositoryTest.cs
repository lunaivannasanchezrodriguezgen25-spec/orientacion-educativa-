using BaseDatos;
using BaseDatos.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BaseDatosTest;

public class DocentesRepositoryTest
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

        services.AddTransient<DocentesRepository>();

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

    [Test]
    public async Task ObtieneDatosDeDocentes()
    {
        var repository = this.serviceProvider.GetRequiredService<DocentesRepository>();
        var list = await repository.ListarTodos();

        int cuantosDocentes = list.Count;
        int registrosEsperados = 10;

        Assert.That(cuantosDocentes > 0, "No contiene docentes");
        Assert.That(cuantosDocentes == registrosEsperados,
            $"Se esperaban {registrosEsperados} docentes, pero se obtuvieron {cuantosDocentes}");
    }
}
