using Microsoft.Extensions.Hosting;

HostBuilder builder = new();
builder.ConfigureFunctionsWorkerDefaults();

IHost host = builder.Build();
host.Run();
