namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IPT_Locale : IXmlAssist
    {
        /// <summary>
        ///     Designation of the local language
        /// </summary>
        string Language { get; set; }

        /// <summary>
        ///     Descriptive version of Language
        /// </summary>
        string LanguageDescription { get; set; }

        /// <summary>
        ///     Designation of the specific country of the local language
        /// </summary>
        string Country { get; set; }

        /// <summary>
        ///     Designation of the characterset to be used to encode the textual value of the locale. Use MD_CharacterSetCode defined in ISO 19115-1.
        /// </summary>
        string CharacterEncoding { get; set; }
    }
}
