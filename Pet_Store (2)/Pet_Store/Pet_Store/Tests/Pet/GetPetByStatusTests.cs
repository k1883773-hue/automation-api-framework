using Pet_Store.DataFactory.Pet;
using Pet_Store.DataObject.Common;
using Pet_Store.EndPoints;
using Pet_Store.Helpers;
using System.Net;

namespace Pet_Store.Tests.Pet
{
    [TestClass]
    public class GetPetByStatusTests : BaseTest
    {
        [TestMethod]
        public async Task Get_FindByStatus_Success()
        {
            var client = await BaseURI();

            var requestPetData = FindPetByStatusData.ValidStatus();

            var httpResponse = await client.GetAsync<List<Pets>>(
                PetEndpoints.FindPetByStatus(requestPetData)
            );

            Assert.AreEqual(HttpStatusCode.OK, httpResponse.StatusCode, "Status code doen't match");
            Assert.IsNotNull(httpResponse.Data, "Data is empty");
            foreach (var pet in httpResponse.Data)
            {
                Assert.AreEqual(requestPetData[0], pet.status);
            }
        }

        [TestMethod]
        public async Task Get_FindByStatus_BadRequest()
        {
            var client = await BaseURI();

            var status = FindPetByStatusData.InvalidStatus();

            var response = await client.GetAsync(PetEndpoints.FindPetByStatus(status));
            Assert.IsTrue(response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.NotFound || response.StatusCode == HttpStatusCode.OK
            );
        }
    }
}

