namespace OrderService.Models;

public class Order
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string CustomerName { get; set; } = "";

    public string ProductName { get; set; } = "";

    public int Quantity { get; set; }

    public string Status { get; set; } = "Pending";

    public bool SimulatePaymentFailure { get; set; }
}