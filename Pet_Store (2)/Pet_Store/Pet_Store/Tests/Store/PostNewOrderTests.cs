using Pet_Store.DataFactory.Store;
using Pet_Store.DataObject.Store;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.Store
{
    [TestClass]
    [TestCategory("PetStore")]
    public class PostNewOrderTests : BaseTest
    {
        [TestMethod]
        public async Task Post_Order_Success()
        {
            var client = await BaseURI();
            var orderRequest = CreateOrder.ValidData();
            var httpResponse = await client.PostAsync<PlaceOrderPetResponse>(StoreEndPoints.PlaceOrderPet(), orderRequest);

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
            Assert.AreEqual(orderRequest.id, httpResponse.Data.id, "Order ID should match the request ID");
            Assert.AreEqual(orderRequest.petId.ToString(), httpResponse.Data.petId.ToString(), "Pet ID should match the request Pet ID");
            Assert.AreEqual(orderRequest.quantity, httpResponse.Data.quantity, "Quantity should match the request quantity");
            Assert.AreEqual(orderRequest.status, httpResponse.Data.status, "Status should match the request status");
        }

        [TestMethod]
        public async Task Post_Order_BadRequest()
        {
            var client = await BaseURI();
            var orderRequest = CreateOrder.InvalidData();

            var httpResponse = await client.PostAsync<PlaceOrderPetResponse>(StoreEndPoints.PlaceOrderPet(), orderRequest);

            Assert.IsNotNull(httpResponse.Data, "Response body should not be null");
        }
    }
}
