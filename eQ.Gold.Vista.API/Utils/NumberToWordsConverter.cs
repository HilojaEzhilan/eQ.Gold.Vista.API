namespace eQ.Gold.Vista.API.Utils
{
    public class NumberToWordsConverter
    {
        private static readonly string[] UnitsMap = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        private static readonly string[] TensMap = { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        public static string ConvertAmountToWords(decimal amount)
        {
            if (amount == 0)
                return "Zero Rupees Only";

            int wholeNumber = (int)amount;
            int fraction = (int)((amount - wholeNumber) * 100); // For paise
            string words = ConvertToWords(wholeNumber) + " Rupees";

            if (fraction > 0)
            {
                words += " and " + ConvertToWords(fraction) + " Paise";
            }

            return words + " Only";
        }

        private static string ConvertToWords(int number)
        {
            if (number == 0)
                return "";
            if (number < 20)
                return UnitsMap[number];
            if (number < 100)
                return TensMap[number / 10] + (number % 10 > 0 ? " " + ConvertToWords(number % 10) : "");
            if (number < 1000)
                return UnitsMap[number / 100] + " Hundred" + (number % 100 > 0 ? " and " + ConvertToWords(number % 100) : "");
            if (number < 100000)
                return ConvertToWords(number / 1000) + " Thousand" + (number % 1000 > 0 ? " " + ConvertToWords(number % 1000) : "");
            if (number < 10000000)
                return ConvertToWords(number / 100000) + " Lakh" + (number % 100000 > 0 ? " " + ConvertToWords(number % 100000) : "");

            return ConvertToWords(number / 10000000) + " Crore" + (number % 10000000 > 0 ? " " + ConvertToWords(number % 10000000) : "");
        }
    }
}