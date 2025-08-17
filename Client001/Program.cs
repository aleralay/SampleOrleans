using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using GrainInterfaces;
using Orleans.Configuration;

IHostBuilder builder = Host.CreateDefaultBuilder(args)
    .UseOrleansClient(client =>
    {
        client.UseLocalhostClustering()
        .Configure<ClusterOptions>(
                        options =>
                        {
                            options.ClusterId = "PoCCluster";
                            options.ServiceId = "OrleansPoC";
                        });
    })
    .ConfigureLogging(logging => logging.AddConsole())
    .UseConsoleLifetime();

using IHost host = builder.Build();
await host.StartAsync();

IClusterClient client = host.Services.GetRequiredService<IClusterClient>();

IHello friend = client.GetGrain<IHello>(0);
IHello friend2 = client.GetGrain<IHello>(1);

// IP0001 p0001 = client.GetGrain<IP0001>(10);

for(int i=0;i<20000;i++){
    string response = await friend.SayHello("Hi friend!");
    string response2 = await friend2.SayHello("Hi friend!");

    Console.WriteLine($"""
        {response}
        """);
    Console.WriteLine($"""
        {response2}
        """);
}
// Console.WriteLine($"""
//     Press any key to exit...
//     """);
// Console.ReadKey();

await host.StopAsync();