using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Data
{
    public class XmlFileReader
    {
        public XmlDocument Read(string fileName)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(fileName);
            return xmlDoc;
        }
    }
}
