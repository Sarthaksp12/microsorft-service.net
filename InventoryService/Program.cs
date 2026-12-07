
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Temporary in-memory inventory
var inventory = new List<InventoryItem>
{
    new InventoryItem
    {
        ProductId = 1,
        ProductName = "Laptop",
        AvailableStock = 10,
        ReservedStock = 0
    },
    new InventoryItem
    {
        ProductId = 2,
        ProductName = "Mobile",
        AvailableStock = 20,
        ReservedStock = 0
    }
};

// Get all inventory
app.MapGet("/api/inventory", () =>
{
    return Results.Ok(inventory);
});

// Get inventory by product ID
app.MapGet("/api/inventory/{productId}", (int productId) =>
{
    var item = inventory.FirstOrDefault(
        x => x.ProductId == productId);

    return item is null
        ? Results.NotFound("Product not found")
        : Results.Ok(item);
});

// Reserve stock
app.MapPost("/api/inventory/reserve", (ReserveRequest request) =>
{
    var item = inventory.FirstOrDefault(
        x => x.ProductId == request.ProductId);

    if (item is null)
        return Results.NotFound("Product not found");

    if (item.AvailableStock < request.Quantity)
        return Results.BadRequest("Insufficient stock");

    item.AvailableStock -= request.Quantity;
    item.ReservedStock += request.Quantity;

    return Results.Ok(new
    {
        message = "Stock reserved successfully",
        item
    });
});

// Release reserved stock
app.MapPost("/api/inventory/release", (ReserveRequest request) =>
{
    var item = inventory.FirstOrDefault(
        x => x.ProductId == request.ProductId);

    if (item is null)
        return Results.NotFound("Product not found");

    if (item.ReservedStock < request.Quantity)
        return Results.BadRequest("Not enough reserved stock");

    item.ReservedStock -= request.Quantity;
    item.AvailableStock += request.Quantity;

    return Results.Ok(new
    {
        message = "Stock released successfully",
        item
    });
});

// Restock
app.MapPost("/api/inventory/restock", (ReserveRequest request) =>
{
    var item = inventory.FirstOrDefault(
        x => x.ProductId == request.ProductId);

    if (item is null)
        return Results.NotFound("Product not found");

    item.AvailableStock += request.Quantity;

    return Results.Ok(new
    {
        message = "Stock added successfully",
        item
    });
});

app.Run();

public class InventoryItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int AvailableStock { get; set; }
    public int ReservedStock { get; set; }
}

public class ReserveRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public int OrderId { get; set; }
}
