using AdventOfCode.Helpers;

namespace AdventOfCode._2026
{
    internal class Day1(HelperClass helper)
    {
        string Example = "Example.txt";
        string Input = "Input.txt";
        bool example = false;

        public void FirstStar()
        {
            List<string> Inputs = example ? helper.ReadFileList(Example) : helper.ReadFileList(Input);

            var most = Inputs.GroupBy(i => i).OrderByDescending(grp => grp.Count())
                .Select(grp => grp.Key);

            var numb = 0;
            var a = 1;
            foreach (var input in most)
            {
                numb++;
                a *= Int32.Parse(input);
                if (numb >= 3)
                    break;
            }
            Console.WriteLine(a);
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
                if (numb >= 3)
                    break;
            }
            Console.WriteLine(a);
        }
    }
}
