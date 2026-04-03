using Pet_Store.DataFactory.User;
using Pet_Store.DataObject.Common;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.User
{
    [TestClass]
    public class PostUserWithObjectTests : BaseTest
    {
        [TestMethod]
        public async Task Post_User_Success()
        {
            var client = await BaseURI();

            // Arrange
            var requestUserData = CreateUsers.ValidData();

            // Act
            var httpResponse = await client.PostAsync<ApiResponse>(
                UserEndPoints.CreateUser(), requestUserData);

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Expected OK when user is created");
            Assert.IsNotNull(httpResponse.Data, "Response data should not be null");
            Assert.AreEqual("unknown", httpResponse.Data.type, "Response type should be 'unknown'");
            Assert.IsFalse(string.IsNullOrEmpty(httpResponse.Data.message), "Response message should not be empty");
        }

    }
}
