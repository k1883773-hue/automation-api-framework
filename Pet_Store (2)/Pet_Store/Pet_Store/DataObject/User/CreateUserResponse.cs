
namespace Pet_Store.DataObject.User
{
    public class CreateUserResponse
    {       
        public int Code { get; set; }
        public required string Type { get; set; }
        public required string Message { get; set; }
    }
}

