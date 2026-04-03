
namespace Pet_Store.DataObject.Common
{
    public class ApiResponse
    {
        public int code { get; set; }
        public required string type { get; set; }
        public required string message { get; set; }
    }
}
