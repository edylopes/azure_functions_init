using OrderProcessor.Functions.Models;

namespace OrderProcessor.Functions.Services
{
    public interface IOrderService
    {
        Task SaveAsync(Order order);
    }
}
