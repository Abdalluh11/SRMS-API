namespace SRMS.Data.Enums
{
    public enum PartyType
    {
        Customer,
        Supplier,
        Employee, // يستخدم لإنشاء Employee عام، لكن في EF Core يجب أن يكون نوعاً ملموساً

        Admin,
        ProductionManager,
        InventoryManager,
        DeliveryPerson,
        Cashier,
        OtherEmployee

    }
}
