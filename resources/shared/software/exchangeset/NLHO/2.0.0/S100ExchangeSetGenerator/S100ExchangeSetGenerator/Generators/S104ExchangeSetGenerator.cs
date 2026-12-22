using S100ExchangeSetGenerator.Interface;
using S100ExchangeSetGenerator.MetaData;
using S100ExchangeSetGenerator.Types;
using System.Globalization;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Generators
{
    public class S104ExchangeSetGenerator : GeneratorBase
    {

        /// <summary>
        ///     DataCodingFormat to use in the S-104 product. Each DCF has a different handling.
        /// </summary>
        public Enumerations.DataCodingFormatEnum? DataCodingFormat { get; set; } = DataCodingFormatEnum.regularGrid;

        public S104ExchangeSetGenerator()
        {
            XmlNamespaces = new Dictionary<string, string>()
            {
                { "cit http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/cit/2.0"},
                { "gco http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gco/1.0"},
                { "gcx http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gcx/1.0"},
                { "gmd http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gmd/1.0"},
                { "mcc http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mcc/1.0"},
                { "mco http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mco/1.0"},
                { "mdb http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mdb/2.0"},
                { "mds http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mds/2.0"},
                { "mri http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mri/1.0"},
                { "gex http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/gex/1.0"},
                { "lan http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/lan/1.0"},
                { "dqm http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/dqm/1.0"},
                { "mdq http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mdq/1.0"},
                { "mmi http://www.w3.org/2000/xmlns/", "http://standards.iso.org/iso/19115/-3/mmi/1.0"},
                { "XC http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/xc/5.2" },
                { "S100XC http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/xc/5.2" },
                { "S100SE http://www.w3.org/2000/xmlns/", "http://www.iho.int/s100/se/5.2" },
                { "gml http://www.w3.org/2000/xmlns/", "http://www.opengis.net/gml/3.2" },
                { "xlink http://www.w3.org/2000/xmlns/", "http://www.w3.org/1999/xlink" },
                { "xsi http://www.w3.org/2000/xmlns/", "http://www.w3.org/2001/XMLSchema-instance" }
            };

            Name = "Water Level Information for Surface Navigation";
            Standard = "S-104";
            Version = "2.0.0";
            VersionDate = DateTime.ParseExact("2024-12-27", "yyyy-MM-dd", new CultureInfo("en-US"));
            Number = "209";

            MetadataBuilder = new ExchangesetMetadataBuilder()
            {
                BasePath = BasePath,
                RootFolderName = "S100_ROOT",
                SubFolderName = Standard,
                ProducerCode = string.Empty,
                Standard = Standard,
                StandardName = Name,
                ExportFeatureCatalog = ExportFeatureCatalog,
                ExchangeCatalogue = new S104_ExchangeCatalogue()
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataFiles"></param>
        /// <param name="attributes"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override bool Generate(string[] dataFiles, Dictionary<string, string> attributes)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Resets all data structures 
        /// </summary>
        public override void Reset()
        {
            MetadataBuilder?.Reset();
        }

        /// <summary>
        ///     Load the specified exchangeset in the Xml Document
        /// </summary>
        /// <param name="fileName">full path and name of the exchangeset</param>
        /// <returns>XmlDocument</returns>
        public override IS100_ExchangeCatalogue? LoadFromExchangeSet(string fileName)
        {
            throw new NotImplementedException();
        }

        public override bool IsValidDataFile(string dataFile)
        {
            throw new NotImplementedException();
        }
    }
}
