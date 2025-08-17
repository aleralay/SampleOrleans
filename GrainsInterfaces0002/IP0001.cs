namespace GrainInterfaces;

public interface IP0001 : IGrainWithIntegerKey
{
    ValueTask<string> SayHello(string greeting);
}