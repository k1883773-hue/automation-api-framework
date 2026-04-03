using Pet_Store.DataFactory.Common;
using Pet_Store.DataFactory.Pet;
using Pet_Store.DataObject.Common;
using Pet_Store.DataObject.Pet;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;
using static Pet_Store.DataFactory.Pet.AddNewPet;

namespace Pet_Store.Tests.Pet
{
    [TestClass]
    public class GetPetByIdTests : BaseTest
    {
        [TestMethod]
        public async Task Get_PetById_Success()
        {
            var client = await BaseURI();

            // First create pet 
            var request = AddNewPet.ValidData();
            var postResponse = await client.PostAsync<AddNewPetResponse>(PetEndpoints.AddNewPet(), request);

            var petId = postResponse.Data.id;

            // Act
            var httpResponse = await client.GetAsync<Pets>(PetEndpoints.FindPetById(petId));

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Expected status code 200 but got different value");
            Assert.IsNotNull(httpResponse.Data, "Response data should not be null");
            Assert.AreEqual(petId, httpResponse.Data.id, "Pet Id does not match the created pet");
        }

        [TestMethod]
        public async Task Get_PetById_NotFound()
        {
            var client = await BaseURI();

            // Arrange
            var petId = GetPetByIdData.NonExistingId();

            // Act
            var httpResponse = await client.GetAsync<ApiResponse>(PetEndpoints.FindPetById(petId));
            var expectedResponse = ApiResponseData.DataNotFound();

            // Assert
            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Expected status code 404 when pet is not found");
            Assert.AreEqual(expectedResponse.code, httpResponse.Data.code, "Code mismatch");
            Assert.AreEqual(expectedResponse.type, httpResponse.Data.type, "Type mismatch");
            Assert.AreEqual(expectedResponse.message, httpResponse.Data.message, "Message mismatch");
        }

        [TestMethod]
        public async Task Get_PetById_BadRequest()
        {
            var client = await BaseURI();

            // Arrange
            var invalidId = GetPetByIdData.InvalidId();

            // Act
            var httpResponse = await client.GetAsync<ApiResponse>(PetEndpoints.FindPetById(invalidId));

            // Assert
            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Expected 404 for invalid pet Id as per actual API behavior");
            Assert.IsNotNull(httpResponse.Data, "Error response should not be null");
        }
    }
}
