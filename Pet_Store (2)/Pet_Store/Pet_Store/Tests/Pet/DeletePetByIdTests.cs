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
    public class DeletePetByIdTests : BaseTest
    {
        [TestMethod]
        public async Task Delete_Pet_Success()
        {
            var client = await BaseURI();

            // Arrange - create pet first
            var request = AddNewPet.ValidData();
            var postResponse = await client.PostAsync<AddNewPetResponse>(
                PetEndpoints.AddNewPet(), request);

            var petId = postResponse.Data.id;

            // Act - delete pet
            var httpResponse = await client.DeleteAsync<ApiResponse>(
                PetEndpoints.DeletePet(petId));

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Expected OK when pet is deleted");
            Assert.IsNotNull(httpResponse.Data, "Response data should not be null");
        }

        [TestMethod]
        public async Task Delete_PetStore_Pet_NotFound()
        {
            var client = await BaseURI();

            // Arrange
            var petId = GetPetByIdData.NonExistingId();

            // Act
            var httpResponse = await client.DeleteAsync<ApiResponse>(
                PetEndpoints.DeletePet(petId));

            // Assert
            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Expected NotFound for non-existing pet");

        }

    }
}
