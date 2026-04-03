using Pet_Store.DataObject.Common;
namespace Pet_Store.DataFactory.Common
{
    public class ApiResponseData
    {
        public static ApiResponse DataNotFound()
        {
            return new ApiResponse
            {
                code = 1,
                type = "error",
                message = "Pet not found"
            };
        }
    }
}
