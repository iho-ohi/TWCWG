namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public abstract class CustomEnumBase
    {
        public const long ATTRIBUTE_CREATE = 648518346341351439;
        public abstract void WriteToHdf5(long groupId, byte current);
        public abstract void WriteToHdf5(long groupId);
    }
}
