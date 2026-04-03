using Pet_Store.DataObject.Common;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.User
{
    [TestClass]
    public class GetUserLogoutTests : BaseTest
    {
        [TestMethod]
        public async Task Get_LogoutUser_Success()
        {
            var client = await BaseURI();
            var responseUserData = await client.GetAsync<ApiResponse>(UserEndPoints.LogoutUser());

            Assert.AreEqual(HttpStatusCode.OK, responseUserData.StatusCode, "Expected OK on logout");

        }
    }
}
