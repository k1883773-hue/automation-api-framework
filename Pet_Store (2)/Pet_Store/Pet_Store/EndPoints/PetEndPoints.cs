using Pet_Store.DataObject.Common;

namespace Pet_Store.EndPoints
{
    public static class PetEndpoints
    {
        //pet
        public static string UploadPetImage(long petId) => $"v2/pet/{petId}/uploadImage";
        public static string AddNewPet() => "v2/pet";
        public static string UpdateExistingPet() => "v2/pet";
        public static string FindPetByStatus(List<PetStatus> status) => $"v2/pet/findByStatus?status={string.Join("&status=", status)}";
        public static string FindPetById(long petId) => $"v2/pet/{petId}";
        public static string FindPetById(string petId) => $"v2/pet/{petId}";
        public static string UpdateExistingPetWithFormData(long petId) => $"v2/pet/{petId}";
        public static string DeletePet(long petId) => $"v2/pet/{petId}";
        public static string DeletePet(string petId) => $"v2/pet/{petId}";
    }
}
