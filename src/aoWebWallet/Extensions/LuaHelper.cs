using System.Text;

namespace aoWebWallet.Extensions
{
    /// <summary>
    /// Helpers for embedding untrusted values into generated Lua code.
    /// </summary>
    public static class LuaHelper
    {
        private static readonly HashSet<string> ReservedWords = new(StringComparer.Ordinal)
        {
            "and", "break", "do", "else", "elseif", "end", "false", "for", "function",
            "goto", "if", "in", "local", "nil", "not", "or", "repeat", "return",
            "then", "true", "until", "while"
        };

        /// <summary>
        /// Escapes a value so it can be placed between quotes in a Lua string literal.
        /// The result never contains a raw quote, backslash or line break, which prevents
        /// a crafted value from breaking out of the string and injecting Lua code.
        /// </summary>
        public static string EscapeString(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            var builder = new StringBuilder(value.Length);

            foreach (var c in value)
            {
                switch (c)
                {
                    case '\\':
                        builder.Append("\\\\");
                        break;
                    case '"':
                        builder.Append("\\\"");
                        break;
                    case '\'':
                        builder.Append("\\'");
                        break;
                    case '\n':
                        builder.Append("\\n");
                        break;
                    case '\r':
                        builder.Append("\\r");
                        break;
                    case '\t':
                        builder.Append("\\t");
                        break;
                    default:
                        if (char.IsControl(c))
                            builder.Append("\\" + ((int)c).ToString("D3"));
                        else
                            builder.Append(c);
                        break;
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// Returns a double quoted Lua string literal for a value.
        /// </summary>
        public static string ToLuaStringLiteral(string? value)
            => "\"" + EscapeString(value) + "\"";

        /// <summary>
        /// Returns a Lua table key. Plain identifiers are kept as-is (so existing generated
        /// code does not change), anything else is emitted as a quoted key.
        /// </summary>
        public static string ToLuaTableKey(string? name)
        {
            if (IsIdentifier(name))
                return name!;

            return "[" + ToLuaStringLiteral(name) + "]";
        }

        private static bool IsIdentifier(string? name)
        {
            if (string.IsNullOrEmpty(name) || ReservedWords.Contains(name))
                return false;

            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];

                bool isLetter = c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or '_';
                bool isDigit = c is >= '0' and <= '9';

                if (i == 0 && !isLetter)
                    return false;

                if (i > 0 && !isLetter && !isDigit)
                    return false;
            }

            return true;
        }
    }
}
