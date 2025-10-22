using OrderProcessor.Functions.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;

namespace OrderProcessor.Functions.Services
{
    public class OrderService : IOrderService
    {
        const string DatabaseId = "OrdersDB";
        const string ContainerId = "Orders";
        private readonly Container _container;

        private readonly ILogger<OrderService> _logger;

        public OrderService(CosmosClient client, ILogger<OrderService> logger)
        {
            _container = client.GetContainer(DatabaseId, ContainerId);
            _logger = logger;
        }

        public async Task SaveAsync(Order order)
        {
            if (string.IsNullOrEmpty(order?.CustomerId))
            {
                _logger.LogWarning("Order com CustomerId nulo ou vazio, pulando inserção.");
                return;
            }

            var item = new
            {
                id = order.Id,
                name = order.Name,
                createAt = order.CreatedAt,
                totalAmount = order.TotalAmount,
                customerId = order.CustomerId,
            };

            _logger.LogInformation($"📦 Processando ordem  de {order.Name} - R${order.TotalAmount}");
            await _container.CreateItemAsync(item, new PartitionKey(item.customerId));
        }
    }
}
