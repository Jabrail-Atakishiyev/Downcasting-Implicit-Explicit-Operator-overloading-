using System;
namespace Downcasting__Implicit_Explicit__Operator_overloading_
{
    public class Celsius_calculation
    {
        public double Celsius { get; set; }

        public Celsius_calculation(double celsius_degree)
        {
            Celsius = celsius_degree;
        }
        public static implicit operator Kelvin(Celsius_calculation c)
        {
            return new Kelvin(c.Celsius + 273);
        }
    }
}