using aoWebWallet.Models;
using aoww.Services;
using Microsoft.Extensions.Options;

namespace aoWebWallet.Services
{
    public class GatewayUrlHelper
    {
        private readonly GatewayConfig config;

        public GatewayUrlHelper(IOptions<GatewayConfig> config)
        {
            this.config = config.Value;
        }

        /// <summary>
        /// Builds a gateway URL for an Arweave id. Only valid transaction ids and absolute
        /// http(s) URLs are accepted, so a value coming from (untrusted) token metadata or a
        /// URL query string cannot point somewhere else (for example a javascript: URL or a
        /// different host through a protocol relative path).
        /// </summary>
        public string? GetArweaveUrl(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            if (GraphqlClient.IsValidArweaveId(id))
                return new Uri(new Uri(config.GatewayUrl, UriKind.Absolute), id).ToString();

            // Some tokens store a full logo url instead of a transaction id.
            if (Uri.TryCreate(id, UriKind.Absolute, out var absoluteUrl)
                && (absoluteUrl.Scheme == Uri.UriSchemeHttps || absoluteUrl.Scheme == Uri.UriSchemeHttp))
                return absoluteUrl.ToString();

            // Relative paths keep resolving against the gateway, as they always did, but a
            // protocol relative "//host" or path traversal is never allowed.
            if (!id.StartsWith("//", StringComparison.Ordinal)
                && !id.Contains(':')
                && !id.Contains('\\')
                && !id.Contains("..", StringComparison.Ordinal)
                && !id.Any(char.IsControl))
                return new Uri(new Uri(config.GatewayUrl, UriKind.Absolute), id).ToString();

            return null;
        }
    }
}
