using Microsoft.EntityFrameworkCore;
using NotificationService.Configuration;
using NotificationService.Data;
using NotificationService.RabbitMq;
using NotificationService.Services.Implementation;
using NotificationService.Services.Interface;

//using NotificationService.Services.Implementation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<NotificationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMQ"));
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddHostedService<OrderPlacedConsumer>();
builder.Services.AddTransient<IEmailService, EmailService>();

var app = builder.Build();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
