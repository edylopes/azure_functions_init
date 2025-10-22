

using System.Text.Json.Serialization;

namespace OrderProcessor.Functions.Models
{
    public class Order
    {

        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CustomerId { get; set; } = "TEST" + Guid.NewGuid().ToString();
        public string Name { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}