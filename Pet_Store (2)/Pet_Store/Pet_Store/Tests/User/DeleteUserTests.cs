using Pet_Store.DataFactory.User;
using Pet_Store.DataObject.Common;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.User
{
    [TestClass]
    public class DeleteUserTests : BaseTest
    {
        [TestMethod]
        public async Task Delete_User_NotFound()
        {
            var client = await BaseURI();
            var requestUserData = CreateUsers.ValidData();
            await client.PostAsync<ApiResponse>(UserEndPoints.CreateUser(), requestUserData);

            var httpResponse = await client.DeleteAsync<ApiResponse>(UserEndPoints.DeleteUser(requestUserData.Username));

            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Status code doen't match");
        }

        [TestMethod]
        public async Task Delete_User_BadRequest()
        {
            var client = await BaseURI();

            var invalidUsername = "@";

            var httpResponse = await client.DeleteAsync(
                UserEndPoints.DeleteUser(invalidUsername));

            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Status code doen't match");
        }
    }
}
