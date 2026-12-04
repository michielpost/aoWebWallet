using aoww.ProcesModels.Action;

namespace aoww.ProcesModels.Tests
{
    [TestClass]
    public class AoActionQueryStringTests
    {
        private const string ProcessId = "OT9qTE2467gcozb2g8R6D6N3nQS94ENcaAIJfUzHCww";

        private static AoAction CreateAction(string paramValue)
        {
            var action = new AoAction();

            action.Params.Add(new ActionParam { Key = "target", Value = ProcessId, ParamType = ActionParamType.Target });
            action.Params.Add(new ActionParam { Key = "Action", Value = "Transfer", ParamType = ActionParamType.Filled });
            action.Params.Add(new ActionParam { Key = "Note", Value = paramValue, ParamType = ActionParamType.Filled });
            action.Params.Add(new ActionParam
            {
                Key = "Recipient",
                ParamType = ActionParamType.Input,
                Args = new List<string> { ProcessId }
            });

            return action;
        }

        [TestMethod]
        public void ToQueryString_RoundTripsValidAction()
        {
            var action = CreateAction("hello");

            var queryString = action.ToQueryString();
            var parsed = AoAction.CreateFromQueryString(queryString);

            Assert.AreEqual(ProcessId, parsed.Target?.Value);
            Assert.AreEqual("Transfer", parsed.Params.Single(x => x.Key == "Action").Value);
            Assert.AreEqual("hello", parsed.Params.Single(x => x.Key == "Note").Value);

            var recipient = parsed.Params.Single(x => x.Key == "Recipient");
            Assert.AreEqual(ActionParamType.Input, recipient.ParamType);
            Assert.AreEqual(ProcessId, recipient.Args.Single());
        }

        [TestMethod]
        public void ToQueryString_EncodesValuesSoTheyCannotInjectParameters()
        {
            // Tag values can come from URL query strings; a raw "&" or "=" used to inject
            // extra action parameters.
            var action = CreateAction("a&target=evilprocess&X-HasData=1");

            var queryString = action.ToQueryString();

            Assert.IsFalse(queryString.Contains("=evilprocess"));

            var parsed = AoAction.CreateFromQueryString(queryString);

            Assert.AreEqual("a&target=evilprocess&X-HasData=1", parsed.Params.Single(x => x.Key == "Note").Value);
            Assert.AreEqual(ProcessId, parsed.Target?.Value);
            Assert.IsFalse(parsed.HasData);
            Assert.AreEqual(4, parsed.Params.Count);
        }

        [TestMethod]
        public void CreateFromQueryString_HandlesEmptyValues()
        {
            // A link with an empty value used to throw InvalidOperationException
            // because the split result was accessed with First().
            var parsed = AoAction.CreateFromQueryString("target=&X-Input=Recipient");

            Assert.IsNotNull(parsed);
            Assert.AreEqual(string.Empty, parsed.Target?.Value);
            Assert.AreEqual(ActionParamType.Input, parsed.Params.Single(x => x.Key == "Recipient").ParamType);
        }

        [TestMethod]
        public void ToQueryString_WithoutTargetReturnsEmptyString()
        {
            Assert.AreEqual(string.Empty, new AoAction().ToQueryString());
        }
    }
}
