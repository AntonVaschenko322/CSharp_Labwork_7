using ClassLibrary;
using System.Text.Json;
namespace Labwork_8
{
    public class Program
    {
        static void Main()
        {
            var Lion = new Lion("Alex", "Madagascar", false);
            string JsonString = JsonSerializer.Serialize(Lion);
            Console.WriteLine(JsonString);
            var Desser = JsonSerializer.Deserialize<Lion>(JsonString);
            Console.WriteLine(Desser.Country);
            Console.WriteLine(Desser.Name);
        }
    }
}
