using System;

class Task4
{
    public static void Run()
    {
        int[] favNums = { 5, 3, 9, 1, 7 };

        Array.Sort(favNums);
        Array.Reverse(favNums);

        Console.WriteLine("Sorted & Reversed numbers:");
        for (int i = 0; i < favNums.Length; i++)
            Console.WriteLine(favNums[i]);

        int position = Array.IndexOf(favNums, 7);
        Console.WriteLine($"Number 7 found at index: {position}");
    }
}