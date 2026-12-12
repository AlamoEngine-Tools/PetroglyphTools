// Copyright (c) Alamo Engine Tools and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace PG.StarWarsGame.Localisation.Data.Config.v1
{
    /// <summary>
    /// Serialisation class for the text editor's XML format, as <c>eaw-translation.xsd</c> describes it:
    /// no namespace, <c>Key</c>, one <c>TranslationData</c> per key.
    /// Superseded by <c>IXmlTranslationImporter</c> and <c>IXmlTranslationExporter</c>, which read and write
    /// both formats. Deliberately not marked <c>[Obsolete]</c>: before .NET 10 the
    /// <c>XmlSerializer</c> leaves out what is marked obsolete, and the classes would not deserialise.
    /// </summary>
    [ExcludeFromCodeCoverage]
    [GeneratedCode("xsd", "4.8.3928.0")]
    [Serializable]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class TranslationType : object, INotifyPropertyChanged
    {
        private string? m_languageField;
        private string? m_valueField;

        /// <remarks />
        [XmlAttribute]
        public string? Language
        {
            get => m_languageField;
            set
            {
                m_languageField = value;
                RaisePropertyChanged("Language");
            }
        }

        /// <remarks />
        [XmlText]
        public string? Value
        {
            get => m_valueField;
            set
            {
                m_valueField = value;
                RaisePropertyChanged("Value");
            }
        }

        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        private void RaisePropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
