using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tryparsetutorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str1 = "100";
            bool isconverted = int.TryParse(str1, out int result);
            if (isconverted)
                Console.WriteLine($"original string value: {str1} converted int value:{result}");
            else
                Console.WriteLine($"try parse failed to convert {str1} to integer");

            string str2 = "HELLO";
            bool isconverted2 = int.TryParse(str2, out int result1);
            if (isconverted2)
                Console.WriteLine($"original string value: {str2} converted int value:{result1}");
            else
                Console.WriteLine($"try parse failed to convert {str2} to integer");
            Console.ReadKey();
        }
    }
}
