using Newtonsoft.Json;
using Pet_Store.DataObject.Pet;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Pet_Store.Helpers
{
    public static class Extensions
    {
        // GET
        public static async Task<ApiResponse<TResponseDto>> GetAsync<TResponseDto>(
            this HttpClient client, string requestUri)
        {
            var httpResponse = await client.GetAsync(requestUri);
            return await Map<TResponseDto>(httpResponse);
        }

        // POST
        public static async Task<ApiResponse<TResponseDto>> PostAsync<TResponseDto>(
            this HttpClient client, string requestUri, object dto)
        {
            var httpContent = dto.ToStringContent();

            var httpResponse = await client.PostAsync(requestUri, httpContent);
            return await Map<TResponseDto>(httpResponse);
        }


        // PUT
        public static async Task<ApiResponse<TResponseDto>> PutAsync<TResponseDto>(
            this HttpClient client, string requestUri, object dto)
        {
            var httpContent = dto.ToStringContent();

            var httpResponse = await client.PutAsync(requestUri, httpContent);
            return await Map<TResponseDto>(httpResponse);
        }

        public static async Task<HttpResponseMessage> PutAsync(
            this HttpClient client, string requestUri, object dto)
        {
            var httpContent = dto.ToStringContent();
            return await client.PutAsync(requestUri, httpContent);
        }

        // DELETE
        public static async Task<ApiResponse<TResponseDto>> DeleteAsync<TResponseDto>(
            this HttpClient client, string requestUri)
        {
            var httpResponse = await client.DeleteAsync(requestUri);
            return await Map<TResponseDto>(httpResponse);

        }

        // Convert object to JSON
        public static StringContent ToStringContent(this object dto)
        {
            var json = JsonConvert.SerializeObject(dto);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        // Response Mapper
        private static async Task<ApiResponse<T>> Map<T>(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();

            return new ApiResponse<T>
            {
                StatusCode = response.StatusCode,
                Data = JsonConvert.DeserializeObject<T>(json)
            };
        }
        //Multipart
        public static async Task<ApiResponse<TResponseDto>> PostMultipartAsync<TResponseDto>(
            this HttpClient client,
            string requestUri,
            UploadPetImageRequest request)
        {
            using var form = new MultipartFormDataContent();

            // File
            var fileContent = new ByteArrayContent(File.ReadAllBytes(request.FilePath));
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");

            form.Add(fileContent, "file", Path.GetFileName(request.FilePath));

            // Optional Metadata
            if (!string.IsNullOrEmpty(request.AdditionalMetadata))
            {
                form.Add(new StringContent(request.AdditionalMetadata), "additionalMetadata");
            }

            var httpResponse = await client.PostAsync(requestUri, form);

            return await Map<TResponseDto>(httpResponse);
        }
    }

    // ApiResponse Class
    public class ApiResponse<T>
    {
        public HttpStatusCode StatusCode { get; set; }
        public T Data { get; set; }
    }
}