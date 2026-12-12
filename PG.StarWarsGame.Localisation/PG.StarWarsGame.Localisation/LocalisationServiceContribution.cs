// Copyright (c) Alamo Engine Tools and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PG.StarWarsGame.Localisation.Data;
using PG.StarWarsGame.Localisation.IO.Csv;
using PG.StarWarsGame.Localisation.IO.Dat;
using PG.StarWarsGame.Localisation.IO.Properties;
using PG.StarWarsGame.Localisation.IO.Xml;
using PG.StarWarsGame.Localisation.Languages;
using PG.StarWarsGame.Localisation.Services;

namespace PG.StarWarsGame.Localisation
{
    /// <summary>
    /// Provides initialization routines for the PG.StarWarsGame.Localisation library.
    /// </summary>
    public static class LocalisationServiceContribution
    {
        /// <summary>
        /// Adds all services provided by this library to the specified <see cref="IServiceCollection"/>.
        /// </summary>
        /// <remarks>
        /// Safe to call more than once, and alongside other contributions that call it themselves: a service
        /// or language definition that is already registered is left as it is.
        /// </remarks>
        public static IServiceCollection SupportLocalisation(this IServiceCollection serviceCollection)
        {
            // Register all 11 officially supported language definitions. TryAddEnumerable keys on the
            // definition's type, so a second call does not register a language twice.
            AddLanguage(serviceCollection, new EnglishAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new GermanAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new FrenchAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new SpanishAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new ItalianAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new ChineseAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new JapaneseAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new KoreanAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new PolishAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new RussianAlamoLanguageDefinition());
            AddLanguage(serviceCollection, new ThaiAlamoLanguageDefinition());

            serviceCollection.TryAddSingleton<ILanguageService>(sp =>
                new LanguageService(sp.GetServices<IAlamoLanguageDefinition>()));

            serviceCollection.TryAddSingleton<ITranslationDatabaseFactory, TranslationDatabaseFactory>();

            serviceCollection.TryAddTransient<IDatTranslationImporter, DatTranslationImporter>();
            serviceCollection.TryAddTransient<IDatTranslationExporter, DatTranslationExporter>();
            serviceCollection.TryAddTransient<IXmlTranslationImporter, XmlTranslationImporter>();
            serviceCollection.TryAddTransient<IXmlTranslationExporter, XmlTranslationExporter>();
            serviceCollection.TryAddTransient<ICsvTranslationImporter, CsvTranslationImporter>();
            serviceCollection.TryAddTransient<ICsvTranslationExporter, CsvTranslationExporter>();
            serviceCollection.TryAddTransient<IPropertiesTranslationImporter, PropertiesTranslationImporter>();
            serviceCollection.TryAddTransient<IPropertiesTranslationExporter, PropertiesTranslationExporter>();

            return serviceCollection;
        }

        private static void AddLanguage(IServiceCollection serviceCollection, IAlamoLanguageDefinition language)
        {
            serviceCollection.TryAddEnumerable(ServiceDescriptor.Singleton(typeof(IAlamoLanguageDefinition), language));
        }
    }
}
