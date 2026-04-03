using Pet_Store.DataFactory.User;
using Pet_Store.DataObject.User;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;
namespace Pet_Store.Tests.User

{
    [TestClass]
    public class PostNewUserWithListTests : BaseTest
    {
        [TestMethod]
        public async Task Post_UserWithList_Success()
        {
            var client = await BaseURI();

            var requestUserData = CreateUsersWithList.ValidData();

            var httpResponse = await client.PostAsync<CreateUserResponse>(UserEndPoints.CreateUserWithList(), requestUserData);

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
            Assert.IsNotNull(httpResponse.Data, "Response data should not be null");
            Assert.AreEqual("unknown", httpResponse.Data.Type, "Response type does not match");
            Assert.IsFalse(string.IsNullOrEmpty(httpResponse.Data.Message), "Response message should not be empty");
        }
    }
}

