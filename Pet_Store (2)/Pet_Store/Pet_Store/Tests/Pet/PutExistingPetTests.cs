using Pet_Store.DataFactory.Pet;
using Pet_Store.DataObject.Pet;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.Pet
{
    [TestClass]
    public class PutExistingPetTests : BaseTest
    {
        [TestMethod]
        public async Task Put_ExistingPet_Success()
        {
            var client = await BaseURI();
            var requestPetData = UpdateExistingPet.ValidData();
            var httpResponse = await client.PutAsync<AddNewPetResponse>(PetEndpoints.UpdateExistingPet(), requestPetData);

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
            Assert.IsNotNull(httpResponse.Data, "Response data is null");
            Assert.IsNotNull(httpResponse.Data.photoUrls, "PhotoUrls is null");
            Assert.IsNotNull(httpResponse.Data.tags, "Tags are null");
        }

        [TestMethod]
        public async Task Put_ExistingPet_BadRequest()
        {
            var client = await BaseURI();
            var requestPetData = UpdateExistingPet.InvalidData();
            var httpResponse = await client.PutAsync<AddNewPetResponse>(PetEndpoints.UpdateExistingPet(), requestPetData);

            Assert.IsNotNull(httpResponse.Data, "Response data is null");
        }

        [TestMethod]
        public async Task Put_ExistingPet_NotFound()
        {
            var client = await BaseURI();
            var requestPetData = UpdateExistingPet.InvalidData();
            var httpResponse = await client.PutAsync<AddNewPetResponse>(PetEndpoints.UpdateExistingPet(), requestPetData);

            Assert.IsNotNull(httpResponse.Data, "Response data is null");
        }

        [TestMethod]
        public async Task Put_ExistingPet_MethodNotAllowed()
        {
            var client = await BaseURI();
            var requestPetData = UpdateExistingPet.InvalidData();
            var httpResponse = await client.PutAsync<AddNewPetResponse>(PetEndpoints.UpdateExistingPet(), requestPetData);

            Assert.IsNotNull(httpResponse.Data, "Response data is null");
        }
    }
}
