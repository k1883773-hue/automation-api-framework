using Pet_Store.DataObject.Common;
using Pet_Store.DataObject.Pet;

namespace Pet_Store.DataFactory.Pet
{
    public class UpdateExistingPet
    {
        public static UpdateExistingPetRequest ValidData()
        {
            var randomId = new Random().Next(10000, 99999);

            // Creating and returning the UpdateExistingPetRequest with the populated pet object
            return new UpdateExistingPetRequest
            {
                id = randomId, // Assign a pet ID
                category = new Category { id = 1, name = $"Dog_{randomId}" }, // Assign a category object
                name = string.Empty,
                photoUrls = new List<string>
                {
                    Path.Combine("TestData", "dog.jpg")
                },
                tags =
                [
                    new Tag { id = 1, name = $"Friendly_{randomId}" },
                    new Tag { id = 2, name = $"Energetic_{randomId}" }
                ],
                status = PetStatus.available // Assign a pet status (Enum)
            };
        }
        public static UpdateExistingPetRequest InvalidData()
        {
            return new UpdateExistingPetRequest
            {
                id = 0,
                category = null,
                name = string.Empty,
                photoUrls = null,
                tags = null,
                status = 0
            };
        }
    }
}
