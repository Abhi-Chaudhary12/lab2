using System;
using System.Collections.Generic;

class Task6
{
    public static void Run()
    {
        List<string> fruits = new List<string> { "Apple", "Banana", "Mango" };
        fruits.Add("Orange");
        fruits.Remove("Banana");

        Console.WriteLine("Fruits in list:");
        foreach (var f in fruits)
            Console.WriteLine(f);

        Dictionary<int, string> fruitDict = new Dictionary<int, string>
        {
            {1, "Apple"},
            {2, "Mango"},
            {3, "Orange"}
        };
        fruitDict.Add(4, "Grapes");

        Console.WriteLine("\nFruit dictionary:");
        foreach (var pair in fruitDict)
            Console.WriteLine($"{pair.Key} → {pair.Value}");
    }
}