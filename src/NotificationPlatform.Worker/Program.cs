using NotificationPlatform.Application;
using NotificationPlatform.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, forWorker: true);

var host = builder.Build();
host.Run();
