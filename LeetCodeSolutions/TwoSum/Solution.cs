using System;
using System.Collections.Generic;
using System.Text;

namespace TwoSum
{
    internal class Solution
    {
        public int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> dictionary = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                var diffValue = target - nums[i];
                if (dictionary.ContainsKey(diffValue))
                {
                    return new[] { dictionary[diffValue], i };
                }
                else
                {
                    dictionary.TryAdd(nums[i], i);
                }
            }
            return new[] { 0, 0 };
        }
    }
}
