namespace aoWebWallet.Services
{
    public class BalanceHelper
    {
        // Token denominations come from on-chain token metadata. Cap them so formatting
        // cannot overflow or produce absurdly long strings.
        private const int MaxDenomination = 28;

        private static int NormalizeDenomination(int denomination)
        {
            if (denomination < 0)
                return 0;

            return denomination > MaxDenomination ? MaxDenomination : denomination;
        }

        public static string FormatBalance(long? balance, int denomination)
        {
            if (!balance.HasValue)
                return string.Empty;

            denomination = NormalizeDenomination(denomination);

            if (balance == 0)
                return string.Format($"{0:N1}", 0);
            
            // Convert the long to a decimal
            decimal decimalBalance = Convert.ToDecimal(balance);

            decimal multiplier = (decimal)Math.Pow(10, denomination);

            decimal result = decimalBalance / multiplier;

            string formattedDecimal = string.Format($"{{0:N{denomination}}}", result);

            return formattedDecimal;
        }

        public static long DecimalToTokenAmount(decimal amount, int denomination)
        {
            denomination = NormalizeDenomination(denomination);

            decimal multiplier = (decimal)Math.Pow(10, denomination);

            decimal result = amount * multiplier;
            var longResult = Convert.ToInt64(result);
           

            return longResult;
        }
    }
}
