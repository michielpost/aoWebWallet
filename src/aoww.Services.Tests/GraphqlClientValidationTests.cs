using aoww.Services;

namespace aoww.Services.Tests
{
    [TestClass]
    public class GraphqlClientValidationTests
    {
        private static string ValidId => new string('A', 42) + "_";

        [TestMethod]
        public void IsValidArweaveId_AcceptsBase64UrlOfLength43()
        {
            Assert.IsTrue(GraphqlClient.IsValidArweaveId(ValidId));
            Assert.IsTrue(GraphqlClient.IsValidArweaveId(new string('-', 43)));
            Assert.IsTrue(GraphqlClient.IsValidArweaveId("OT9qTE2467gcozb2g8R6D6N3nQS94ENcaAIJfUzHCww"));
        }

        [TestMethod]
        public void IsValidArweaveId_RejectsWrongLength()
        {
            Assert.IsFalse(GraphqlClient.IsValidArweaveId(null));
            Assert.IsFalse(GraphqlClient.IsValidArweaveId(string.Empty));
            Assert.IsFalse(GraphqlClient.IsValidArweaveId(new string('A', 42)));
            Assert.IsFalse(GraphqlClient.IsValidArweaveId(new string('A', 44)));
            Assert.IsFalse(GraphqlClient.IsValidArweaveId(ValidId + " "));
        }

        [TestMethod]
        public void IsValidArweaveId_RejectsGraphqlInjection()
        {
            // Process ids come from URLs, so anything that could terminate the
            // interpolated string literal and add fields must be rejected.
            Assert.IsFalse(GraphqlClient.IsValidArweaveId("AA\" ] }) { id } #" + new string('A', 24)));
            Assert.IsFalse(GraphqlClient.IsValidArweaveId(ValidId.Replace("A", "{").Replace("_", "}")));
            Assert.IsFalse(GraphqlClient.IsValidArweaveId("../../etc/passwd" + new string('A', 27)));
            Assert.IsFalse(GraphqlClient.IsValidArweaveId(new string('A', 42) + "\n"));
        }

        [TestMethod]
        public void IsValidCursor_AcceptsBase64AndBase64Url()
        {
            Assert.IsTrue(GraphqlClient.IsValidCursor("abcDEF012-_xyz"));
            Assert.IsTrue(GraphqlClient.IsValidCursor("aGVsbG8+/w=="));
            Assert.IsTrue(GraphqlClient.IsValidCursor("5"));
        }

        [TestMethod]
        public void IsValidCursor_RejectsBadCursors()
        {
            Assert.IsFalse(GraphqlClient.IsValidCursor(null));
            Assert.IsFalse(GraphqlClient.IsValidCursor(string.Empty));
            Assert.IsFalse(GraphqlClient.IsValidCursor("abc\"def"));
            Assert.IsFalse(GraphqlClient.IsValidCursor("abc def"));
            Assert.IsFalse(GraphqlClient.IsValidCursor("abc\ndef"));
            Assert.IsFalse(GraphqlClient.IsValidCursor("a}) { id }"));
            Assert.IsFalse(GraphqlClient.IsValidCursor(new string('a', 1025)));
        }
    }
}
