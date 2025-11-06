using System;

class Task5
{
    public static void Run()
    {
        DateTime birthDate = new DateTime(2002, 4, 15);
        DateTime now = DateTime.Now;
        TimeSpan age = now - birthDate;

        Console.WriteLine($"Birthdate: {birthDate:d}");
        Console.WriteLine($"Current date: {now:d}");
        Console.WriteLine($"Age (years): {(int)(age.Days / 365.25)}");

        DateTime plus10 = birthDate.AddDays(10);
        Console.WriteLine($"10 days after birthdate: {plus10:d}");
    }
}