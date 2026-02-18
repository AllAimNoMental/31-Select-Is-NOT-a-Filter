using System.Linq;

public class program
{
    static void Main()
    {
        List<string> names = new() { "mage", "warrior", "rogue" };
        var NamesPro = names.Select(x => x.ToUpper()).ToList();
        var lengt = names.Select(x =>x.Length).ToList();
        foreach (var n in NamesPro)
        {
            Console.WriteLine(n);
        }
        foreach (var n in lengt)
        {
            Console.WriteLine(n);
        }
    }
}