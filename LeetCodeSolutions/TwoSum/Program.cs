namespace TwoSum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //call TwoSum method
            int[] nums = new[] { 2, 7, 11, 15 };
            int target = 13;
            var sol=new Solution();
            int[] result = sol.TwoSum(nums, target);
            Console.WriteLine($"[{result[0]}, {result[1]}]");
        }
    }
}
