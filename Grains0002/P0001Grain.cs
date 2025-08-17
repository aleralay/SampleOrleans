using GrainInterfaces;
using Microsoft.Extensions.Logging;

namespace Grains;

public class P0001Grain : Grain, IP0001
{
    private readonly ILogger _logger;

    public P0001Grain(ILogger<P0001Grain> logger) => _logger = logger;

    ValueTask<string> IP0001.SayHello(string greeting)
    {
        _logger.LogInformation("""
            SayHello message received: greeting = "{Greeting}"
            """,
            greeting);
        
        return ValueTask.FromResult($"""

            Client said: "{greeting}", so P0001Grain says: Hello!
            """);
    }
}