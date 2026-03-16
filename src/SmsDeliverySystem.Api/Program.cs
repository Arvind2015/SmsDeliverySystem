using SmsDeliverySystem.Api.IoC;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.RegisterServices();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
