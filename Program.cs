namespace _0_s_To_The_End_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 0, 3, 4, 0, 6, 7, 0, 9 };
            int insertPosition = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] != 0)
                {
                    nums[insertPosition] = nums[i];
                    insertPosition++;

                }
                


            }
            for (int j = insertPosition; j < nums.Length; j++)
            {
                nums[j] = 0;
                
            }
            Console.WriteLine(string.Join(" ", nums));
            Console.ReadLine();

        }
    }
}
