using System;

class Task3
{
    public static void Run()
    {
        byte b = 1;
        short s = 10;
        int i = 42;
        long l = 123456789;
        float f = 3.14f;
        double d = 2.718;
        decimal dec = 10.5m;
        char c = 'A';
        bool flag = true;

        string strFromInt = i.ToString();
        double dblFromStr = Convert.ToDouble("3.14");

        Console.WriteLine($"byte: {b}, short: {s}, int: {i}, long: {l}");
        Console.WriteLine($"float: {f}, double: {d}, decimal: {dec}");
        Console.WriteLine($"char: {c}, bool: {flag}");
        Console.WriteLine($"Converted int→string: {strFromInt}");
        Console.WriteLine($"Converted string→double: {dblFromStr}");
    }
}