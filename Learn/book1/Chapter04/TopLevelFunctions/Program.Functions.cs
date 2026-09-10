using static System.Console;
// Do not define a namespace so this class goes in the default empty
// namespace just like the auto-generated partial Program class.
partial class Program
{
    static void WhatsMyNamespace() // Define a static function.
    {
        WriteLine("Namespace of Program class: {0}",
        arg0: typeof(Program).Namespace ?? "null");
    }

    static void PrintMultiplicationEquation(int num, int times) // Define another static function.
    {
        WriteLine($"{num} x {times} = {num * times}");
    }

    static void PrintMultiplicationTable(int start = 7, int end = 8, int timesStart = 0, int times = 12) // Define another static function.
    {
        for (int num = start; num <= end; num++)
        {
            for (int i = timesStart; i <= times; i++)
            {
                PrintMultiplicationEquation(num, i); // Call the function.
            }
            WriteLine(); // Print a blank line between tables.
        }
    }
}