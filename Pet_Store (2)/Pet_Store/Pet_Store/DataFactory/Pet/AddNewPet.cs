using Pet_Store.DataObject.Common;
using Pet_Store.DataObject.Pet;

namespace Pet_Store.DataFactory.Pet
{
    public class AddNewPet
    {
        public static AddNewPetRequest ValidData()
        {
            var randomId = new Random().Next(10000, 99999);

            // Creating and returning the UpdateExistingPetRequest with the populated pet object
            return new AddNewPetRequest
            {
                id = randomId,
                category = new Category { id = 1, name = $"Dog_{randomId}" },
                name = $"Dog_{randomId}",
                photoUrls = new List<string>
                {
                    Path.Combine("TestData", "dog.jpg")
                },
                tags =
                [
                    new Tag { id = 1, name = $"Friendly_{randomId}" }
                ],
                status = PetStatus.available
            };
        }
        public static AddNewPetRequest InvalidData()
        {
            return new AddNewPetRequest
            {
                id = 0,
                category = null,
                name = string.Empty,
                photoUrls = null,
                tags = null,
                status = 0
            };
        }
        public class GetPetByIdData
        {
            public static string InvalidId()
            {
                return "invalid_id"; // invalid format 
            }

        public static long NonExistingId()
        {
            return new Random().NextInt64(9999999, 99999999);
        }
        }
    }
}
