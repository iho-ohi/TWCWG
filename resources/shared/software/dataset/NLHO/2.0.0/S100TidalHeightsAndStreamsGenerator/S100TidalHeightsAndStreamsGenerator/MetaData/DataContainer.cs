namespace S100TidalHeightsAndStreamsGenerator.MetaData
{
    public class DataContainer<T>
    {
        public T[]? Data { get; set; } = default;
        public Dictionary<string, string> MetadataAttributes { get; set; } = new Dictionary<string, string>();
        public Type DataContainerType {  get { return typeof(T); } }
    }
}
