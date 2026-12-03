using S100TidalHeightsAndStreamsGenerator.Interface;

namespace S100TidalHeightsAndStreamsGenerator.MetaData
{
    public class SupportFileBuilder : StandardSupportBase, ISupportFileBuilder
    {
        #region Private methods

        /// <summary>
        ///     Create file system for storage of support files
        /// </summary>
        /// <returns></returns>
        private bool CreateFolders()
        {
            return true;
        }

        /// <summary>
        ///     Modifies attribute collection to add information from support files
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        private static Dictionary<string, string> ProcessAttributes(Dictionary<string, string> attributes)
        {
            // S104, S111 don't support any support files other than the feature catalogue
            return attributes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        private static Dictionary<string, string> RemoveTemplateAtributes(Dictionary<string, string> attributes)
        {
            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/FileName"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/FileName");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/RevisionStatus"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/RevisionStatus");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/EditionNumber"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/EditionNumber");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/IssueDate"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/IssueDate");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Name"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Name");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Version"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Version");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Date"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/SupportFileSpecification/Date");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DataType"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DataType");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/CompressionFlag"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/CompressionFlag");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DigitalSignatureReference/Value"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DigitalSignatureReference/Value");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/CertificateRef");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DigitalSignatureValue[0]/SignatureOnData/Certificate");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DefaultLocale/Language"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DefaultLocale/Language");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DefaultLocale/LanguageDescription"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DefaultLocale/LanguageDescription");
            }

            if (attributes.ContainsKey("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DefaultLocale/CharacterEncoding"))
            {
                attributes.Remove("/ExchangeCatalogue/SupportFileDiscoveryMetadata/DefaultLocale/CharacterEncoding");
            }

            return attributes;
        }

        #endregion

            #region Public methods

            /// <summary>
            ///     Processes attributes to initialize feature catalogue(s)
            /// </summary>
            /// <param name="attributes"></param>
            /// <param name="removeOnly"></param>
        public override Dictionary<string, string> Process(Dictionary<string, string> attributes, bool removeOnly = false)
        {
            if (!removeOnly)
            {
                attributes = ProcessAttributes(attributes);
            }
            return RemoveTemplateAtributes(attributes);
        }

        #endregion
    }
}
