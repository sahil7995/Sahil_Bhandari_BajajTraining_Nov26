namespace OneDArray;

internal class Orders
{
    int OrderId;
    DateTime OrderDate;
    int Quantity;

    public Orders(int orderId, DateTime orderDate, int quantity)
    {
        OrderId = orderId;
        OrderDate= orderDate;
        Quantity= quantity;
    }
}
