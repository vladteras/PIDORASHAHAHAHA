using BSL.v59.Core;
namespace BSL.v59;

public static class Program
{
    public static void Main(string[] args)
    {
        var port = ResolveListenPort();
        new LaserTcpCentralGateway(port).Start();

        Thread.Sleep(Timeout.Infinite);
    }

    private static ushort ResolveListenPort()
    {
        // Railway (and many PaaS) provide PORT for public networking.
        var raw = Environment.GetEnvironmentVariable("PORT")
                  ?? Environment.GetEnvironmentVariable("BSL_PORT");

        if (UInt16.TryParse(raw, out var port) && port >= 1000)
            return port;

        return 9339;
    }
}
