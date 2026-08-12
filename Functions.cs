using System.Runtime.InteropServices;
using ExcelDna.Integration;

namespace ExcelDnaTest110p5;

public static class Functions
{
    [ExcelFunction(Description = "Minimal Excel-DNA .NET 10 test")]
    public static string Dna110Hello(string name)
    {
        return $"Hello {name} from {RuntimeInformation.FrameworkDescription}";
    }

    [ExcelFunction(Description = "Reports the runtime used by Excel-DNA")]
    public static string Dna110Runtime()
    {
        return RuntimeInformation.FrameworkDescription;
    }
}
