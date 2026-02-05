using System;
using System.Collections.Generic;

namespace ConsoleAppW3CL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Palindrome
            Console.WriteLine("IsPalindrome(\"eye\") → " + IsPalindrome("eye"));
            Console.WriteLine("IsPalindrome(\"home\") → " + IsPalindrome("home"));
            Console.WriteLine();

            // 2. Sum digits in string
            Console.WriteLine("SumDigitsInString(\"1q2w3e\") → " + SumDigitsInString("1q2w3e"));
            Console.WriteLine("SumDigitsInString(\"L0r3m.1p5um\") → " + SumDigitsInString("L0r3m.1p5um"));
            Console.WriteLine("SumDigitsInString(\"\") → " + SumDigitsInString(""));
            Console.WriteLine();

            // 3. Two Sum
            int[] nums = { 2, 7, 11, 15 };
            int target = 9;
            int[] result = TwoSum(nums, target);
            Console.WriteLine($"TwoSum([2,7,11,15], 9) → [{result[0]}, {result[1]}]");
            Console.WriteLine();

            // 4. Remove AB and CD
            Console.WriteLine("MinLengthAfterRemovals(\"ABFCACDB\") → " +
                MinLengthAfterRemovals("ABFCACDB"));
            Console.WriteLine("MinLengthAfterRemovals(\"ACBBD\") → " +
                MinLengthAfterRemovals("ACBBD"));

            Console.ReadLine(); // keep console open
        }

        // 1) Palindrome
        static bool IsPalindrome(string s)
        {
            int i = 0, j = s.Length - 1;

            while (i < j)
            {
                if (s[i] != s[j])
                    return false;

                i++;
                j--;
            }

            return true;
        }

        // 2) Sum digits in string
        static int SumDigitsInString(string s)
        {
            int sum = 0;

            foreach (char c in s)
            {
                if (char.IsDigit(c))
                    sum += c - '0';
            }

            return sum;
        }

        // 3) Two Sum
        static int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> seen = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int needed = target - nums[i];

                if (seen.ContainsKey(needed))
                    return new int[] { seen[needed], i };

                if (!seen.ContainsKey(nums[i]))
                    seen[nums[i]] = i;
            }

            return new int[0];
        }

        // 4) Remove "AB" and "CD"
        static int MinLengthAfterRemovals(string s)
        {
            string previous;

            do
            {
                previous = s;
                s = s.Replace("AB", "");
                s = s.Replace("CD", "");
            }
            while (s.Length != previous.Length);

            return s.Length;
        }
    }
}
