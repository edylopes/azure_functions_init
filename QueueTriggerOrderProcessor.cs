using System;
using System.Text.Json;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using OrderProcessor.Functions.Models;
using OrderProcessor.Functions.Services;

namespace OrderProcessor.Function;

public class QueueTriggerOrderProcessor(
     ILogger<QueueTriggerOrderProcessor> logger,
     IOrderService orderService)
{


    [Function(nameof(QueueTriggerOrderProcessor))]
    public async Task Run([QueueTrigger("fila-orders", Connection = "AzureWebJobsStorage")] string message)
    {

        try
        {
            logger.LogInformation($"🟢 Mensagem recebida: {message}");

            var order = JsonSerializer.Deserialize<Order>(message, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            await orderService.SaveAsync(order);
            logger.LogInformation(" 📦 Order {OrderId} saved to Cosmos DB", order.Id);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao processar mensagem");
            throw; // necessário para o comportamento da poison queue
        }
    }
}