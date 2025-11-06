using System;

class Circle
{
    public const double PI = 3.14;

    public static double Area(double r) => PI * r * r;
    public static double Perimeter(double r) => 2 * PI * r;
}

class Task2
{
    public static void Run()
    {
        // Circle.PI = 3.14159; // ❌ Uncomment to see compile-time error

        double radius = 5;
        Console.WriteLine($"Area: {Circle.Area(radius)}");
        Console.WriteLine($"Perimeter: {Circle.Perimeter(radius)}");
    }
}