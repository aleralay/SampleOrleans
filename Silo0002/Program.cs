using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orleans.Configuration;

IHostBuilder builder = Host.CreateDefaultBuilder(args)
    .UseOrleans(silo =>
    {
        silo.UseLocalhostClustering()
.Configure<ClusterOptions>(
                        options =>
                        {
                            options.ClusterId = "PoCCluster2";
                            options.ServiceId = "OrleansPoC2";
                        })
            .ConfigureLogging(logging => logging.AddConsole());
        // silo.Configure<ClusterOptions>(
        //                 options =>
        //                 {
        //                     options.ClusterId = "PoCCluster";
        //                     options.ServiceId = "OrleansPoC";
        //                 });
    })
    .UseConsoleLifetime();

using IHost host = builder.Build();

await host.RunAsync();