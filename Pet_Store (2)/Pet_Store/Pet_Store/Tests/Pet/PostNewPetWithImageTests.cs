using Pet_Store.DataFactory.Pet;
using Pet_Store.DataObject.Common;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.Pet
{
    [TestClass]
    public class PostNewPetWithImageTests : BaseTest
    {
        [TestMethod]
        public async Task Post_UploadImage_Success()
        {
            var client = await BaseURI();

            var requestPetData = UploadPetImageFactory.ValidData();

            var httpResponse = await client.PostMultipartAsync<ApiResponse>(PetEndpoints.UploadPetImage(requestPetData.PetId), requestPetData);

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
            Assert.Contains("File uploaded", httpResponse.Data.message, "Upload message does not match");
            Assert.IsFalse(string.IsNullOrEmpty(httpResponse.Data.type), "Response type should not be empty");
            Assert.IsFalse(string.IsNullOrEmpty(httpResponse.Data.message), "Response message should not be empty");
        }
    }
}
