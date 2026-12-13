using AdventOfCode.Helpers;
using System.Drawing;

namespace AdventOfCode._2026
{
    internal class Day2() : HelperClass
    {
        string Example = "Example.txt";
        string Input = "Input.txt";
        bool example = false; 
        Dictionary<char, int> pattern = new Dictionary<char, int>
            {
                {'r', 1 },
                {'o', 2 },
                {'y', 3 },
                {'g', 4 },
                {'b', 5 },
                {'v', 6 }
            };
        public void FirstStar()
        {
            string Inputs = example ? ReadFileString(Example) : ReadFileString(Input);
            int travel = 0;
            char active = Inputs[0];

            for (int i = 0; i < Inputs.Length; i++)
            {
                for (int j = 0; j < pattern.Count; j++)
                {
                    var t = pattern.ElementAt(j);
                    var activePatter = pattern;
                    if (Inputs[i] == t.Key)
                    {
                        var res = t.Value - pattern[active];
                        if (res <= 0)
                            res += 6;
                        travel += res;
                        active = t.Key;
                        break;
                    }
                }
            }
            Console.WriteLine(travel);
        }
        public void SecondStar()
        {
            string Inputs = example ? ReadFileString(Example) : ReadFileString(Input);
            Dictionary<char, int> res = new Dictionary<char, int>
                {
                {'r', 0 },
                {'o', 0 },
                {'y', 0 },
                {'g', 0 },
                {'b', 0 },
                {'v', 0 }
            };
            for (int i = 0; i < Inputs.Length; i++)
            {
                if (!res.ContainsKey(Inputs[i]))                
                    res.Add(Inputs[i],1);                
                else                
                    res[Inputs[i]]++;                
            }
            int travel = 0;
            char active = Inputs[0];
            string colors = "roygbv";            

            for (int i = 0; i < Inputs.Length; i++)
            {
                for (int j = 0; j < colors.Count(); j++)
                {
                    int value = pattern[active] - j;
                    if (value <= 0)
                        value += 6;
                    char c = colors[value - 1];
                    if (res[c] > 0)
                    {
                        res[c]--;
                        travel += 6 - j;
                        active = c;
                        break;
                    }
                }
            }
            Console.WriteLine(travel);
        }
    }
}
