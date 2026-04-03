using Pet_Store.DataObject.Pet;

namespace Pet_Store.DataFactory.Pet
{
    public class UploadPetImageFactory
    {
        public static UploadPetImageRequest ValidData()
        {
            var randomId = new Random().Next(10000, 99999);

            return new UploadPetImageRequest
            {
                PetId = randomId,
                FilePath = Path.Combine("TestData", "dog.jpg"),
                AdditionalMetadata = "Pet Image Upload"
            };
        }
    }
}
