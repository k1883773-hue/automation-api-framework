
namespace Pet_Store.DataObject.Common
{
    public class Order
    {
        public long id { get; set; }
        public object petId { get; set; }
        public long quantity { get; set; }
        public DateTime shipDate { get; set; }
        public OrderStatus status { get; set; } // Enum for order status
        public bool complete { get; set; }
    }
}
