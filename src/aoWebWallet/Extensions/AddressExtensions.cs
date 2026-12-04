namespace aoWebWallet.Extensions
{
    public static class AddressExtensions
    {
        private const int ShortLength = 7;

        /// <summary>
        /// Shortens an address for display (e.g. "abcdefg...abcdefg").
        /// Returns short input unchanged instead of throwing on values that are
        /// too short to shorten; addresses can come from untrusted URL input.
        /// </summary>
        public static string ToShortAddress(this string? address)
        {
            if (string.IsNullOrEmpty(address))
                return string.Empty;

            if (address.Length <= ShortLength * 2)
                return address;

            return address[0..ShortLength] + "..." + address[^ShortLength..];
        }
    }
}
