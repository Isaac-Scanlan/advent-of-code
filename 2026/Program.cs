
using AdventOfCode2026.Solutions;

// Day01Test();
Day02Test();


void Day01Test()
{
    var testInput01 = File.ReadAllLines("Inputs\\Day01_Input.txt")
    .Select(int.Parse)
    .ToArray();

    var part1 = Day01.Part01(testInput01);
    var part2 = Day01.Part02(testInput01);

    Console.WriteLine(part1);
    Console.WriteLine(part2);
}

void Day02Test()
{
    var testInput01 = File.ReadAllLines("Inputs\\Day02_Input.txt")[0];
    Console.WriteLine(Day02.Part01("roygbv"));
    Console.WriteLine(Day02.Part01("vbgyor"));
    Console.WriteLine(Day02.Part01("vvvvvv"));
    Console.WriteLine(Day02.Part01(testInput01));

    Console.WriteLine();
    Console.WriteLine(Day02.Part02("vrvbvg"));
    Console.WriteLine(Day02.Part02("groovyyoyo"));
    Console.WriteLine(Day02.Part02("roygbvroygbvroygbv"));
    Console.WriteLine(Day02.Part02(testInput01));
}