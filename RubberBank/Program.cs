using RubberBank;
using RubberBank.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<RubberBankDatabaseHandler>();
builder.Services.AddSingleton<TelegramMessageHandler>();
builder.Services.AddSingleton<UserAuthorizationHandler>();
builder.Services.AddSingleton<ExpenseHandler>();
builder.Services.AddSingleton<IncomeHandler>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();