
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace OrderProcessor.Functions.Services
{

    public class CosmosInitializer : IHostedService
    {

        private readonly CosmosClient _client;
        const string DatabaseId = "OrdersDB";
        const string ContainerId = "Orders";

        private readonly ILogger<CosmosInitializer> _logger;

        public CosmosInitializer(CosmosClient cosmosClient, ILogger<CosmosInitializer> logger)
        {
            _client = cosmosClient;
            _logger = logger;

        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("🚀 Inicializando Cosmos DB...");
                var db = await _client.CreateDatabaseIfNotExistsAsync(DatabaseId);
                await db.Database.CreateContainerIfNotExistsAsync(ContainerId, "/customerId");
                _logger.LogInformation("✅ Cosmos DB pronto!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao inicializar Cosmos DB");
            }
        }


        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}