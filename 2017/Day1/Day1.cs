using AdventOfCode.Helpers;

namespace AdventOfCode._2017
{
    internal class Day1() : HelperClass
    {
        string Example = "Example.txt";
        string Input = "Input.txt";
        bool example = false;
        public void FirstStar()
        {
            string Inputs = example ? ReadFileString(Example) : ReadFileString(Input);
            int res = 0;
            Inputs += Inputs[0];
            for (int i = 0; i < Inputs.Length - 1; i++)            
                if (Inputs[i + 1] == Inputs[i])                
                    res += Inputs[i] - '0';     
            Console.WriteLine(res);
        }
        public void SecondStar()
        {

        }
    }
}
