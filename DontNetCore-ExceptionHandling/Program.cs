
using DontNetCore_ExceptionHandling;

var builder = WebApplication.CreateBuilder(args);


// register global exception handler if needed
builder.Services.AddExceptionHandler<AppExceptionHandler>();
//Problem Details is a standardized JSON format for error responses in HTTP APIs, defined by RFC 7807
builder.Services.AddProblemDetails();


var app = builder.Build();

// global exception middleware
app.UseExceptionHandler(_ => { });

// Use a lambda to call OrderService
app.MapGet("/test/{id}", (int id) =>
{
    var order = OrderService.GetOrderById(id);
    return Results.Ok(order);
});

app.Run();
