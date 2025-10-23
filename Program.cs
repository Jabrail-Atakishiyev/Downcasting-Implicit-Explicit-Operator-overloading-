using Downcasting__Implicit_Explicit__Operator_overloading_;
using System;
internal class Program
{
    static void Main()
    {
        Console.WriteLine("Celsi derecesini yazin");
        double a = Convert.ToDouble(Console.ReadLine());
        Celsius_calculation c = new Celsius_calculation(a);
        Kelvin k = c;
        Console.WriteLine($"Kelvin : {k.kelvin}");
        Console.WriteLine($"Celsius : {c.Celsius}");
    }
}






