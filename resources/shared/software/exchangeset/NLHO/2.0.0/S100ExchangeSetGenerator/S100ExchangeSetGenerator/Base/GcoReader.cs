using System.Xml;

namespace S100ExchangeSetGenerator.Base
{
    internal static class GcoReader
    {
        public const string GcoNs = "http://standards.iso.org/iso/19115/-3/gco/1.0";

        /// <summary>
        /// Reads an element of the form:
        /// &lt;someElement&gt;&lt;gco:CharacterString&gt;text&lt;/gco:CharacterString&gt;&lt;/someElement&gt;
        /// Reader must be positioned on the start of "someElement".
        /// </summary>
        public static string? ReadCharacterStringWrapper(XmlReader reader)
        {
            string localName = reader.LocalName;
            string ns = reader.NamespaceURI;
            bool isEmpty = reader.IsEmptyElement;

            reader.ReadStartElement(localName, ns);

            if (isEmpty) return null;

            string? value = null;
            if (reader.NodeType == XmlNodeType.Element
                && reader.LocalName == "CharacterString"
                && reader.NamespaceURI == GcoNs)
            {
                value = reader.ReadElementContentAsString();
            }
            else
            {
                reader.Skip();
            }

            reader.ReadEndElement();
            return value;
        }
    }

}
