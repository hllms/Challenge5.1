using System.Collections.Generic;

namespace Challenge5._1
{
    internal class Program
    {

        static int ReturnLoneNumberInArray(int[] array)
        {
            Dictionary<int, int> nums = new Dictionary<int, int>();
            for (int i = 0; i < array.Length; i++)
            {
                if (nums.ContainsKey(array[i]))
                {
                    nums[array[i]]++;
                }
                else
                {
                    nums[array[i]] = 1;
                }
            }

            foreach (KeyValuePair<int, int> kvp in nums)
            {
                if (kvp.Value == 1)
                {
                    return kvp.Key;
                }
                
            }
            return -1;
        }


            static void Main(string[] args)
            {
                int[] array = { 1, 2, 1, 2, 3 };
                Console.WriteLine(ReturnLoneNumberInArray(array));
            }
        }
    }


