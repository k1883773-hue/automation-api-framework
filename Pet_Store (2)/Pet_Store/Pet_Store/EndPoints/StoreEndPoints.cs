namespace Pet_Store.EndPoints

{
    public class StoreEndPoints
    {
        public static string GetPetInventoryByStatus() => "v2/store/inventory";
        public static string PlaceOrderPet() => "v2/store/order";
        public static string FindPurchaseOrderById(object orderId) => $"v2/store/order/{orderId}";
        public static string DeletePurchaseOrderById(object orderId) => $"v2/store/order/{orderId}";
    }
}
