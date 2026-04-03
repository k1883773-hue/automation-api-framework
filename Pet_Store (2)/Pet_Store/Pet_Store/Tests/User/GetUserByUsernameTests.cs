using Pet_Store.DataFactory.User;
using Pet_Store.DataObject.Common;
using Pet_Store.DataObject.User;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.User
{
    [TestClass]
    public class GetUserByUsernameTests : BaseTest
    {
        [TestMethod]
        public async Task Get_User_NotFound()
        {
            var client = await BaseURI();

            // Arrange - create user first
            Users request = CreateUsers.ValidData();
            var postResponse = await client.PostAsync<AddNewUserResponse>(
                UserEndPoints.CreateUser(), request);

            // Act
            var httpResponse = await client.GetAsync<Users>(
                UserEndPoints.GetUserWithUserName(request.Username));

            // Assert
            Assert.AreEqual(HttpStatusCode.NotFound, httpResponse.StatusCode, "Expected OK when user exists");
            Assert.IsNotNull(httpResponse.Data, "User data should not be null");
        }

        [TestMethod]
        public async Task Get_User_MethodNotAllowed()
        {
            var client = await BaseURI();

            // Arrange
            var username = CreateUsers.InvalidUserName();

            // Act
            var httpResponse = await client.GetAsync(
                UserEndPoints.GetUserWithUserName(username));

            // Assert
            Assert.AreEqual(HttpStatusCode.MethodNotAllowed, httpResponse.StatusCode, "Expected OK when user exists");
        }
    }
}

