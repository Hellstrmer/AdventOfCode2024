using AdventOfCode.Helpers;

namespace AdventOfCode._2026
{
    internal class Day2(HelperClass helper)
    {
        string Example = "Example.txt";
        string Input = "Input.txt";
        bool example = true;

        public void FirstStar()
        {
            string Inputs = example ? helper.ReadFileString(Example) : helper.ReadFileString(Input);

            //string pattern = "roygbv";

            Dictionary<char, int> pattern = new Dictionary<char, int>
            {
                {'r', 1 },
                {'o', 2 },
                {'y', 3 },
                {'g', 4 },
                {'b', 5 },
                {'v', 6 }
            };


            string program = "obbvb";
            int travel = 0;
            int last = 0;

            for (int i = 0; i < Inputs.Length; i++)
            {
                for (int j = last; j < pattern.Count; j++)
                {
                    var t = pattern.ElementAt(j);
                    if (t.Key == Inputs[i])                        
                    {                                          
                        travel += j - last -1 ;
                        last = j +1;
                        break;                        
                    } else if (j == pattern.Count -1)
                    {
                        travel += 6;
                    }
                }
            }

            Console.WriteLine(travel);
        }

        public void SecondStar()
        {
            List<string> Inputs = example ? helper.ReadFileList(Example) : helper.ReadFileList(Input);

            var most = Inputs.GroupBy(i => i).OrderByDescending(grp => grp.Count())
                .Select(grp => grp.Key).Reverse();

            
            var numb = 0;
            var a = 1;
            foreach (var input in most)
            {
                numb++;
                a *= Int32.Parse(input);
                Console.WriteLine(input);
                if (numb >= 3)
                    break;
            }
            Console.WriteLine(a);
        }
    }
}
