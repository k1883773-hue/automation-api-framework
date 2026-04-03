
namespace Pet_Store.DataObject.Pet
{
    public class UploadPetImageRequest
    {
        public long PetId { get; set; }
        public required string FilePath { get; set; }
        public string? AdditionalMetadata { get; set; }
    }
}
