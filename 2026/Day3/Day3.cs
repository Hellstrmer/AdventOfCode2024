using AdventOfCode.Helpers;

namespace AdventOfCode._2026
{
    internal class Day3() : HelperClass
    {
        string Example = "Example.txt";
        string Input = "Input.txt";
        bool example = false;
        private int _width;
        private int _height;
        private char[,]? _grid;
        char goal = '#';

        public void FirstStar()
        {
            String[] Inputs = example ? ReadFileArr(Example) : ReadFileArr(Input);
            (_grid, _width, _height) = Readgrid(Inputs);
            int match = 0;
            for (int y = 0; y < _height; y++)          
                for (int x = 0; x < _width; x++)                
                    if (_grid[y, x] == goal)                    
                        match += findNext(y, x);     
            Console.WriteLine(match);
        }

        private int findNext(int y, int x)
        {
            int match = 0;
            for (int i = 1; i < _height - y && i < _width - x; i++)                               
                if (_grid[y + i, x] == goal 
                    && _grid[y, x + i] == goal
                    && _grid[y + i, x + i] == goal)                                     
                    match++;            
            return match;           
        }

        public void SecondStar()
        {
            string Inputs = example ? ReadFileString(Example) : ReadFileString(Input);
            Dictionary<char, int> pattern = new Dictionary<char, int>
            {
                {'r', 1 },
                {'o', 2 },
                {'y', 3 },
                {'g', 4 },
                {'b', 5 },
                {'v', 6 }
            };
            string tttt = "rybryb";
            var newPattern = new Dictionary<char, int>();
            newPattern.Add(Inputs[0], pattern[Inputs[0]]);
            string News = "";
            News += Inputs[0];
            for (int i = 1; i < Inputs.Length; i++)
            {
                var Next = pattern[Inputs[i]];                
                var Current = pattern[News[News.Length - 1]];
                News = Next > Current ? News + Inputs[i].ToString() : News.Insert(0, Inputs[i].ToString());
            }

            int travel = 0;
            char active = 'r';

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
                            res = 6 + res;
                        travel += res;
                        active = t.Key;
                        break;
                    }
                }
            }
            Console.WriteLine(travel);
        }
    }
}
