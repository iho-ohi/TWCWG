using S100TidalHeightsAndStreamsGenerator.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class MD_Resolution : XmlAssist, IMD_Resolution
    {
        public override XmlSchema? GetSchema()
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

        /// <summary>
        ///     Parses input dictionary 
        /// </summary>
        /// <param name="attributes">dictionary of key value string pairs</param>
        public override void Parse(string basePath, Dictionary<string, string> attributes)
        {

        }
    }
}
