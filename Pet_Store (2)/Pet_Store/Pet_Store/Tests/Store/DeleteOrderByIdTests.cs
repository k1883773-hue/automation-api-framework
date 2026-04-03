using Pet_Store.DataFactory.Store;
using Pet_Store.DataObject.Common;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.Store
{
    [TestClass]
    public class DeleteOrderByIdTests : BaseTest
    {
        [TestMethod]
        public async Task Delete_OrderById_Success()
        {
            var client = await BaseURI();
            var request = CreateOrder.ValidData();

            var httpResponse = await client.DeleteAsync<ApiResponse>(StoreEndPoints.DeletePurchaseOrderById(request.id));

            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Status code doen't match");
        }

        [TestMethod]
        public async Task Delete_OrderById_BadRequest()
        {
            var client = await BaseURI();
            var invalidOrderId = CreateOrder.InvalidOrderId();

            var httpResponse = await client.DeleteAsync<ApiResponse>(StoreEndPoints.DeletePurchaseOrderById(invalidOrderId));

            Assert.IsNotNull(httpResponse.Data, "Response body should not be null");
        }
    }
}
