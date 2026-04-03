namespace Pet_Store.DataObject.Common
{
    public class Pets
    {
        public long id { get; set; }
        public required Category category { get; set; }
        public required string name { get; set; }
        public required List<string> photoUrls { get; set; }
        public required List<Tag> tags { get; set; }
        public PetStatus status { get; set; } // Enum for pet status in the store
    }
}

