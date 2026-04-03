using Pet_Store.DataObject.Common;
using Pet_Store.DataObject.Pet;

namespace Pet_Store.DataFactory.Pet
{
    public class UpdateExistingPetWithFormData
    {
        public static UpdateExistingPetWithFormDataRequest ValidData()
        {
            var randomId = new Random().Next(10000, 99999);
            return new UpdateExistingPetWithFormDataRequest
            {
                petId = randomId,
                name = $"German shepherd_{randomId}",
                status = PetStatus.available,
            };
        }

        public static UpdateExistingPetWithFormDataRequest InvalidData()
        {
            return new UpdateExistingPetWithFormDataRequest
            {
                petId = 0,
                name = string.Empty,
                status = (PetStatus)999
            };
        }

        public static FormUrlEncodedContent InvalidFormData()
        {
            var data = InvalidData();

            return new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("name", data.name),
                new KeyValuePair<string, string>("status", data.status.ToString())
            });
        }
    }
}