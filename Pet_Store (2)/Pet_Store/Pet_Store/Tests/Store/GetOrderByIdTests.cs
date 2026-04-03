using Pet_Store.DataFactory.Store;
using Pet_Store.DataObject.Store;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.Store
{
    [TestClass]
    public class GetOrderByIdTests : BaseTest
    {
        [TestMethod]
        public async Task Get_OrderById_Success()
        {
            var client = await BaseURI();
            var orderRequest = CreateOrder.ValidData();
            await client.PostAsync<PlaceOrderPetResponse>(StoreEndPoints.PlaceOrderPet(), orderRequest);

            var httpResponse = await client.GetAsync<PlaceOrderPetResponse>(StoreEndPoints.FindPurchaseOrderById(orderRequest.id));

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
            Assert.AreEqual(orderRequest.id, httpResponse.Data.id, "Order ID should match the request ID");
            Assert.AreEqual(orderRequest.petId.ToString(), httpResponse.Data.petId.ToString(), "Pet ID should match the request Pet ID");
            Assert.AreEqual(orderRequest.quantity, httpResponse.Data.quantity, "Quantity should match the request quantity");
        }

        [TestMethod]
        public async Task Get_OrderById_NotFound()
        {
            var client = await BaseURI();
            var invalidOrderId = CreateOrder.NonExistingOrderId();

            var httpResponse = await client.GetAsync<PlaceOrderPetResponse>(StoreEndPoints.FindPurchaseOrderById(invalidOrderId));

            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Status code doen't match");
        }

        [TestMethod]
        public async Task Get_OrderById_BadRequest()
        {
            var client = await BaseURI();
            var invalidOrderId = CreateOrder.InvalidOrderId();

            var httpResponse = await client.GetAsync<PlaceOrderPetResponse>(StoreEndPoints.FindPurchaseOrderById(invalidOrderId));

            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Status code doen't match");
        }
    }
}
