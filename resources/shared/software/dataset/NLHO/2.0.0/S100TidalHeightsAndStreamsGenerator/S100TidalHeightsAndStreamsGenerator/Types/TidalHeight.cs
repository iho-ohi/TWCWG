using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    [Serializable]
    public class TidalHeight : TidalEntity
    {
        public float Height { get; set; }
        public short Trend { get; set; }

        public override XmlSchema? GetSchema()
        {
            throw new NotImplementedException();
        }

        public override bool Parse(XmlNode node)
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
    }
}
