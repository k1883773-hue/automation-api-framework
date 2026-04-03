namespace Pet_Store.Tests
{
    public class BaseTest
    {
        private const string BaseUrl = "https://petstore.swagger.io";

        public static async Task<HttpClient> BaseURI()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl)
            }; 

            return await Task.FromResult(client);
        }
    }
}