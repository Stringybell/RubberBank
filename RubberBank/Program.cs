using RubberBank;
using Rubberbank.Services;
using RubberBank.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<RubberBankDatabaseHandler>();
builder.Services.AddSingleton<TelegramMessageHandler>();
builder.Services.AddSingleton<UserAuthorizationHandler>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();