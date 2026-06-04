using ModelContextProtocol.Server;
using System.ComponentModel;

namespace McpDemoLocal;

[McpServerToolType]
public class DemoTools
{
    protected DemoTools() { }

    [McpServerTool, Description("Echoes the input message back to the caller.")]
    public static string Echo([Description("The message to echo")] string message)
    {
        return message;
    }

    [McpServerTool, Description("Returns the current UTC date and time in ISO 8601 format.")]
    public static string UtcNow()
    {
        return DateTime.UtcNow.ToString("o");
    }

    [McpServerTool, Description("Determines if the input integer is a prime number.")]
    public static bool IsPrime([Description("The integer to test for primality.")] int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        for (int i = 3; i <= Math.Sqrt(n); i += 2)
        {
            if (n % i == 0) return false;
        }

        return true;
    }
}
