using Azure.Storage.Queues;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderProcessor.Functions.Services;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Logging;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

// ✅ Configuração global de Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

var config = builder.Configuration;

// Cosmos DB local (HTTP + ignorando SSL se quiser)
var cosmosConn = config["CosmosDBConnection"]!;
var queueConn = config["AzureWebJobsStorage"];


// CosmosClientOptions para ignorar SSL (caso ainda queira HTTPS)

var cosmosClient = new CosmosClient(
    cosmosConn,
    new CosmosClientOptions
    {
        ConnectionMode = ConnectionMode.Gateway,
        RequestTimeout = TimeSpan.FromSeconds(60),
        HttpClientFactory = () =>
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            return new HttpClient(handler);
        }
    });



// Criação assíncrona de DB e Container

builder.Services.AddSingleton(cosmosClient);
builder.Services.AddSingleton<IOrderService, OrderService>();
builder.Services.AddHostedService<CosmosInitializer>();


// Queue (Azurite)/* */

builder.Services.AddSingleton(_ =>
{
    var client = new QueueClient(queueConn, "fila-orders",
             new QueueClientOptions
             {
                 MessageEncoding = QueueMessageEncoding.Base64
             });

    client.CreateIfNotExists();
    // versão síncrona para registrar
    return client;
});

builder.Build()
   .Run();
