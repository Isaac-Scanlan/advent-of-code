
using AdventOfCode2026.Solutions;


var testInput = File.ReadAllLines("Inputs\\Day01_Input.txt")
    .Select(int.Parse)
    .ToArray();

var part1 = Day01.Part01(testInput);
var part2 = Day01.Part02(testInput);

Console.WriteLine(part1);
Console.WriteLine(part2);