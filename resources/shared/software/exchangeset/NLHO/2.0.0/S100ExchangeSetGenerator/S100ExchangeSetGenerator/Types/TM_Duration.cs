using S100ExchangeSetGenerator.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;

namespace S100ExchangeSetGenerator.Types
{
    public class TM_Duration : XmlAssist, ITM_Duration
    {
        public override XmlSchema? GetSchema()
        {
            throw new NotImplementedException();
        }

        public override bool LoadDataIntoTemplateNode(ref XmlNode node, XmlNamespaceManager xmlNamespaceManager)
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

        public override void Reset()
        {
            throw new NotImplementedException();
        }
    }
}
