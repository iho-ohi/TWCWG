using S100TidalHeightsAndStreamsGenerator.Interface;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_Dimension : XmlAssist, IMD_Dimension
    {
        public MD_DimensionNameTypeCodeEnum DimensionName { get; set; }
        public int DimensionSize { get; set; }
        public string Resolution { get; set; } = string.Empty;
        public string DimensionTitle { get; set; } = string.Empty;
        public string DimensionDescription { get; set; } = string.Empty;

        public override XmlSchema? GetSchema()
        {
            throw new NotImplementedException();
        }

        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {
            throw new NotImplementedException();
        }

        public override void ReadXml(XmlReader reader)
        {
            throw new NotImplementedException();
        }

        public override void WriteXml(XmlWriter writer)
        {
            throw new NotImplementedException();
        }

        public override void WriteXml(string elementName, XmlWriter writer, bool createRootElement = true)
        {
            throw new NotImplementedException();
        }
    }
}
