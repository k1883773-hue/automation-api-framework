using Pet_Store.DataFactory.User;
using Pet_Store.DataObject.Common;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.User
{
    [TestClass]
    public class GetUserLoginTests : BaseTest
    {
        [TestMethod]
        public async Task Get_LoginUser_Success()
        {
            var client = await BaseURI();
            var requestUserData = CreateUsers.ValidData();
            await client.PostAsync<ApiResponse>(UserEndPoints.CreateUser(), requestUserData);
            var httpResponse = await client.GetAsync<ApiResponse>(UserEndPoints.LoginUser(requestUserData.Username, requestUserData.Password));

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Expected OK on login");
            Assert.IsNotNull(httpResponse.Data, "User data should not be null");
        }
    }
}
