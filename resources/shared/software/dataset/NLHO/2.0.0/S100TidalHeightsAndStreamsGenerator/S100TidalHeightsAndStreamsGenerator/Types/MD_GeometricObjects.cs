using S100TidalHeightsAndStreamsGenerator.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_GeometricObjects : XmlAssist, IMD_GeometricObjects
    {
        public MD_GeometricObjectTypeCodeEnum GeometricObjectType { get; set; }
        public int GeometricObjectCount { get; set; }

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
