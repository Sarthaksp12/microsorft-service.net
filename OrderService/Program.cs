
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Register SQL Server connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// CREATE ORDER - Save to SQL Server
app.MapPost("/api/orders", async (
    Order order,
    AppDbContext context) =>
{
    if (order.Quantity <= 0)
        return Results.BadRequest("Quantity must be greater than zero");

    if (order.ProductId <= 0)
        return Results.BadRequest("Invalid product ID");

    order.Id = 0;
    order.Status = "Pending";

    context.Orders.Add(order);

    await context.SaveChangesAsync();

    return Results.Created(
        $"/api/orders/{order.Id}",
        order);
});

// GET ALL ORDERS
app.MapGet("/api/orders", async (AppDbContext context) =>
{
    var orders = await context.Orders.ToListAsync();

    return Results.Ok(orders);
});

// GET ORDER BY ID
app.MapGet("/api/orders/{id}", async (
    int id,
    AppDbContext context) =>
{
    var order = await context.Orders.FindAsync(id);

    return order is null
        ? Results.NotFound("Order not found")
        : Results.Ok(order);
});

// CANCEL ORDER
app.MapPut("/api/orders/{id}/cancel", async (
    int id,
    AppDbContext context) =>
{
    var order = await context.Orders.FindAsync(id);

    if (order is null)
        return Results.NotFound("Order not found");

    if (order.Status != "Confirmed")
        return Results.BadRequest("Only confirmed orders can be cancelled");

    order.Status = "Cancelled";

    await context.SaveChangesAsync();

    return Results.Ok(order);
});

app.Run();
