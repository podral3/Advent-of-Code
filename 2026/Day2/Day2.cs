using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AoC2026.Day2;
public class Day2
{
    public long Run()
    {
        long distanceSum = 0;
        string colors = "roygbv";
        string instruction = File.ReadAllText("2026/Day2/data.txt");
        int i = 0;
        char current = 'r';
        while (i < instruction.Length) 
        {
            char next = instruction[i];   
            if (colors.IndexOf(next) <= colors.IndexOf(current))
            {
                distanceSum += colors.Length - colors.IndexOf(current) + colors.IndexOf(next);
            }
            else
            {
                distanceSum += colors.IndexOf(next) - colors.IndexOf(current);
            }
            current = next;
            i++;
        }

        return distanceSum;
    }

    public long Run2()
    {
        long distanceSum = 0;
        string colors = "roygbv";
        string instruction = File.ReadAllText("2026/Day2/data.txt");
        Dictionary<char, int> dict = instruction.CountBy(c => c).ToDictionary();
        int i = 0;
        char current = 'r';
        char chosenChar = 'r';

        while (dict.Any())
        {
            int bestDistance = -1;
            
            
            foreach (var kvp in dict)
            {
                
                int currentDistance = 0;
                char next = kvp.Key;
                if (colors.IndexOf(next) <= colors.IndexOf(current))
                {
                    currentDistance += colors.Length - colors.IndexOf(current) + colors.IndexOf(next);
                }
                else
                {
                    currentDistance += colors.IndexOf(next) - colors.IndexOf(current);
                }
                if (currentDistance == 6)
                {
                    bestDistance = currentDistance;
                    chosenChar = kvp.Key;
                    break;
                }
                if ( currentDistance > bestDistance )
                {
                    bestDistance = currentDistance;
                    chosenChar = kvp.Key;
                }
            }
            current = chosenChar;
            distanceSum += bestDistance;
            dict[chosenChar]--;
            if (dict[chosenChar] == 0)
            {
                dict.Remove(chosenChar);
            }
        }

        return distanceSum;
    }
}
