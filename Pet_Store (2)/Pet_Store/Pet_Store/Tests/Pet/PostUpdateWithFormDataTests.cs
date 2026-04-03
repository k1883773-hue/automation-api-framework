using Pet_Store.DataFactory.Pet;
using Pet_Store.EndPoints;
using System.Net;

namespace Pet_Store.Tests.Pet
{
    [TestClass]
    public class PostUpdateWithFormDataTests : BaseTest
    {

        [TestMethod]
        public async Task Post_UpdatePetWithFormData_NotFound()
        {
            var client = await BaseURI();
            var data = UpdateExistingPetWithFormData.InvalidData();
            var content = UpdateExistingPetWithFormData.InvalidFormData();

            var httpResponse = await client.PostAsync(PetEndpoints.UpdateExistingPetWithFormData(data.petId), content);

            Assert.IsNotNull(httpResponse, "Response should not be null");
            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Status Code doesn't match");
        }
    }
}
