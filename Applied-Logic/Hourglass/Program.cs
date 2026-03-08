using Shared;

var options = new List<string> { "s", "n" };
var answer = string.Empty;

do
{
    var size = ConsoleExtension.GetInt("Ingrese el orden de la matriz: ");
    var matrix = new int[size, size];
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            matrix[i, j] = i + j;
        }
    }

    Console.WriteLine("");
    Console.WriteLine("             Matriz completa");
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            Console.Write($"{matrix[i, j],4}");
        }
        Console.WriteLine();
    }
    Console.WriteLine("\n");


    Console.WriteLine("     Matriz en forma de reloj de arena");
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            if ((j >= i && j <= size - 1 - i) || (j <= i && j >= size - 1 - i))
                Console.Write($"{matrix[i, j],4}");
            else
                Console.Write("    ");
        }
        Console.WriteLine();
    }
    Console.WriteLine("\n");

    do
    {
        answer = ConsoleExtension.GetValidOptions("Quieres continuar? (s/n) ", options);
    } while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));


} while (answer!.Equals("s", StringComparison.CurrentCultureIgnoreCase));
Console.WriteLine("Game over.");