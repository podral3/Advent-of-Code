using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AoC2026.Day1;

public class Day1
{
    public long Run()
    {
        string[] lines = File.ReadAllLines("2026/Day1/data.txt");
        List<int> numbers = [.. lines.Select(x => int.Parse(x))];
        Dictionary<int, int> counted = numbers.CountBy(x => x).ToDictionary();
        var sorted = counted.OrderByDescending(x => x.Value).ToDictionary();
        List<int> nums = [.. sorted.Keys];


        return nums[0] * nums[1] * nums[2];
    }

    public long Run2()
    {
        string[] lines = File.ReadAllLines("2026/Day1/data.txt");
        List<int> numbers = [.. lines.Select(x => int.Parse(x))];
        Dictionary<int, int> counted = numbers.CountBy(x => x).ToDictionary();
        var sorted = counted.OrderBy(x => x.Value).ToDictionary();
        List<int> nums = [.. sorted.Keys];


        return nums[0] * nums[1] * nums[2];
    }
}
