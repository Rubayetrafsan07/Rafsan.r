using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SE2_lab2
{
    internal class StringCalculator
    {
        public int Calculate(string arg)
        {
            if (arg == "")
                return 0;

            string delimiter = ",";
            string numbersPart = arg;

            // Custom delimiter
            if (arg.StartsWith("//"))
            {
                int newlineIndex = arg.IndexOf('\n');
                string delimiterSection = arg.Substring(2, newlineIndex - 2);

                if (delimiterSection.StartsWith("[") && delimiterSection.EndsWith("]"))
                    delimiter = delimiterSection.Substring(1, delimiterSection.Length - 2);
                else
                    delimiter = delimiterSection;

                numbersPart = arg.Substring(newlineIndex + 1);
            }

           
            numbersPart = numbersPart.Replace("\n", delimiter);    // Replace newline with delimiter so we split 

            string[] numbers = numbersPart.Split(delimiter);

            int sum = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                int value = int.Parse(numbers[i]);

                if (value < 0)
                    throw new ArgumentException("Negative numbers are not allowed");

                if (value <= 1000)
                    sum += value;
            }

            return sum;
        }
    }
}