using Pet_Store.DataFactory.Store;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.Store
{
    [TestClass]
    public class GeOrderByStatusTests : BaseTest
    {
        [TestMethod]
        public async Task Get_OrderByStatus_Success()
        {
            // Arrange
            var client = await BaseURI();

            // Act
            var httpResponse = await client.GetAsync<StoreInventoryResponse>(
                StoreEndPoints.GetPetInventoryByStatus());

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
            Assert.IsNotEmpty(httpResponse.Data, "Inventory should not be empty");
        }
    }
}
