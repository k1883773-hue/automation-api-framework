using Pet_Store.DataObject.Common;

namespace Pet_Store.DataObject.Pet
{
    public class UpdateExistingPetWithFormDataRequest
    {
        public long petId { get; set; }
        public required string name { get; set; } // Required field
        public PetStatus status { get; set; } // Enum for pet status in the store
    }
}
