// Copyright (c) Alamo Engine Tools and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using PG.StarWarsGame.Files.DAT.Data;

namespace PG.StarWarsGame.Localisation.IO.Dat
{
    /// <summary>
    /// Exports a single language from a translation database to a DAT model.
    /// Every entry that has a translation for the language is written, empty values included; an entry the
    /// DAT format rejects fails the export with an <see cref="System.InvalidOperationException"/> instead of
    /// being left out.
    /// </summary>
    public interface IDatTranslationExporter : ITranslationExporter<IDatModel>
    {
    }
}
