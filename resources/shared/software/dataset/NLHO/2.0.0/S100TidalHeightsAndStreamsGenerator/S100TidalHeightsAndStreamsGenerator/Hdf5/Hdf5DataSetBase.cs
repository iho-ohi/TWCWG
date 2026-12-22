using System.Xml;

namespace S100TidalHeightsAndStreamsGenerator.Hdf5
{
    public abstract class Hdf5DatasetBase
    {
        public abstract void Analyse(XmlNodeList? itemNodes);
        public abstract Dictionary<string, object> Write(string name, Dictionary<string, List<string>> attributes);

    }
}
