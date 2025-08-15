using Krost.Net.Infrastructure.Common;

namespace Krost.Net.Infrastructure.Barcode
{
    public class BarcodeGenerator
    {
        public static string GenerateRandom()
        {
            List<int> numbers = [4, 6, 0, ..ArrayHelpers.GenerateArrayWithRandomInts(9, 0, 9)];

            var evenSum = numbers
                .Where((_, i) => (i + 1) % 2 == 0)
                .Sum();
            var oddSum = numbers
                .Where((_, i) =>  (i < numbers.Count - 1) && (i + 1) % 2 > 0)
                .Sum();

            var checksum = (evenSum * 3 + oddSum) % 10;
            if (checksum > 0)
            {
                checksum = 10 - checksum;
            }

            numbers.Add(checksum);

            return string.Join("", numbers);
        }
    }
}
