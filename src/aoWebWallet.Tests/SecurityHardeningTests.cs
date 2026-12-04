using aoWebWallet.Extensions;
using aoWebWallet.Services;

namespace aoWebWallet.Tests
{
    [TestClass]
    public class SecurityHardeningTests
    {
        [TestMethod]
        public void ToShortAddress_ShortInputIsReturnedUnchanged()
        {
            // Addresses can come from URL query strings; a short value used to throw.
            Assert.AreEqual(string.Empty, ((string?)null).ToShortAddress());
            Assert.AreEqual(string.Empty, string.Empty.ToShortAddress());
            Assert.AreEqual("abc", "abc".ToShortAddress());
            Assert.AreEqual("abcdefghijklmn", "abcdefghijklmn".ToShortAddress());
        }

        [TestMethod]
        public void ToShortAddress_LongAddressIsShortened()
        {
            var address = "OT9qTE2467gcozb2g8R6D6N3nQS94ENcaAIJfUzHCww";

            Assert.AreEqual("OT9qTE2...fUzHCww", address.ToShortAddress());
        }

        [TestMethod]
        public void EscapeString_NeutralizesQuotesBackslashesAndLineBreaks()
        {
            Assert.AreEqual(string.Empty, LuaHelper.EscapeString(null));
            Assert.AreEqual("plain value", LuaHelper.EscapeString("plain value"));
            Assert.AreEqual("a\\\"b", LuaHelper.EscapeString("a\"b"));
            Assert.AreEqual("a\\\\b", LuaHelper.EscapeString("a\\b"));
            Assert.AreEqual("a\\'b", LuaHelper.EscapeString("a'b"));
            Assert.AreEqual("a\\nb", LuaHelper.EscapeString("a\nb"));
            Assert.AreEqual("a\\tb", LuaHelper.EscapeString("a\tb"));

            // A would-be injection attempt must not be able to close the string literal:
            // every quote must be escaped by a backslash.
            var escaped = LuaHelper.EscapeString("\", Evil = true, X = \"");
            for (int i = 0; i < escaped.Length; i++)
            {
                if (escaped[i] == '"')
                    Assert.IsTrue(i > 0 && escaped[i - 1] == '\\', "found an unescaped quote");
            }
        }

        [TestMethod]
        public void ToLuaStringLiteral_WrapsEscapedValue()
        {
            Assert.AreEqual("\"abc\"", LuaHelper.ToLuaStringLiteral("abc"));
            Assert.AreEqual("\"\"", LuaHelper.ToLuaStringLiteral(null));
            Assert.AreEqual("\"a\\\"b\"", LuaHelper.ToLuaStringLiteral("a\"b"));
        }

        [TestMethod]
        public void ToLuaTableKey_KeepsIdentifiersAndQuotesEverythingElse()
        {
            // Existing valid tag names must produce exactly the same output as before.
            Assert.AreEqual("Action", LuaHelper.ToLuaTableKey("Action"));
            Assert.AreEqual("XWallet_1", LuaHelper.ToLuaTableKey("XWallet_1"));
            Assert.AreEqual("[\"X-Wallet\"]", LuaHelper.ToLuaTableKey("X-Wallet"));
            Assert.AreEqual("[\"1abc\"]", LuaHelper.ToLuaTableKey("1abc"));
            Assert.AreEqual("[\"end\"]", LuaHelper.ToLuaTableKey("end"));
            Assert.AreEqual("[\"\"]", LuaHelper.ToLuaTableKey(null));
            Assert.AreEqual("[\"a\\\"b\"]", LuaHelper.ToLuaTableKey("a\"b"));
        }

        [TestMethod]
        public void FormatBalance_ClampsUnreasonableDenominations()
        {
            // Token metadata is on-chain data and can contain any denomination.
            Assert.AreEqual(BalanceHelper.FormatBalance(1000, 28), BalanceHelper.FormatBalance(1000, 100));
            Assert.AreEqual(BalanceHelper.FormatBalance(1000, 0), BalanceHelper.FormatBalance(1000, -5));
            Assert.AreEqual(BalanceHelper.FormatBalance(0, 1), BalanceHelper.FormatBalance(0, 28));
            Assert.AreNotEqual(string.Empty, BalanceHelper.FormatBalance(1000, 28));
            Assert.AreEqual(string.Empty, BalanceHelper.FormatBalance(null, 28));
        }

        [TestMethod]
        public void DecimalToTokenAmount_ClampsUnreasonableDenominations()
        {
            Assert.AreEqual(1500L, BalanceHelper.DecimalToTokenAmount(1.5m, 3));
            Assert.AreEqual(
                BalanceHelper.DecimalToTokenAmount(0.000000000000000001m, 28),
                BalanceHelper.DecimalToTokenAmount(0.000000000000000001m, 500));
            Assert.AreEqual(
                BalanceHelper.DecimalToTokenAmount(1m, 0),
                BalanceHelper.DecimalToTokenAmount(1m, -1));
        }
    }
}
