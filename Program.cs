namespace Assignment_10._2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rng = new();
            int[] nums = new int[10];

            for (int i = 0; i < nums.Length; i++)
            {
                nums[i] = rng.Next(250);
            }

            Array.ForEach(nums, n => Console.Write(n + " "));
            Console.WriteLine();

            nums.Where(n => n > 80)
                .ToList()
                .ForEach(n => Console.Write(n + " "));
        }
    }
}
