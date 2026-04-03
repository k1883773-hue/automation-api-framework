using Pet_Store.DataFactory.User;
using Pet_Store.DataObject.Common;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.User
{
    [TestClass]
    public class PutExistingUserTests : BaseTest
    {
        [TestMethod]
        public async Task Put_ExistingUser_Success()
        {
            var client = await BaseURI();
            var createRequest = CreateUsers.ValidData();
            await client.PostAsync<ApiResponse>(UserEndPoints.CreateUser(), createRequest);
            createRequest.FirstName = "UpdatedName";

            var updateRequest = CreateUsers.UpdatedData(createRequest);
            var httpResponse = await client.PutAsync<ApiResponse>(
                UserEndPoints.UpdateUser(createRequest.Username), updateRequest);

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
        }

        [TestMethod]
        public async Task Put_ExistingUser_BadRequest()
        {
            var client = await BaseURI();

            var invalidRequest = CreateUsers.UpdateUserInvalidData.EmptyUsername();

            var httpResponse = await client.PutAsync(
                UserEndPoints.UpdateUser(""),
                invalidRequest);

            Assert.AreEqual(HttpStatusCode.MethodNotAllowed, httpResponse.StatusCode, "Status code doen't match");
        }
    }
}
