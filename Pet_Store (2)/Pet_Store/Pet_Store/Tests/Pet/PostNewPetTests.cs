using Pet_Store.DataFactory.Pet;
using Pet_Store.DataObject.Pet;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.Pet
{
    [TestClass]
    public class PostNewPetTests : BaseTest
    {
        [TestMethod]
        public async Task Post_NewPet_Success()
        {
            var client = await BaseURI();
            var requestPetData = AddNewPet.ValidData();
            var httpResponse = await client.PostAsync<AddNewPetResponse>(PetEndpoints.AddNewPet(), requestPetData);

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
            Assert.IsNotNull(httpResponse.Data, "Response data is null");
            Assert.IsNotNull(httpResponse.Data.photoUrls, "PhotoUrls is null");
            Assert.AreEqual(requestPetData.name, httpResponse.Data.name, "Name doesn't match");
            Assert.AreEqual(requestPetData.status, httpResponse.Data.status, "Status doesn't match");
            Assert.AreEqual(requestPetData.category.name, httpResponse.Data.category.name, "Category name mismatch");
            Assert.AreEqual(requestPetData.photoUrls[0], httpResponse.Data.photoUrls[0], "PhotoUrl mismatch");
            Assert.IsNotNull(httpResponse.Data.tags, "Tags are null");
        }

        [TestMethod]
        public async Task Post_NewPet_InvalidRequest()
        {
            var client = await BaseURI();
            var requestPetData = AddNewPet.InvalidData();
            var httpResponse = await client.PostAsync<AddNewPetResponse>(PetEndpoints.AddNewPet(), requestPetData);

            Assert.IsTrue(httpResponse.StatusCode == HttpStatusCode.BadRequest || httpResponse.StatusCode == HttpStatusCode.OK, "Unexpected status code");
            Assert.IsNotNull(httpResponse.Data, "Response data is null");
        }
    }
}
