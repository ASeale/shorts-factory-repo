using Microsoft.Extensions.Hosting;
using AutoShorts.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<VideoAssembler>();

var host = builder.Build();
host.Run();