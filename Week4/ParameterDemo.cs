using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week4
{
    public class ParameterDemo
    {
        // 1. ref parameter
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        // 2. out parameter
        public void GetFullName(out string fullname)
        {
            fullname = "Sarina Karki";   // put your full name here
        }

        // 3. params parameter
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }

}
