using Amazon;
using Amazon.DynamoDBv2;
using Amazon.SimpleEmail;
using Amazon.SimpleNotificationService;
using FondosApi.Application.Interfaces;
using FondosApi.Application.Services;
using FondosApi.Core.Interfaces;
using FondosApi.Infrastructure.Repositories;
using FondosApi.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IAmazonDynamoDB>(new AmazonDynamoDBClient(RegionEndpoint.USEast1));
builder.Services.AddScoped<IFondoRepository, DynamoFondoRepository>();
builder.Services.AddScoped<IFondoService, FondoService>();

builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddAWSProvider();

// Registro para AWS
builder.Services.AddAWSService<IAmazonSimpleEmailService>();
builder.Services.AddAWSService<IAmazonSimpleNotificationService>();
builder.Services.AddScoped<INotificacionService, AwsNotificacionService>();

// Opcional: Mock para desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<INotificacionService, MockNotificacionService>();
}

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
