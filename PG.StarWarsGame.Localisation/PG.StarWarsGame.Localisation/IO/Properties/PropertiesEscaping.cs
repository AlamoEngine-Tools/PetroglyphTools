// Copyright (c) Alamo Engine Tools and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System.Text;

namespace PG.StarWarsGame.Localisation.IO.Properties
{
    /// <summary>
    /// The escaping shared by the .properties exporter and importer. A backslash escapes the character after
    /// it; <c>\n</c>, <c>\r</c> and <c>\t</c> stand for the control characters, so that every entry stays on
    /// one line.
    /// </summary>
    internal static class PropertiesEscaping
    {
        public static void AppendEscaped(StringBuilder target, string text, bool isKey)
        {
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                switch (c)
                {
                    case '\\': target.Append("\\\\"); break;
                    case '\n': target.Append("\\n"); break;
                    case '\r': target.Append("\\r"); break;
                    case '\t': target.Append("\\t"); break;
                    // Only a key has to protect the separator and the comment marker.
                    case '=' or ':' or '#' when isKey:
                    // The importer skips leading whitespace of a line.
                    case ' ' when isKey && i == 0:
                        target.Append('\\').Append(c);
                        break;
                    default: target.Append(c); break;
                }
            }
        }

        public static string Unescape(string text)
        {
            if (text.IndexOf('\\') < 0) return text;

            var sb = new StringBuilder(text.Length);
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (c != '\\' || i == text.Length - 1)
                {
                    sb.Append(c);
                    continue;
                }

                var next = text[++i];
                sb.Append(next switch
                {
                    'n' => '\n',
                    'r' => '\r',
                    't' => '\t',
                    _ => next
                });
            }
            return sb.ToString();
        }

        /// <summary>The index of the first <c>=</c> in <paramref name="line"/> that is not escaped, or -1.</summary>
        public static int IndexOfSeparator(string line)
        {
            for (var i = 0; i < line.Length; i++)
            {
                if (line[i] == '\\') i++;
                else if (line[i] == '=') return i;
            }
            return -1;
        }
    }
}
