using System;
using System.Collections.Generic;

namespace SmartStringToNumberConverter.Parsers
{
    public class EnglishNumberParser
    {
        private Dictionary<string, int> numberWords =
            new Dictionary<string, int>()
        {
            {"zero",0},
            {"one",1},
            {"two",2},
            {"three",3},
            {"four",4},
            {"five",5},
            {"six",6},
            {"seven",7},
            {"eight",8},
            {"nine",9},
            {"ten",10},
            {"eleven",11},
            {"twelve",12},
            {"thirteen",13},
            {"fourteen",14},
            {"fifteen",15},
            {"sixteen",16},
            {"seventeen",17},
            {"eighteen",18},
            {"nineteen",19},
            {"twenty",20},
            {"thirty",30},
            {"forty",40},
            {"fifty",50},
            {"sixty",60},
            {"seventy",70},
            {"eighty",80},
            {"ninety",90}
        };

        public int Parse(string input)
        {
            input = input.ToLower();

            string[] words = input.Split(' ');

            int total = 0;
            int current = 0;
            bool isNegative = false;

            foreach (string word in words)
            {
                if (word == "minus")
                {
                    isNegative = true;
                }
                else if (numberWords.ContainsKey(word))
                {
                    current += numberWords[word];
                }
                else if (word == "hundred")
                {
                    current *= 100;
                }
                else if (word == "thousand")
                {
                    total += current * 1000;
                    current = 0;
                }
                else if (word == "million")
                {
                    total += current * 1000000;
                    current = 0;
                }
            }

            total += current;

            if (isNegative)
            {
                total *= -1;
            }

            return total;
        }
    }
}