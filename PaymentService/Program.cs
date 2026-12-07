
using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Register SQL Server database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// PROCESS PAYMENT
app.MapPost("/api/payments", async (
    Payment payment,
    AppDbContext context) =>
{
    payment.Status = payment.SimulateFailure
        ? "Failed"
        : "Success";

    context.Payments.Add(payment);

    await context.SaveChangesAsync();

    return Results.Ok(payment);
});

// GET ALL PAYMENTS
app.MapGet("/api/payments", async (AppDbContext context) =>
{
    var payments = await context.Payments.ToListAsync();

    return Results.Ok(payments);
});

// GET PAYMENT BY ID
app.MapGet("/api/payments/{id}", async (
    int id,
    AppDbContext context) =>
{
    var payment = await context.Payments.FindAsync(id);

    return payment is null
        ? Results.NotFound("Payment not found")
        : Results.Ok(payment);
});

// REFUND PAYMENT
app.MapPost("/api/payments/{id}/refund", async (
    int id,
    AppDbContext context) =>
{
    var payment = await context.Payments.FindAsync(id);

    if (payment is null)
        return Results.NotFound("Payment not found");

    if (payment.Status != "Success")
        return Results.BadRequest("Payment cannot be refunded");

    payment.Status = "Refunded";

    await context.SaveChangesAsync();

    return Results.Ok(payment);
});

app.Run();
