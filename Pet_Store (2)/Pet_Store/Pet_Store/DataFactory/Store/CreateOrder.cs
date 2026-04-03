using Pet_Store.DataObject.Common;
using Pet_Store.DataObject.Store;

namespace Pet_Store.DataFactory.Store
{
    public class CreateOrder
    {
        public static PlaceOrderPetResponse ValidData()
        {
            var randomId = new Random().Next(10000, 99999);
            // Creating and returning the UpdateExistingPetRequest with the populated pet object
            return new PlaceOrderPetResponse
            {
                id = randomId,
                petId = randomId,
                quantity = randomId,
                shipDate = DateTime.Parse("2026-03-11T10:39:12.084Z", null, System.Globalization.DateTimeStyles.RoundtripKind),
                status = OrderStatus.placed,
                complete = true
            };
        }

        public static PlaceOrderPetResponse InvalidData()
        {
            var request = ValidData();
            request.petId = "invalid";

            return request;

        }
        public static string InvalidOrderId()
        {
            return "invalid";
        }

        public static int NonExistingOrderId()
        {
            return 99999999;
        }
    }
}
