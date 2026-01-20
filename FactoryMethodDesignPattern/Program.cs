using FactoryMethodDesignPattern.Application.Payments.Factories;
using FactoryMethodDesignPattern.Application.Payments.Services;
using FactoryMethodDesignPattern.InfraStructure.Payments;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<PaymobGetway>();
builder.Services.AddScoped<StripeGetway>();
builder.Services.AddScoped<IPaymentGetwayFactory, PaymentGetwayFactory>();
builder.Services.AddScoped<IPyamentSrvice, PaymentService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
