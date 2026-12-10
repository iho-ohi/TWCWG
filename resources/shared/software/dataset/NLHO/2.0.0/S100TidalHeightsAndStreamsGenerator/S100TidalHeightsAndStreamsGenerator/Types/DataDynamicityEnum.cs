namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class DataDynamicityEnum : CustomEnumBase
    {
        private Dictionary<byte, string> _values = new Dictionary<byte, string>()
        {
            { 1, "observation" },
            { 2, "astronomicalPrediction" },
            { 3, "analysisOrHybrid" },
            { 4, "hydrodynamicHindcast" },
            { 5, "hydrodynamicForecast" },
            { 6, "observedMinusPredicted" },
            { 7, "observedMinusAnalysis" },
            { 8, "observedMinusHindcast" },
            { 9, "observedMinusForecast" },
            { 10, "forecastMinusPredicted" }
        };

        private byte _current;

        public DataDynamicityEnum()
        {

        }

        public DataDynamicityEnum(byte current)
        {
            if (_values.ContainsKey(current))
            {
                this._current = current;
            }
            else
            {
                throw new InvalidDataException($"{current} is an invalid value!");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="current"></param>
        public override void WriteToHdf5(long groupId, byte current)
        {
            if (_values.ContainsKey(current))
            {
                _current = current;
                WriteToHdf5(groupId);
            }
            else
            {
                throw new InvalidDataException($"{current} is an invalid value!");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        public override void WriteToHdf5(long groupId)
        {
            throw new NotImplementedException();

            //long enum_id = H5T.enum_create(H5T.NATIVE_UINT8);

            //var currentHandle = GCHandle.Alloc(_current, GCHandleType.Pinned);
            //var handles = new List<GCHandle>();
            //foreach (KeyValuePair<byte, string> item in _values)
            //{
            //    var handle = GCHandle.Alloc(item.Key, GCHandleType.Pinned);
            //    H5T.enum_insert(enum_id, item.Value, handle.AddrOfPinnedObject());
            //    handles.Add(handle);
            //}

            //try
            //{
            //    var space_id = H5S.create(H5S.class_t.SCALAR);
            //    var acpl = H5P.create(ATTRIBUTE_CREATE);
            //    H5P.set_char_encoding(acpl, H5T.cset_t.UTF8);

            //    var attr_id = H5A.create(groupId, "dataDynamicity", enum_id, space_id, acpl, H5P.DEFAULT);
            //    H5A.write(attr_id, enum_id, currentHandle.AddrOfPinnedObject());
            //    H5A.close(attr_id);
            //}
            //finally
            //{
            //    foreach (GCHandle handle in handles)
            //    {
            //        handle.Free();
            //    }
            //    currentHandle.Free();
            //}
        }
    }
}
