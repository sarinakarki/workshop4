using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week4
{
    public class Calculator
    {
        // 1. Void method
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // 2. Add method with return type
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // 3. Multiply method with optional parameter
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }

}
