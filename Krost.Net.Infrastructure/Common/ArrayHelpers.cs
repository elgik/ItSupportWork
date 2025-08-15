namespace Krost.Net.Infrastructure.Common
{
    public class ArrayHelpers
    {
        public static int[] GenerateArrayWithRandomInts(int length, int min, int max)
        {
            var array = new int[length];
            var random = new Random();

            for (var i = 0; i < length; i++)
            { 
                array[i] = random.Next(min, max);
            }

            return array;
        }
    }
}
