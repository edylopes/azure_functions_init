using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Azure.Storage.Queues;
using System.Text.Json;
using OrderProcessor.Functions.Models;
namespace OrderProcessor.Function;

public class HttpTriggerSendOrder(QueueClient queueClient, ILogger<HttpTriggerSendOrder> logger)
{


    [Function("HttpTriggersendOrder")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {

        logger.LogInformation("C# HTTP trigger function processed a request.");
        try
        {
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();

            var order = JsonSerializer.Deserialize<Order>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            logger.LogInformation($"URI: {queueClient.Uri}");

            var message = JsonSerializer.Serialize(order, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await queueClient.SendMessageAsync(message);

            return new OkObjectResult("Your order has been send!");
        }
        catch (Exception ex)
        {

            throw new Exception("Error on processing you requesst", ex);
        }

    }
}