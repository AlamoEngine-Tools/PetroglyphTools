// Copyright (c) Alamo Engine Tools and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.IO;
using PG.StarWarsGame.Localisation.Data;
using PG.StarWarsGame.Localisation.Languages;

namespace PG.StarWarsGame.Localisation.IO.Properties
{
    /// <summary>
    /// Default implementation of <see cref="IPropertiesTranslationImporter"/>.
    /// Reads <c>KEY=Value</c> lines; lines starting with <c>#</c> are comments and are skipped.
    /// Only the first unescaped <c>=</c> is treated as a separator; the value may contain further <c>=</c>
    /// characters. A backslash escapes the character after it, and <c>\n</c>, <c>\r</c> and <c>\t</c> are
    /// read as a line feed, carriage return and tab.
    /// </summary>
    public sealed class PropertiesTranslationImporter : IPropertiesTranslationImporter
    {
        /// <inheritdoc/>
        public void Import(TextReader source, IAlamoLanguageDefinition language, ITranslationDatabase target)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (language is null) throw new ArgumentNullException(nameof(language));
            if (target is null) throw new ArgumentNullException(nameof(target));

            string? line;
            while ((line = source.ReadLine()) is not null)
            {
                var trimmed = line.TrimStart();
                if (trimmed.Length == 0 || trimmed[0] == '#') continue;

                var separator = PropertiesEscaping.IndexOfSeparator(trimmed);
                if (separator < 0) continue;

                var key = PropertiesEscaping.Unescape(trimmed.Substring(0, separator));
                var value = PropertiesEscaping.Unescape(trimmed.Substring(separator + 1));
                target.SetTranslation(key, language, value);
            }
        }
    }
}
