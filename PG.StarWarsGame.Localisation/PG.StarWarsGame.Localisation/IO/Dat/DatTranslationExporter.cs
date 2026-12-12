// Copyright (c) Alamo Engine Tools and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using PG.StarWarsGame.Files.DAT.Data;
using PG.StarWarsGame.Files.DAT.Services.Builder;
using PG.StarWarsGame.Localisation.Data;
using PG.StarWarsGame.Localisation.Languages;

namespace PG.StarWarsGame.Localisation.IO.Dat
{
    /// <summary>
    /// Default implementation of <see cref="IDatTranslationExporter"/>.
    /// Produces a sorted (CRC32-ordered) model for <see cref="IKeyedTranslationDatabase"/>
    /// and an unsorted model for <see cref="IOrderedTranslationDatabase"/>.
    /// </summary>
    public sealed class DatTranslationExporter : IDatTranslationExporter
    {
        private readonly IServiceProvider _services;

        /// <summary>Initialises a new instance with the given service provider.</summary>
        public DatTranslationExporter(IServiceProvider services)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">
        /// The DAT format rejects an entry of <paramref name="source"/>, e.g. because its key is not valid
        /// or collides with the key of another entry.
        /// </exception>
        public IDatModel Export(ITranslationDatabase source, IAlamoLanguageDefinition language)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (language is null) throw new ArgumentNullException(nameof(language));

            using IDatBuilder builder = source is IKeyedTranslationDatabase
                ? new EmpireAtWarMasterTextBuilder(false, _services)
                : new EmpireAtWarCreditsTextBuilder(_services);

            foreach (var entry in source)
            {
                // Only an entry without a translation for the language is left out. An empty value is a value:
                // credits files use empty rows, and dropping one would shift every row after it.
                if (!entry.TryGetTranslation(language, out var value) || value is null)
                    continue;

                var result = builder.AddEntry(entry.Key, value);
                if (!result.Added)
                    throw new InvalidOperationException(
                        $"The entry '{entry.Key}' cannot be written to a DAT file ({result.Status}): {result.Message}");
            }

            return builder.BuildModel();
        }
    }
}
