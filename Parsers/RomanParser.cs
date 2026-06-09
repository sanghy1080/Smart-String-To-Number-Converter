using System.Collections.Generic;

namespace SmartStringToNumberConverter.Parsers
{
    public class RomanParser
    {
        private Dictionary<char, int> romanMap =
            new Dictionary<char, int>()
        {
            {'I',1},
            {'V',5},
            {'X',10},
            {'L',50},
            {'C',100},
            {'D',500},
            {'M',1000}
        };

        public int Parse(string roman)
        {
            roman = roman.ToUpper();

            int total = 0;

            for (int i = 0; i < roman.Length; i++)
            {
                int current = romanMap[roman[i]];

                if (i + 1 < roman.Length &&
                    current < romanMap[roman[i + 1]])
                {
                    total -= current;
                }
                else
                {
                    total += current;
                }
            }

            return total;
        }
    }
}