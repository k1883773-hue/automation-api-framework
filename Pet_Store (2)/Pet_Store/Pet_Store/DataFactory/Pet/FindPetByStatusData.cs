using Pet_Store.DataObject.Common;

namespace Pet_Store.DataFactory.Pet
{
    public class FindPetByStatusData
    {
        public static List<PetStatus> ValidStatus()
        {
            return new List<PetStatus>
            {
                PetStatus.pending
            };
        }

        public static List<PetStatus> MultipleStatus()
        {
            return new List<PetStatus>
            {
                PetStatus.available,
                PetStatus.pending
            };
        }

        public static List<PetStatus> InvalidStatus()
        {
            // If enum restriction exists, you can cast invalid value
            return new List<PetStatus>
            {
                (PetStatus)999
            };
        }
    }
}
